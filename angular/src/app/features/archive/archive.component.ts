import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ChangeDetectionStrategy, Component, HostListener, Input, OnChanges, OnDestroy, OnInit, SimpleChanges } from '@angular/core';
import { apiClient } from '../../core/services/api-client.service';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatChipsModule } from '@angular/material/chips';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatTabsModule } from '@angular/material/tabs';
import { showConfirmDialog, showPromptDialog } from '../../shared/services/dialog.service';
import { archiveFileUrl, deleteArchiveFile, loadArchiveFiles, releaseArchiveFileUrl, saveArchiveFile, saveArchiveFolder, updateArchiveFile } from './archive.service';

type ArchiveEntry = { id: string; name: string; type: string; size: number; modified: number; added: number; favorite: boolean; kind: string; ownerId?: number; blob?: Blob };
type ArchiveShare = { userId: number; name: string; email: string };
type ArchiveUser = { id: number; name: string; email: string };

@Component({
  selector: 'grh-archive',
  standalone: true,
  imports: [CommonModule, FormsModule, MatCheckboxModule, MatChipsModule, MatFormFieldModule, MatIconModule, MatInputModule, MatTabsModule],
  templateUrl: './archive.component.html',
  styleUrl: './archive.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ArchiveComponent implements OnChanges, OnInit, OnDestroy {
  @Input() active = false;
  @Input() canCreate = false;
  @Input() canEdit = false;
  @Input() canDelete = false;
  @Input() canShare = false;
  @Input() currentUserId: number | null = null;
  @Input() language = 'fr';

  files: ArchiveEntry[] = [];
  tab = 'recent';
  query = '';
  kindFilter = 'all';
  favoritesOnly = false;
  loading = false;
  error = false;
  preview: ArchiveEntry | null = null;
  shareEntry: ArchiveEntry | null = null;
  shares: ArchiveShare[] = [];
  matches: ArchiveUser[] = [];
  shareQuery = '';
  shareLoading = false;
  private searchTimer?: number;
  private searchSequence = 0;
  private readonly reloadListener = (): void => { if (this.active) void this.reload(); };

  get isArabic(): boolean { return this.language === 'ar'; }
  get usedBytes(): number { return this.files.reduce((sum, entry) => sum + (entry.size || 0), 0); }
  get visibleEntries(): ArchiveEntry[] {
    const query = this.query.trim().toLocaleLowerCase();
    return this.files.filter(entry => {
      if (this.tab === 'photos' && !(entry.kind === 'file' && entry.type.startsWith('image/'))) return false;
      if (this.tab === 'folders' && entry.kind !== 'folder') return false;
      if (this.tab === 'favorites' && !entry.favorite) return false;
      if (this.favoritesOnly && !entry.favorite) return false;
      if (this.kindFilter === 'images' && !(entry.kind === 'file' && entry.type.startsWith('image/'))) return false;
      if (this.kindFilter === 'documents' && (entry.kind !== 'file' || entry.type.startsWith('image/'))) return false;
      if (this.kindFilter === 'folders' && entry.kind !== 'folder') return false;
      return !query || entry.name.toLocaleLowerCase().includes(query);
    }).sort((a, b) => (b.added || 0) - (a.added || 0));
  }
  get storageLabel(): string { return this.isArabic ? 'تخزين SQLite' : 'Stockage SQLite'; }

  ngOnInit(): void {
    window.addEventListener('grh-archive-reload', this.reloadListener);
    window.addEventListener('templateapp-file-shared', this.reloadListener);
    window.addEventListener('templateapp-archive-changed', this.reloadListener);
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['active']?.currentValue && this.active) void this.reload();
  }

  ngOnDestroy(): void {
    if (this.searchTimer) window.clearTimeout(this.searchTimer);
    if (this.preview) releaseArchiveFileUrl(this.preview);
    window.removeEventListener('grh-archive-reload', this.reloadListener);
    window.removeEventListener('templateapp-file-shared', this.reloadListener);
    window.removeEventListener('templateapp-archive-changed', this.reloadListener);
  }

  async reload(): Promise<void> {
    this.loading = true;
    this.error = false;
    try { this.files = await loadArchiveFiles(this.canCreate) as ArchiveEntry[]; }
    catch { this.error = true; }
    finally { this.loading = false; }
  }

  async upload(files: FileList | null): Promise<void> {
    if (!this.canCreate || !files?.length) return;
    const selected = Array.from(files);
    try {
      await Promise.all(selected.map(file => saveArchiveFile(file)));
      await this.reload();
      this.toast(`${selected.length} ${this.isArabic ? 'ملف تمت إضافته' : `fichier${selected.length > 1 ? 's' : ''} ajouté${selected.length > 1 ? 's' : ''}`} ${this.isArabic ? 'إلى الأرشيف' : 'à l’archive.'}`);
    } catch (error) { this.toast(this.errorMessage(error, 'Impossible d’importer les fichiers.')); }
  }

  async createFolder(): Promise<void> {
    if (!this.canCreate) return;
    const name = await showPromptDialog(this.isArabic ? 'أدخل اسم المجلد الجديد.' : 'Saisissez le nom du nouveau dossier.', { title: this.isArabic ? 'مجلد جديد' : 'Nouveau dossier', placeholder: this.isArabic ? 'اسم المجلد' : 'Nom du dossier', confirmLabel: this.isArabic ? 'إنشاء' : 'Créer' });
    if (!name?.trim()) return;
    try { await saveArchiveFolder(name.trim()); await this.reload(); }
    catch (error) { this.toast(this.errorMessage(error, 'Impossible de créer ce dossier.')); }
  }

  async action(action: string, entry: ArchiveEntry): Promise<void> {
    if (action === 'preview') { this.preview = entry; return; }
    if (action === 'share') { await this.openShare(entry); return; }
    if (action === 'favorite') entry.favorite = !entry.favorite;
    if (action === 'rename') {
      const name = await showPromptDialog(`Saisissez un nouveau nom pour « ${entry.name} ».`, { title: 'Renommer', value: entry.name, placeholder: 'Nom', confirmLabel: 'Enregistrer' });
      if (!name?.trim() || name.trim() === entry.name) return;
      entry.name = name.trim();
    }
    if (action === 'delete') {
      if (!await showConfirmDialog(`Supprimer « ${entry.name} » de l’archive ?`, { title: 'Supprimer de l’archive', confirmLabel: 'Supprimer' })) return;
      try { await deleteArchiveFile(entry); await this.reload(); return; }
      catch (error) { this.toast(this.errorMessage(error, 'Impossible de supprimer ce fichier.')); return; }
    }
    try { await updateArchiveFile(entry); await this.reload(); }
    catch (error) { this.toast(this.errorMessage(error, 'Impossible d’enregistrer les modifications.')); }
  }

  fileUrl(entry: ArchiveEntry): string {
    if (!entry.blob) return '';
    return archiveFileUrl(entry);
  }

  formatSize(bytes: number): string {
    if (bytes < 1024) return `${bytes} o`;
    if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(0)} Ko`;
    if (bytes < 1024 * 1024 * 1024) return `${(bytes / (1024 * 1024)).toFixed(1)} Mo`;
    return `${(bytes / (1024 * 1024 * 1024)).toFixed(1)} Go`;
  }

  fileIcon(entry: ArchiveEntry): string {
    if (entry.kind === 'folder') return 'folder';
    if (entry.type.startsWith('image/')) return 'image';
    if (entry.type === 'application/pdf' || entry.name.toLowerCase().endsWith('.pdf')) return 'picture_as_pdf';
    if (entry.type.startsWith('video/')) return 'movie';
    if (entry.type.startsWith('audio/')) return 'audio_file';
    return 'description';
  }

  canManage(entry: ArchiveEntry): boolean { return this.canEdit && (entry.ownerId == null || entry.ownerId === this.currentUserId); }

  closePreview(): void { this.preview = null; }

  @HostListener('document:keydown.escape') onEscape(): void {
    if (this.preview) this.closePreview();
    else if (this.shareEntry) this.closeShare();
  }

  navigateHome(): void { window.dispatchEvent(new CustomEvent('grh-archive-home')); }

  onDrop(event: DragEvent): void { event.preventDefault(); void this.upload(event.dataTransfer?.files ?? null); }

  onShareSearch(query: string): void {
    this.shareQuery = query;
    this.matches = [];
    const sequence = ++this.searchSequence;
    if (this.searchTimer) window.clearTimeout(this.searchTimer);
    if (query.trim().length < 2) return;
    this.searchTimer = window.setTimeout(async () => {
      try {
        const users = await apiClient.searchArchiveShareUsers(query.trim());
        if (sequence === this.searchSequence) this.matches = users;
      } catch (error) { this.toast(this.errorMessage(error, 'Recherche indisponible.')); }
    }, 250);
  }

  async shareWith(userId: number): Promise<void> {
    if (!this.shareEntry) return;
    const id = this.shareEntry.id;
    try {
      await apiClient.shareArchive(id, userId);
      this.shareQuery = '';
      this.matches = [];
      this.shares = await apiClient.archiveShares(id);
    } catch (error) { this.toast(this.errorMessage(error, 'Impossible de partager cet élément.')); }
  }

  async stopShare(share: ArchiveShare): Promise<void> {
    if (!this.shareEntry) return;
    const id = this.shareEntry.id;
    if (!await showConfirmDialog(`Arrêter le partage avec ${share.name} ?`, { title: 'Arrêter le partage', confirmLabel: 'Arrêter le partage' })) return;
    try { await apiClient.stopArchiveShare(id, share.userId); this.shares = await apiClient.archiveShares(id); }
    catch (error) { this.toast(this.errorMessage(error, 'Impossible d’arrêter ce partage.')); }
  }

  closeShare(): void { this.searchSequence++; this.shareEntry = null; this.shares = []; this.matches = []; this.shareQuery = ''; }

  private async openShare(entry: ArchiveEntry): Promise<void> {
    this.shareEntry = entry;
    this.shareLoading = true;
    try { this.shares = await apiClient.archiveShares(entry.id); }
    catch (error) { this.toast(this.errorMessage(error, 'Impossible de charger les accès.')); }
    finally { this.shareLoading = false; }
  }

  private toast(message: string): void { window.dispatchEvent(new CustomEvent('grh-toast', { detail: message })); }
  private errorMessage(error: unknown, fallback: string): string { return error instanceof Error ? error.message : fallback; }
}
