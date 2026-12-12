import { Injectable, signal } from '@angular/core';

export type Toast = { id: number; message: string };

/** Signal-based replacement for the old `showToast` DOM injection. */
@Injectable({ providedIn: 'root' })
export class ToastService {
  private nextId = 0;
  readonly toasts = signal<Toast[]>([]);

  show(message: string): void {
    if (!message) return;
    const toast: Toast = { id: ++this.nextId, message };
    this.toasts.update(list => [...list.slice(-2), toast]);
    window.setTimeout(() => this.dismiss(toast.id), 2800);
  }

  dismiss(id: number): void {
    this.toasts.update(list => list.filter(toast => toast.id !== id));
  }
}
