// @ts-nocheck
const localHost = ['localhost', '127.0.0.1'].includes(window.location.hostname);
const apiBase = localHost ? `http://${window.location.hostname}:5000/api` : '/api';
const tokenStorageKey = 'template-app-access-token';

const getAccessToken = () => {
  try { return sessionStorage.getItem(tokenStorageKey) || ''; } catch { return ''; }
};

const setAccessToken = token => {
  try { sessionStorage.setItem(tokenStorageKey, token); } catch { throw new Error('Impossible de conserver la session dans cet onglet.'); }
};

const clearAccessToken = () => {
  try { sessionStorage.removeItem(tokenStorageKey); } catch { /* Ignore unavailable session storage. */ }
};

const api = async (path, options = {}) => {
  const token = getAccessToken();
  const response = await fetch(`${apiBase}${path}`, {
    ...options,
    credentials: 'omit',
    headers: {
      'Content-Type': 'application/json',
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
      ...options.headers
    }
  });
  if (!response.ok) {
    const body = await response.json().catch(() => ({}));
    throw new Error(body.detail || body.error || `Erreur ${response.status}`);
  }
  if (response.status === 204) return null;
  return response.json();
};

const json = (method, body) => ({ method, body: JSON.stringify(body) });
const normalizeVehicle = vehicle => {
  if (!vehicle) return vehicle;
  const thumbnailData = vehicle.thumbnailData ?? vehicle.ThumbnailData ?? vehicle.imageData ?? vehicle.ImageData ?? null;
  return { ...vehicle, thumbnailData };
};
const download = async path => {
  const token = getAccessToken();
  const response = await fetch(`${apiBase}${path}`, { headers: token ? { Authorization: `Bearer ${token}` } : {} });
  if (!response.ok) throw new Error(`Erreur ${response.status}`);
  return response.blob();
};

