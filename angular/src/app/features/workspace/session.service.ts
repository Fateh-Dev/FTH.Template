import { Injectable, effect, inject, signal } from '@angular/core';
import { apiClient } from '../../core/services/api-client.service';
import { RealtimeService } from '../../core/realtime.service';
import { Lang } from './i18n';
import { ToastService } from './toast.service';

export type SessionUser = { id: number; name: string; email: string; phone?: string; permissions: string[] };
export type UserProfile = { name: string; email: string; phone: string; image: string };

const PROFILE_STORAGE_KEY = 'template-app-profile';
const INACTIVITY_STORAGE_KEY = 'template-app-last-activity';
const INACTIVITY_LIMIT_MS = 30 * 60 * 1000;

/** Session lifecycle: restore, login, lock, logout, permissions, language, RTL.
 *
 * Replaces the module-level `state`/`navigate`/inactivity functions that used
 * to live in the monolithic workspace.component.ts.
 */
@Injectable({ providedIn: 'root' })
export class SessionService {
  private readonly realtime = inject(RealtimeService);
  private readonly toast = inject(ToastService);

  readonly authReady = signal(false);
  readonly user = signal<SessionUser | null>(null);
  readonly locked = signal(false);
  readonly lockError = signal('');
  readonly lang = signal<Lang>('fr');
  readonly sidebarCollapsed = signal(false);
  readonly mobileOpen = signal(false);
  readonly profile = signal<UserProfile>(this.loadProfile());

  private inactivityTimer = 0;
  private lastActivityAt = 0;
  private lastActivityPersistedAt = 0;

  constructor() {
    effect(() => {
      const lang = this.lang();
      document.documentElement.lang = lang === 'ar' ? 'ar-DZ' : 'fr';
      document.documentElement.dir = lang === 'ar' ? 'rtl' : 'ltr';
    });
    this.initializeInactivityTracking();
  }

  can(permission: string): boolean {
    return this.user()?.permissions?.includes(permission) ?? false;
  }

  defaultLandingPage(): string {
    const permissions: Record<string, string> = {
      dashboard: 'dashboard.view', vehicles: 'vehicles.view', clients: 'clients.view', contracts: 'contracts.view',
      fleet: 'fleet.view', reports: 'reports.view', archive: 'archive.view', users: 'users.view',
      roles: 'roles.view', settings: 'settings.view'
    };
    return Object.entries(permissions).find(([, permission]) => this.can(permission))?.[0] ?? 'profile';
  }

  toggleLanguage(): void {
    this.lang.update(lang => (lang === 'fr' ? 'ar' : 'fr'));
  }

  toggleSidebar(): void {
    if (window.innerWidth <= 820) this.mobileOpen.update(open => !open);
    else this.sidebarCollapsed.update(collapsed => !collapsed);
  }

  closeMobileSidebar(): void { this.mobileOpen.set(false); }

  /** Restores the session from the stored access token. Safe to call once at bootstrap. */
  async restoreSession(): Promise<void> {
    if (!apiClient.accessToken()) {
      this.authReady.set(true);
      return;
    }
    try {
      const user = await apiClient.me() as SessionUser;
      this.user.set(user);
      this.syncProfile(user);
      this.authReady.set(true);
      if (!this.startInactivityTracking()) return;
      void this.connectRealtime();
    } catch {
      this.clearSession();
    }
  }

  async login(email: string, password: string): Promise<SessionUser> {
    const user = await apiClient.login(email, password) as SessionUser;
    this.user.set(user);
    this.syncProfile(user);
    this.locked.set(false);
    this.lockError.set('');
    this.startInactivityTracking(true);
    void this.connectRealtime();
    return user;
  }

  async unlock(password: string): Promise<void> {
    const email = this.user()?.email;
    if (!email) throw new Error('Session expirée, reconnectez-vous.');
    const user = await apiClient.login(email, password) as SessionUser;
    this.user.set(user);
    this.locked.set(false);
    this.lockError.set('');
    this.startInactivityTracking(true);
    void this.connectRealtime();
  }

  lockSession(): void {
    if (!this.user() || this.locked()) return;
    this.stopInactivityTracking();
    this.locked.set(true);
    this.lockError.set('');
    apiClient.clearSession();
    void this.realtime.disconnect();
  }

  async logout(): Promise<void> {
    this.stopInactivityTracking(true);
    void this.realtime.disconnect();
    void apiClient.logout().catch(() => undefined);
    this.clearSession();
  }

