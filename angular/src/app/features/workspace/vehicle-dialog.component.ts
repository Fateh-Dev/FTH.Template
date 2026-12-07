import { Component, EventEmitter, Input, OnChanges, Output, SimpleChanges, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatChipsModule } from '@angular/material/chips';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatRadioModule } from '@angular/material/radio';
import { MatSelectModule } from '@angular/material/select';
import { MatTabsModule } from '@angular/material/tabs';

type VehicleRecord = Record<string, any>;

@Component({
  selector: 'grh-vehicle-dialog',
  standalone: true,
  imports: [ReactiveFormsModule, MatChipsModule, MatFormFieldModule, MatIconModule, MatInputModule, MatRadioModule, MatSelectModule, MatTabsModule],
  templateUrl: './vehicle-dialog.component.html',
  styleUrl: './vehicle-dialog.component.scss'
})
export class VehicleDialogComponent implements OnChanges {
  private readonly formBuilder = inject(FormBuilder);
  @Input() vehicle: VehicleRecord | null = null;
  @Output() closed = new EventEmitter<void>();
  @Output() saved = new EventEmitter<VehicleRecord>();

  readonly form = this.formBuilder.group({
    registration: ['', Validators.required],
    make: ['', Validators.required],
    model: ['', Validators.required],
    year: [new Date().getFullYear(), [Validators.required, Validators.min(1950), Validators.max(2200)]],
    dailyRate: [0, [Validators.required, Validators.min(0)]],
    status: ['available', Validators.required],
    category: ['Berline'],
    fuel: ['Diesel'],
    transmission: ['Manuelle'],
    color: [''],
    seats: [5, [Validators.required, Validators.min(1), Validators.max(100)]],
    purchasePrice: [0, Validators.min(0)],
    mileage: [0, [Validators.required, Validators.min(0)]],
    notes: ['']
  });

  previewData: string | null = null;
  private imageDraft: { imageData: string; thumbnailData: string } | null = null;
  private imageError = '';
  saving = false;

  ngOnChanges(changes: SimpleChanges): void {
    if (!changes['vehicle']) return;
    const vehicle = this.vehicle || {};
    this.form.reset({
      registration: vehicle['registration'] || '', make: vehicle['make'] || '', model: vehicle['model'] || '',
      year: vehicle['year'] || new Date().getFullYear(), dailyRate: vehicle['dailyRate'] ?? 0,
      status: vehicle['status'] || 'available', category: vehicle['category'] || 'Berline', fuel: vehicle['fuel'] || 'Diesel',
      transmission: vehicle['transmission'] || 'Manuelle', color: vehicle['color'] || '', seats: vehicle['seats'] || 5,
      purchasePrice: vehicle['purchasePrice'] ?? 0, mileage: vehicle['mileage'] ?? 0, notes: vehicle['notes'] || ''
    });
    this.previewData = vehicle['thumbnailData'] || vehicle['ThumbnailData'] || vehicle['imageData'] || vehicle['ImageData'] || null;
    this.imageDraft = null;
    this.imageError = '';
    this.saving = false;
  }

  async onPhotoSelected(event: Event): Promise<void> {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) return;
    if (!['image/jpeg', 'image/png', 'image/webp'].includes(file.type) || file.size > 8 * 1024 * 1024) {
      this.imageError = 'Choisissez une image PNG, JPEG ou WebP de moins de 8 Mo.';
      input.value = '';
      return;
    }
    try {
      this.imageDraft = await this.prepareImage(file);
      this.previewData = this.imageDraft.thumbnailData;
      this.imageError = '';
    } catch {
      this.imageDraft = null;
      this.imageError = 'Impossible de préparer cette image. Essayez un autre fichier.';
      input.value = '';
    }
  }

  submit(): void {
    if (this.form.invalid || this.saving) {
      this.form.markAllAsTouched();
      return;
    }
    this.saving = true;
    this.saved.emit({ ...this.form.getRawValue(), ...(this.imageDraft || {}) });
  }

  setSaving(value: boolean): void { this.saving = value; }
  get isEditing(): boolean { return Boolean(this.vehicle?.['id']); }
  get photoError(): string { return this.imageError; }

  private prepareImage(file: File): Promise<{ imageData: string; thumbnailData: string }> {
    return new Promise((resolve, reject) => {
      const reader = new FileReader();
      reader.onerror = () => reject(new Error('read failed'));
      reader.onload = () => {
        const image = new Image();
        image.onerror = () => reject(new Error('decode failed'));
        image.onload = () => {
          try {
            const scale = Math.min(1, 1600 / Math.max(image.naturalWidth, image.naturalHeight));
            const photo = document.createElement('canvas');
            photo.width = Math.max(1, Math.round(image.naturalWidth * scale));
            photo.height = Math.max(1, Math.round(image.naturalHeight * scale));
            photo.getContext('2d')!.drawImage(image, 0, 0, photo.width, photo.height);
            const thumbnail = document.createElement('canvas');
            thumbnail.width = 320; thumbnail.height = 200;
            const cropScale = Math.max(320 / image.naturalWidth, 200 / image.naturalHeight);
            const cropWidth = image.naturalWidth * cropScale; const cropHeight = image.naturalHeight * cropScale;
            thumbnail.getContext('2d')!.drawImage(image, (320 - cropWidth) / 2, (200 - cropHeight) / 2, cropWidth, cropHeight);
            resolve({ imageData: photo.toDataURL('image/jpeg', 0.84), thumbnailData: thumbnail.toDataURL('image/jpeg', 0.78) });
          } catch (error) { reject(error); }
        };
        image.src = String(reader.result);
      };
      reader.readAsDataURL(file);
    });
  }
}
