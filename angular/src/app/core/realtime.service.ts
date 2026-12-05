import { Injectable } from '@angular/core';
import { HubConnection, HubConnectionBuilder, LogLevel } from '@microsoft/signalr';

@Injectable({ providedIn: 'root' })
export class RealtimeService {
  private connection?: HubConnection;
  private starting?: Promise<void>;

  async connect(): Promise<void> {
    if (this.connection?.state === 'Connected') return;
    if (this.starting) return this.starting;

    const local = ['localhost', '127.0.0.1'].includes(window.location.hostname);
    const url = local
      ? `${window.location.protocol}//${window.location.hostname}:5000/hubs/app`
      : `${window.location.origin}/hubs/app`;
    const connection = new HubConnectionBuilder()
      .withUrl(url, { accessTokenFactory: () => {
        try { return sessionStorage.getItem('template-app-access-token') || ''; }
        catch { return ''; }
      } })
      .withAutomaticReconnect()
      .configureLogging(LogLevel.Warning)
      .build();

    connection.on('directMessageReceived', payload => this.dispatch('templateapp-direct-message', payload));
    connection.on('localMailReceived', payload => this.dispatch('templateapp-local-mail', payload));
    connection.on('notificationReceived', payload => this.dispatch('templateapp-notification', payload));
    connection.on('archiveChanged', payload => this.dispatch('templateapp-archive-changed', payload));
    connection.on('fileShared', payload => this.dispatch('templateapp-file-shared', payload));
    this.connection = connection;
    this.starting = connection.start().catch(error => {
      this.connection = undefined;
      throw error;
    }).finally(() => { this.starting = undefined; });

    return this.starting;
  }

  async disconnect(): Promise<void> {
    const connection = this.connection;
    this.connection = undefined;
    if (connection) await connection.stop();
  }

  private dispatch(name: string, detail: unknown): void {
    window.dispatchEvent(new CustomEvent(name, { detail }));
  }
}