  private clearSession(): void {
    apiClient.clearSession();
    this.user.set(null);
    this.locked.set(false);
    this.authReady.set(true);
  }

  private syncProfile(user: SessionUser): void {
    this.profile.update(profile => ({ ...profile, name: user.name, email: user.email, phone: user.phone ?? '' }));
  }

  private loadProfile(): UserProfile {
    try {
      const saved = JSON.parse(localStorage.getItem(PROFILE_STORAGE_KEY) || 'null') as Partial<UserProfile> | null;
      return { name: saved?.name || 'Template Administrator', email: saved?.email || 'admin@template-app.local', phone: saved?.phone || '', image: saved?.image || '' };
    } catch {
      return { name: 'Template Administrator', email: 'admin@template-app.local', phone: '', image: '' };
    }
  }

  persistProfile(profile: UserProfile): void {
    this.profile.set(profile);
    try { localStorage.setItem(PROFILE_STORAGE_KEY, JSON.stringify(profile)); } catch { /* Storage may be unavailable. */ }
  }

  private connectRealtime(): void {
    void this.realtime.connect().catch(() => {
      this.toast.show(this.lang() === 'ar' ? 'الاتصال المباشر غير متاح. تحقق من تشغيل الخادم.' : 'Connexion temps réel indisponible. Vérifiez que le serveur est démarré.');
    });
  }

  // ---- Inactivity tracking (ported from the original implementation) ----

  private stopInactivityTracking(clearStoredActivity = false): void {
    window.clearTimeout(this.inactivityTimer);
    this.inactivityTimer = 0;
    this.lastActivityAt = 0;
    this.lastActivityPersistedAt = 0;
    if (clearStoredActivity) {
      try { sessionStorage.removeItem(INACTIVITY_STORAGE_KEY); } catch { /* Storage may be unavailable in private contexts. */ }
    }
  }

  private checkInactivity(now = Date.now()): boolean {
    if (!this.user() || this.locked() || !this.lastActivityAt) return false;
    if (now - this.lastActivityAt < INACTIVITY_LIMIT_MS) return false;
    this.lockSession();
    return true;
  }

  private scheduleInactivityLock(now = Date.now()): void {
    window.clearTimeout(this.inactivityTimer);
    const remaining = Math.max(0, INACTIVITY_LIMIT_MS - (now - this.lastActivityAt));
    this.inactivityTimer = window.setTimeout(() => {
      if (!this.checkInactivity()) this.scheduleInactivityLock();
    }, remaining);
  }

  private recordUserActivity = (): void => {
    const now = Date.now();
    if (this.checkInactivity(now) || !this.user() || this.locked()) return;
    this.lastActivityAt = now;
    if (now - this.lastActivityPersistedAt >= 15_000) {
      try { sessionStorage.setItem(INACTIVITY_STORAGE_KEY, String(now)); } catch { /* The in-memory timer still enforces the lock. */ }
      this.lastActivityPersistedAt = now;
    }
    this.scheduleInactivityLock(now);
  };

  private startInactivityTracking(resetActivity = false): boolean {
    this.stopInactivityTracking();
    if (!this.user() || this.locked()) return false;
    const now = Date.now();
    let savedActivity = 0;
    try {
      if (!resetActivity) savedActivity = Number(sessionStorage.getItem(INACTIVITY_STORAGE_KEY)) || 0;
      else sessionStorage.removeItem(INACTIVITY_STORAGE_KEY);
    } catch { /* Fall back to the current page session. */ }
    this.lastActivityAt = savedActivity || now;
    this.lastActivityPersistedAt = savedActivity;
    if (this.checkInactivity(now)) return false;
    if (!savedActivity) {
      try { sessionStorage.setItem(INACTIVITY_STORAGE_KEY, String(now)); } catch { /* The in-memory timer still enforces the lock. */ }
      this.lastActivityPersistedAt = now;
    }
    this.scheduleInactivityLock(now);
    return true;
  }

  private initializeInactivityTracking(): void {
    for (const eventName of ['pointerdown', 'keydown', 'wheel', 'touchstart', 'click', 'mousemove'])
      window.addEventListener(eventName, this.recordUserActivity, { passive: true });
    window.addEventListener('focus', this.recordUserActivity);
    document.addEventListener('visibilitychange', () => {
      if (document.visibilityState === 'visible') this.recordUserActivity();
    });
  }
}
