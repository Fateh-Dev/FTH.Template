import { Routes } from '@angular/router';

export const appRoutes: Routes = [
  {
    path: '',
    loadComponent: () => import('./layout/app-shell.component').then(module => module.AppShellComponent)
  },
  { path: '**', redirectTo: '' }
];
