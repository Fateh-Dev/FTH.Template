import { ChangeDetectionStrategy, Component, HostListener, OnDestroy, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { DialogOptions } from '../services/dialog.service';

type PendingDialog = { mode: 'alert' | 'confirm' | 'prompt'; message: string; options: DialogOptions; resolve: (value: string | boolean | null) => void; value: string };

@Component({
  selector: 'grh-dialog-host',
  standalone: true,
  imports: [FormsModule, MatFormFieldModule, MatInputModule],
  templateUrl: './dialog-host.component.html',
  styleUrl: './dialog-host.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class DialogHostComponent implements OnInit, OnDestroy {
  readonly pending = signal<PendingDialog | null>(null);
  private readonly listener = (event: Event): void => {
    const detail = (event as CustomEvent<Omit<PendingDialog, 'value'>>).detail;
    const current = this.pending();
    current?.resolve(current.mode === 'prompt' ? null : false);
    this.pending.set({ ...detail, value: detail.options.value || '' });
    window.setTimeout(() => document.querySelector<HTMLInputElement>('.app-dialog-input')?.focus() ?? document.querySelector<HTMLButtonElement>('[data-dialog-confirm]')?.focus());
  };

  ngOnInit(): void { window.addEventListener('grh-dialog-request', this.listener); }
  ngOnDestroy(): void { window.removeEventListener('grh-dialog-request', this.listener); this.pending()?.resolve(false); }

  @HostListener('document:keydown.escape') onEscape(): void {
    const dialog = this.pending();
    if (dialog) this.finish(dialog.mode === 'prompt' ? null : false);
  }

  finish(value?: string | boolean | null): void {
    const dialog = this.pending();
    if (!dialog) return;
    dialog.resolve(dialog.mode === 'prompt' ? value === true ? dialog.value : null : value === true);
    this.pending.set(null);
  }

  get title(): string {
    const dialog = this.pending();
    return dialog?.options.title || (dialog?.mode === 'alert' ? 'Information' : dialog?.mode === 'prompt' ? 'Saisie' : 'Confirmer');
  }
}
