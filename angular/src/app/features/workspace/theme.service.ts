import { Injectable, effect, signal } from '@angular/core';
import { shade } from './utils';

const THEME_STORAGE_KEY = 'grh-theme';
const DEFAULT_PRIMARY = '#0D47A1';
const DEFAULT_SECONDARY = '#0D9488';

/** Theme colors with localStorage persistence + CSS variable application. */
@Injectable({ providedIn: 'root' })
export class ThemeService {
  readonly primaryColor = signal<string>(DEFAULT_PRIMARY);
  readonly secondaryColor = signal<string>(DEFAULT_SECONDARY);

  constructor() {
    this.load();
    effect(() => this.apply());
  }

  private load(): void {
    try {
      const saved = JSON.parse(localStorage.getItem(THEME_STORAGE_KEY) || '{}') as { primary?: string; secondary?: string };
      if (saved.primary) this.primaryColor.set(saved.primary);
      if (saved.secondary) this.secondaryColor.set(saved.secondary);
    } catch { /* Corrupt theme storage falls back to defaults. */ }
  }

  setPrimary(color: string): void { this.primaryColor.set(color); this.persist(); }
  setSecondary(color: string): void { this.secondaryColor.set(color); this.persist(); }

  reset(): void {
    this.primaryColor.set(DEFAULT_PRIMARY);
    this.secondaryColor.set(DEFAULT_SECONDARY);
    try { localStorage.removeItem(THEME_STORAGE_KEY); } catch { /* Storage may be unavailable. */ }
  }

  private persist(): void {
    try {
      localStorage.setItem(THEME_STORAGE_KEY, JSON.stringify({ primary: this.primaryColor(), secondary: this.secondaryColor() }));
    } catch { /* Storage may be unavailable. */ }
    this.apply();
  }

  private apply(): void {
    const root = document.documentElement;
    const primary = this.primaryColor();
    const secondary = this.secondaryColor();
    root.style.setProperty('--primary', primary);
    root.style.setProperty('--primary-dark', shade(primary, -52));
    root.style.setProperty('--primary-deep', shade(primary, -35));
    root.style.setProperty('--primary-light', shade(primary, 35));
    root.style.setProperty('--secondary', secondary);
    root.style.setProperty('--accent', secondary);
    root.style.setProperty('--on-primary', '#FFFFFF');
  }
}
