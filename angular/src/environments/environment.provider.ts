import { Provider } from '@angular/core';
import { environment as devEnv } from './environment.development';
import { environment as prodEnv } from './environment.production';
import { ENVIRONMENT } from './environment';

export const environmentProvider: Provider =
  typeof window !== 'undefined' && window.location.hostname === 'localhost'
    ? { provide: ENVIRONMENT, useValue: devEnv }
    : { provide: ENVIRONMENT, useValue: prodEnv };
