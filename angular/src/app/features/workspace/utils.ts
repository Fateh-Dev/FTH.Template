import { Lang } from './i18n';

/** Formats an amount in Algerian dinars for the active locale. */
export function money(value: number | string | null | undefined, lang: Lang): string {
  return new Intl.NumberFormat(lang === 'ar' ? 'ar-DZ' : 'fr-DZ', { style: 'currency', currency: 'DZD', maximumFractionDigits: 0 }).format(Number(value || 0));
}

/** Human-readable file size for message/mail attachments. */
export function formatFileSize(size = 0): string {
  if (size >= 1024 * 1024) return `${(size / (1024 * 1024)).toFixed(1)} Mo`;
  if (size >= 1024) return `${Math.max(1, Math.round(size / 1024))} Ko`;
  return `${size} o`;
}

/** Builds a `src="data:..."` URL for inline attachment previews. */
export function attachmentSrc(name: string, contentType: string, base64: string): string {
  const type = (contentType || (name.toLowerCase().endsWith('.pdf') ? 'application/pdf' : 'application/octet-stream')).split(';')[0];
  return `data:${type};base64,${base64}`;
}

/** Triggers a CSV download with a BOM so Excel renders accents correctly. */
export function downloadCsv(filename: string, rows: (string | number | null | undefined)[][]): void {
  const csv = rows.map(row => row.map(cell => `"${String(cell ?? '').replace(/"/g, '""')}`).join(';')).join('\n');
  const blob = new Blob([`\uFEFF${csv}`], { type: 'text/csv;charset=utf-8' });
  const url = URL.createObjectURL(blob);
  const link = document.createElement('a');
  link.href = url;
  link.download = filename;
  link.click();
  setTimeout(() => URL.revokeObjectURL(url), 1000);
}

/** Lightens/darkens a hex color (used for theme color derivations). */
export function shade(hex: string, amount: number): string {
  const value = Number.parseInt(hex.slice(1), 16);
  const channel = (shift: number): number => Math.max(0, Math.min(255, ((value >> shift) & 255) + amount));
  return `#${[channel(16), channel(8), channel(0)].map(v => v.toString(16).padStart(2, '0')).join('')}`;
}

/** Converts a File to base64 without loading it all into one string chunk. */
export async function fileToBase64(file: File): Promise<string> {
  const bytes = new Uint8Array(await file.arrayBuffer());
  let binary = '';
  for (let offset = 0; offset < bytes.length; offset += 0x8000) binary += String.fromCharCode(...bytes.subarray(offset, offset + 0x8000));
  return btoa(binary);
}

/** Today's date as an ISO yyyy-MM-dd string (form defaults). */
export function todayIso(): string {
  return new Date().toISOString().slice(0, 10);
}

/** Bilingual status labels shared by vehicles, contracts and fleet records. */
export function statusLabel(value: string, lang: Lang): string {
  const labels = lang === 'ar'
    ? { available: 'متاحة', rented: 'مؤجرة', maintenance: 'في الصيانة', inactive: 'غير نشطة', draft: 'مسودة', active: 'قيد الإيجار', completed: 'مكتمل', cancelled: 'ملغى', scheduled: 'مجدول', 'in-progress': 'قيد التنفيذ', valid: 'ساري', returned: 'منتهٍ' }
    : { available: 'Disponible', rented: 'En location', maintenance: 'En entretien', inactive: 'Inactif', draft: 'Brouillon', active: 'En cours', completed: 'Terminé', cancelled: 'Annulé', scheduled: 'Planifié', 'in-progress': 'En cours', valid: 'Valide', returned: 'Terminé' };
  return labels[value as keyof typeof labels] || value;
}
