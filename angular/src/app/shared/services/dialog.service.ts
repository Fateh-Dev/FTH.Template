export type DialogOptions = { title?: string; confirmLabel?: string; cancelLabel?: string; placeholder?: string; value?: string };
type DialogMode = 'alert' | 'confirm' | 'prompt';

function request(mode: DialogMode, message: string, options: DialogOptions = {}): Promise<string | boolean | null> {
  return new Promise(resolve => {
    window.dispatchEvent(new CustomEvent('grh-dialog-request', { detail: { mode, message, options, resolve } }));
  });
}

export const showAlertDialog = (message: string, options: DialogOptions = {}): Promise<boolean> => request('alert', message, options) as Promise<boolean>;
export const showConfirmDialog = (message: string, options: DialogOptions = {}): Promise<boolean> => request('confirm', message, options) as Promise<boolean>;
export const showPromptDialog = (message: string, options: DialogOptions = {}): Promise<string | null> => request('prompt', message, options) as Promise<string | null>;
