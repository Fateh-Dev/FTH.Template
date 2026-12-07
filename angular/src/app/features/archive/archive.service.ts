// @ts-nocheck
import { apiClient } from '../../core/services/api-client.service';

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

export function archiveFileUrl(entry) { return fileUrl(entry); }
export function releaseArchiveFileUrl(entry) { if (!objectUrls.has(entry.id)) return; URL.revokeObjectURL(objectUrls.get(entry.id)); objectUrls.delete(entry.id); }
