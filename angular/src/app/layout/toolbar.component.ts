import { ChangeDetectionStrategy, Component, Input } from '@angular/core';
import { MatIconModule } from '@angular/material/icon';
import { MatMenuModule } from '@angular/material/menu';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatTooltipModule } from '@angular/material/tooltip';

@Component({
  selector: 'grh-toolbar',
  standalone: true,
  imports: [MatIconModule, MatMenuModule, MatToolbarModule, MatTooltipModule],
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

  private readonly pageTitles: Record<string, [string, string]> = {
    dashboard: ['Tableau de bord', 'لوحة التحكم'],
    vehicles: ['Véhicules', 'المركبات'],
    clients: ['Clients', 'العملاء'],
    contracts: ['Contrats de location', 'عقود الإيجار'],
    returns: ['Retours de véhicules', 'إرجاع المركبات'],
    fleet: ['Suivi de flotte', 'متابعة الأسطول'],
    maintenance: ['Maintenance', 'الصيانة'],
    consumables: ['Consommables', 'المستهلكات'],
    coverage: ['Assurance et contrôles', 'التأمين والفحص'],
    fuel: ['Carburant', 'الوقود'],
    alerts: ['Centre d’alertes', 'مركز التنبيهات'],
    audit: ['Journal des actions', 'سجل التغييرات'],
    reports: ['Rapports et alertes', 'التقارير والتنبيهات'],
    archive: ['Archive', 'الأرشيف'],
    profile: ['Mon profil', 'الملف الشخصي'],
    roles: ['Rôles et permissions', 'الأدوار والصلاحيات'],
    users: ['Utilisateurs', 'المستخدمون'],
    settings: ['Paramètres', 'الإعدادات'],
  };

  get pageTitle(): string {
    const entry = this.pageTitles[this.page] ?? this.pageTitles['dashboard'];
    return this.language === 'ar' ? entry[1] : entry[0];
  }

  emit(action: string): void {
    window.dispatchEvent(new CustomEvent('grh-toolbar-action', { detail: { action } }));
  }
}
