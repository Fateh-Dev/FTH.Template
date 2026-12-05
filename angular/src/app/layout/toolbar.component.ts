import { ChangeDetectionStrategy, Component, Input } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatMenuModule } from '@angular/material/menu';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatTooltipModule } from '@angular/material/tooltip';

@Component({
  selector: 'grh-toolbar',
  standalone: true,
  imports: [MatButtonModule, MatIconModule, MatMenuModule, MatToolbarModule, MatTooltipModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './toolbar.component.html',
  styleUrl: './toolbar.component.scss',
})
export class ToolbarComponent {
  @Input() page = 'dashboard';
  @Input() language = 'fr';
  @Input() sidebarCollapsed = false;
  @Input() userName = 'Template Administrator';
  @Input() profileImage = '';

  get userInitials(): string {
    return this.userName.trim().split(/\s+/).slice(0, 2).map(part => part[0]?.toUpperCase() || '').join('') || 'U';
  }

  get menuLabel(): string {
    return this.sidebarCollapsed ? 'Développer le menu' : 'Réduire le menu';
  }

  emit(action: string): void {
    window.dispatchEvent(new CustomEvent('grh-toolbar-action', { detail: { action } }));
  }
}
