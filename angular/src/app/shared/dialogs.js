import { escapeHtml } from './escape-html.js';

function openDialog({ mode, title, message, value = '', confirmLabel, cancelLabel, placeholder = '' }) {
  return new Promise(resolve => {
    document.querySelector('.app-dialog-backdrop')?.remove();
    const isPrompt = mode === 'prompt';
    const input = isPrompt ? `<label class="app-dialog-input-label"><span>${escapeHtml(placeholder)}</span><input class="app-dialog-input" value="${escapeHtml(value)}" maxlength="255" autocomplete="off"/></label>` : '';
    const cancel = mode === 'alert' ? '' : `<button type="button" class="btn btn-secondary" data-dialog-cancel>${escapeHtml(cancelLabel)}</button>`;
    document.body.insertAdjacentHTML('beforeend', `<div class="app-dialog-backdrop" data-dialog-backdrop><section class="app-dialog" role="alertdialog" aria-modal="true" aria-labelledby="app-dialog-title" aria-describedby="app-dialog-message"><h2 id="app-dialog-title">${escapeHtml(title)}</h2><p id="app-dialog-message">${escapeHtml(message)}</p>${input}<div class="app-dialog-actions">${cancel}<button type="button" class="btn btn-primary" data-dialog-confirm>${escapeHtml(confirmLabel)}</button></div></section></div>`);
    const backdrop = document.querySelector('.app-dialog-backdrop');
    const promptInput = backdrop.querySelector('.app-dialog-input');
    let settled = false;
    const finish = result => {
      if (settled) return;
      settled = true;
      document.removeEventListener('keydown', onKeyDown);
      backdrop.remove();
      resolve(result);
    };
    const onKeyDown = event => { if (event.key === 'Escape') finish(mode === 'prompt' ? null : false); };
    document.addEventListener('keydown', onKeyDown);
    backdrop.querySelector('[data-dialog-confirm]').addEventListener('click', () => finish(isPrompt ? promptInput.value : true));
    backdrop.querySelector('[data-dialog-cancel]')?.addEventListener('click', () => finish(isPrompt ? null : false));
    backdrop.addEventListener('click', event => { if (event.target === backdrop) finish(isPrompt ? null : false); });
    promptInput?.addEventListener('keydown', event => { if (event.key === 'Enter') { event.preventDefault(); finish(promptInput.value); } });
    if (promptInput) { promptInput.focus(); promptInput.select(); }
    else backdrop.querySelector('[data-dialog-confirm]').focus();
  });
}

export const showAlertDialog = (message, options = {}) => openDialog({ mode: 'alert', title: options.title || 'Information', message, confirmLabel: options.confirmLabel || 'OK' });
export const showConfirmDialog = (message, options = {}) => openDialog({ mode: 'confirm', title: options.title || 'Confirmer', message, confirmLabel: options.confirmLabel || 'Confirmer', cancelLabel: options.cancelLabel || 'Annuler' });
export const showPromptDialog = (message, options = {}) => openDialog({ mode: 'prompt', title: options.title || 'Saisie', message, value: options.value || '', placeholder: options.placeholder || 'Nom', confirmLabel: options.confirmLabel || 'Enregistrer', cancelLabel: options.cancelLabel || 'Annuler' });
