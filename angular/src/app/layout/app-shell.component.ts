import { AfterViewInit, ChangeDetectionStrategy, Component, signal } from '@angular/core';
import { NavigationEnd, Router } from '@angular/router';
import { ToolbarComponent } from './toolbar.component';
import { RealtimeService } from '../core/realtime.service';
import { WorkspaceComponent } from '../features/workspace/workspace.component';
import { ArchiveComponent } from '../features/archive/archive.component';
import { DialogHostComponent } from '../shared/components/dialog-host.component';

type GrhView = { authReady?: boolean; login: boolean; locked?: boolean; page: string; lang: string; sidebarCollapsed: boolean; profileName?: string; profileImage?: string; userId?: number; permissions?: string[] };

@Component({
  selector: 'grh-shell',
  standalone: true,
  imports: [ToolbarComponent, WorkspaceComponent, ArchiveComponent, DialogHostComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './app-shell.component.html',
  styleUrl: './app-shell.component.scss'
})
export class AppShellComponent implements AfterViewInit {
  constructor(private readonly realtime: RealtimeService, private readonly router: Router) {}
  readonly login = signal(false);
  readonly authReady = signal(false);
  readonly page = signal('dashboard');
  readonly language = signal('fr');
  readonly sidebarCollapsed = signal(false);
  readonly profileName = signal('Template Administrator');
  readonly locked = signal(false);
  readonly profileImage = signal('');
  readonly userId = signal<number | null>(null);
  readonly permissions = signal<string[]>([]);

  ngAfterViewInit(): void {
    this.router.events.subscribe(event => {
      if (!(event instanceof NavigationEnd)) return;
      const page = event.urlAfterRedirects.split('?')[0].split('/').filter(Boolean)[0] || '';
      if (page && page !== 'login') window.dispatchEvent(new CustomEvent('grh-route-request', { detail: page }));
    });
    const initialPage = this.router.url.split('?')[0].split('/').filter(Boolean)[0] || '';
    if (initialPage && initialPage !== 'login') window.dispatchEvent(new CustomEvent('grh-route-request', { detail: initialPage }));

    window.addEventListener('grh-view', ((event: CustomEvent<GrhView>) => {
      const view = event.detail;
      this.authReady.set(Boolean(view.authReady));
      this.login.set(Boolean(view.login));
      this.page.set(view.page || 'dashboard');
      this.language.set(view.lang || 'fr');
      this.sidebarCollapsed.set(Boolean(view.sidebarCollapsed));
      this.profileName.set(view.profileName || 'Template Administrator');
      this.profileImage.set(view.profileImage || '');
      this.locked.set(Boolean(view.locked));
      this.userId.set(view.userId ?? null);
      this.permissions.set(view.permissions || []);
    }) as EventListener);

    window.addEventListener('grh-authenticated', () => {
      void this.realtime.connect().catch(() => window.dispatchEvent(new CustomEvent('templateapp-connection-error')));
    });
    window.addEventListener('grh-logout', () => { void this.realtime.disconnect(); });
  }
}
