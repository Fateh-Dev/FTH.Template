import { CanMatchFn, Routes } from '@angular/router';

const shell = () => import('./layout/app-shell.component').then(module => module.AppShellComponent);
const screens = [
  'login', 'dashboard', 'vehicles', 'clients', 'contracts', 'returns', 'fleet', 'maintenance',
  'consumables', 'coverage', 'fuel', 'alerts', 'audit', 'employees', 'leaves',
  'archive', 'reports', 'profile', 'roles', 'users', 'settings'
];
const validScreen: CanMatchFn = (_route, segments) => screens.includes(segments[0]?.path || '');

export const appRoutes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: ':page', loadComponent: shell, canMatch: [validScreen] },
  { path: '**', redirectTo: 'dashboard' }
];
