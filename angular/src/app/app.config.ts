import { ApplicationConfig, inject, provideAppInitializer } from '@angular/core';
import { provideRouter, withInMemoryScrolling } from '@angular/router';
import { appRoutes } from './app.routes';
import { SessionService } from './features/workspace/session.service';

export const appConfig: ApplicationConfig = {
  providers: [
    provideRouter(appRoutes, withInMemoryScrolling({ anchorScrolling: 'enabled', scrollPositionRestoration: 'enabled' })),
    // Restore the session (access token → /auth/me) before the first navigation
    // so auth/permission guards run against the final state.
    provideAppInitializer(() => inject(SessionService).restoreSession())
  ]
};
