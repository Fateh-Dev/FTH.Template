import { ErrorHandler, Injectable } from '@angular/core';

/**
 * Catches uncaught promise rejections and zone-less errors.
 * Routes them to the console (and could forward to a telemetry endpoint).
 */
@Injectable()
export class GlobalErrorHandler implements ErrorHandler {
  handleError(error: unknown): void {
    console.error('[GlobalErrorHandler]', error);
  }
}
