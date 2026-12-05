import { AfterViewInit, ChangeDetectionStrategy, Component, signal } from '@angular/core';
import { ToolbarComponent } from './toolbar.component';
import { RealtimeService } from '../core/realtime.service';

type GrhView = { authReady?: boolean; login: boolean; locked?: boolean; page: string; lang: string; sidebarCollapsed: boolean; profileName?: string; profileImage?: string };

@Component({
  selector: 'grh-shell',
  standalone: true,
  imports: [ToolbarComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './app-shell.component.html',
  styleUrl: './app-shell.component.scss'
})
export class AppShellComponent implements AfterViewInit {
  constructor(private readonly realtime: RealtimeService) {}
  readonly login = signal(false);
  readonly authReady = signal(false);
  readonly page = signal('dashboard');
  readonly language = signal('fr');
  readonly sidebarCollapsed = signal(false);
  readonly profileName = signal('Template Administrator');
  readonly locked = signal(false);
  readonly profileImage = signal('');

  ngAfterViewInit(): void {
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
    }) as EventListener);

    window.addEventListener('grh-authenticated', () => {
      void this.realtime.connect().catch(() => window.dispatchEvent(new CustomEvent('templateapp-connection-error')));
    });
    window.addEventListener('grh-logout', () => { void this.realtime.disconnect(); });

    void import('../features/legacy/app.js');
  }
}
