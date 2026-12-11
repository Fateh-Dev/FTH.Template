import { Component, inject } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef, MatDialogModule } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';

export interface ConfirmDialogData {
  title: string;
  message: string;
  confirmText?: string;
  cancelText?: string;
  destructive?: boolean;
}

/**
 * Replacement for the legacy `dialogs.js` helper.
 * Wraps Angular Material's MatDialog with a typed confirm contract.
 *
 * Usage:
 *   const ref = dialog.open(ConfirmDialogComponent, {
 *     data: { title: 'Delete employee', message: 'Are you sure?' }
 *   });
 *   ref.afterClosed().subscribe((confirmed) => { ... });
 */
@Component({
  selector: 'grh-confirm-dialog',
  standalone: true,
  imports: [MatDialogModule, MatButtonModule],
  template: `
    <h2 mat-dialog-title>{{ data.title }}</h2>
    <mat-dialog-content>{{ data.message }}</mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button mat-dialog-close>{{ data.cancelText ?? 'Cancel' }}</button>
      <button
        mat-button
        [mat-dialog-close]="true"
        [color]="data.destructive ? 'warn' : 'primary'"
      >
        {{ data.confirmText ?? 'Confirm' }}
      </button>
    </mat-dialog-actions>
  `,
})
export class ConfirmDialogComponent {
  readonly data = inject<ConfirmDialogData>(MAT_DIALOG_DATA);
  readonly ref = inject(MatDialogRef<ConfirmDialogComponent>);
}