export const apiClient = {
  login: async (email, password) => {
    const session = await api('/auth/login', json('POST', { email, password }));
    setAccessToken(session.accessToken);
    return session.user;
  },
  logout: async () => {
    try { await api('/auth/logout', { method: 'POST' }); }
    finally { clearAccessToken(); }
  },
  clearSession: clearAccessToken,
  accessToken: getAccessToken,
  me: () => api('/auth/me'),
  updateProfile: profile => api('/profile', json('PUT', profile)),
  updatePassword: (currentPassword, newPassword) => api('/profile/password', json('POST', { currentPassword, newPassword })),
  employees: () => api('/employees'),
  dashboardSummary: () => api('/dashboard/summary'),
  createEmployee: employee => api('/employees', json('POST', employee)),
  updateEmployee: (id, employee) => api(`/employees/${id}`, json('PUT', employee)),
  deleteEmployee: id => api(`/employees/${id}`, { method: 'DELETE' }),
  leaves: () => api('/leaves'),
  createLeave: leave => api('/leaves', json('POST', leave)),
  decideLeave: (id, status, note = '') => api(`/leaves/${id}/decision`, json('PUT', { status, note })),
  report: () => api('/reports/hr-summary'),
  rentalSummary: () => api('/rental/summary'),
  rentalAlerts: () => api('/rental/alerts'),
  rentalReport: () => api('/rental/reports'),
  vehicles: async (q = '', status = 'all') => (await api(`/vehicles?q=${encodeURIComponent(q)}&status=${encodeURIComponent(status)}`)).map(normalizeVehicle),
  saveVehicle: async (vehicle, id) => {
    const saved = await api(id ? `/vehicles/${id}` : '/vehicles', json(id ? 'PUT' : 'POST', vehicle));
    return normalizeVehicle({ ...saved, thumbnailData: saved?.thumbnailData ?? saved?.ThumbnailData ?? vehicle.thumbnailData ?? vehicle.ThumbnailData ?? vehicle.imageData ?? vehicle.ImageData ?? null });
  },
  deleteVehicle: id => api(`/vehicles/${id}`, { method: 'DELETE' }),
  clients: q => api(`/clients?q=${encodeURIComponent(q || '')}`),
  saveClient: (client, id) => api(id ? `/clients/${id}` : '/clients', json(id ? 'PUT' : 'POST', client)),
  deleteClient: id => api(`/clients/${id}`, { method: 'DELETE' }),
  contracts: (status, q = '') => api(`/contracts?q=${encodeURIComponent(q)}&status=${encodeURIComponent(status || 'all')}`),
  saveContract: (contract, id) => api(id ? `/contracts/${id}` : '/contracts', json(id ? 'PUT' : 'POST', contract)),
  returnContract: (id, result) => api(`/contracts/${id}/return`, json('POST', result)),
  deleteContract: id => api(`/contracts/${id}`, { method: 'DELETE' }),
  cancelContract: id => api(`/contracts/${id}/cancel`, json('POST', {})),
  fleetRecords: (kind, vehicleId) => api(`/fleet-records?kind=${encodeURIComponent(kind || 'all')}${vehicleId ? `&vehicleId=${vehicleId}` : ''}`),
  saveFleetRecord: (record, id) => api(id ? `/fleet-records/${id}` : '/fleet-records', json(id ? 'PUT' : 'POST', record)),
  deleteFleetRecord: id => api(`/fleet-records/${id}`, { method: 'DELETE' }),
  fuelEntries: vehicleId => api(`/fuel-entries${vehicleId ? `?vehicleId=${vehicleId}` : ''}`),
  saveFuelEntry: (entry, id) => api(id ? `/fuel-entries/${id}` : '/fuel-entries', json(id ? 'PUT' : 'POST', entry)),
  deleteFuelEntry: id => api(`/fuel-entries/${id}`, { method: 'DELETE' }),
  consumables: vehicleId => api(`/consumables${vehicleId ? `?vehicleId=${vehicleId}` : ''}`),
  saveConsumableConfig: config => api('/consumables', json('POST', config)),
  deleteConsumableConfig: id => api(`/consumables/${id}`, { method: 'DELETE' }),
  fleetAlertSettings: () => api('/fleet-settings'),
  saveFleetAlertSettings: settings => api('/fleet-settings', json('PUT', settings)),
  auditLogs: entityType => api(`/audit-logs?entityType=${encodeURIComponent(entityType || 'all')}`),
  archiveFiles: () => api('/archive'),
  createArchiveFile: entry => api('/archive', json('POST', entry)),
  updateArchiveFile: entry => api(`/archive/${encodeURIComponent(entry.id)}`, json('PUT', { name: entry.name, favorite: entry.favorite })),
  deleteArchiveFile: id => api(`/archive/${encodeURIComponent(id)}`, { method: 'DELETE' }),
  searchArchiveShareUsers: query => api(`/archive/share-users?query=${encodeURIComponent(query)}`),
  archiveShares: id => api(`/archive/${encodeURIComponent(id)}/shares`),
  shareArchive: (id, userId) => api(`/archive/${encodeURIComponent(id)}/shares`, json('POST', { userId })),
  stopArchiveShare: (id, userId) => api(`/archive/${encodeURIComponent(id)}/shares/${encodeURIComponent(userId)}`, { method: 'DELETE' }),
  roles: () => api('/roles'),
  createRole: role => api('/roles', json('POST', role)),
  updateRole: (id, role) => api(`/roles/${id}`, json('PUT', role)),
  updateRolePermissions: (id, permissions) => api(`/roles/${id}/permissions`, json('PUT', { permissions })),
  users: () => api('/users'),
  createUser: user => api('/users', json('POST', user)),
  messageContacts: () => api('/messages/contacts'),
  directMessages: id => api(`/messages/${encodeURIComponent(id)}`),
  sendDirectMessage: message => api('/messages', json('POST', message)),
  messageAttachment: id => download(`/messages/${encodeURIComponent(id)}/attachment`),
  localMailInbox: () => api('/mail/inbox'),
  localMailSent: () => api('/mail/sent'),
  searchLocalMailRecipients: query => api(`/mail/recipients?query=${encodeURIComponent(query)}`),
  sendLocalMail: mail => api('/mail', json('POST', mail)),
  markLocalMailRead: id => api(`/mail/${encodeURIComponent(id)}/read`, { method: 'PUT' }),
  localMailAttachment: id => download(`/mail/${encodeURIComponent(id)}/attachment`)
};
