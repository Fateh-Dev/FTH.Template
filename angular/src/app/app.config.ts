import { ApplicationConfig, provideZonelessChangeDetection } from '@angular/core';
import { provideRouter, withComponentInputBinding } from '@angular/router';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { provideAnimationsAsync } from '@angular/platform-browser/animations/async';
import { appRoutes } from './app.routes';
import { tokenInterceptor } from './core/auth/token.interceptor';
import { unauthInterceptor } from './core/auth/unauth.interceptor';
import { GlobalErrorHandler } from './core/errors/global-error.handler';

export const appConfig: ApplicationConfig = {
  providers: [
    provideRouter(appRoutes, withComponentInputBinding()),
    provideHttpClient(withInterceptors([tokenInterceptor, unauthInterceptor])),
    provideAnimationsAsync(),
    { provide: GlobalErrorHandler, useClass: GlobalErrorHandler },
  ],
};
