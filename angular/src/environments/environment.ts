export interface Environment {
  apiUrl: string;
  production: boolean;
  /** Default SignalR hub endpoint (relative path is proxied in dev). */
  hubUrl: string;
}

export const ENVIRONMENT = 'ENVIRONMENT';
