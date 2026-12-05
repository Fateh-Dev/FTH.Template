import { apiClient } from '../../core/api-client.js';
import { escapeHtml } from '../../shared/escape-html.js';

const legacyDatabaseName = 'template-app-archive';
const legacyStoreName = 'entries';
const objectUrls = new Map();

function readLegacyArchive() {
  return new Promise((resolve, reject) => {
    const request = indexedDB.open(legacyDatabaseName, 1);
    request.onupgradeneeded = () => request.result.createObjectStore(legacyStoreName, { keyPath: 'id' });
    request.onsuccess = () => {
      const transaction = request.result.transaction(legacyStoreName, 'readonly');
      const getAll = transaction.objectStore(legacyStoreName).getAll();
      getAll.onsuccess = () => resolve(getAll.result || []);
      getAll.onerror = () => reject(getAll.error);
    };
    request.onerror = () => reject(request.error);
  });
}

async function migrateLegacyArchive(canCreate) {
  const marker = 'template-app-archive-sqlite-migrated';
  if (localStorage.getItem(marker) || !canCreate) return;
  const legacy = await readLegacyArchive().catch(() => []);
  if (legacy.length) {
    const current = new Set((await apiClient.archiveFiles()).map(entry => entry.id));
    for (const entry of legacy) {
      if (current.has(entry.id)) continue;
      let contentBase64 = '';
      if (entry.kind !== 'folder' && entry.blob) {
        if (entry.blob.size > 15 * 1024 * 1024) continue;
        const bytes = new Uint8Array(await entry.blob.arrayBuffer());
        let binary = '';
        for (let offset = 0; offset < bytes.length; offset += 0x8000) binary += String.fromCharCode(...bytes.subarray(offset, offset + 0x8000));
        contentBase64 = btoa(binary);
      }
      await apiClient.createArchiveFile({ id: entry.id, name: entry.name, type: entry.type, modified: entry.modified || 0, added: entry.added || 0, favorite: Boolean(entry.favorite), kind: entry.kind || 'file', contentBase64 });
    }
  }
  localStorage.setItem(marker, 'true');
}

function hydrateArchiveEntry(entry) {
  const binary = atob(entry.contentBase64 || '');
  const bytes = Uint8Array.from(binary, char => char.charCodeAt(0));
  const { contentBase64, ...metadata } = entry;
  return { ...metadata, blob: entry.kind === 'folder' ? undefined : new Blob([bytes], { type: entry.type || 'application/octet-stream' }) };
}

export async function loadArchiveFiles(canCreate = false) {
  await migrateLegacyArchive(canCreate);
  return (await apiClient.archiveFiles()).map(hydrateArchiveEntry);
}

export async function saveArchiveFile(file) {
  const id = globalThis.crypto?.randomUUID?.() || `archive-${Date.now()}-${Math.random().toString(36).slice(2)}`;
  const bytes = new Uint8Array(await file.arrayBuffer());
  let binary = '';
  for (let offset = 0; offset < bytes.length; offset += 0x8000) binary += String.fromCharCode(...bytes.subarray(offset, offset + 0x8000));
  const contentBase64 = btoa(binary);
  const entry = { id, name: file.name, type: file.type || 'application/octet-stream', size: file.size, modified: file.lastModified || Date.now(), added: Date.now(), favorite: false, kind: 'file', contentBase64 };
  return hydrateArchiveEntry(await apiClient.createArchiveFile(entry));
}

export async function saveArchiveFolder(name) {
  const id = globalThis.crypto?.randomUUID?.() || `folder-${Date.now()}-${Math.random().toString(36).slice(2)}`;
  const entry = { id, name, type: 'folder', size: 0, modified: Date.now(), added: Date.now(), favorite: false, kind: 'folder' };
  return hydrateArchiveEntry(await apiClient.createArchiveFile({ ...entry, contentBase64: '' }));
}

export async function updateArchiveFile(entry) {
  return hydrateArchiveEntry(await apiClient.updateArchiveFile(entry));
}

export function deleteArchiveFile(entry) {
  if (objectUrls.has(entry.id)) { URL.revokeObjectURL(objectUrls.get(entry.id)); objectUrls.delete(entry.id); }
  return apiClient.deleteArchiveFile(entry.id);
}

const icon = (name, extra = '') => `<span class="material-icons archive-glyph ${extra}" aria-hidden="true">${name}</span>`;

function formatSize(bytes = 0) {
  if (bytes < 1024) return `${bytes} o`;
  if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(0)} Ko`;
  if (bytes < 1024 * 1024 * 1024) return `${(bytes / (1024 * 1024)).toFixed(1)} Mo`;
  return `${(bytes / (1024 * 1024 * 1024)).toFixed(1)} Go`;
}

function fileIcon(entry) {
  if (entry.kind === 'folder') return 'folder';
  if (entry.type.startsWith('image/')) return 'image';
  if (entry.type === 'application/pdf' || entry.name.toLowerCase().endsWith('.pdf')) return 'picture_as_pdf';
  if (entry.type.startsWith('video/')) return 'movie';
  if (entry.type.startsWith('audio/')) return 'audio_file';
  return 'description';
}

function fileUrl(entry) {
  if (!entry.blob) return '';
  if (!objectUrls.has(entry.id)) objectUrls.set(entry.id, URL.createObjectURL(entry.blob));
  return objectUrls.get(entry.id);
}

function visibleFiles(files, tab, query) {
  const q = query.trim().toLocaleLowerCase();
  return files.filter(entry => {
    if (tab === 'photos' && !(entry.kind === 'file' && entry.type.startsWith('image/'))) return false;
    if (tab === 'folders' && entry.kind !== 'folder') return false;
    if (tab === 'favorites' && !entry.favorite) return false;
    return !q || entry.name.toLocaleLowerCase().includes(q);
  }).sort((a, b) => (b.added || 0) - (a.added || 0));
}

export function archiveResults(files, tab, query, permissions = {}) {
  const entries = visibleFiles(files, tab, query);
  if (!entries.length) {
    const hasFiles = files.length > 0;
    return `<div class="archive-results-empty">${icon(hasFiles ? 'search_off' : 'folder_open')}<p>${hasFiles ? 'Aucun fichier ne correspond à cette recherche.' : 'Aucun fichier dans cette vue pour le moment.'}</p></div>`;
  }
  return `<div class="archive-file-grid">${entries.map(entry => {
    const url = fileUrl(entry);
    const isImage = entry.kind === 'file' && entry.type.startsWith('image/') && url;
    const canManage = permissions.edit && (entry.ownerId == null || entry.ownerId === permissions.currentUserId);
    return `<article class="archive-file-item" data-file-id="${escapeHtml(entry.id)}">
      <div class="archive-file-preview">${isImage ? `<button type="button" class="archive-preview-trigger" data-archive-preview="${escapeHtml(entry.id)}" aria-label="Prévisualiser ${escapeHtml(entry.name)}" aria-haspopup="dialog" title="Prévisualiser l’image"><img src="${url}" alt="" loading="lazy"/></button>` : `<div class="archive-file-type ${entry.kind === 'folder' ? 'is-folder' : ''}">${icon(fileIcon(entry))}</div>`}</div>
      <div class="archive-file-details"><span class="archive-file-name" title="${escapeHtml(entry.name)}">${escapeHtml(entry.name)}</span><span class="archive-file-meta">${entry.kind === 'folder' ? 'Dossier' : formatSize(entry.size)} · ${new Date(entry.modified || entry.added).toLocaleDateString('fr-FR')}</span></div>
      <div class="archive-file-actions">
        ${canManage ? `<button type="button" class="archive-action ${entry.favorite ? 'is-favorite' : ''}" data-archive-action="favorite" data-id="${escapeHtml(entry.id)}" aria-label="${entry.favorite ? 'Retirer des favoris' : 'Ajouter aux favoris'}" title="${entry.favorite ? 'Retirer des favoris' : 'Ajouter aux favoris'}">${icon('star')}</button>` : ''}
        ${entry.kind === 'file' ? `<a class="archive-action" href="${url}" download="${escapeHtml(entry.name)}" aria-label="Télécharger ${escapeHtml(entry.name)}" title="Télécharger">${icon('download')}</a>` : ''}
        ${canManage ? `<button type="button" class="archive-action" data-archive-action="rename" data-id="${escapeHtml(entry.id)}" aria-label="Renommer ${escapeHtml(entry.name)}" title="Renommer">${icon('edit')}</button>` : ''}
        ${permissions.share && entry.ownerId === permissions.currentUserId ? `<button type="button" class="archive-action" data-archive-action="share" data-id="${escapeHtml(entry.id)}" aria-label="Partager ${escapeHtml(entry.name)}" title="Partager">${icon('group_add')}</button>` : ''}
        ${permissions.delete && canManage ? `<button type="button" class="archive-action is-danger" data-archive-action="delete" data-id="${escapeHtml(entry.id)}" aria-label="Supprimer ${escapeHtml(entry.name)}" title="Supprimer">${icon('delete')}</button>` : ''}
      </div>
    </article>`;
  }).join('')}</div>`;
}

export function archiveImagePreview(entry) {
  const url = fileUrl(entry);
  return `<section class="archive-image-viewer" data-archive-viewer role="dialog" aria-modal="true" aria-label="Aperçu de ${escapeHtml(entry.name)}" tabindex="-1">
    <header class="archive-viewer-top"><div><strong>${escapeHtml(entry.name)}</strong><span>${formatSize(entry.size)} · ${entry.type.split('/')[1]?.toUpperCase() || 'IMAGE'}</span></div><button type="button" class="archive-viewer-close" data-archive-close aria-label="Fermer l’aperçu" title="Fermer">${icon('close')}</button></header>
    <div class="archive-viewer-stage"><img src="${url}" alt="${escapeHtml(entry.name)}"/></div>
    <footer class="archive-viewer-bottom"><span>Image enregistrée dans votre archive</span><a class="archive-viewer-download" href="${url}" download="${escapeHtml(entry.name)}">${icon('download')}<span>Télécharger</span></a></footer>
  </section>`;
}

export function archivePage(files, tab, query, loading = false, error = false, permissions = {}) {
  const used = files.reduce((total, file) => total + (file.size || 0), 0);
  const tabs = [['recent', 'Récents', 'schedule'], ['folders', 'Dossiers', 'folder_open'], ['favorites', 'Favoris', 'star_outline']];
  const selected = value => tab === value ? 'is-active' : '';
  const uploadControl = permissions.create
    ? `<label class="archive-upload-dock-button" for="archive-file-input" title="Importer un fichier">${icon('upload_file')}<span>Importer un fichier</span></label>`
    : `<button class="archive-upload-dock-button is-disabled" type="button" disabled title="Votre rôle ne permet pas d’importer des fichiers">${icon('upload_file')}<span>Importer un fichier</span></button>`;
  const listActions = permissions.create ? `<button class="archive-new-folder" type="button" data-archive-action="new-folder">${icon('create_new_folder')}<span>Nouveau dossier</span></button>` : '';
  const mainBody = error
    ? `<div class="archive-results-empty">${icon('cloud_off')}<p>Le stockage local est indisponible. Rechargez la page pour réessayer.</p></div>`
    : loading
      ? `<div class="archive-loading" aria-label="Chargement des fichiers"><span></span><span></span><span></span></div>`
      : files.length && visibleFiles(files, tab, query).length
        ? `<div class="archive-list-heading"><div><h1>${tab === 'photos' ? 'Galerie' : tab === 'folders' ? 'Dossiers' : tab === 'favorites' ? 'Favoris' : tab === 'recent' ? 'Récemment ajoutés' : 'Tous les fichiers'}</h1><p>${visibleFiles(files, tab, query).length} élément${visibleFiles(files, tab, query).length === 1 ? '' : 's'}</p></div>${listActions}</div><div id="archive-results">${archiveResults(files, tab, query, permissions)}</div>`
        : files.length
          ? `<div class="archive-list-heading"><div><h1>${tab === 'photos' ? 'Galerie' : tab === 'folders' ? 'Dossiers' : tab === 'favorites' ? 'Favoris' : tab === 'recent' ? 'Récemment ajoutés' : 'Tous les fichiers'}</h1><p>Vos fichiers apparaissent ici.</p></div>${listActions}</div><div id="archive-results">${archiveResults(files, tab, query, permissions)}</div>`
          : `<section class="archive-empty-state"><div class="archive-stack" aria-hidden="true"><div class="archive-stack-sheet archive-stack-back">${icon('description')}</div><div class="archive-stack-sheet archive-stack-mid">${icon('folder')}</div><div class="archive-stack-sheet archive-stack-front">${icon('inventory_2')}</div></div><h1>Gardez vos fichiers à portée de main</h1><p>Ajoutez des documents et des images pour commencer votre archive.</p><div class="archive-empty-actions">${permissions.create ? `<label class="archive-empty-action" for="archive-file-input">${icon('add_photo_alternate')}<span><strong>Ajouter des fichiers</strong><small>Importer depuis cet appareil · 15 Mo maximum</small></span></label><button class="archive-empty-action" type="button" data-archive-action="new-folder">${icon('create_new_folder')}<span><strong>Créer un dossier</strong><small>Organiser vos documents</small></span></button>` : ''}</div></section>`;
  const workspaceClass = files.length && !loading && !error ? 'archive-workspace-has-items' : '';
  return `<main class="archive-shell" aria-label="Archive de fichiers">
    <header class="archive-topbar"><div class="archive-brand-zone"><button class="archive-apps-button" type="button" data-archive-home aria-label="Retour à l’application" title="Retour à l’application">${icon('apps')}</button><div class="archive-brand-mark">${icon('inventory_2')}</div><strong class="archive-brand-name">Archive</strong><div class="archive-mode-switch" role="tablist" aria-label="Type de contenu"><button type="button" role="tab" aria-selected="${tab === 'photos'}" class="${selected('photos')}" data-archive-tab="photos">Galerie</button><button type="button" role="tab" aria-selected="${tab !== 'photos'}" class="${selected('files')}" data-archive-tab="files">Fichiers</button></div></div>
      <nav class="archive-main-nav" aria-label="Navigation de l’archive">${tabs.map(([value, label, glyph]) => `<button type="button" class="archive-nav-item ${selected(value)}" data-archive-tab="${value}">${icon(glyph)}<span>${label}</span></button>`).join('')}</nav>
      <div class="archive-account-zone"><span class="archive-storage-note">${icon('cloud_done')}<span>Stockage SQLite · ${formatSize(used)}</span></span><button type="button" class="archive-top-icon" aria-label="Paramètres de l’archive" title="Paramètres">${icon('settings')}</button><span class="archive-user-mark" aria-label="Compte utilisateur">AM</span></div>
    </header>
    <section class="archive-workspace ${workspaceClass}" id="archive-workspace">${mainBody}</section>
    ${permissions.create ? `<input id="archive-file-input" class="archive-file-input" type="file" multiple aria-label="Importer un fichier"/>` : ''}<div class="archive-search-dock">${uploadControl}<label class="archive-search-field">${icon('search')}<input id="archive-search" type="search" placeholder="Rechercher dans l’archive" value="${escapeHtml(query)}" autocomplete="off"/><kbd>/</kbd></label></div>
    <div class="archive-drop-message" aria-live="polite">Déposez vos fichiers pour les ajouter à l’archive</div>
  </main>`;
}
