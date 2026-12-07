// @ts-nocheck
import { AfterViewInit, ChangeDetectionStrategy, Component, ViewChild, signal } from '@angular/core';
import { Router } from '@angular/router';
import { apiClient } from '../../core/services/api-client.service';
import { escapeHtml } from '../../shared/utilities/escape-html';
import { showConfirmDialog, showPromptDialog } from '../../shared/services/dialog.service';
import { VehicleDialogComponent } from './vehicle-dialog.component';

const icons = {
  menu: '<svg class="icon" viewBox="0 0 24 24"><path d="M4 6h16M4 12h16M4 18h16"/></svg>',
  grid: '<svg class="icon" viewBox="0 0 24 24"><rect x="3" y="3" width="7" height="7" rx="1"/><rect x="14" y="3" width="7" height="7" rx="1"/><rect x="3" y="14" width="7" height="7" rx="1"/><rect x="14" y="14" width="7" height="7" rx="1"/></svg>',
  users: '<svg class="icon" viewBox="0 0 24 24"><path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2"/><circle cx="9" cy="7" r="4"/><path d="M22 21v-2a4 4 0 0 0-3-3.87M16 3.13a4 4 0 0 1 0 7.75"/></svg>',
  calendar: '<svg class="icon" viewBox="0 0 24 24"><rect x="3" y="4" width="18" height="17" rx="2"/><path d="M16 2v4M8 2v4M3 10h18"/></svg>',
  briefcase: '<svg class="icon" viewBox="0 0 24 24"><rect x="3" y="7" width="18" height="13" rx="2"/><path d="M8 7V5a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2M3 12h18M10 12v2h4v-2"/></svg>',
  chart: '<svg class="icon" viewBox="0 0 24 24"><path d="M4 19V5M4 19h17"/><path d="m7 15 3-4 3 2 5-7"/></svg>',
  settings: '<svg class="icon" viewBox="0 0 24 24"><circle cx="12" cy="12" r="3"/><path d="M19.4 15a1.7 1.7 0 0 0 .34 1.88l.06.06-1.4 1.4-.06-.06a1.7 1.7 0 0 0-1.88-.34 1.7 1.7 0 0 0-1 1.55V21h-2v-.09a1.7 1.7 0 0 0-1-1.55 1.7 1.7 0 0 0-1.88.34l-.06.06-1.4-1.4.06-.06A1.7 1.7 0 0 0 8.6 15a1.7 1.7 0 0 0-1.55-1H7v-2h.05a1.7 1.7 0 0 0 1.55-1 1.7 1.7 0 0 0-.34-1.88L8.2 9.06l1.4-1.4.06.06a1.7 1.7 0 0 0 1.88.34 1.7 1.7 0 0 0 1-1.55V6h2v.51a1.7 1.7 0 0 0 1 1.55 1.7 1.7 0 0 0 1.88-.34l.06-.06 1.4 1.4-.06.06A1.7 1.7 0 0 0 18.4 11a1.7 1.7 0 0 0 1.55 1H20v2h-.05a1.7 1.7 0 0 0-1.55 1Z"/></svg>',
  bell: '<svg class="icon" viewBox="0 0 24 24"><path d="M18 8a6 6 0 0 0-12 0c0 7-3 7-3 9h18c0-2-3-2-3-9M10 21h4"/></svg>',
  message: '<svg class="icon" viewBox="0 0 24 24"><path d="M21 11.5a8.4 8.4 0 0 1-9 8.5 9.5 9.5 0 0 1-4-.9L3 21l1.5-4A8.4 8.4 0 0 1 3 11.5 8.5 8.5 0 0 1 12 3a8.5 8.5 0 0 1 9 8.5Z"/></svg>',
  home: '<svg class="icon" viewBox="0 0 24 24"><path d="m3 10 9-7 9 7v10a1 1 0 0 1-1 1H4a1 1 0 0 1-1-1Z"/><path d="M9 21v-6h6v6"/></svg>',
  chevron: '<svg class="icon icon-sm" viewBox="0 0 24 24"><path d="m9 18 6-6-6-6"/></svg>',
  plus: '<svg class="icon icon-sm" viewBox="0 0 24 24"><path d="M12 5v14M5 12h14"/></svg>',
  search: '<svg class="icon icon-sm" viewBox="0 0 24 24"><circle cx="11" cy="11" r="7"/><path d="m20 20-4-4"/></svg>',
  download: '<svg class="icon icon-sm" viewBox="0 0 24 24"><path d="M12 3v12M7 10l5 5 5-5M5 21h14"/></svg>',
  more: '<svg class="icon icon-sm" viewBox="0 0 24 24"><circle cx="5" cy="12" r="1"/><circle cx="12" cy="12" r="1"/><circle cx="19" cy="12" r="1"/></svg>',
  edit: '<svg class="icon icon-sm" viewBox="0 0 24 24"><path d="m4 16-.8 4.8L8 20l11-11-4-4Z"/><path d="m13.5 6.5 4 4"/></svg>',
  eye: '<svg class="icon" viewBox="0 0 24 24"><path d="M2 12s3.5-7 10-7 10 7 10 7-3.5 7-10 7S2 12 2 12Z"/><circle cx="12" cy="12" r="3"/></svg>',
  eyeOff: '<svg class="icon" viewBox="0 0 24 24"><path d="m3 3 18 18M10.6 10.6a2 2 0 0 0 2.8 2.8M9.9 4.3A10.7 10.7 0 0 1 12 4c6.5 0 10 8 10 8a17.6 17.6 0 0 1-3.1 4.4M6.6 6.6C3.6 8.7 2 12 2 12s3.5 8 10 8a9.8 9.8 0 0 0 3-.5"/></svg>',
  user: '<svg class="icon" viewBox="0 0 24 24"><circle cx="12" cy="8" r="4"/><path d="M4 21a8 8 0 0 1 16 0"/></svg>',
  lock: '<svg class="icon" viewBox="0 0 24 24"><rect x="4" y="10" width="16" height="11" rx="2"/><path d="M8 10V7a4 4 0 0 1 8 0v3"/></svg>',
  check: '<svg class="icon" viewBox="0 0 24 24"><path d="m5 12 4 4L19 6"/></svg>',
  error: '<svg class="icon" viewBox="0 0 24 24"><circle cx="12" cy="12" r="9"/><path d="M12 8v4M12 16h.01"/></svg>',
  clock: '<svg class="icon" viewBox="0 0 24 24"><circle cx="12" cy="12" r="9"/><path d="M12 7v5l3 2"/></svg>',
  building: '<svg class="icon" viewBox="0 0 24 24"><path d="M4 21V5l8-2v18M12 21h8V9l-8-2M7 7h1M7 11h1M7 15h1M15 12h1M15 16h1M10 21v-3h2v3"/></svg>',
  file: '<svg class="icon" viewBox="0 0 24 24"><path d="M6 3h8l4 4v14H6z"/><path d="M14 3v5h4M9 13h6M9 17h6"/></svg>',
  close: '<svg class="icon" viewBox="0 0 24 24"><path d="m6 6 12 12M18 6 6 18"/></svg>'
};

const t = {
  fr: { dashboard: 'Tableau de bord', employees: 'Employés', organization: 'Organisation', administration: 'Administration', overview: 'Vue d’ensemble', hr: 'Ressources humaines', settings: 'Paramètres', today: 'Aujourd’hui', goodMorning: 'Bonjour, Amina', dashboardDesc: 'Voici l’état de votre gestion du parc automobile pour aujourd’hui.', addEmployee: 'Ajouter un employé', export: 'Exporter', totalEmployees: 'Total employés', activeEmployees: 'Collaborateurs actifs', onLeave: 'En congé aujourd’hui', pending: 'Demandes en attente', compared: 'vs. mois dernier', activity: 'Activité récente', activityDesc: 'Les dernières opérations de votre organisation', seeAll: 'Voir tout', context: 'Contexte administratif', contextTitle: 'Une organisation prête à avancer.', contextDesc: 'Centralisez vos dossiers, suivez les mouvements et gardez une vision fiable de votre administration.', company: 'Direction des ressources humaines', location: 'Alger · Algérie', period: 'Exercice 2024 / 2025', quickActions: 'Accès rapides', manageRecords: 'Gérer les dossiers', leaveRequests: 'Demandes de congé', reports: 'Rapports RH', employeesTitle: 'Dossiers des employés', employeesDesc: 'Consultez et gérez les informations de votre effectif.', search: 'Rechercher un nom, matricule…', allStatuses: 'Tous les statuts', active: 'Actif', leave: 'En congé', inactive: 'Inactif', employee: 'Employé', department: 'Département', contract: 'Contrat', status: 'Statut', lastUpdate: 'Dernière mise à jour', actions: 'Actions', showing: 'Affichage de 1 à 5 sur 248 employés', signIn: 'Connexion', signInDesc: 'Accédez à votre espace d’gestion du parc automobile.', username: 'Identifiant professionnel', password: 'Mot de passe', remember: 'Se souvenir de moi', forgot: 'Mot de passe oublié ?', signInButton: 'Se connecter', invalid: 'Identifiant ou mot de passe incorrect. Vérifiez vos informations puis réessayez.', brandSubtitle: 'L’gestion du parc automobile claire, fiable et connectée.', version: 'Version 2.4.0 · Environnement sécurisé', loginFooter: '© 2025 Parc Auto. Tous droits réservés.', nav: 'Navigation principale', hide: 'Réduire le menu', show: 'Afficher le menu', language: 'العربية', profile: 'Mon profil', notifications: 'Notifications', messages: 'Messages', home: 'Accueil', loginPreview: 'Aperçu connexion', added: 'La création d’un employé sera disponible dans votre workflow connecté.', exported: 'Export préparé avec succès.' },
  ar: { dashboard: 'لوحة التحكم', employees: 'الموظفون', organization: 'المؤسسة', administration: 'الإدارة', overview: 'نظرة عامة', hr: 'الموارد البشرية', settings: 'الإعدادات', today: 'اليوم', goodMorning: 'مرحباً، أمينة', dashboardDesc: 'إليك حالة إدارة الموارد البشرية لهذا اليوم.', addEmployee: 'إضافة موظف', export: 'تصدير', totalEmployees: 'إجمالي الموظفين', activeEmployees: 'الموظفون النشطون', onLeave: 'في إجازة اليوم', pending: 'الطلبات المعلقة', compared: 'مقارنة بالشهر الماضي', activity: 'النشاط الأخير', activityDesc: 'آخر العمليات في مؤسستك', seeAll: 'عرض الكل', context: 'السياق الإداري', contextTitle: 'مؤسسة مستعدة للتقدم.', contextDesc: 'مركز واحد لملفاتكم، وتتبع الحركات، ورؤية موثوقة للإدارة.', company: 'مديرية الموارد البشرية', location: 'الجزائر · الجزائر', period: 'السنة المالية 2024 / 2025', quickActions: 'الوصول السريع', manageRecords: 'إدارة الملفات', leaveRequests: 'طلبات الإجازة', reports: 'تقارير الموارد البشرية', employeesTitle: 'ملفات الموظفين', employeesDesc: 'اطلع على معلومات الموظفين وأدرها.', search: 'البحث عن اسم أو رقم…', allStatuses: 'كل الحالات', active: 'نشط', leave: 'في إجازة', inactive: 'غير نشط', employee: 'الموظف', department: 'القسم', contract: 'العقد', status: 'الحالة', lastUpdate: 'آخر تحديث', actions: 'الإجراءات', showing: 'عرض 1 إلى 5 من أصل 248 موظفاً', signIn: 'تسجيل الدخول', signInDesc: 'ادخل إلى مساحة إدارة الموارد البشرية.', username: 'المعرّف المهني', password: 'كلمة المرور', remember: 'تذكرني', forgot: 'هل نسيت كلمة المرور؟', signInButton: 'تسجيل الدخول', invalid: 'المعرّف أو كلمة المرور غير صحيحة. تحقق من معلوماتك وحاول مرة أخرى.', brandSubtitle: 'إدارة موارد بشرية واضحة وموثوقة ومترابطة.', version: 'الإصدار 2.4.0 · بيئة آمنة', loginFooter: '© 2025 Parc Auto. جميع الحقوق محفوظة.', nav: 'التنقل الرئيسي', hide: 'طي القائمة', show: 'إظهار القائمة', language: 'Français', profile: 'ملفي الشخصي', notifications: 'الإشعارات', messages: 'الرسائل', home: 'الرئيسية', loginPreview: 'معاينة تسجيل الدخول', added: 'سيكون إنشاء موظف متاحاً ضمن سير العمل المتصل.', exported: 'تم تجهيز التصدير بنجاح.' }
};

const employees = [
  { name: 'Leïla Benali', role: 'Responsable RH', initials: 'LB', department: 'Ressources humaines', contract: 'CDI', status: 'active', updated: '04 déc. 2025' },
  { name: 'Yacine Meziane', role: 'Chef de projet', initials: 'YM', department: 'Transformation', contract: 'CDI', status: 'active', updated: '03 déc. 2025' },
  { name: 'Sara Haddad', role: 'Analyste financière', initials: 'SH', department: 'Finances', contract: 'CDD', status: 'leave', updated: '02 déc. 2025' },
  { name: 'Nassim Kaci', role: 'Administrateur systèmes', initials: 'NK', department: 'Informatique', contract: 'CDI', status: 'active', updated: '01 déc. 2025' },
  { name: 'Imane Touati', role: 'Assistante administrative', initials: 'IT', department: 'Administration', contract: 'CDD', status: 'inactive', updated: '28 nov. 2025' }
];

const savedTheme = JSON.parse(localStorage.getItem('grh-theme') || '{}');
const permissionResources = [
  { id: 'dashboard', label: 'Tableau de bord', actions: ['view'] },
  { id: 'vehicles', label: 'Véhicules', actions: ['view', 'create', 'edit', 'delete'] },
  { id: 'clients', label: 'Clients', actions: ['view', 'create', 'edit', 'delete'] },
  { id: 'contracts', label: 'Contrats de location', actions: ['view', 'create', 'edit', 'delete', 'return'] },
  { id: 'fleet', label: 'Suivi de flotte', actions: ['view', 'manage'] },
  { id: 'reports', label: 'Rapports', actions: ['view'] },
  { id: 'archive', label: 'Archive', actions: ['view', 'create', 'edit', 'delete', 'share'] },
  { id: 'settings', label: 'Paramètres', actions: ['view', 'manage'] },
  { id: 'users', label: 'Utilisateurs', actions: ['view', 'create', 'edit', 'delete'] },
  { id: 'roles', label: 'Rôles et permissions', actions: ['view', 'manage'] }
];
const permissionLabels = { view: 'Voir', create: 'Créer', edit: 'Modifier', delete: 'Supprimer', share: 'Partager', approve: 'Approuver', reject: 'Refuser', export: 'Exporter', manage: 'Gérer' };
const defaultRoles = [
  { id: 'administrator', name: 'Administrateur', description: 'Accès complet à l’espace de travail.', permissions: Object.fromEntries(permissionResources.map(resource => [resource.id, Object.fromEntries(resource.actions.map(action => [action, true]))])) },
  { id: 'workspace-manager', name: 'Gestionnaire d’espace', description: 'Gestion des accès et des fichiers partagés.', permissions: { dashboard: { view: true }, archive: { view: true, create: true, edit: true, share: true }, users: { view: true }, roles: { view: true } } },
  { id: 'read-only', name: 'Consultation', description: 'Consultation des informations autorisées.', permissions: { dashboard: { view: true }, archive: { view: true } } }
];
const savedProfile = JSON.parse(localStorage.getItem('template-app-profile') || 'null') || {};
const state = { lang: 'fr', page: 'dashboard', sidebarCollapsed: false, mobileOpen: false, authReady: false, login: true, locked: false, lockError: '', passwordVisible: false, user: null, employees: [], employeeModal: null, users: [], roles: [], selectedRoleId: null, leaveRequests: [], report: null, rentalSummary: null, rentalReport: null, rentalAlerts: [], vehicles: [], clients: [], contracts: [], fleetRecords: [], fuelEntries: [], mileageRecords: [], consumables: [], auditLogs: [], alertSettings: null, rentalQuery: '', rentalStatus: 'all', rentalKind: 'all', rentalModal: null, vehicleView: localStorage.getItem('template-app-vehicle-view') === 'grid' ? 'grid' : 'table', returnContractId: null, rentalLoading: false, rentalError: false, rentalAlertsError: false, rentalLoadSequence: 0, primaryColor: savedTheme.primary || '#0D47A1', secondaryColor: savedTheme.secondary || '#0D9488', profile: { name: savedProfile.name || 'Template Administrator', email: savedProfile.email || 'admin@template-app.local', phone: savedProfile.phone || '', image: savedProfile.image || '' }, archiveFiles: [], archiveLoaded: false, archiveError: false, archiveTab: 'files', archiveQuery: '', archiveShare: null, messagesOpen: false, messageContacts: [], messageContactId: null, messageThread: [], messageLoading: false, messageSending: false, messageAttachment: null, messageDraft: '', mailOpen: false, mailMode: 'inbox', mailItems: [], mailContacts: [], mailRecipientQuery: '', mailSelectedId: null, mailLoading: false, mailComposing: false, mailSending: false, mailRecipientId: '', mailSubject: '', mailBody: '', mailAttachment: null };
const genericText = {
  fr: { settings: 'Paramètres', totalEmployees: 'Comptes utilisateurs', activeEmployees: 'Comptes actifs', onLeave: 'Rôles configurés', pending: 'Fichiers archivés', dashboardDesc: 'Vue d’ensemble de votre espace de travail.', activity: 'Activité récente', activityDesc: 'Les dernières mises à jour de votre espace.', context: 'Votre espace', contextTitle: 'Un espace de travail prêt à évoluer.', contextDesc: 'Gérez les accès, organisez vos fichiers et suivez les changements depuis un seul endroit.', company: 'Espace de travail partagé', location: 'Accès contrôlé par rôle', period: 'Fichiers et notifications en direct', quickActions: 'Accès rapides', manageRecords: 'Parcourir l’archive', leaveRequests: 'Gérer les utilisateurs', reports: 'Gérer les rôles', signInDesc: 'Connectez-vous à votre espace de location.', brandSubtitle: 'La gestion de flotte automobile, claire et connectée.', addEmployee: 'Ouvrir l’archive', lock: 'Verrouiller l’écran', unlock: 'Déverrouiller', lockedTitle: 'Espace verrouillé', lockedDesc: 'Saisissez votre mot de passe pour reprendre votre session.', version: 'Parc Auto · Gestion locative sécurisée', loginFooter: 'Parc Auto · Gestion de flotte', loginTitle: 'Votre agence, au même endroit.' },
  ar: { settings: 'الإعدادات', totalEmployees: 'حسابات المستخدمين', activeEmployees: 'الحسابات النشطة', onLeave: 'الأدوار المُهيأة', pending: 'الملفات المؤرشفة', dashboardDesc: 'نظرة عامة على مساحة العمل.', activity: 'النشاط الأخير', activityDesc: 'آخر التحديثات في مساحة العمل.', context: 'مساحة العمل', contextTitle: 'مساحة عمل جاهزة للتوسع.', contextDesc: 'أدر الصلاحيات ونظم الملفات وتابع التغييرات من مكان واحد.', company: 'مساحة عمل مشتركة', location: 'صلاحيات حسب الدور', period: 'ملفات وإشعارات مباشرة', quickActions: 'وصول سريع', manageRecords: 'تصفح الأرشيف', leaveRequests: 'إدارة المستخدمين', reports: 'إدارة الأدوار', signInDesc: 'سجل الدخول إلى مساحة تأجير السيارات.', brandSubtitle: 'إدارة أسطول السيارات بشكل واضح ومترابط.', addEmployee: 'فتح الأرشيف', lock: 'قفل الشاشة', unlock: 'فتح القفل', lockedTitle: 'مساحة العمل مقفلة', lockedDesc: 'أدخل كلمة المرور لاستئناف جلستك.', version: 'Parc Auto · إدارة تأجير آمنة', loginFooter: 'Parc Auto · إدارة الأسطول', loginTitle: 'وكالتك، في مكان واحد.' }
};
const tr = key => key === 'goodMorning' ? (state.lang === 'ar' ? 'مرحباً بك في مساحة العمل' : 'Bienvenue dans votre espace') : genericText[state.lang][key] ?? t[state.lang][key] ?? key;
const isRtl = () => state.lang === 'ar';
const inactivityLimitMs = 30 * 60 * 1000;
const inactivityStorageKey = 'template-app-last-activity';
let inactivityTimer = 0;
let lastActivityAt = 0;
let lastActivityPersistedAt = 0;

function stopInactivityTracking(clearStoredActivity = false) {
  window.clearTimeout(inactivityTimer);
  inactivityTimer = 0;
  lastActivityAt = 0;
  lastActivityPersistedAt = 0;
  if (clearStoredActivity) {
    try { sessionStorage.removeItem(inactivityStorageKey); } catch { /* Storage may be unavailable in private contexts. */ }
  }
}

function lockSession() {
  if (!state.user || state.login || state.locked) return;
  stopInactivityTracking();
  state.locked = true;
  state.lockError = '';
  apiClient.clearSession();
  window.dispatchEvent(new CustomEvent('grh-logout'));
  render();
}

function checkInactivity(now = Date.now()) {
  if (!state.user || state.login || state.locked || !lastActivityAt) return false;
  if (now - lastActivityAt < inactivityLimitMs) return false;
  lockSession();
  return true;
}

function scheduleInactivityLock(now = Date.now()) {
  window.clearTimeout(inactivityTimer);
  const remaining = Math.max(0, inactivityLimitMs - (now - lastActivityAt));
  inactivityTimer = window.setTimeout(() => {
    if (!checkInactivity()) scheduleInactivityLock();
  }, remaining);
}

function recordUserActivity() {
  const now = Date.now();
  if (checkInactivity(now) || !state.user || state.login || state.locked) return;
  lastActivityAt = now;
  if (now - lastActivityPersistedAt >= 15_000) {
    try { sessionStorage.setItem(inactivityStorageKey, String(now)); } catch { /* The in-memory timer still enforces the lock. */ }
    lastActivityPersistedAt = now;
  }
  scheduleInactivityLock(now);
}

function startInactivityTracking(resetActivity = false) {
  stopInactivityTracking();
  if (!state.user || state.login || state.locked) return false;
  const now = Date.now();
  let savedActivity = 0;
  try {
    if (!resetActivity) savedActivity = Number(sessionStorage.getItem(inactivityStorageKey)) || 0;
    else sessionStorage.removeItem(inactivityStorageKey);
  } catch { /* Fall back to the current page session. */ }
  lastActivityAt = savedActivity || now;
  lastActivityPersistedAt = savedActivity;
  if (checkInactivity(now)) return false;
  if (!savedActivity) {
    try { sessionStorage.setItem(inactivityStorageKey, String(now)); } catch { /* The in-memory timer still enforces the lock. */ }
    lastActivityPersistedAt = now;
  }
  scheduleInactivityLock(now);
  return true;
}

function initializeInactivityTracking() {
  for (const eventName of ['pointerdown', 'keydown', 'wheel', 'touchstart', 'click', 'mousemove'])
    window.addEventListener(eventName, recordUserActivity, { passive: true });
  window.addEventListener('focus', recordUserActivity);
  document.addEventListener('visibilitychange', () => {
    if (document.visibilityState === 'visible') recordUserActivity();
  });
}

function brandMark() { return `<div class="brand-mark" aria-hidden="true"><svg viewBox="0 0 32 32" fill="none"><path d="M16 4 6 8.5v7.2c0 6.2 4.3 10.2 10 12.3 5.7-2.1 10-6.1 10-12.3V8.5L16 4Z" fill="currentColor" opacity=".18"/><path d="M16 7 9 10v5.2c0 4.3 2.8 7.3 7 9 4.2-1.7 7-4.7 7-9V10l-7-3Z" stroke="currentColor" stroke-width="1.8"/><path d="m12 16 2.5 2.5L20 13" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/></svg></div>`; }
function statusLabel(status) { return tr(status === 'active' ? 'active' : status === 'leave' ? 'leave' : 'inactive'); }
let activeRouter: Router | null = null;
let pendingRoutePage = '';
const routePages = ['dashboard','vehicles','clients','contracts','returns','fleet','maintenance','consumables','coverage','fuel','alerts','audit','employees','leaves','archive','reports','profile','roles','users','settings'];
function navigate(page, updateUrl = true) {
  if (!state.user) { pendingRoutePage = page; state.login = true; render(); return; }
  const required = { dashboard: 'dashboard.view', vehicles: 'vehicles.view', clients: 'clients.view', contracts: 'contracts.view', returns: 'contracts.view', fleet: 'fleet.view', maintenance: 'fleet.view', consumables: 'fleet.view', coverage: 'fleet.view', fuel: 'fleet.view', alerts: 'fleet.view', audit: 'fleet.view', employees: 'employees.view', leaves: 'leaves.view', archive: 'archive.view', reports: 'reports.view', roles: 'roles.view', users: 'users.view', settings: 'settings.view' }[page];
  if (required && !can(required)) {
    showToast('Votre rôle ne permet pas d’accéder à cet espace.');
    if (updateUrl && activeRouter) void activeRouter.navigateByUrl(`/${defaultLandingPage()}`);
    return;
  }
  if (page === state.page && !state.login) return;
  state.page = page; state.login = false; state.mobileOpen = false; render();
  if (updateUrl && activeRouter && activeRouter.url !== `/${page}`) void activeRouter.navigateByUrl(`/${page}`);
  if (page === 'employees') loadEmployees();
  if (['vehicles', 'clients', 'contracts', 'returns', 'fleet', 'maintenance', 'consumables', 'coverage', 'fuel', 'alerts', 'audit', 'reports', 'dashboard'].includes(page)) loadRentalPage(page);
  if (page === 'leaves') loadLeaveRequests();
  if (page === 'settings' && can('fleet.view')) void loadFleetAlertSettings();
  if (page === 'roles') loadRoles();
  if (page === 'users') { loadRoles(); loadUsers(); }
}

async function loadRentalPage(page = state.page) {
  const sequence = ++state.rentalLoadSequence;
  state.rentalLoading = true; state.rentalError = false; state.rentalAlertsError = false;
  if (state.page === page) render();
  try {
    if (page === 'vehicles') { const result = await apiClient.vehicles(state.rentalQuery, state.rentalStatus); if (sequence !== state.rentalLoadSequence) return; state.vehicles = result; }
    if (page === 'clients') { const result = await apiClient.clients(state.rentalQuery); if (sequence !== state.rentalLoadSequence) return; state.clients = result; }
    if (page === 'contracts') { const result = await apiClient.contracts(state.rentalStatus, state.rentalQuery); if (sequence !== state.rentalLoadSequence) return; state.contracts = result; }
    if (page === 'returns') { const result = await apiClient.contracts('active', state.rentalQuery); if (sequence !== state.rentalLoadSequence) return; state.contracts = result; }
    if (page === 'fleet') { const [vehicles, records] = await Promise.all([apiClient.vehicles(), apiClient.fleetRecords(state.rentalKind)]); if (sequence !== state.rentalLoadSequence) return; state.vehicles = vehicles; state.fleetRecords = records; }
    if (['maintenance','coverage'].includes(page)) { const [vehicles, records] = await Promise.all([apiClient.vehicles(), apiClient.fleetRecords('all')]); if (sequence !== state.rentalLoadSequence) return; state.vehicles = vehicles; state.fleetRecords = records.filter(record => page === 'maintenance' ? record.kind === 'maintenance' : ['insurance','inspection'].includes(record.kind)); }
    if (page === 'consumables') { const [vehicles, consumables, records] = await Promise.all([apiClient.vehicles(), apiClient.consumables(), apiClient.fleetRecords('consumable')]); if (sequence !== state.rentalLoadSequence) return; state.vehicles = vehicles; state.consumables = consumables; state.fleetRecords = records; }
    if (page === 'fuel') { const [vehicles, entries, mileage] = await Promise.all([apiClient.vehicles(), apiClient.fuelEntries(), apiClient.fleetRecords('mileage')]); if (sequence !== state.rentalLoadSequence) return; state.vehicles = vehicles; state.fuelEntries = entries; state.mileageRecords = mileage; }
    if (page === 'alerts') { const [alerts, settings] = await Promise.all([apiClient.rentalAlerts(), apiClient.fleetAlertSettings()]); if (sequence !== state.rentalLoadSequence) return; state.rentalAlerts = alerts; state.alertSettings = settings; }
    if (page === 'audit') { state.auditLogs = await apiClient.auditLogs(); if (sequence !== state.rentalLoadSequence) return; }
    if (page === 'dashboard') {
      const [summaryResult, alertsResult] = await Promise.allSettled([
        apiClient.rentalSummary(),
        can('fleet.view') ? apiClient.rentalAlerts() : Promise.resolve([])
      ]);
      if (sequence !== state.rentalLoadSequence) return;
      if (summaryResult.status === 'rejected') throw summaryResult.reason;
      state.rentalSummary = summaryResult.value;
      state.rentalAlerts = alertsResult.status === 'fulfilled' ? alertsResult.value : [];
      state.rentalAlertsError = alertsResult.status === 'rejected';
    }
    if (page === 'reports') {
      const [alertsResult, reportResult] = await Promise.allSettled([
        can('fleet.view') ? apiClient.rentalAlerts() : Promise.resolve([]),
        apiClient.rentalReport()
      ]);
      if (sequence !== state.rentalLoadSequence) return;
      if (reportResult.status === 'rejected') throw reportResult.reason;
      state.rentalAlerts = alertsResult.status === 'fulfilled' ? alertsResult.value : [];
      state.rentalAlertsError = alertsResult.status === 'rejected';
      state.rentalReport = reportResult.value;
    }
  } catch (error) { state.rentalError = true; if (state.page === page) showToast(error.message || 'Impossible de charger les données de flotte.'); }
  finally { if (sequence === state.rentalLoadSequence) { state.rentalLoading = false; if (state.page === page) render(); } }
}

async function loadEmployees() {
  try { state.employees = await apiClient.employees(); if (state.page === 'employees') render(); }
  catch (error) { showToast(error.message); }
}

async function loadFleetAlertSettings() {
  try { state.alertSettings = await apiClient.fleetAlertSettings(); if (state.page === 'settings') render(); }
  catch (error) { showToast(error.message || 'Impossible de charger les seuils d’alerte.'); }
}

async function restoreSession() {
  if (!apiClient.accessToken()) {
    state.authReady = true;
    state.login = true;
    render();
    return;
  }
  try {
    state.user = await apiClient.me();
    state.profile = { ...state.profile, name: state.user.name, email: state.user.email, phone: state.user.phone || '' };
    state.login = false;
    state.page = defaultLandingPage();
    state.authReady = true;
    if (!startInactivityTracking()) return;
    render();
    window.dispatchEvent(new CustomEvent('grh-authenticated'));
    const requestedPage = pendingRoutePage;
    pendingRoutePage = '';
    if (requestedPage) navigate(requestedPage);
    else if (state.page === 'dashboard' || ['vehicles','clients','contracts','returns','fleet','reports'].includes(state.page)) await loadRentalPage(state.page);
    if (state.user.permissions?.includes('employees.view')) await loadEmployees();
  } catch { stopInactivityTracking(true); apiClient.clearSession(); state.user = null; state.login = true; state.authReady = true; render(); }
}

function can(permission) { return state.user?.permissions?.includes(permission) ?? false; }
function defaultLandingPage() {
  const permissions = { dashboard: 'dashboard.view', vehicles: 'vehicles.view', clients: 'clients.view', contracts: 'contracts.view', fleet: 'fleet.view', reports: 'reports.view', archive: 'archive.view', users: 'users.view', roles: 'roles.view', settings: 'settings.view' };
  return Object.entries(permissions).find(([, permission]) => can(permission))?.[0] || 'profile';
}

async function loadRoles() {
  try {
    const roles = await apiClient.roles();
    state.roles = roles.map(role => ({ ...role, permissions: Object.fromEntries(permissionResources.map(resource => [resource.id, Object.fromEntries(resource.actions.map(action => [action, role.permissions.includes(`${resource.id}.${action}`)]))])) }));
    if (!state.roles.some(role => String(role.id) === String(state.selectedRoleId))) state.selectedRoleId = state.roles[0]?.id;
    if (state.page === 'roles' || state.page === 'users') render();
  } catch (error) { showToast(error.message); }
}

async function loadUsers() {
  try { state.users = await apiClient.users(); if (state.page === 'users') render(); }
  catch (error) { showToast(error.message); }
}



async function loadLeaveRequests() {
  try { state.leaveRequests = await apiClient.leaves(); if (state.user?.permissions?.includes('employees.view')) await loadEmployees(); if (state.page === 'leaves') render(); }
  catch (error) { showToast(error.message); }
}

async function loadReport() {
  try { state.report = await apiClient.report(); if (state.page === 'reports') render(); }
  catch (error) { showToast(error.message); }
}

function shade(hex, amount) { const value = Number.parseInt(hex.slice(1), 16); const channel = shift => Math.max(0, Math.min(255, ((value >> shift) & 255) + amount)); return `#${[channel(16), channel(8), channel(0)].map(v => v.toString(16).padStart(2, '0')).join('')}`; }
function applyThemeColors() {
  const root = document.documentElement;
  root.style.setProperty('--primary', state.primaryColor);
  root.style.setProperty('--primary-dark', shade(state.primaryColor, -52));
  root.style.setProperty('--primary-deep', shade(state.primaryColor, -35));
  root.style.setProperty('--primary-light', shade(state.primaryColor, 35));
  root.style.setProperty('--secondary', state.secondaryColor);
  root.style.setProperty('--accent', state.secondaryColor);
  root.style.setProperty('--on-primary', '#FFFFFF');
}
function showToast(message) { document.querySelector('.toast')?.remove(); document.body.insertAdjacentHTML('beforeend', `<div class="toast" role="status">${icons.check}<span>${message}</span></div>`); setTimeout(() => document.querySelector('.toast')?.remove(), 2800); }

function messageLabels() {
  return state.lang === 'ar'
    ? { title: 'الرسائل', close: 'إغلاق', contacts: 'المستخدمون', choose: 'اختر مستخدماً لبدء المحادثة', empty: 'لا توجد رسائل بعد. ابدأ المحادثة الآن.', placeholder: 'اكتب رسالتك…', attach: 'إرفاق ملف', send: 'إرسال', loading: 'جارٍ تحميل الرسائل…', noContacts: 'لا يوجد مستخدمون آخرون نشطون.', remove: 'إزالة الملف', fileTooLarge: 'الحد الأقصى لحجم الملف هو 10 ميغابايت.', attachment: 'ملف مرفق' }
    : { title: 'Messages', close: 'Fermer', contacts: 'Utilisateurs', choose: 'Choisissez un utilisateur pour démarrer une conversation', empty: 'Pas encore de message. Écrivez le premier.', placeholder: 'Écrivez votre message…', attach: 'Joindre un fichier', send: 'Envoyer', loading: 'Chargement des messages…', noContacts: 'Aucun autre utilisateur actif.', remove: 'Retirer le fichier', fileTooLarge: 'La taille maximale d’un fichier est de 10 Mo.', attachment: 'Fichier joint' };
}

async function openMessages() {
  state.mailOpen = false;
  state.messagesOpen = true;
  state.messageLoading = true;
  render();
  try {
    state.messageContacts = await apiClient.messageContacts();
    if (!state.messageContacts.some(contact => contact.id === state.messageContactId))
      state.messageContactId = state.messageContacts[0]?.id ?? null;
    if (state.messageContactId) state.messageThread = await apiClient.directMessages(state.messageContactId);
    else state.messageThread = [];
  } catch (error) {
    state.messageThread = [];
    showToast(error.message || 'Impossible de charger les messages.');
  } finally {
    state.messageLoading = false;
    if (state.messagesOpen) render();
  }
}

async function reloadMessageThread() {
  if (!state.messageContactId) return;
  try {
    state.messageThread = await apiClient.directMessages(state.messageContactId);
    if (state.messagesOpen) render();
  } catch (error) { showToast(error.message || 'Impossible de charger la conversation.'); }
}

function messageFileSize(size = 0) {
  return size < 1024 * 1024 ? `${Math.max(1, Math.round(size / 1024))} Ko` : `${(size / (1024 * 1024)).toFixed(1)} Mo`;
}
const messageIcon = glyph => `<span class="material-icons message-glyph" aria-hidden="true">${glyph}</span>`;

function messagesDialog() {
  const labels = messageLabels();
  const selected = state.messageContacts.find(contact => contact.id === state.messageContactId);
  const contactList = state.messageContacts.length
    ? state.messageContacts.map(contact => `<button type="button" class="message-contact ${contact.id === state.messageContactId ? 'is-active' : ''}" data-message-contact="${contact.id}"><span class="message-contact-avatar">${escapeHtml(contact.name.split(/\s+/).slice(0, 2).map(part => part[0] || '').join('').toUpperCase())}</span><span class="message-contact-copy"><strong>${escapeHtml(contact.name)}</strong><small>${escapeHtml(contact.email)}</small></span></button>`).join('')
    : `<p class="message-no-contacts">${labels.noContacts}</p>`;
  const thread = state.messageLoading
    ? `<div class="message-empty">${labels.loading}</div>`
    : state.messageThread.length
      ? state.messageThread.map(message => `<article class="message-bubble ${message.senderId === state.user?.id ? 'is-mine' : ''}"><p>${escapeHtml(message.text || '')}</p>${message.attachmentName ? `<button type="button" class="message-attachment" data-message-attachment="${message.id}">${messageIcon('download')}<span>${escapeHtml(message.attachmentName)}</span>${Number.isFinite(message.attachmentSize) ? `<small>${messageFileSize(message.attachmentSize)}</small>` : ''}</button>` : ''}<time>${new Date(message.sentAt).toLocaleString(state.lang === 'ar' ? 'ar-DZ' : 'fr-FR', { dateStyle: 'short', timeStyle: 'short' })}</time></article>`).join('')
      : `<div class="message-empty">${selected ? labels.empty : labels.choose}</div>`;
  return `<div class="messages-backdrop" data-messages-backdrop><section class="messages-dialog" role="dialog" aria-modal="true" aria-label="${labels.title}"><header class="messages-header"><div><h2>${labels.title}</h2><p>Parc Auto</p></div><button type="button" class="messages-close" data-messages-close aria-label="${labels.close}">${messageIcon('close')}</button></header><div class="messages-layout"><aside class="messages-contacts"><h3>${labels.contacts}</h3>${contactList}</aside><section class="messages-conversation">${selected ? `<header class="message-recipient"><span class="message-contact-avatar">${escapeHtml(selected.name.split(/\s+/).slice(0, 2).map(part => part[0] || '').join('').toUpperCase())}</span><div><strong>${escapeHtml(selected.name)}</strong><small>${escapeHtml(selected.email)}</small></div></header>` : ''}<div class="message-thread" id="message-thread">${thread}</div>${selected ? `<form class="message-compose" id="message-compose-form"><div class="message-compose-file">${state.messageAttachment ? `<span>${messageIcon('attach_file')}<span>${escapeHtml(state.messageAttachment.name)}</span><small>${messageFileSize(state.messageAttachment.size)}</small><button type="button" data-message-remove-file aria-label="${labels.remove}">${messageIcon('close')}</button></span>` : ''}</div><textarea id="message-compose-text" maxlength="4000" placeholder="${labels.placeholder}">${escapeHtml(state.messageDraft)}</textarea><div class="message-compose-actions"><label class="message-attach-button" for="message-attachment-input" title="${labels.attach}">${messageIcon('attach_file')}<span>${labels.attach}</span></label><input id="message-attachment-input" type="file" class="message-file-input"/><button type="submit" class="btn btn-primary" ${state.messageSending ? 'disabled' : ''}>${messageIcon('send')}<span>${labels.send}</span></button></div></form>` : ''}</section></div></section></div>`;
}

function localMailLabels() {
  return state.lang === 'ar'
    ? { title: 'البريد المحلي', inbox: 'الوارد', sent: 'المرسلة', compose: 'رسالة جديدة', close: 'إغلاق', from: 'من', to: 'إلى', subject: 'الموضوع', body: 'نص الرسالة', send: 'إرسال البريد', attach: 'إرفاق ملف', recipientHint: 'اكتب اسماً أو اسم مستخدم', recipientPrompt: 'اكتب حرفين على الأقل للبحث.', recipientLoading: 'جارٍ البحث عن المستخدمين…', recipientEmpty: 'لا يوجد مستخدم مطابق.', chooseMatch: 'اختر مستلماً من النتائج.', emptyInbox: 'لا توجد رسائل واردة.', emptySent: 'لا توجد رسائل مرسلة.', select: 'اختر رسالة لعرضها.', loading: 'جارٍ تحميل البريد…', remove: 'إزالة الملف', fileLimit: 'الحد الأقصى لحجم الملف هو 10 ميغابايت.', sentNotice: 'تم إرسال البريد.' }
    : { title: 'Courrier local', inbox: 'Boîte de réception', sent: 'Envoyés', compose: 'Nouveau courrier', close: 'Fermer', from: 'De', to: 'À', subject: 'Objet', body: 'Message', send: 'Envoyer le courrier', attach: 'Joindre un fichier', recipientHint: 'Saisissez un nom ou un identifiant utilisateur', recipientPrompt: 'Saisissez au moins deux caractères pour rechercher.', recipientLoading: 'Recherche des utilisateurs…', recipientEmpty: 'Aucun utilisateur correspondant.', chooseMatch: 'Choisissez un destinataire dans les résultats.', emptyInbox: 'Aucun courrier reçu.', emptySent: 'Aucun courrier envoyé.', select: 'Sélectionnez un courrier pour le lire.', loading: 'Chargement du courrier…', remove: 'Retirer le fichier', fileLimit: 'La taille maximale d’un fichier est de 10 Mo.', sentNotice: 'Courrier envoyé.' };
}

let localMailRecipientSearchTimer;
let localMailRecipientSearchSequence = 0;

function updateLocalMailRecipientResults(query, contacts, message = '') {
  const results = document.querySelector('#mail-recipient-results');
  if (!results) return;
  if (contacts?.length) {
    results.innerHTML = contacts.map(contact => `<button type="button" role="option" class="mail-recipient-result" data-mail-recipient-id="${contact.id}"><span class="mail-recipient-avatar">${escapeHtml(contact.name.split(/\s+/).slice(0, 2).map(part => part[0] || '').join('').toUpperCase())}</span><span><strong>${escapeHtml(contact.name)}</strong><small>${escapeHtml(contact.email)}</small></span></button>`).join('');
    results.hidden = false;
    results.querySelectorAll('[data-mail-recipient-id]').forEach(button => button.addEventListener('click', () => {
      const contact = contacts.find(item => item.id === Number(button.dataset.mailRecipientId));
      if (!contact) return;
      state.mailRecipientId = String(contact.id);
      state.mailRecipientQuery = contact.name;
      state.mailContacts = [];
      render();
      document.querySelector('#mail-subject')?.focus();
    }));
    return;
  }
  if (!message && query.trim().length < 2) message = localMailLabels().recipientPrompt;
  results.innerHTML = message ? `<p class="mail-recipient-message">${escapeHtml(message)}</p>` : '';
  results.hidden = !message;
}

function searchLocalMailRecipients(query) {
  const sequence = ++localMailRecipientSearchSequence;
  window.clearTimeout(localMailRecipientSearchTimer);
  state.mailRecipientId = '';
  state.mailRecipientQuery = query;
  const cleaned = query.trim();
  state.mailContacts = [];
  if (cleaned.length < 2) {
    updateLocalMailRecipientResults(cleaned, [], cleaned ? '' : localMailLabels().recipientPrompt);
    return;
  }
  updateLocalMailRecipientResults(cleaned, [], localMailLabels().recipientLoading);
  localMailRecipientSearchTimer = window.setTimeout(async () => {
    try {
      const matches = await apiClient.searchLocalMailRecipients(cleaned);
      if (sequence !== localMailRecipientSearchSequence || !state.mailOpen || !state.mailComposing) return;
      state.mailContacts = matches;
      updateLocalMailRecipientResults(cleaned, matches, matches.length ? '' : localMailLabels().recipientEmpty);
    } catch (error) {
      if (sequence !== localMailRecipientSearchSequence) return;
      updateLocalMailRecipientResults(cleaned, [], error.message || localMailLabels().recipientEmpty);
    }
  }, 250);
}

async function refreshLocalMail() {
  state.mailLoading = true;
  if (state.mailOpen) render();
  try {
    state.mailItems = state.mailMode === 'sent' ? await apiClient.localMailSent() : await apiClient.localMailInbox();
    if (!state.mailItems.some(email => email.id === state.mailSelectedId)) state.mailSelectedId = state.mailItems[0]?.id ?? null;
  } catch (error) {
    state.mailItems = [];
    showToast(error.message || 'Impossible de charger le courrier.');
  } finally {
    state.mailLoading = false;
    if (state.mailOpen) render();
  }
}

async function openLocalMail() {
  state.messagesOpen = false;
  state.mailOpen = true;
  state.mailMode = 'inbox';
  state.mailComposing = false;
  state.mailRecipientQuery = '';
  state.mailRecipientId = '';
  state.mailSelectedId = null;
  state.mailLoading = true;
  render();
  await refreshLocalMail();
}

function localMailDialog() {
  const labels = localMailLabels();
  const selected = state.mailItems.find(email => email.id === state.mailSelectedId);
  const list = state.mailLoading
    ? `<div class="mail-empty">${labels.loading}</div>`
    : state.mailItems.length
      ? state.mailItems.map(email => {
        const other = state.mailMode === 'sent' ? email.recipientName : email.senderName;
        return `<button type="button" class="mail-list-item ${email.id === state.mailSelectedId ? 'is-active' : ''} ${!email.isRead && state.mailMode === 'inbox' ? 'is-unread' : ''}" data-local-mail-id="${email.id}"><span class="mail-list-top"><strong>${escapeHtml(other)}</strong><time>${new Date(email.sentAt).toLocaleDateString(state.lang === 'ar' ? 'ar-DZ' : 'fr-FR')}</time></span><span class="mail-list-subject">${escapeHtml(email.subject)}</span><span class="mail-list-preview">${escapeHtml(email.body.slice(0, 90))}</span></button>`;
      }).join('')
      : `<div class="mail-empty">${state.mailMode === 'sent' ? labels.emptySent : labels.emptyInbox}</div>`;
  const pane = state.mailComposing
    ? `<form class="mail-compose" id="local-mail-form"><label class="mail-recipient-search">${labels.to}<input id="mail-recipient" type="search" role="combobox" aria-autocomplete="list" aria-controls="mail-recipient-results" aria-expanded="${state.mailContacts.length > 0}" autocomplete="off" maxlength="120" required placeholder="${labels.recipientHint}" value="${escapeHtml(state.mailRecipientQuery)}"/><div id="mail-recipient-results" class="mail-recipient-results" role="listbox" hidden></div></label><label>${labels.subject}<input id="mail-subject" maxlength="200" required value="${escapeHtml(state.mailSubject)}"/></label><label>${labels.body}<textarea id="mail-body" maxlength="10000" required>${escapeHtml(state.mailBody)}</textarea></label><div class="mail-compose-footer"><div class="mail-compose-attachment">${state.mailAttachment ? `<span>${messageIcon('attach_file')}<span>${escapeHtml(state.mailAttachment.name)}</span><small>${messageFileSize(state.mailAttachment.size)}</small><button type="button" data-mail-remove-file aria-label="${labels.remove}">${messageIcon('close')}</button></span>` : ''}</div><div class="mail-compose-actions"><label class="mail-attach-button" for="mail-attachment-input">${messageIcon('attach_file')}<span>${labels.attach}</span></label><input id="mail-attachment-input" class="message-file-input" type="file"/><button class="btn btn-primary" type="submit" ${state.mailSending ? 'disabled' : ''}>${messageIcon('send')}<span>${labels.send}</span></button></div></div></form>`
    : selected
      ? `<article class="mail-detail"><div class="mail-detail-heading"><h3>${escapeHtml(selected.subject)}</h3><time>${new Date(selected.sentAt).toLocaleString(state.lang === 'ar' ? 'ar-DZ' : 'fr-FR', { dateStyle: 'medium', timeStyle: 'short' })}</time></div><div class="mail-detail-meta"><span><strong>${labels.from}:</strong> ${escapeHtml(selected.senderName)}</span><span><strong>${labels.to}:</strong> ${escapeHtml(selected.recipientName)}</span></div><div class="mail-detail-body">${escapeHtml(selected.body)}</div>${selected.attachmentName ? `<button class="mail-attachment-download" type="button" data-mail-attachment="${selected.id}">${messageIcon('download')}<span>${escapeHtml(selected.attachmentName)}</span>${Number.isFinite(selected.attachmentSize) ? `<small>${messageFileSize(selected.attachmentSize)}</small>` : ''}</button>` : ''}</article>`
      : `<div class="mail-empty mail-empty-pane">${state.mailItems.length ? labels.select : (state.mailMode === 'sent' ? labels.emptySent : labels.emptyInbox)}</div>`;
  return `<div class="mail-backdrop" data-mail-backdrop><section class="mail-dialog" role="dialog" aria-modal="true" aria-label="${labels.title}"><header class="mail-header"><div class="mail-heading"><h2>${labels.title}</h2><nav class="mail-tabs"><button type="button" data-mail-mode="inbox" class="${state.mailMode === 'inbox' ? 'is-active' : ''}">${labels.inbox}</button><button type="button" data-mail-mode="sent" class="${state.mailMode === 'sent' ? 'is-active' : ''}">${labels.sent}</button></nav></div><div class="mail-header-actions"><button type="button" class="mail-compose-button" data-mail-compose>${messageIcon('edit')}<span>${labels.compose}</span></button><button type="button" class="messages-close" data-mail-close aria-label="${labels.close}">${messageIcon('close')}</button></div></header><div class="mail-layout"><aside class="mail-list">${list}</aside><main class="mail-pane">${pane}</main></div></section></div>`;
}

async function downloadLocalMailAttachment(emailId) {
  try {
    const file = await apiClient.localMailAttachment(emailId);
    const url = URL.createObjectURL(file);
    const email = state.mailItems.find(item => item.id === emailId);
    const anchor = document.createElement('a');
    anchor.href = url;
    anchor.download = email?.attachmentName || 'attachment';
    anchor.click();
    window.setTimeout(() => URL.revokeObjectURL(url), 1000);
  } catch (error) { showToast(error.message || 'Impossible de télécharger la pièce jointe.'); }
}

async function sendMessageAttachment(messageId) {
  try {
    const blob = await apiClient.messageAttachment(messageId);
    const url = URL.createObjectURL(blob);
    const anchor = document.createElement('a');
    anchor.href = url;
    anchor.download = state.messageThread.find(message => message.id === messageId)?.attachmentName || 'attachment';
    anchor.click();
    window.setTimeout(() => URL.revokeObjectURL(url), 1000);
  } catch (error) { showToast(error.message || 'Impossible de télécharger ce fichier.'); }
}

function sidebar() {
  const sideIcon = name => `<mat-icon class="material-icons sidebar-mat-icon" aria-hidden="true">${name}</mat-icon>`;
  return `<aside class="sidebar ${state.sidebarCollapsed ? 'collapsed' : ''} ${state.mobileOpen ? 'mobile-open' : ''}" aria-label="${tr('nav')}">
    <div class="sidebar-search">${sideIcon('search')}<input id="nav-search" type="search" placeholder="${state.lang === 'ar' ? 'بحث في القائمة' : 'Rechercher dans le menu'}" aria-label="${state.lang === 'ar' ? 'بحث في القائمة' : 'Rechercher dans le menu'}"/><kbd>/</kbd></div>
    <div class="sidebar-section">
      ${can('dashboard.view') ? `<button class="nav-item ${state.page === 'dashboard' ? 'active' : ''}" data-page="dashboard">${sideIcon('dashboard')}<span class="nav-label">${state.lang === 'ar' ? 'لوحة الأسطول' : 'Vue de flotte'}</span></button>` : ''}
    </div>
    <div class="sidebar-section"><div class="sidebar-section-label">${state.lang === 'ar' ? 'التأجير' : 'Parc automobile'}</div>
      ${can('vehicles.view') ? `<button class="nav-item ${state.page === 'vehicles' ? 'active' : ''}" data-page="vehicles">${sideIcon('directions_car')}<span class="nav-label">${state.lang === 'ar' ? 'المركبات' : 'Véhicules'}</span></button>` : ''}
      ${can('clients.view') ? `<button class="nav-item ${state.page === 'clients' ? 'active' : ''}" data-page="clients">${sideIcon('group')}<span class="nav-label">${state.lang === 'ar' ? 'العملاء' : 'Clients'}</span></button>` : ''}
      ${can('contracts.view') ? `<button class="nav-item ${state.page === 'contracts' ? 'active' : ''}" data-page="contracts">${sideIcon('description')}<span class="nav-label">${state.lang === 'ar' ? 'عقود الإيجار' : 'Contrats de location'}</span></button>` : ''}
      ${can('contracts.view') ? `<button class="nav-item ${state.page === 'returns' ? 'active' : ''}" data-page="returns">${sideIcon('assignment_return')}<span class="nav-label">${state.lang === 'ar' ? 'إرجاع المركبات' : 'Retours de véhicules'}</span></button>` : ''}
      ${can('fleet.view') ? `<button class="nav-item ${state.page === 'fleet' ? 'active' : ''}" data-page="fleet">${sideIcon('build_circle')}<span class="nav-label">${state.lang === 'ar' ? 'عمليات الأسطول' : 'Suivi de flotte'}</span></button>` : ''}
      ${can('fleet.view') ? `<button class="nav-item ${state.page === 'maintenance' ? 'active' : ''}" data-page="maintenance">${sideIcon('handyman')}<span class="nav-label">${state.lang === 'ar' ? 'الصيانة' : 'Maintenance'}</span></button>` : ''}
      ${can('fleet.view') ? `<button class="nav-item ${state.page === 'consumables' ? 'active' : ''}" data-page="consumables">${sideIcon('settings_suggest')}<span class="nav-label">${state.lang === 'ar' ? 'المستهلكات' : 'Consommables'}</span></button>` : ''}
      ${can('fleet.view') ? `<button class="nav-item ${state.page === 'coverage' ? 'active' : ''}" data-page="coverage">${sideIcon('verified_user')}<span class="nav-label">${state.lang === 'ar' ? 'التأمين والفحص' : 'Assurance et contrôles'}</span></button>` : ''}
      ${can('fleet.view') ? `<button class="nav-item ${state.page === 'fuel' ? 'active' : ''}" data-page="fuel">${sideIcon('local_gas_station')}<span class="nav-label">${state.lang === 'ar' ? 'الوقود' : 'Carburant'}</span></button>` : ''}
      ${can('fleet.view') ? `<button class="nav-item ${state.page === 'alerts' ? 'active' : ''}" data-page="alerts">${sideIcon('notifications_active')}<span class="nav-label">${state.lang === 'ar' ? 'مركز التنبيهات' : 'Centre d’alertes'}</span></button>` : ''}
      ${can('reports.view') ? `<button class="nav-item ${state.page === 'reports' ? 'active' : ''}" data-page="reports">${sideIcon('analytics')}<span class="nav-label">${state.lang === 'ar' ? 'التقارير والتنبيهات' : 'Rapports et alertes'}</span></button>` : ''}
      ${can('fleet.view') ? `<button class="nav-item ${state.page === 'audit' ? 'active' : ''}" data-page="audit">${sideIcon('history')}<span class="nav-label">${state.lang === 'ar' ? 'سجل التغييرات' : 'Journal des actions'}</span></button>` : ''}
    </div>
    ${can('archive.view') ? `<div class="sidebar-section"><div class="sidebar-section-label">Documents</div><button class="nav-item ${state.page === 'archive' ? 'active' : ''}" data-page="archive">${sideIcon('inventory_2')}<span class="nav-label">Archive</span></button></div>` : ''}
    <div class="sidebar-section"><div class="sidebar-section-label">${state.lang === 'ar' ? 'Paramètres' : 'Paramètres'}</div>
      <button class="nav-item ${state.page === 'settings' ? 'active' : ''}" data-page="settings">${sideIcon('palette')}<span class="nav-label">${state.lang === 'ar' ? 'الألوان' : 'Couleurs'}</span></button>
    </div>
    <div class="sidebar-section"><div class="sidebar-section-label">${state.lang === 'ar' ? 'Administration' : 'Administration'}</div>
      ${can('users.view') ? `<button class="nav-item ${state.page === 'users' ? 'active' : ''}" data-page="users">${sideIcon('group')}<span class="nav-label">Utilisateurs</span></button>` : ''}
      ${can('roles.view') ? `<button class="nav-item ${state.page === 'roles' ? 'active' : ''}" data-page="roles">${sideIcon('manage_accounts')}<span class="nav-label">Rôles et accès</span></button>` : ''}
    </div>
    <div class="sidebar-footer"><div class="sidebar-footer-card"><strong>Parc Auto</strong><span>${state.lang === 'ar' ? 'إدارة تأجير المركبات' : 'Gestion de location automobile'}</span></div></div>
  </aside><div class="mobile-overlay ${state.mobileOpen ? 'visible' : ''}" id="mobile-overlay"></div>`;
}

function dashboard() { return rentalDashboard(); }

function rentalDashboard() {
  const isArabic = state.lang === 'ar';
  const t = isArabic ? {
    home: 'الرئيسية', title: 'نظرة عامة على الأسطول', subtitle: 'تابع توفر المركبات والإيجارات والمهام القادمة.', newRental: 'إيجار جديد', retry: 'إعادة المحاولة', loading: 'جارٍ تحميل البيانات…', loadError: 'تعذر تحميل بيانات الأسطول.', alertsLoadError: 'تعذر تحميل تنبيهات الأسطول.', noMetrics: 'لا توجد مؤشرات متاحة لهذا الحساب.', utilization: 'معدل الاستخدام', active: 'عقد نشط', rented: 'مركبة مستأجرة', available: 'المركبات المتاحة', inMaintenance: 'في الصيانة من أصل', vehicles: 'مركبة', returns: 'عمليات الإرجاع', dueToday: 'مستحقة اليوم', overdue: 'متأخرة', collected: 'المدفوع للعقود التي بدأت هذا الشهر', outstanding: 'الرصيد المستحق', availability: 'حالة الأسطول', operational: 'متاحة أو مؤجرة حالياً', seeVehicles: 'عرض المركبات', maintenance: 'في الصيانة', inactive: 'غير نشطة', pending: 'عقد بانتظار التأكيد', returnsTitle: 'عمليات الإرجاع القادمة', returnsDesc: 'المركبات المتوقع إرجاعها خلال 7 أيام', allContracts: 'كل العقود', status: 'الحالة', dueDate: 'موعد الإرجاع', contractClient: 'العقد والعميل', vehicle: 'المركبة', late: 'متأخر', upcoming: 'قادم', noReturns: 'لا توجد مركبات متوقعة خلال الأيام السبعة القادمة.', quick: 'وصول سريع', frequent: 'إجراءات متكررة', createRental: 'إنشاء عقد إيجار', manageVehicles: 'إدارة المركبات', clients: 'ملفات العملاء', fleet: 'الصيانة وسجل المركبات', deadlines: 'تنبيهات الأسطول', viewAll: 'عرض الكل', noneAlerts: 'لا توجد تنبيهات مستحقة.', recent: 'أحدث الإيجارات', recentDesc: 'آخر العقود المسجلة في النظام', contract: 'العقد', client: 'العميل', period: 'فترة الإيجار', paid: 'المدفوع', noRecent: 'لا توجد عقود إيجار مسجلة بعد.', clientsCount: 'عميل مسجل', alertsCount: 'تنبيه خلال 30 يوماً', archive: 'فتح أرشيف الملفات', noActions: 'لا توجد إجراءات سريعة متاحة لهذا الحساب.', errorRetry: 'تعذر تحميل البيانات. حاول مرة أخرى.'
  } : {
    home: 'Accueil', title: 'Vue d’ensemble de la flotte', subtitle: 'Suivez les disponibilités, les locations et les prochaines échéances.', newRental: 'Nouvelle location', retry: 'Réessayer', loading: 'Chargement des données…', loadError: 'Les données du parc n’ont pas pu être chargées.', alertsLoadError: 'Les échéances ne sont pas disponibles.', noMetrics: 'Aucun indicateur n’est disponible pour ce compte.', utilization: 'Taux d’utilisation', active: 'contrat actif', rented: 'véhicule loué', available: 'Véhicules disponibles', inMaintenance: 'en entretien sur', vehicles: 'véhicules', returns: 'Retours à gérer', dueToday: 'à rendre aujourd’hui', overdue: 'en retard', collected: 'Payé sur les contrats commencés ce mois', outstanding: 'Solde restant', availability: 'Disponibilité du parc', operational: 'disponibles ou actuellement loués', seeVehicles: 'Voir les véhicules', maintenance: 'En entretien', inactive: 'Inactifs', pending: 'contrat à confirmer', returnsTitle: 'Retours à préparer', returnsDesc: 'Véhicules attendus sous 7 jours', allContracts: 'Tous les contrats', status: 'État', dueDate: 'Retour prévu', contractClient: 'Contrat et client', vehicle: 'Véhicule', late: 'En retard', upcoming: 'À venir', noReturns: 'Aucun retour prévu dans les sept prochains jours.', quick: 'Accès rapide', frequent: 'Actions fréquentes', createRental: 'Créer une location', manageVehicles: 'Gérer les véhicules', clients: 'Fiches clients', fleet: 'Entretien et relevés', deadlines: 'Échéances administratives', viewAll: 'Tout voir', noneAlerts: 'Aucune échéance à traiter.', recent: 'Locations récentes', recentDesc: 'Derniers contrats enregistrés dans le système', contract: 'Contrat', client: 'Client', period: 'Période', paid: 'Déjà payé', noRecent: 'Aucune location enregistrée pour le moment.', clientsCount: 'client(s) enregistré(s)', alertsCount: 'échéance(s) dans les 30 jours', archive: 'Ouvrir l’archive des documents', noActions: 'Aucune action rapide n’est disponible pour ce compte.', errorRetry: 'Impossible de charger les données. Réessayez.'
  };
  const s = state.rentalSummary;
  const loading = state.rentalLoading && !s;
  const hasData = Boolean(s);
  const locale = isArabic ? 'ar-DZ' : 'fr-DZ';
  const number = value => new Intl.NumberFormat(isArabic ? 'ar-DZ' : 'fr-FR').format(value || 0);
  const currency = value => new Intl.NumberFormat(locale, { style: 'currency', currency: 'DZD', maximumFractionDigits: 0 }).format(value || 0);
  const todayDate = new Date();
  const localDate = `${todayDate.getFullYear()}-${String(todayDate.getMonth() + 1).padStart(2, '0')}-${String(todayDate.getDate()).padStart(2, '0')}`;
  const today = new Intl.DateTimeFormat(isArabic ? 'ar-DZ' : 'fr-FR', { weekday: 'long', day: 'numeric', month: 'long', year: 'numeric' }).format(todayDate);
  const values = s || {};
  const operational = (values.available || 0) + (values.rented || 0);
  const fleetTotal = values.vehicles || 0;
  const maintenance = values.maintenanceVehicles || 0;
  const inactive = Math.max(0, fleetTotal - operational - maintenance);
  const percent = count => fleetTotal ? Math.min(100, count / fleetTotal * 100) : 0;
  const alerts = state.rentalAlerts || [];
  const recent = values.recentContracts || [];
  const upcomingReturns = values.upcomingReturns || [];
  const returnCount = (values.returnsToday || 0) + (values.overdueReturns || 0);
  const metricMarkup = loading
    ? '<div class="rental-metric-skeleton" aria-hidden="true"><span></span><strong></strong><small></small></div>'.repeat(4)
    : !hasData ? ''
    : [
      ...(can('vehicles.view') ? [rentalMetric(t.utilization, `${number(values.utilizationRate)} %`, `${number(values.rented)} ${t.rented}`)] : []),
      ...(can('vehicles.view') ? [rentalMetric(t.available, number(values.available), `${number(maintenance)} ${t.inMaintenance} ${number(fleetTotal)} ${t.vehicles}`)] : []),
      ...(can('contracts.view') ? [rentalMetric(t.returns, number(returnCount), `${number(values.returnsToday)} ${t.dueToday}, ${number(values.overdueReturns)} ${t.overdue}`)] : []),
      ...(can('contracts.view') ? [rentalMetric(t.collected, currency(values.revenueThisMonth), `${t.outstanding} : ${currency(values.outstanding)}`)] : [])
    ].join('');
  const shortcuts = [
    can('contracts.create') ? `<button class="rental-shortcut" data-create-contract>${icons.plus}<span>${t.createRental}</span>${icons.chevron}</button>` : '',
    can('vehicles.view') ? rentalShortcut('directions_car', t.manageVehicles, 'vehicles') : '',
    can('clients.view') ? rentalShortcut('group', t.clients, 'clients') : '',
    can('fleet.view') ? rentalShortcut('build_circle', t.fleet, 'fleet') : '',
    can('archive.view') ? rentalShortcut('inventory_2', t.archive, 'archive') : ''
  ].filter(Boolean).join('');
  const availabilityPanel = can('vehicles.view') ? `<section class="rental-availability panel"><div class="rental-availability-copy"><div><div class="panel-title">${t.availability}</div><div class="panel-meta">${number(operational)} ${t.operational}</div></div><button class="text-action" data-page="vehicles">${t.seeVehicles} ${icons.chevron}</button></div><div class="rental-fleet-chart-row"><div class="rental-fleet-donut" style="--available:${percent(values.available)}%;--rented:${percent(values.rented)}%;--maintenance:${percent(maintenance)}%;--inactive:${percent(inactive)}%" role="img" aria-label="${number(values.available)} ${t.available}, ${number(values.rented)} ${t.rented}, ${number(maintenance)} ${t.maintenance}, ${number(inactive)} ${t.inactive}"><div><strong>${number(fleetTotal)}</strong><span>${t.vehicles}</span></div></div><div class="rental-availability-legend"><span><i class="available"></i>${number(values.available)} ${t.available.toLowerCase()}</span><span><i class="rented"></i>${number(values.rented)} ${t.rented}</span><span><i class="maintenance"></i>${number(maintenance)} ${t.maintenance.toLowerCase()}</span><span><i class="inactive"></i>${number(inactive)} ${t.inactive.toLowerCase()}</span>${can('contracts.view') ? `<span class="rental-pending">${number(values.pendingContracts)} ${t.pending}</span>` : ''}</div></div></section>` : '';
  const returnsPanel = can('contracts.view') ? `<article class="panel rental-data-panel"><div class="panel-header"><div><div class="panel-title">${t.returnsTitle}</div><div class="panel-meta">${t.returnsDesc}</div></div><button class="btn btn-secondary btn-compact" data-page="returns">${t.viewAll}</button></div><div class="table-wrap"><table><thead><tr><th>${t.status}</th><th>${t.dueDate}</th><th>${t.contractClient}</th><th>${t.vehicle}</th></tr></thead><tbody>${loading ? `<tr><td colspan="4" class="rental-empty">${t.loading}</td></tr>` : upcomingReturns.length ? upcomingReturns.map(r => `<tr><td><span class="rental-priority ${r.overdue ? 'critical' : 'warning'}">${r.overdue ? t.late : t.upcoming}</span></td><td>${escapeHtml(r.dueOn)}</td><td><strong>${escapeHtml(r.number)}</strong><small class="cell-sub">${escapeHtml(r.clientName)}</small></td><td>${escapeHtml(r.registration)}<small class="cell-sub">${escapeHtml(r.vehicleName)}</small></td></tr>`).join('') : `<tr><td colspan="4" class="rental-empty">${t.noReturns}</td></tr>`}</tbody></table></div></article>` : '';
  const alertContent = loading ? `<span class="rental-mini-empty">${t.loading}</span>` : state.rentalAlertsError ? `<div class="rental-mini-empty">${t.alertsLoadError}</div><button class="text-action" data-retry-rental>${t.retry}</button>` : alerts.length ? alerts.slice(0, 3).map(a => `<button class="rental-mini-alert" data-page="${can('reports.view') ? 'reports' : 'fleet'}"><span class="rental-priority ${a.severity}">${a.severity === 'critical' ? t.late : t.upcoming}</span><span><strong>${escapeHtml(a.title)}</strong><small>${escapeHtml(a.dueOn)} — ${escapeHtml(a.vehicle)}</small></span></button>`).join('') : `<span class="rental-mini-empty">${t.noneAlerts}</span>`;
  const alertsPanel = can('fleet.view') ? `<div class="rental-mini-alerts"><div class="rental-mini-alerts-heading"><strong>${t.deadlines}</strong>${can('reports.view') ? `<button class="text-action" data-page="reports">${t.viewAll} ${icons.chevron}</button>` : ''}</div>${alertContent}</div>` : '';
  const recentPanel = can('contracts.view') ? `<section class="panel rental-recent-panel"><div class="panel-header"><div><div class="panel-title">${t.recent}</div><div class="panel-meta">${t.recentDesc}</div></div><button class="text-action" data-page="contracts">${t.allContracts} ${icons.chevron}</button></div><div class="table-wrap"><table><thead><tr><th>${t.contract}</th><th>${t.client}</th><th>${t.vehicle}</th><th>${t.period}</th><th>${t.paid}</th><th>${t.status}</th></tr></thead><tbody>${loading ? `<tr><td colspan="6" class="rental-empty">${t.loading}</td></tr>` : recent.length ? recent.map(c => `<tr><td><strong>${escapeHtml(c.number)}</strong></td><td>${escapeHtml(c.clientName)}</td><td>${escapeHtml(c.registration)}<small class="cell-sub">${escapeHtml(c.vehicleName)}</small></td><td>${escapeHtml(c.startDate)} ${isArabic ? 'إلى' : 'au'} ${escapeHtml(c.endDate)}</td><td>${currency(c.amountPaid)}</td><td><span class="rental-status ${escapeHtml(c.status)}">${rentalStatusLabel(c.status)}</span></td></tr>`).join('') : `<tr><td colspan="6" class="rental-empty">${t.noRecent}</td></tr>`}</tbody></table></div></section>` : '';
  return `<main class="main-content"><div class="page-wrap rental-page">
    <div class="breadcrumbs">${icons.home}<span>${t.home}</span>${icons.chevron}<span class="current">${t.title}</span></div>
    <div class="page-head rental-dashboard-heading"><div><h1>${t.title}</h1><p class="page-subtitle">${t.subtitle}</p></div><div class="head-actions"><time class="rental-dashboard-date" datetime="${localDate}">${escapeHtml(today)}</time>${can('contracts.create') ? `<button class="btn btn-primary" id="new-contract-shortcut">${icons.plus}${t.newRental}</button>` : ''}</div></div>
    ${state.rentalError ? `<div class="rental-state error" role="alert"><span>${t.loadError}</span><button class="btn btn-secondary" data-retry-rental>${t.retry}</button></div>` : ''}
    ${metricMarkup ? `<section class="rental-metrics-strip" aria-label="${t.title}">${metricMarkup}</section>` : !hasData && state.rentalError ? '' : `<div class="rental-state">${t.noMetrics}</div>`}
    ${loading ? '<section class="rental-availability panel rental-skeleton" aria-hidden="true"><span></span><span></span><span></span></section>' : !hasData ? '' : availabilityPanel}
    ${!hasData && !loading && !state.rentalError ? `<div class="rental-empty-state" role="status">${t.errorRetry}</div>` : ''}
    <section class="rental-dashboard-grid rental-dashboard-insights ${can('contracts.view') ? '' : 'single'}">
      ${returnsPanel}
      <article class="panel rental-shortcuts"><div class="panel-header"><div><div class="panel-title">${t.quick}</div><div class="panel-meta">${t.frequent}</div></div></div><div class="rental-shortcut-list">${shortcuts || `<span class="rental-mini-empty">${t.noActions}</span>`}</div>${alertsPanel}</article>
    </section>
    ${recentPanel}
    ${s && (can('clients.view') || can('fleet.view')) ? `<div class="rental-dashboard-foot">${can('clients.view') ? `<span>${number(values.clients)} ${t.clientsCount}</span>` : ''}${can('fleet.view') ? `<span>${number(values.openAlerts)} ${t.alertsCount}</span>` : ''}</div>` : ''}
  </div></main>`;
}
function rentalStat(icon,label,value,note) { return `<article class="rental-stat"><div class="rental-stat-head"><span>${label}</span><mat-icon class="material-icons" aria-hidden="true">${icon}</mat-icon></div><strong>${escapeHtml(String(value))}</strong><small>${escapeHtml(note)}</small></article>`; }
function rentalMetric(label,value,note) { return `<div class="rental-metric"><span>${escapeHtml(label)}</span><strong>${escapeHtml(String(value))}</strong><small>${escapeHtml(note)}</small></div>`; }
function rentalShortcut(icon,label,page) { return `<button class="rental-shortcut" data-page="${page}"><mat-icon class="material-icons" aria-hidden="true">${icon}</mat-icon><span>${label}</span>${icons.chevron}</button>`; }

function rentalReturnsPage() {
  const isArabic = state.lang === 'ar';
  const t = isArabic
    ? { title: 'إرجاع المركبات', desc: 'تابع المركبات المستأجرة وسجل إعادتها إلى الأسطول.', today: 'مستحقة اليوم', overdue: 'متأخرة', soon: 'خلال 7 أيام', search: 'ابحث برقم العقد أو العميل أو المركبة', count: 'عقد نشط', due: 'موعد الإرجاع', contract: 'العقد والعميل', vehicle: 'المركبة', balance: 'الرصيد المستحق', action: 'الإجراء', late: 'متأخر', dueToday: 'اليوم', upcoming: 'قادم', process: 'تسجيل الإرجاع', noReturns: 'لا توجد مركبات مستأجرة حالياً.', loading: 'جارٍ تحميل العقود…', error: 'تعذر تحميل العقود النشطة.', retry: 'إعادة المحاولة', dashboard: 'نظرة عامة على الأسطول' }
    : { title: 'Retours de véhicules', desc: 'Suivez les véhicules loués et enregistrez leur retour au parc.', today: 'À rendre aujourd’hui', overdue: 'En retard', soon: 'Sous 7 jours', search: 'N° de contrat, client ou immatriculation', count: 'contrat(s) actif(s)', due: 'Retour prévu', contract: 'Contrat et client', vehicle: 'Véhicule', balance: 'Solde restant', action: 'Action', late: 'En retard', dueToday: 'Aujourd’hui', upcoming: 'À venir', process: 'Enregistrer le retour', noReturns: 'Aucun véhicule en location actuellement.', loading: 'Chargement des contrats…', error: 'Les contrats actifs n’ont pas pu être chargés.', retry: 'Réessayer', dashboard: 'Vue d’ensemble de la flotte' };
  const toDate = value => value ? new Date(`${value}T00:00:00`) : null;
  const dateKey = date => `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`;
  const today = new Date(); today.setHours(0, 0, 0, 0);
  const todayKey = dateKey(today);
  const week = new Date(today); week.setDate(week.getDate() + 7);
  const current = [...state.contracts].filter(contract => contract.status === 'active').sort((a, b) => String(a.endDate).localeCompare(String(b.endDate)));
  const overdue = current.filter(contract => contract.endDate < todayKey).length;
  const dueToday = current.filter(contract => contract.endDate === todayKey).length;
  const dueSoon = current.filter(contract => contract.endDate >= todayKey && contract.endDate <= dateKey(week)).length;
  const unavailable = state.rentalLoading || state.rentalError;
  const locale = isArabic ? 'ar-DZ' : 'fr-FR';
  const formatDate = value => { const date = toDate(value); return date ? new Intl.DateTimeFormat(locale, { day: 'numeric', month: 'short', year: 'numeric' }).format(date) : '—'; };
  const formatMoney = value => new Intl.NumberFormat(isArabic ? 'ar-DZ' : 'fr-DZ', { style: 'currency', currency: 'DZD', maximumFractionDigits: 0 }).format(value || 0);
  const rows = current.map(contract => {
    const stateLabel = contract.endDate < todayKey ? t.late : contract.endDate === todayKey ? t.dueToday : t.upcoming;
    const priority = contract.endDate < todayKey ? 'critical' : contract.endDate === todayKey ? 'warning' : '';
    return `<tr><td><span class="rental-priority ${priority}">${stateLabel}</span><small class="cell-sub">${formatDate(contract.endDate)}</small></td><td><strong>${escapeHtml(contract.number)}</strong><small class="cell-sub">${escapeHtml(contract.clientName)}</small></td><td><strong>${escapeHtml(contract.registration)}</strong><small class="cell-sub">${escapeHtml(contract.vehicleName)}</small></td><td>${formatMoney(contract.balance)}</td><td>${can('contracts.return') ? `<button class="btn btn-primary btn-compact" data-return-contract="${contract.id}">${t.process}</button>` : '—'}</td></tr>`;
  }).join('');
  return `<main class="main-content"><div class="page-wrap rental-page rental-returns-page"><div class="breadcrumbs">${icons.home}<span>${t.dashboard}</span>${icons.chevron}<span class="current">${t.title}</span></div>
    <div class="page-head"><div><h1>${t.title}</h1><p class="page-subtitle">${t.desc}</p></div><div class="head-actions"><button class="btn btn-secondary" data-page="dashboard">${icons.chevron}${t.dashboard}</button></div></div>
    ${state.rentalError ? `<div class="rental-state error" role="alert"><span>${t.error}</span><button class="btn btn-secondary" data-retry-rental>${t.retry}</button></div>` : ''}
    <section class="rental-returns-summary"><article><span>${t.overdue}</span><strong>${unavailable ? '—' : overdue}</strong></article><article><span>${t.today}</span><strong>${unavailable ? '—' : dueToday}</strong></article><article><span>${t.soon}</span><strong>${unavailable ? '—' : dueSoon}</strong></article></section>
    <section class="panel table-panel rental-table-panel"><div class="table-toolbar"><div class="table-tools"><div class="search-input">${icons.search}<input id="rental-search" type="search" value="${escapeHtml(state.rentalQuery)}" placeholder="${t.search}" aria-label="${t.search}"/></div></div><span class="rental-result-count">${state.rentalLoading ? t.loading : state.rentalError ? t.error : `${current.length} ${t.count}`}</span></div><div class="table-wrap"><table><thead><tr><th>${t.due}</th><th>${t.contract}</th><th>${t.vehicle}</th><th>${t.balance}</th><th>${t.action}</th></tr></thead><tbody>${state.rentalLoading ? `<tr><td colspan="5" class="rental-empty">${t.loading}</td></tr>` : state.rentalError ? `<tr><td colspan="5" class="rental-empty">${t.error}</td></tr>` : rows || `<tr><td colspan="5" class="rental-empty"><mat-icon class="material-icons" aria-hidden="true">assignment_turned_in</mat-icon><strong>${t.noReturns}</strong></td></tr>`}</tbody></table></div></section>
    ${rentalReturnDialog()}
  </div></main>`;
}

function rentalReturnDialog() {
  if (!state.returnContractId) return '';
  const contract = state.contracts.find(item => item.id === state.returnContractId);
  if (!contract) return '';
  const isArabic = state.lang === 'ar';
  const t = isArabic
    ? { title: 'تسجيل إرجاع المركبة', desc: 'تحقق من العداد والتكاليف قبل إغلاق العقد.', mileage: 'عداد المسافة عند الإرجاع', charges: 'رسوم إضافية عند الإرجاع (دج)', payment: 'المبلغ المستلم الآن (دج)', cancel: 'إلغاء', submit: 'تأكيد الإرجاع' }
    : { title: 'Enregistrer le retour', desc: 'Vérifiez le compteur et les frais avant de clôturer le contrat.', mileage: 'Kilométrage au retour', charges: 'Frais supplémentaires au retour (DZD)', payment: 'Montant encaissé maintenant (DZD)', cancel: 'Annuler', submit: 'Confirmer le retour' };
  return `<div class="employee-dialog-backdrop" id="rental-return-backdrop"><form class="employee-dialog panel rental-return-dialog" id="rental-return-form" data-contract-id="${contract.id}" aria-labelledby="rental-return-title"><div class="panel-header"><div><div class="panel-title" id="rental-return-title">${t.title} · ${escapeHtml(contract.number)}</div><div class="panel-meta">${escapeHtml(contract.registration)} · ${escapeHtml(contract.clientName)}</div></div><button type="button" class="icon-button" id="close-rental-return" aria-label="${isArabic ? 'إغلاق' : 'Fermer'}">${icons.close}</button></div><div class="panel-body rental-return-fields"><p>${t.desc}</p><label>${t.mileage}<input class="form-control" name="mileageIn" type="number" min="${contract.mileageOut}" value="${contract.mileageOut}" required/></label><label>${t.charges}<input class="form-control" name="extraCharges" type="number" min="0" step="0.01" value="0" required/></label><label>${t.payment}<input class="form-control" name="amountPaid" type="number" min="0" step="0.01" value="0" required/></label><p class="field-hint">${isArabic ? 'الرصيد الحالي' : 'Solde actuel'} : ${new Intl.NumberFormat(isArabic ? 'ar-DZ' : 'fr-DZ', { style: 'currency', currency: 'DZD', maximumFractionDigits: 0 }).format(contract.balance || 0)}</p></div><div class="employee-dialog-actions"><button type="button" class="btn btn-secondary" id="cancel-rental-return">${t.cancel}</button><button type="submit" class="btn btn-primary">${icons.check}${t.submit}</button></div></form></div>`;
}

function rentalStatusLabel(value) {
  const labels = state.lang === 'ar'
    ? { available: 'متاحة', rented: 'مؤجرة', maintenance: 'في الصيانة', inactive: 'غير نشطة', draft: 'مسودة', active: 'قيد الإيجار', completed: 'مكتمل', cancelled: 'ملغى', scheduled: 'مجدول', 'in-progress': 'قيد التنفيذ', valid: 'ساري' }
    : { available: 'Disponible', rented: 'En location', maintenance: 'En entretien', inactive: 'Inactif', draft: 'Brouillon', active: 'En cours', completed: 'Terminé', cancelled: 'Annulé', scheduled: 'Planifié', 'in-progress': 'En cours', valid: 'Valide' };
  return labels[value] || value;
}
function fleetRecordTable(records, empty) {
  const rows = records.map(record => `<tr><td><strong>${escapeHtml(record.title)}</strong><small class="cell-sub">${escapeHtml(record.kind)} · ${escapeHtml(record.occurredOn)}</small></td><td>${escapeHtml(record.registration)} · ${escapeHtml(record.vehicleName)}</td><td>${escapeHtml(record.dueOn || '—')}</td><td>${record.mileage == null ? '—' : `${Number(record.mileage).toLocaleString('fr-FR')} km`}</td><td>${record.amount == null ? '—' : money(record.amount)}</td><td><div class="row-actions">${can('fleet.manage') ? `<button class="icon-button" data-rental-edit="record:${record.id}" aria-label="Modifier">${icons.edit}</button><button class="icon-button" data-rental-delete="record:${record.id}" aria-label="Supprimer">${icons.close}</button>` : '—'}</div></td></tr>`).join('');
  return `<div class="table-wrap"><table><thead><tr><th>Opération</th><th>Véhicule</th><th>Prochaine échéance</th><th>Odomètre</th><th>Coût</th><th>Actions</th></tr></thead><tbody>${state.rentalLoading ? '<tr><td colspan="6" class="rental-empty">Chargement des données…</td></tr>' : rows || `<tr><td colspan="6" class="rental-empty">${empty}</td></tr>`}</tbody></table></div>`;
}
function money(value) { return new Intl.NumberFormat(state.lang === 'ar' ? 'ar-DZ' : 'fr-DZ', { style: 'currency', currency: 'DZD', maximumFractionDigits: 0 }).format(Number(value || 0)); }
function fleetEnhancementPage() {
  const page = state.page;
  const isAr = state.lang === 'ar';
  const copy = {
    maintenance: ['Maintenance', isAr ? 'Planifiez et suivez les interventions du parc.' : 'Planifiez et suivez les interventions préventives et correctives.'],
    consumables: ['Consommables', isAr ? 'Suivez l’usure selon le kilométrage et le calendrier.' : 'Suivez les remplacements selon les intervalles kilométriques et calendaires.'],
    coverage: ['Assurance et contrôles', isAr ? 'Suivez les contrats et les échéances réglementaires.' : 'Suivez les polices et les contrôles techniques à renouveler.'],
    fuel: ['Carburant et kilométrage', isAr ? 'Enregistrez les pleins et observez la consommation.' : 'Enregistrez les pleins et comparez la consommation entre pleins complets.'],
    alerts: ['Centre d’alertes', isAr ? 'Priorisez les échéances et les véhicules à vérifier.' : 'Priorisez les échéances et les véhicules à vérifier.'],
    audit: ['Journal des actions', isAr ? 'Consultez les dernières modifications du parc.' : 'Consultez les dernières modifications apportées au parc.']
  }[page];
  const head = `<div class="breadcrumbs">${icons.home}<span>${tr('home')}</span>${icons.chevron}<span class="current">${copy[0]}</span></div><div class="page-head"><div><h1>${copy[0]}</h1><p class="page-subtitle">${copy[1]}</p></div><div class="head-actions"><button class="btn btn-secondary" data-page="fleet">${icons.chevron}Suivi de flotte</button>${page === 'maintenance' ? `<button class="btn btn-primary" data-rental-create="fleet" data-kind-preset="maintenance">${icons.plus}Nouvelle intervention</button>` : ''}${page === 'coverage' ? `<button class="btn btn-primary" data-rental-create="fleet" data-kind-preset="insurance">${icons.plus}Ajouter une police</button><button class="btn btn-secondary" data-rental-create="fleet" data-kind-preset="inspection">Ajouter un contrôle</button>` : ''}${page === 'consumables' ? `<button class="btn btn-primary" data-rental-create="fleet" data-kind-preset="consumable" data-status-preset="completed">${icons.plus}Enregistrer un remplacement</button>` : ''}</div></div>`;
  if (state.rentalError) return `<main class="main-content"><div class="page-wrap rental-page">${head}<div class="rental-state error" role="alert">Impossible de charger les données. <button class="btn btn-secondary" data-retry-rental>Réessayer</button></div></div></main>`;
  if (page === 'alerts') {
    const alerts = state.rentalAlerts.map(alert => `<tr><td><span class="rental-priority ${alert.severity}">${alert.severity === 'critical' ? 'En retard' : 'À surveiller'}</span></td><td>${escapeHtml(alert.dueOn)}</td><td><strong>${escapeHtml(alert.title)}</strong></td><td>${escapeHtml(alert.vehicle)}</td><td>${escapeHtml(alert.kind)}</td></tr>`).join('');
    const urgent = state.rentalAlerts.filter(alert => alert.severity === 'critical').length;
    return `<main class="main-content"><div class="page-wrap rental-page">${head}<section class="rental-returns-summary"><article><span>Alertes à traiter</span><strong>${urgent}</strong></article><article><span>À venir</span><strong>${state.rentalAlerts.length - urgent}</strong></article><article><span>Seuils d’échéance</span><strong>${escapeHtml([state.alertSettings?.insuranceExpiryDays,state.alertSettings?.inspectionExpiryDays].filter(Boolean).join(' · ') || '30, 15, 7')} jours</strong></article></section><section class="panel table-panel rental-table-panel"><div class="panel-header"><div><div class="panel-title">Échéances du parc</div><div class="panel-meta">Permis, assurance, contrôle technique, entretien, consommables et inactivité.</div></div><div class="head-actions"><button class="btn btn-secondary" data-page="settings">${icons.settings}Régler les seuils</button><button class="btn btn-secondary" data-alert-export>${icons.download}Exporter</button></div></div><div class="table-wrap"><table><thead><tr><th>Priorité</th><th>Échéance ou dernier mouvement</th><th>Élément</th><th>Véhicule ou client</th><th>Type</th></tr></thead><tbody>${state.rentalLoading ? '<tr><td colspan="5" class="rental-empty">Chargement des alertes…</td></tr>' : alerts || '<tr><td colspan="5" class="rental-empty">Aucune échéance à signaler.</td></tr>'}</tbody></table></div></section></div></main>`;
  }
  if (page === 'coverage') return `<main class="main-content"><div class="page-wrap rental-page">${head}<section class="rental-returns-summary"><article><span>Polices d’assurance</span><strong>${state.fleetRecords.filter(x => x.kind === 'insurance').length}</strong></article><article><span>Contrôles techniques</span><strong>${state.fleetRecords.filter(x => x.kind === 'inspection').length}</strong></article><article><span>Échéances à venir</span><strong>${state.fleetRecords.filter(x => x.dueOn && x.dueOn <= new Date(Date.now()+31*86400000).toISOString().slice(0,10) && x.status !== 'completed').length}</strong></article></section><section class="panel table-panel rental-table-panel">${fleetRecordTable(state.fleetRecords, 'Aucune police ni inspection enregistrée.')}</section></div>${rentalModalView()}</main>`;
  if (page === 'maintenance') return `<main class="main-content"><div class="page-wrap rental-page">${head}<section class="rental-returns-summary"><article><span>Interventions</span><strong>${state.fleetRecords.length}</strong></article><article><span>À planifier</span><strong>${state.fleetRecords.filter(x => x.status === 'scheduled').length}</strong></article><article><span>Coût suivi</span><strong>${money(state.fleetRecords.reduce((sum, x) => sum + Number(x.amount || 0), 0))}</strong></article></section><section class="panel table-panel rental-table-panel"><div class="panel-header"><div><div class="panel-title">Historique de maintenance</div><div class="panel-meta">Interventions préventives et correctives du parc.</div></div></div>${fleetRecordTable(state.fleetRecords, 'Aucune intervention enregistrée.')}</section></div>${rentalModalView()}</main>`;
  if (page === 'consumables') {
    const due = state.consumables.filter(item => item.status === 'due').length;
    const configRows = state.consumables.map(item => `<tr><td><strong>${escapeHtml(item.type)}</strong><small class="cell-sub">${escapeHtml(item.registration)} · ${escapeHtml(item.vehicleName)}</small></td><td>${item.intervalKm ? `${Number(item.intervalKm).toLocaleString('fr-FR')} km` : '—'}</td><td>${item.intervalMonths ? `${item.intervalMonths} mois` : '—'}</td><td>${item.lastServicedOn || '—'}</td><td>${item.dueAtMileage ? `${Number(item.dueAtMileage).toLocaleString('fr-FR')} km` : '—'}${item.nextDueOn ? `<small class="cell-sub">${item.nextDueOn}</small>` : ''}</td><td><span class="status status-${item.status === 'due' ? 'leave' : item.status === 'ok' ? 'active' : 'inactive'}">${item.status === 'due' ? 'À remplacer' : item.status === 'ok' ? 'À jour' : 'À renseigner'}</span></td><td>${can('fleet.manage') ? `<button class="icon-button" data-consumable-delete="${item.id}" aria-label="Supprimer la fréquence">${icons.close}</button>` : '—'}</td></tr>`).join('');
    const vehicleOptions = state.vehicles.map(vehicle => `<option value="${vehicle.id}">${escapeHtml(vehicle.registration)} · ${escapeHtml(vehicle.make)} ${escapeHtml(vehicle.model)}</option>`).join('');
    return `<main class="main-content"><div class="page-wrap rental-page">${head}<section class="rental-returns-summary"><article><span>Références suivies</span><strong>${state.consumables.length}</strong></article><article><span>Remplacements à prévoir</span><strong>${due}</strong></article><article><span>Historique de remplacement</span><strong>${state.fleetRecords.length}</strong></article></section>${can('fleet.manage') ? `<form class="panel fleet-inline-form" id="consumable-config-form"><div class="panel-header"><div><div class="panel-title">Configurer un intervalle</div><div class="panel-meta">Renseignez un seuil kilométrique, mensuel, ou les deux.</div></div></div><div class="panel-body fleet-form-grid"><label>Véhicule<select class="form-control" name="vehicleId" required>${vehicleOptions}</select></label><label>Consommable<select class="form-control" name="type" required><option value="OilChange">Huile moteur</option><option value="OilFilter">Filtre à huile</option><option value="AirFilter">Filtre à air</option><option value="FuelFilter">Filtre à carburant</option><option value="CabinFilter">Filtre habitacle</option><option value="FrontBrakes">Freins avant</option><option value="RearBrakes">Freins arrière</option><option value="FrontTires">Pneus avant</option><option value="RearTires">Pneus arrière</option><option value="Battery">Batterie</option><option value="Coolant">Liquide de refroidissement</option></select></label><label>Intervalle (km)<input class="form-control" name="intervalKm" type="number" min="0" value="10000"/></label><label>Intervalle (mois)<input class="form-control" name="intervalMonths" type="number" min="0" value="12"/></label><button class="btn btn-primary" type="submit">${icons.check}Enregistrer l’intervalle</button></div></form>` : ''}<section class="panel table-panel rental-table-panel"><div class="panel-header"><div><div class="panel-title">État des consommables</div><div class="panel-meta">Les prochaines échéances utilisent le dernier remplacement enregistré.</div></div></div><div class="table-wrap"><table><thead><tr><th>Consommable</th><th>Intervalle km</th><th>Intervalle temps</th><th>Dernier remplacement</th><th>Prochaine échéance</th><th>État</th><th>Actions</th></tr></thead><tbody>${configRows || '<tr><td colspan="7" class="rental-empty">Aucun intervalle configuré. Ajoutez une ligne pour commencer le suivi.</td></tr>'}</tbody></table></div></section><section class="panel table-panel rental-table-panel"><div class="panel-header"><div><div class="panel-title">Remplacements enregistrés</div><div class="panel-meta">Chaque opération complétée alimente le suivi d’usure.</div></div></div>${fleetRecordTable(state.fleetRecords,'Aucun remplacement enregistré.')}</section></div>${rentalModalView()}</main>`;
  }
  if (page === 'fuel') {
    const liters = state.fuelEntries.reduce((sum, entry) => sum + Number(entry.liters || 0), 0);
    const cost = state.fuelEntries.reduce((sum, entry) => sum + Number(entry.cost || 0), 0);
    const consumption = state.fuelEntries.filter(entry => entry.consumptionLitersPer100Km != null);
    const average = consumption.length ? (consumption.reduce((sum, entry) => sum + Number(entry.consumptionLitersPer100Km), 0) / consumption.length).toFixed(1) : '—';
    const rows = state.fuelEntries.map(entry => `<tr><td>${escapeHtml(entry.occurredOn)}</td><td><strong>${escapeHtml(entry.registration)}</strong><small class="cell-sub">${escapeHtml(entry.vehicleName)}</small></td><td>${Number(entry.odometer).toLocaleString('fr-FR')} km</td><td>${Number(entry.liters).toLocaleString('fr-FR')} L${entry.isFullTank ? '<small class="cell-sub">Plein complet</small>' : ''}</td><td>${entry.consumptionLitersPer100Km == null ? '—' : `${entry.consumptionLitersPer100Km} L/100 km`}</td><td>${money(entry.cost)}</td><td>${escapeHtml(entry.station || '—')}</td><td>${can('fleet.manage') ? `<div class="row-actions"><button class="icon-button" data-fuel-edit="${entry.id}" aria-label="Modifier le plein">${icons.edit}</button><button class="icon-button" data-fuel-delete="${entry.id}" aria-label="Supprimer le plein">${icons.close}</button></div>` : '—'}</td></tr>`).join('');
    const vehicleOptions = state.vehicles.map(vehicle => `<option value="${vehicle.id}">${escapeHtml(vehicle.registration)} · ${escapeHtml(vehicle.make)} ${escapeHtml(vehicle.model)}</option>`).join('');
    const mileageRows = state.mileageRecords.map(record => `<tr><td>${escapeHtml(record.occurredOn)}</td><td><strong>${escapeHtml(record.registration)}</strong><small class="cell-sub">${escapeHtml(record.vehicleName)}</small></td><td>${Number(record.mileage).toLocaleString('fr-FR')} km</td><td>${escapeHtml(record.notes || record.title)}</td><td>${can('fleet.manage') ? `<button class="icon-button" data-rental-delete="record:${record.id}" aria-label="Supprimer le relevé">${icons.close}</button>` : '—'}</td></tr>`).join('');
    return `<main class="main-content"><div class="page-wrap rental-page">${head}<section class="stats-grid report-metrics">${rentalStat('local_gas_station','Volume enregistré',`${liters.toLocaleString('fr-FR')} L`,'tous véhicules')}${rentalStat('payments','Coût du carburant',money(cost),'tous pleins enregistrés')}${rentalStat('speed','Consommation moyenne',average === '—' ? average : `${average} L/100 km`,'calculée entre pleins complets')}</section>${can('fleet.manage') ? `<form class="panel fleet-inline-form" id="fuel-entry-form"><input type="hidden" name="entryId" value=""/><div class="panel-header"><div><div class="panel-title">Enregistrer un plein</div><div class="panel-meta">Le kilométrage du plein met aussi à jour l’odomètre du véhicule.</div></div></div><div class="panel-body fleet-form-grid"><label>Véhicule<select class="form-control" name="vehicleId" required>${vehicleOptions}</select></label><label>Date<input class="form-control" name="occurredOn" type="date" value="${new Date().toISOString().slice(0,10)}" required/></label><label>Odomètre (km)<input class="form-control" name="odometer" type="number" min="0" required/></label><label>Litres<input class="form-control" name="liters" type="number" min="0.01" step="0.01" required/></label><label>Coût (DZD)<input class="form-control" name="cost" type="number" min="0" step="0.01" required/></label><label>Station<input class="form-control" name="station" maxlength="120"/></label><label class="fleet-check-field"><input name="isFullTank" type="checkbox"/> Plein complet</label><button class="btn btn-primary" type="submit">${icons.plus}Enregistrer le plein</button></div></form>` : ''}<section class="panel table-panel rental-table-panel"><div class="panel-header"><div><div class="panel-title">Historique du carburant</div><div class="panel-meta">La consommation est calculée uniquement entre deux pleins complets.</div></div><span class="rental-result-count">${state.fuelEntries.length} plein(s)</span></div><div class="table-wrap"><table><thead><tr><th>Date</th><th>Véhicule</th><th>Odomètre</th><th>Volume</th><th>Consommation</th><th>Coût</th><th>Station</th><th></th></tr></thead><tbody>${rows || '<tr><td colspan="8" class="rental-empty">Aucun plein enregistré.</td></tr>'}</tbody></table></div></section>${can('fleet.manage') ? `<form class="panel fleet-inline-form" id="mileage-entry-form"><div class="panel-header"><div><div class="panel-title">Relevé manuel du kilométrage</div><div class="panel-meta">Un relevé plus récent met à jour automatiquement l’odomètre central.</div></div></div><div class="panel-body fleet-form-grid"><label>Véhicule<select class="form-control" name="vehicleId" required>${vehicleOptions}</select></label><label>Date<input class="form-control" name="occurredOn" type="date" value="${new Date().toISOString().slice(0,10)}" required/></label><label>Odomètre (km)<input class="form-control" name="mileage" type="number" min="0" required/></label><label>Note<input class="form-control" name="title" value="Relevé manuel" maxlength="120" required/></label><button class="btn btn-primary" type="submit">${icons.check}Enregistrer le relevé</button></div></form>` : ''}<section class="panel table-panel rental-table-panel"><div class="panel-header"><div><div class="panel-title">Historique du kilométrage</div><div class="panel-meta">Relevés manuels et odomètre synchronisé.</div></div></div><div class="table-wrap"><table><thead><tr><th>Date</th><th>Véhicule</th><th>Odomètre</th><th>Note</th><th></th></tr></thead><tbody>${mileageRows || '<tr><td colspan="5" class="rental-empty">Aucun relevé manuel.</td></tr>'}</tbody></table></div></section></div></main>`;
  }
  const logs = state.auditLogs.map(log => `<tr><td>${new Intl.DateTimeFormat('fr-DZ',{dateStyle:'medium',timeStyle:'short'}).format(new Date(log.occurredAt))}</td><td>${escapeHtml(log.userName)}</td><td>${escapeHtml(log.action)}</td><td>${escapeHtml(log.entityType)}</td><td>${escapeHtml(log.entityId)}</td><td><details><summary>Voir</summary><pre>${escapeHtml([log.beforeJson,log.afterJson].filter(Boolean).join('\n→\n'))}</pre></details></td></tr>`).join('');
  return `<main class="main-content"><div class="page-wrap rental-page">${head}<section class="panel table-panel rental-table-panel"><div class="panel-header"><div><div class="panel-title">Activité récente</div><div class="panel-meta">Les 500 dernières opérations liées au parc automobile.</div></div><span class="rental-result-count">${state.auditLogs.length} action(s)</span></div><div class="table-wrap"><table><thead><tr><th>Date</th><th>Utilisateur</th><th>Action</th><th>Élément</th><th>Identifiant</th><th>Détails</th></tr></thead><tbody>${logs || '<tr><td colspan="6" class="rental-empty">Aucune modification enregistrée.</td></tr>'}</tbody></table></div></section></div></main>`;
}
function rentalPage() {
  const key = state.page;
  const titles = { vehicles:['Véhicules','Gérez les caractéristiques, tarifs et disponibilité du parc.'], clients:['Clients','Conservez les coordonnées et les informations de permis.'], contracts:['Contrats de location','Préparez les départs, suivez les paiements et enregistrez les retours.'], fleet:['Suivi de flotte','Historique des kilomètres, entretien, assurances et contrôles.'], reports:['Rapports et alertes','Suivez les échéances administratives et les opérations à traiter.'] };
  if (key === 'reports') return rentalAlertsPage(titles.reports);
  const [title,desc] = titles[key];
  const rows = key === 'vehicles' ? state.vehicles.map(v => `<tr><td><strong>${escapeHtml(v.registration)}</strong><small class="cell-sub">${escapeHtml(v.make)} ${escapeHtml(v.model)} · ${v.year}</small></td><td>${escapeHtml(v.category)}</td><td>${v.mileage.toLocaleString('fr-FR')} km</td><td>${new Intl.NumberFormat('fr-DZ',{style:'currency',currency:'DZD',maximumFractionDigits:0}).format(v.dailyRate)} / jour</td><td><span class="rental-status ${v.status}">${rentalStatusLabel(v.status)}</span></td><td>${rentalRowActions(v.id,'vehicle')}</td></tr>`).join('')
    : key === 'clients' ? state.clients.map(c => `<tr><td><strong>${escapeHtml(c.name)}</strong><small class="cell-sub">${escapeHtml(c.email || c.phone)}</small></td><td>${escapeHtml(c.phone)}</td><td>${escapeHtml(c.driverLicenseNumber || '—')}</td><td>${escapeHtml(c.driverLicenseExpiresOn || '—')}</td><td>${c.rentalCount}</td><td>${rentalRowActions(c.id,'client')}</td></tr>`).join('')
    : key === 'contracts' ? state.contracts.map(c => `<tr><td><strong>${escapeHtml(c.number)}</strong><small class="cell-sub">${escapeHtml(c.startDate)} → ${escapeHtml(c.endDate)}</small></td><td>${escapeHtml(c.clientName)}</td><td>${escapeHtml(c.vehicleName)} · ${escapeHtml(c.registration)}</td><td>${new Intl.NumberFormat('fr-DZ',{style:'currency',currency:'DZD',maximumFractionDigits:0}).format(c.balance)}</td><td><span class="rental-status ${c.status}">${rentalStatusLabel(c.status)}</span></td><td>${c.status === 'active' && can('contracts.return') ? `<button class="btn btn-secondary btn-compact" data-return-contract="${c.id}">Enregistrer le retour</button>` : rentalRowActions(c.id,'contract')}</td></tr>`).join('')
    : state.fleetRecords.map(r => `<tr><td><strong>${escapeHtml(r.title)}</strong><small class="cell-sub">${escapeHtml(r.kind)} · ${escapeHtml(r.occurredOn)}</small></td><td>${escapeHtml(r.vehicleName)} · ${escapeHtml(r.registration)}</td><td>${escapeHtml(r.dueOn || '—')}</td><td>${r.mileage == null ? '—' : `${r.mileage.toLocaleString('fr-FR')} km`}</td><td>${r.amount == null ? '—' : new Intl.NumberFormat('fr-DZ',{style:'currency',currency:'DZD',maximumFractionDigits:0}).format(r.amount)}</td><td>${rentalRowActions(r.id,'record')}</td></tr>`).join('');
  const headers = key === 'vehicles' ? ['Véhicule','Catégorie','Kilométrage','Tarif','Disponibilité',''] : key === 'clients' ? ['Client','Téléphone','Permis','Expire le','Locations',''] : key === 'contracts' ? ['Contrat','Client','Véhicule','Solde','État',''] : ['Opération','Véhicule','Prochaine échéance','Kilométrage','Coût',''];
  const dataPresent = rows.length > 0;
  const vehicleCards = key === 'vehicles' ? state.vehicles.map(v => { const photo = v.thumbnailData || v.ThumbnailData || v.imageData || v.ImageData; return `<article class="vehicle-card"><div class="vehicle-card-media">${photo ? `<img src="${escapeHtml(photo)}" alt="${escapeHtml(`${v.make} ${v.model}`)} · ${escapeHtml(v.registration)}" loading="lazy"/>` : `<div class="vehicle-card-placeholder"><mat-icon class="material-icons" aria-hidden="true">directions_car</mat-icon><span>Photo à ajouter</span></div>`}<span class="rental-status ${escapeHtml(v.status)}">${rentalStatusLabel(v.status)}</span></div><div class="vehicle-card-body"><div class="vehicle-card-heading"><div><h2>${escapeHtml(v.make)} ${escapeHtml(v.model)}</h2><span>${escapeHtml(v.registration)} · ${v.year}</span></div>${rentalRowActions(v.id,'vehicle')}</div><div class="vehicle-card-specs"><span>${escapeHtml(v.category)}</span><span>${escapeHtml(v.fuel)}</span><span>${v.mileage.toLocaleString('fr-FR')} km</span></div><div class="vehicle-card-footer"><span>Tarif journalier</span><strong>${new Intl.NumberFormat('fr-DZ',{style:'currency',currency:'DZD',maximumFractionDigits:0}).format(v.dailyRate)}</strong></div></div></article>`; }).join('') : '';
  const search = key !== 'fleet' ? `<div class="search-input">${icons.search}<input id="rental-search" type="search" value="${escapeHtml(state.rentalQuery)}" placeholder="${key === 'vehicles' ? 'Immatriculation, marque ou modèle' : key === 'clients' ? 'Nom, téléphone ou permis' : key === 'contracts' ? 'N° contrat, client ou immatriculation' : 'Rechercher'}" aria-label="Rechercher"/></div>` : `<select class="filter-select" id="fleet-kind"><option value="all">Tous les types</option>${['maintenance','consumable','insurance','inspection','mileage'].map(k=>`<option value="${k}" ${state.rentalKind===k?'selected':''}>${({maintenance:'Entretien',consumable:'Consommable',insurance:'Assurance',inspection:'Contrôle technique',mileage:'Kilométrage'})[k]}</option>`).join('')}</select>`;
  const filter = key === 'vehicles' || key === 'contracts' ? `<select class="filter-select" id="rental-status"><option value="all">Tous les états</option>${(key==='vehicles'?['available','rented','maintenance','inactive']:['draft','active','completed','cancelled']).map(s=>`<option value="${s}" ${state.rentalStatus===s?'selected':''}>${rentalStatusLabel(s)}</option>`).join('')}</select>` : '';
  const createPermission = { vehicles:'vehicles.create', clients:'clients.create', contracts:'contracts.create', fleet:'fleet.manage' }[key];
  const createLabel = { vehicles:'Ajouter un véhicule', clients:'Ajouter un client', contracts:'Nouveau contrat', fleet:'Nouvelle opération' }[key];
  return `<main class="main-content"><div class="page-wrap rental-page"><div class="breadcrumbs">${icons.home}<span>Parc Auto</span>${icons.chevron}<span class="current">${escapeHtml(title)}</span></div>
    <div class="page-head"><div><h1>${escapeHtml(title)}</h1><p class="page-subtitle">${escapeHtml(desc)}</p></div><div class="head-actions">${key==='vehicles'||key==='clients'||key==='contracts'?`<button class="btn btn-secondary" data-rental-export>${icons.download}Exporter CSV</button>`:''}${can(createPermission)?`<button class="btn btn-primary" data-rental-create="${key}">${icons.plus}${createLabel}</button>`:''}</div></div>
    <section class="panel table-panel rental-table-panel"><div class="table-toolbar"><div class="table-tools">${search}${filter}</div>${key==='vehicles'?`<div class="vehicle-view-toggle" role="group" aria-label="Affichage des véhicules"><button type="button" class="btn btn-secondary btn-compact" data-vehicle-view="table" aria-pressed="${state.vehicleView==='table'}">Liste</button><button type="button" class="btn btn-secondary btn-compact" data-vehicle-view="grid" aria-pressed="${state.vehicleView==='grid'}">${icons.grid}Cartes</button></div>`:''}<span class="rental-result-count">${state.rentalLoading?'Chargement…':`${key==='vehicles'?state.vehicles.length:key==='clients'?state.clients.length:key==='contracts'?state.contracts.length:state.fleetRecords.length} résultat(s)`}</span></div>
      ${key==='vehicles'?`<div class="vehicle-card-grid" ${state.vehicleView==='grid'?'':'hidden'}>${state.rentalLoading?'<div class="vehicle-grid-empty">Chargement des véhicules…</div>':!dataPresent?`<div class="vehicle-grid-empty"><mat-icon class="material-icons" aria-hidden="true">directions_car</mat-icon><strong>Aucun véhicule pour le moment</strong><span>Ajoutez une fiche pour commencer à suivre votre parc.</span></div>`:vehicleCards}</div>`:''}<div class="table-wrap" ${key==='vehicles'&&state.vehicleView==='grid'?'hidden':''}><table><thead><tr>${headers.map(h=>`<th>${h}</th>`).join('')}</tr></thead><tbody>${state.rentalLoading?`<tr><td colspan="${headers.length}" class="rental-empty">Chargement des données…</td></tr>`:!dataPresent?`<tr><td colspan="${headers.length}" class="rental-empty"><mat-icon class="material-icons" aria-hidden="true">${key==='vehicles'?'directions_car':key==='clients'?'group':key==='contracts'?'description':'build_circle'}</mat-icon><strong>${key==='vehicles'?'Aucun véhicule pour le moment':key==='clients'?'Aucun client enregistré':key==='contracts'?'Aucun contrat trouvé':'Aucune opération enregistrée'}</strong><span>Ajoutez une fiche pour commencer à suivre votre activité.</span></td></tr>`:rows}</tbody></table></div></section>
    ${state.rentalModal? rentalModalView():''}${state.returnContractId ? rentalReturnDialog() : ''}</div></main>`;
}
function rentalRowActions(id,kind) { const edit = {vehicle:'vehicles.edit',client:'clients.edit',contract:'contracts.edit',record:'fleet.manage'}[kind], remove = {vehicle:'vehicles.delete',client:'clients.delete',contract:'contracts.delete',record:'fleet.manage'}[kind]; const contract = kind === 'contract' ? state.contracts.find(item => item.id === id) : null; return `<div class="row-actions">${can(edit)?`<button class="icon-button" data-rental-edit="${kind}:${id}" aria-label="Modifier">${icons.edit}</button>`:''}${contract?.status === 'draft' && can('contracts.edit') ? `<button class="btn btn-ghost" data-contract-cancel="${id}">Annuler</button>` : ''}${can(remove)?`<button class="icon-button" data-rental-delete="${kind}:${id}" aria-label="Supprimer">${icons.close}</button>`:''}</div>`; }

function rentalAlertsPage(titleInfo) {
  const report = state.rentalReport;
  const money = value => new Intl.NumberFormat('fr-DZ', { style: 'currency', currency: 'DZD', maximumFractionDigits: 0 }).format(value || 0);
  const clients = report?.topClients?.map(client => `<tr><td>${escapeHtml(client.clientName)}</td><td>${client.contracts}</td><td>${money(client.paid)}</td><td>${money(client.outstanding)}</td></tr>`).join('') || '';
  const vehicles = report?.vehicleActivity?.map(vehicle => `<tr><td><strong>${escapeHtml(vehicle.registration)}</strong><small class="cell-sub">${escapeHtml(vehicle.vehicleName)}</small></td><td>${vehicle.contracts}</td><td>${money(vehicle.paid)}</td><td>${money(vehicle.outstanding)}</td></tr>`).join('') || '';
  const unpaid = report?.outstandingContracts?.map(contract => `<tr><td><strong>${escapeHtml(contract.number)}</strong></td><td>${escapeHtml(contract.clientName)}</td><td>${escapeHtml(contract.registration)}</td><td>${escapeHtml(contract.endDate)}</td><td>${money(contract.balance)}</td></tr>`).join('') || '';
  const alerts = state.rentalAlerts.map(alert => `<tr><td><span class="rental-priority ${alert.severity}">${alert.severity === 'critical' ? 'À traiter' : 'À venir'}</span></td><td>${escapeHtml(alert.dueOn)}</td><td><strong>${escapeHtml(alert.title)}</strong></td><td>${escapeHtml(alert.vehicle)}</td><td>${escapeHtml(alert.kind)}</td></tr>`).join('');
  const tableBody = (content, colspan, empty, alertTable = false) => state.rentalLoading
    ? `<tr><td colspan="${colspan}" class="rental-empty">Chargement des données…</td></tr>`
    : state.rentalError || (alertTable && state.rentalAlertsError)
      ? `<tr><td colspan="${colspan}" class="rental-empty">Données indisponibles. Réessayez.</td></tr>`
      : content || `<tr><td colspan="${colspan}" class="rental-empty">${empty}</td></tr>`;
  const metricValue = value => report ? value : '—';
  return `<main class="main-content"><div class="page-wrap rental-page rental-report-page"><div class="breadcrumbs">${icons.home}<span>Parc Auto</span>${icons.chevron}<span class="current">${escapeHtml(titleInfo[0])}</span></div>
    <div class="page-head"><div><h1>${escapeHtml(titleInfo[0])}</h1><p class="page-subtitle">${escapeHtml(titleInfo[1])}</p></div><div class="head-actions"><button class="btn btn-secondary" data-rental-export-alerts>${icons.download}Exporter les alertes</button><button class="btn btn-secondary" data-cost-export>${icons.download}Exporter les coûts</button></div></div>
    <section class="rental-stats" aria-label="Synthèse des locations">${rentalStat('payments','Paiements du mois',metricValue(report ? money(report.paymentsThisMonth) : ''),'encaissé sur les contrats')}${rentalStat('request_quote','Soldes à recevoir',metricValue(report ? money(report.outstanding) : ''),'sur les contrats ouverts')}${rentalStat('task_alt','Contrats terminés',metricValue(report?.completedContracts),'retours enregistrés')}${rentalStat('schedule','Contrats avec solde',metricValue(report?.unpaidContracts),'à suivre')}</section>
    ${state.rentalError ? `<div class="rental-state error" role="alert"><span>Impossible de charger les rapports.</span><button class="btn btn-secondary" data-retry-rental>Réessayer</button></div>` : ''}
    <section class="panel table-panel rental-table-panel rental-report-alerts"><div class="panel-header"><div><div class="panel-title">Alertes de flotte</div><div class="panel-meta">Permis, assurances, entretiens, consommables et contrôles selon les seuils configurés.</div></div><span class="rental-result-count">${state.rentalLoading ? 'Chargement…' : `${state.rentalAlerts.length} alerte(s)`}</span></div><div class="table-wrap"><table><thead><tr><th>Priorité</th><th>Échéance</th><th>Élément</th><th>Véhicule ou client</th><th>Type</th></tr></thead><tbody>${tableBody(alerts, 5, 'Aucune échéance selon les seuils configurés.', true)}</tbody></table></div></section>
    <section class="panel table-panel rental-table-panel rental-report-outstanding"><div class="panel-header"><div><div class="panel-title">Contrats à solder</div><div class="panel-meta">Le solde tient compte du tarif journalier, de la durée et des frais enregistrés.</div></div></div><div class="table-wrap"><table><thead><tr><th>Contrat</th><th>Client</th><th>Véhicule</th><th>Échéance</th><th>Solde</th></tr></thead><tbody>${tableBody(unpaid, 5, 'Aucun solde à recevoir.')}</tbody></table></div></section>
    <section class="rental-dashboard-grid rental-report-grid"><article class="panel rental-data-panel"><div class="panel-header"><div><div class="panel-title">Activité par client</div><div class="panel-meta">Contrats et montants enregistrés</div></div></div><div class="table-wrap"><table><thead><tr><th>Client</th><th>Contrats</th><th>Payé</th><th>Solde</th></tr></thead><tbody>${tableBody(clients, 4, 'Aucune location enregistrée.')}</tbody></table></div></article>
      <article class="panel rental-data-panel"><div class="panel-header"><div><div class="panel-title">Activité des véhicules</div><div class="panel-meta">Utilisation et encaissements par immatriculation</div></div></div><div class="table-wrap"><table><thead><tr><th>Véhicule</th><th>Contrats</th><th>Payé</th><th>Solde</th></tr></thead><tbody>${tableBody(vehicles, 4, 'Aucune activité de location.')}</tbody></table></div></article></section>
    <section class="panel table-panel rental-table-panel"><div class="panel-header"><div><div class="panel-title">Coût total et rentabilité par véhicule</div><div class="panel-meta">Coût total de possession = prix d’achat + entretien + consommables + assurance + carburant. L’utilisation couvre les 365 derniers jours.</div></div><span class="rental-result-count">Coût flotte · ${money(report?.fleetTotalCost)}</span></div><div class="table-wrap"><table><thead><tr><th>Véhicule</th><th>Utilisation</th><th>Achat</th><th>Entretien</th><th>Consommables</th><th>Assurance</th><th>Carburant</th><th>Coût total</th><th>Recettes encaissées</th><th>Net</th></tr></thead><tbody>${tableBody((report?.vehicleCosts || []).map(item => `<tr><td><strong>${escapeHtml(item.registration)}</strong><small class="cell-sub">${escapeHtml(item.vehicleName)}</small></td><td>${item.utilizationRate}%</td><td>${money(item.purchasePrice)}</td><td>${money(item.maintenanceCost)}</td><td>${money(item.consumableCost)}</td><td>${money(item.insuranceCost)}</td><td>${money(item.fuelCost)}</td><td>${money(item.totalCost)}</td><td>${money(item.revenue)}</td><td>${money(item.net)}</td></tr>`).join(''), 10, 'Aucun coût de véhicule enregistré.')}</tbody></table></div></section>
  </div></main>`;
}

function rentalModalView() {
  if (!state.rentalModal) return '';
  const {kind}=state.rentalModal; const item=state.rentalModal.item||{}; const editing=Boolean(item.id); const field=(label,name,type='text',value='',required=false,extra='')=>`<label>${label}<input class="form-control" name="${name}" type="${type}" value="${escapeHtml(String(value??''))}" ${required?'required':''} ${extra}/></label>`;
  if (kind === 'vehicles') return '';
  const select=(label,name,options,value)=>`<label>${label}<select class="form-control" name="${name}">${options.map(([v,l])=>`<option value="${v}" ${v===value?'selected':''}>${l}</option>`).join('')}</select></label>`;
  let content='';
  if(kind==='clients') content=`${field('Nom complet','name','text',item.name,true)}${field('E-mail','email','email',item.email)}${field('Téléphone','phone','tel',item.phone,true)}${field('Adresse','address','text',item.address)}${field('Pièce d’identité','nationalId','text',item.nationalId)}${field('N° de permis','driverLicenseNumber','text',item.driverLicenseNumber)}${field('Expiration du permis','driverLicenseExpiresOn','date',item.driverLicenseExpiresOn)}<label class="rental-field-wide">Notes<textarea class="form-control" name="notes">${escapeHtml(item.notes||'')}</textarea></label>`;
  if(kind==='contracts') content=`${select('Client','clientId',state.clients.map(c=>[String(c.id),c.name]),String(item.clientId||state.clients[0]?.id||''))}${select('Véhicule','vehicleId',state.vehicles.filter(v=>v.status==='available'||v.id===item.vehicleId).map(v=>[String(v.id),`${v.registration} · ${v.make} ${v.model}`]),String(item.vehicleId||state.vehicles.find(v=>v.status==='available')?.id||''))}${field('Début','startDate','date',item.startDate||new Date().toISOString().slice(0,10),true)}${field('Fin prévue','endDate','date',item.endDate||new Date().toISOString().slice(0,10),true)}${field('Kilométrage départ','mileageOut','number',item.mileageOut||0,true,'min="0"')}${field('Tarif journalier (DZD)','dailyRate','number',item.dailyRate??state.vehicles.find(v=>v.id===item.vehicleId)?.dailyRate??0,true,'min="0" step="0.01"')}${field('Frais (DZD)','charges','number',item.charges||0,false,'min="0" step="0.01"')}${field('Caution (DZD)','deposit','number',item.deposit||0,false,'min="0" step="0.01"')}${field('Montant payé (DZD)','amountPaid','number',item.amountPaid||0,false,'min="0" step="0.01"')}${select('Paiement','paymentMethod',[['cash','Espèces'],['card','Carte'],['transfer','Virement'],['cheque','Chèque']],item.paymentMethod||'cash')}${select('État','status',[['draft','Brouillon'],['active','Confirmer la location']],item.status||'draft')}<label class="rental-field-wide">Notes<textarea class="form-control" name="notes">${escapeHtml(item.notes||'')}</textarea></label>`;
  const fleetTitle = item.kind === 'consumable' ? select('Consommable','title',[['OilChange','Huile moteur'],['OilFilter','Filtre à huile'],['AirFilter','Filtre à air'],['FuelFilter','Filtre à carburant'],['CabinFilter','Filtre habitacle'],['FrontBrakes','Freins avant'],['RearBrakes','Freins arrière'],['FrontTires','Pneus avant'],['RearTires','Pneus arrière'],['Battery','Batterie']],item.title||'OilChange') : field('Objet','title','text',item.title,true);
  if(kind==='fleet') content=`${select('Véhicule','vehicleId',state.vehicles.map(v=>[String(v.id),`${v.registration} · ${v.make} ${v.model}`]),String(item.vehicleId||state.vehicles[0]?.id||''))}${select('Type','kind',[['maintenance','Entretien'],['consumable','Consommable'],['insurance','Assurance'],['inspection','Contrôle technique'],['mileage','Kilométrage']],item.kind||'maintenance')}${fleetTitle}${field('Date','occurredOn','date',item.occurredOn||new Date().toISOString().slice(0,10),true)}${field('Prochaine échéance','dueOn','date',item.dueOn)}${field('Kilométrage','mileage','number',item.mileage||'')}${field('Coût (DZD)','amount','number',item.amount||'')}${field('Prestataire','provider','text',item.provider)}${field('Référence / police','reference','text',item.reference)}${select('État','status',[['scheduled','Planifié'],['in-progress','En cours'],['completed','Terminé'],['valid','Valide']],item.status||'scheduled')}<label class="rental-field-wide">Notes<textarea class="form-control" name="notes">${escapeHtml(item.notes||'')}</textarea></label>`;
  const title={vehicles:'Véhicule',clients:'Client',contracts:'Contrat de location',fleet:'Opération de flotte'}[kind];
  return `<div class="employee-dialog-backdrop" id="rental-modal-backdrop"><form class="employee-dialog panel rental-dialog ${kind==='vehicles'?'rental-vehicle-dialog':''}" id="rental-form" data-kind="${kind}" data-id="${item.id||''}"><div class="panel-header rental-dialog-header"><div><div class="panel-title">${editing?'Modifier':'Ajouter'} · ${title.toLowerCase()}</div><div class="panel-meta">${kind==='vehicles'?'Complétez les informations essentielles, puis ajoutez une photo pour reconnaître votre véhicule.':'Les modifications sont enregistrées dans la base de données.'}</div></div><button type="button" class="icon-button" id="close-rental-modal" aria-label="Fermer">${icons.close}</button></div><div class="panel-body rental-form-grid ${kind==='vehicles'?'rental-vehicle-form-grid':''}">${content}</div><div class="employee-dialog-actions rental-dialog-actions"><button type="button" class="btn btn-secondary" id="cancel-rental-modal">Annuler</button><button type="submit" class="btn btn-primary">${icons.check}${editing?'Enregistrer les modifications':'Ajouter le véhicule'}</button></div></form></div>`;
}

function employeeDialog(employee = {}) {
  const editing = Boolean(employee.id);
  return `<div class="employee-dialog-backdrop" id="employee-dialog-backdrop"><form class="employee-dialog panel" id="employee-form" data-id="${employee.id || ''}"><div class="panel-header"><div><div class="panel-title">${editing ? 'Modifier un employé' : 'Ajouter un employé'}</div><div class="panel-meta">Les informations seront enregistrées dans SQLite.</div></div><button type="button" class="icon-button" id="close-employee-dialog" aria-label="Fermer">${icons.close}</button></div><div class="panel-body employee-dialog-fields"><label>Nom complet<input class="form-control" name="name" required maxlength="120" value="${escapeHtml(employee.name || '')}"/></label><label>Poste<input class="form-control" name="title" required maxlength="120" value="${escapeHtml(employee.title || '')}"/></label><label>Département<input class="form-control" name="department" required maxlength="120" value="${escapeHtml(employee.department || '')}"/></label><label>Contrat<input class="form-control" name="contract" required maxlength="60" value="${escapeHtml(employee.contract || 'CDI')}"/></label><label>Statut<select class="form-control" name="status"><option value="active" ${employee.status === 'active' ? 'selected' : ''}>Actif</option><option value="leave" ${employee.status === 'leave' ? 'selected' : ''}>En congé</option><option value="inactive" ${employee.status === 'inactive' ? 'selected' : ''}>Inactif</option></select></label></div><div class="employee-dialog-actions"><button type="button" class="btn btn-secondary" id="cancel-employee-dialog">Annuler</button><button type="submit" class="btn btn-primary">${icons.check}Enregistrer</button></div></form></div>`;
}

function employeePage() {
  const rows = state.employees.map(e => {
    const initials = e.name.split(/\s+/).slice(0, 2).map(part => part[0] || '').join('').toUpperCase();
    const updated = new Intl.DateTimeFormat(state.lang === 'ar' ? 'ar-DZ' : 'fr-FR', { dateStyle: 'medium' }).format(new Date(e.updatedAt));
    return `<tr><td><div class="employee"><div class="employee-avatar">${escapeHtml(initials)}</div><div><div class="employee-name">${escapeHtml(e.name)}</div><div class="employee-role">${escapeHtml(e.title)}</div></div></div></td><td>${escapeHtml(e.department)}</td><td>${escapeHtml(e.contract)}</td><td><span class="status status-${escapeHtml(e.status)}">${statusLabel(e.status)}</span></td><td>${updated}</td><td><div class="row-actions">${can('employees.edit') ? `<button class="icon-button" data-edit-employee="${e.id}" aria-label="Modifier ${escapeHtml(e.name)}" title="Modifier">${icons.edit}</button>` : ''}${can('employees.delete') ? `<button class="icon-button" data-delete-employee="${e.id}" aria-label="Supprimer ${escapeHtml(e.name)}" title="Supprimer">${icons.close}</button>` : ''}</div></td></tr>`;
  }).join('');
  return `<main class="main-content"><div class="page-wrap"><div class="breadcrumbs">${icons.home}<span>${tr('home')}</span>${icons.chevron}<span>${tr('hr')}</span>${icons.chevron}<span class="current">${tr('employees')}</span></div>
    <div class="page-head"><div><div class="page-kicker">${tr('hr')}</div><h1>${tr('employeesTitle')}</h1><p class="page-subtitle">${tr('employeesDesc')}</p></div><div class="head-actions"><button class="btn btn-secondary" id="export-button">${icons.download}${tr('export')}</button>${can('employees.create') ? `<button class="btn btn-primary" id="add-button">${icons.plus}${tr('addEmployee')}</button>` : ''}</div></div>
    <section class="panel table-panel"><div class="table-toolbar"><div class="table-tools"><div class="search-input">${icons.search}<input id="employee-search" type="search" placeholder="${tr('search')}" aria-label="${tr('search')}"/></div><select class="filter-select" id="employee-status-filter" aria-label="${tr('status')}"><option value="all">${tr('allStatuses')}</option><option value="active">${tr('active')}</option><option value="leave">${tr('leave')}</option><option value="inactive">${tr('inactive')}</option></select></div><button class="btn btn-secondary">${icons.settings} Colonnes</button></div><div class="table-wrap"><table><thead><tr><th>${tr('employee')}</th><th>${tr('department')}</th><th>${tr('contract')}</th><th>${tr('status')}</th><th>${tr('lastUpdate')}</th><th>${tr('actions')}</th></tr></thead><tbody id="employee-rows">${rows}</tbody></table></div><div class="pagination"><span>${state.employees.length} employé${state.employees.length === 1 ? '' : 's'}</span></div></section>
    ${state.employeeModal ? employeeDialog(state.employeeModal) : ''}
  </div></main>`;
}

function leavePage() {
  const rows = state.leaveRequests.map(request => {
    const status = { pending: 'À traiter', approved: 'Approuvée', rejected: 'Refusée' }[request.status] || request.status;
    return `<tr><td><strong>${escapeHtml(request.employeeName)}</strong></td><td>${escapeHtml(request.startDate)} – ${escapeHtml(request.endDate)}</td><td>${escapeHtml(request.reason)}</td><td><span class="status status-${request.status === 'approved' ? 'active' : request.status === 'rejected' ? 'inactive' : 'leave'}">${status}</span></td><td>${request.status === 'pending' ? `<div class="row-actions">${can('leaves.approve') ? `<button class="btn btn-secondary leave-decision" data-leave-id="${request.id}" data-decision="approved">Approuver</button>` : ''}${can('leaves.reject') ? `<button class="btn btn-ghost leave-decision" data-leave-id="${request.id}" data-decision="rejected">Refuser</button>` : ''}</div>` : '—'}</td></tr>`;
  }).join('');
  const employeeOptions = state.employees.map(employee => `<option value="${employee.id}">${escapeHtml(employee.name)}</option>`).join('');
  return `<main class="main-content"><div class="page-wrap"><div class="breadcrumbs">${icons.home}<span>${tr('home')}</span>${icons.chevron}<span class="current">${tr('leaveRequests')}</span></div><div class="page-head"><div><h1>${tr('leaveRequests')}</h1><p class="page-subtitle">Suivez et traitez les demandes d’absence.</p></div></div>${can('leaves.create') ? `<form class="panel leave-request-form" id="leave-form"><div class="panel-header"><div><div class="panel-title">Nouvelle demande</div><div class="panel-meta">La demande sera enregistrée dans la base SQLite.</div></div></div><div class="panel-body employee-dialog-fields"><label>Employé<select class="form-control" name="employeeId" required>${employeeOptions}</select></label><label>Motif<input class="form-control" name="reason" maxlength="200" required/></label><label>Date de début<input class="form-control" name="startDate" type="date" required/></label><label>Date de fin<input class="form-control" name="endDate" type="date" required/></label><div class="leave-form-submit"><button class="btn btn-primary" type="submit">${icons.plus}Créer la demande</button></div></div></form>` : ''}<section class="panel table-panel"><div class="table-wrap"><table><thead><tr><th>Employé</th><th>Période</th><th>Motif</th><th>État</th><th>Décision</th></tr></thead><tbody>${rows || '<tr><td colspan="5">Aucune demande de congé.</td></tr>'}</tbody></table></div></section></div></main>`;
}

function reportPage() {
  const report = state.report;
  const metric = (label, value) => `<article class="stat-card"><div class="stat-label">${label}</div><div class="stat-value">${value ?? '—'}</div></article>`;
  const departments = report?.departments?.map(row => `<tr><td>${escapeHtml(row.department)}</td><td>${row.total}</td><td>${row.active}</td></tr>`).join('') || '';
  return `<main class="main-content"><div class="page-wrap"><div class="breadcrumbs">${icons.home}<span>${tr('home')}</span>${icons.chevron}<span class="current">${tr('reports')}</span></div><div class="page-head"><div><h1>${tr('reports')}</h1><p class="page-subtitle">Synthèse actuelle des effectifs et des congés.</p></div><div class="head-actions">${can('reports.export') ? `<button class="btn btn-primary" id="export-report">${icons.download}Exporter CSV</button>` : ''}</div></div><section class="stats-grid report-metrics">${metric('Effectif total', report?.totalEmployees)}${metric('Collaborateurs actifs', report?.activeEmployees)}${metric('Employés en congé', report?.employeesOnLeave)}${metric('Demandes en attente', report?.pendingLeaveRequests)}</section><section class="panel table-panel"><div class="panel-header"><div><div class="panel-title">Effectifs par département</div><div class="panel-meta">${report ? `Généré le ${new Intl.DateTimeFormat('fr-FR', { dateStyle: 'medium', timeStyle: 'short' }).format(new Date(report.generatedAt))}` : 'Chargement du rapport…'}</div></div></div><div class="table-wrap"><table><thead><tr><th>Département</th><th>Total</th><th>Actifs</th></tr></thead><tbody>${departments || '<tr><td colspan="3">Aucune donnée disponible.</td></tr>'}</tbody></table></div></section></div></main>`;
}

function downloadCsv(filename, rows) {
  const quote = value => { let cell = String(value ?? ''); if (/^[=+\-@]/.test(cell)) cell = `'${cell}`; return `"${cell.replaceAll('"', '""')}"`; };
  const csv = `\uFEFF${rows.map(row => row.map(quote).join(';')).join('\r\n')}`;
  const url = URL.createObjectURL(new Blob([csv], { type: 'text/csv;charset=utf-8' }));
  const link = document.createElement('a'); link.href = url; link.download = filename; link.click();
  setTimeout(() => URL.revokeObjectURL(url), 1000);
}

function themeSettingsPage() {
  const isArabic = state.lang === 'ar';
  return `<main class="main-content"><div class="page-wrap"><div class="breadcrumbs">${icons.home}<span>${tr('home')}</span>${icons.chevron}<span class="current">${isArabic ? 'الإعدادات' : 'Paramètres'}</span></div>
    <div class="page-head"><div><h1>${isArabic ? 'ألوان المظهر' : 'Couleurs du thème'}</h1><p class="page-subtitle">${isArabic ? 'غيّر اللون الرئيسي والثانوي لواجهة الإدارة.' : 'Choisissez les couleurs principales de votre espace.'}</p></div></div>
    <section class="theme-settings"><div class="theme-settings-grid">
      <div class="theme-color-field"><label for="primary-color">${isArabic ? 'اللون الرئيسي' : 'Couleur principale'}</label><p>${isArabic ? 'لون شريط الأدوات والإجراءات الرئيسية.' : 'Utilisée pour la barre d’outils et les actions principales.'}</p><input id="primary-color" type="color" value="${state.primaryColor}" aria-label="${isArabic ? 'اللون الرئيسي' : 'Couleur principale'}"/></div>
      <div class="theme-color-field"><label for="secondary-color">${isArabic ? 'اللون الثانوي' : 'Couleur secondaire'}</label><p>${isArabic ? 'لون الإبراز والعناصر secondaires.' : 'Utilisée pour les accents et les indicateurs secondaires.'}</p><input id="secondary-color" type="color" value="${state.secondaryColor}" aria-label="${isArabic ? 'اللون الثانوي' : 'Couleur secondaire'}"/></div>
    </div><div class="theme-preview" aria-live="polite"><div class="theme-preview-toolbar"><strong>Parc Auto</strong><span>${isArabic ? 'لوحة التحكم' : 'Tableau de bord'}</span><span>${isArabic ? 'المستخدم' : 'Profil'}</span></div><div class="theme-preview-body">${isArabic ? 'معاينة اللون الثانوي' : 'Aperçu du'} <strong>${isArabic ? '' : 'couleur secondaire'}</strong></div></div>
    <button type="button" class="btn btn-secondary theme-reset" id="reset-theme">${isArabic ? 'استعادة الألوان الافتراضية' : 'Rétablir les couleurs par défaut'}</button></section>
    <section class="panel fleet-alert-settings"><div class="panel-header"><div><div class="panel-title">Seuils des alertes de flotte</div><div class="panel-meta">Choisissez les délais d’avertissement et le seuil d’inactivité du véhicule.</div></div></div>${can('fleet.manage') ? `<form id="fleet-alert-settings-form" class="panel-body fleet-form-grid"><label>Permis (jours avant)<input class="form-control" name="licenseExpiryDays" value="${escapeHtml(state.alertSettings?.licenseExpiryDays || '30,15,7')}" placeholder="30,15,7" required/></label><label>Assurance (jours avant)<input class="form-control" name="insuranceExpiryDays" value="${escapeHtml(state.alertSettings?.insuranceExpiryDays || '30,15,7')}" placeholder="30,15,7" required/></label><label>Contrôle technique (jours avant)<input class="form-control" name="inspectionExpiryDays" value="${escapeHtml(state.alertSettings?.inspectionExpiryDays || '30,15,7')}" placeholder="30,15,7" required/></label><label>Maintenance (jours avant)<input class="form-control" name="maintenanceNotifyDaysBefore" type="number" min="0" max="365" value="${state.alertSettings?.maintenanceNotifyDaysBefore ?? 30}" required/></label><label>Consommable (km avant)<input class="form-control" name="consumableNotifyKmBefore" type="number" min="0" value="${state.alertSettings?.consumableNotifyKmBefore ?? 500}" required/></label><label>Consommable (jours avant)<input class="form-control" name="consumableNotifyDaysBefore" type="number" min="0" max="365" value="${state.alertSettings?.consumableNotifyDaysBefore ?? 30}" required/></label><label>Inactivité (jours)<input class="form-control" name="inactivityDays" type="number" min="1" max="365" value="${state.alertSettings?.inactivityDays ?? 30}" required/></label><button class="btn btn-primary" type="submit">${icons.check}Enregistrer les seuils</button></form>` : '<div class="panel-body">Vous pouvez consulter les alertes, mais seul un gestionnaire de flotte peut modifier leurs seuils.</div>'}</section>
    ${can('fleet.view') ? `<section class="panel table-panel"><div class="panel-header"><div><div class="panel-title">Journal des actions</div><div class="panel-meta">Consultez les modifications récentes du parc.</div></div><button class="btn btn-secondary" data-page="audit">Ouvrir le journal</button></div></section>` : ''}
  </div></main>`;
}

function roleAccessPage() {
  const selectedRole = state.roles.find(role => String(role.id) === String(state.selectedRoleId)) || state.roles[0];
  if (!selectedRole) return '';
  const roleButtons = state.roles.map(role => `<button type="button" class="role-list-item ${String(role.id) === String(selectedRole.id) ? 'active' : ''}" data-select-role="${escapeHtml(role.id)}"><strong>${escapeHtml(role.name)}</strong><span>${escapeHtml(role.description || 'Aucune description')}</span></button>`).join('');
  const permissionRows = permissionResources.map(resource => `<tr><th scope="row">${resource.label}</th>${Object.keys(permissionLabels).map(action => {
    const supported = resource.actions.includes(action);
    const checked = Boolean(selectedRole.permissions?.[resource.id]?.[action]);
    return `<td><input type="checkbox" class="permission-check" data-resource="${resource.id}" data-action="${action}" aria-label="${escapeHtml(permissionLabels[action])} · ${escapeHtml(resource.label)}" ${checked ? 'checked' : ''} ${supported ? '' : 'disabled'}/></td>`;
  }).join('')}</tr>`).join('');
  return `<main class="main-content"><div class="page-wrap"><div class="breadcrumbs">${icons.home}<span>${tr('home')}</span>${icons.chevron}<span class="current">Rôles et permissions</span></div>
    <div class="page-head"><div><h1>Rôles et permissions</h1><p class="page-subtitle">Définissez les actions autorisées pour chaque rôle.</p></div><div class="head-actions">${can('roles.manage') ? `<button class="btn btn-secondary" id="create-role">${icons.plus}Nouveau rôle</button><button class="btn btn-primary" id="save-roles">${icons.check}Enregistrer</button>` : ''}</div></div>
    <div class="role-access-layout"><aside class="role-list panel"><div class="panel-header"><div class="panel-title">Rôles</div></div><div class="role-list-items">${roleButtons}</div></aside>
      <section class="role-editor"><div class="panel role-details"><div class="panel-body role-details-fields"><label for="role-name">Nom du rôle</label><input id="role-name" class="form-control" value="${escapeHtml(selectedRole.name)}" maxlength="60"/><label for="role-description">Description</label><input id="role-description" class="form-control" value="${escapeHtml(selectedRole.description || '')}" maxlength="140"/></div></div>
        <section class="panel permission-panel"><div class="panel-header"><div><div class="panel-title">Permissions</div><div class="panel-meta">Cochez les actions autorisées pour ce rôle.</div></div></div><div class="table-wrap"><table class="permission-table"><thead><tr><th scope="col">Espace</th>${Object.values(permissionLabels).map(label => `<th scope="col">${label}</th>`).join('')}</tr></thead><tbody>${permissionRows}</tbody></table></div></section>
      </section>
    </div>
  </div></main>`;
}

function usersPage() {
  const rows = state.users.map(user => `<tr><td>${escapeHtml(user.name)}</td><td>${escapeHtml(user.email)}</td><td>${escapeHtml(user.role)}</td><td><span class="status status-${user.isActive ? 'active' : 'inactive'}">${user.isActive ? 'Actif' : 'Inactif'}</span></td></tr>`).join('');
  const roleOptions = state.roles.map(role => `<option value="${role.id}">${escapeHtml(role.name)}</option>`).join('');
  return `<main class="main-content"><div class="page-wrap"><div class="breadcrumbs">${icons.home}<span>${tr('home')}</span>${icons.chevron}<span class="current">Utilisateurs</span></div><div class="page-head"><div><h1>Utilisateurs</h1><p class="page-subtitle">Créez les comptes et attribuez-leur un rôle d’accès.</p></div>${can('users.create') ? `<button class="btn btn-primary" id="create-user">${icons.plus}Nouvel utilisateur</button>` : ''}</div><section class="panel table-panel"><div class="table-wrap"><table><thead><tr><th>Nom</th><th>Adresse e-mail</th><th>Rôle</th><th>État</th></tr></thead><tbody>${rows || '<tr><td colspan="4">Aucun utilisateur trouvé.</td></tr>'}</tbody></table></div></section>${state.userModal ? `<div class="employee-dialog-backdrop" id="user-dialog-backdrop"><form class="employee-dialog panel" id="user-form"><div class="panel-header"><div><div class="panel-title">Nouvel utilisateur</div></div><button type="button" class="icon-button" id="close-user-dialog" aria-label="Fermer">${icons.close}</button></div><div class="panel-body employee-dialog-fields"><label>Nom complet<input class="form-control" name="name" required maxlength="120"/></label><label>Adresse e-mail<input class="form-control" name="email" type="email" required/></label><label>Mot de passe initial<input class="form-control" name="password" type="password" minlength="8" required/></label><label>Rôle<select class="form-control" name="roleId">${roleOptions}</select></label></div><div class="employee-dialog-actions"><button type="button" class="btn btn-secondary" id="cancel-user-dialog">Annuler</button><button type="submit" class="btn btn-primary">${icons.check}Créer le compte</button></div></form></div>` : ''}</div></main>`;
}

function profilePage() {
  const profile = state.profile;
  const avatar = profile.image ? `<img class="profile-photo-preview" src="${escapeHtml(profile.image)}" alt="Photo de profil"/>` : `<span class="profile-photo-fallback">${escapeHtml(profile.name.split(/\s+/).slice(0, 2).map(part => part[0] || '').join('').toUpperCase())}</span>`;
  return `<main class="main-content"><div class="page-wrap"><div class="breadcrumbs">${icons.home}<span>${tr('home')}</span>${icons.chevron}<span class="current">Mon profil</span></div>
    <div class="page-head"><div><h1>Mon profil</h1><p class="page-subtitle">Mettez à jour vos informations personnelles et vos accès.</p></div></div>
    <div class="profile-layout"><section class="panel profile-card"><div class="panel-header"><div><div class="panel-title">Informations personnelles</div><div class="panel-meta">Ces informations sont enregistrées sur cet appareil.</div></div></div>
      <form id="profile-form" class="panel-body profile-form"><div class="profile-photo-row">${avatar}<div><label class="btn btn-secondary profile-photo-button" for="profile-photo">${icons.user}Changer la photo</label><input id="profile-photo" type="file" accept="image/*"/><p class="field-hint">Image JPG, PNG ou WebP (maximum 1 Mo).</p></div></div>
        <label for="profile-name">Nom complet</label><input id="profile-name" class="form-control" value="${escapeHtml(profile.name)}" maxlength="80" required/>
        <label for="profile-email">Adresse e-mail</label><input id="profile-email" class="form-control" type="email" value="${escapeHtml(profile.email)}" required/>
        <label for="profile-phone">Téléphone</label><input id="profile-phone" class="form-control" type="tel" value="${escapeHtml(profile.phone)}" autocomplete="tel"/>
        <div class="profile-form-actions"><button class="btn btn-primary" type="submit">${icons.check}Enregistrer le profil</button></div>
      </form></section>
      <section class="panel profile-card"><div class="panel-header"><div><div class="panel-title">Mot de passe</div><div class="panel-meta">Choisissez un mot de passe d’au moins 8 caractères.</div></div></div>
        <form id="profile-password-form" class="panel-body profile-form"><label for="current-password">Mot de passe actuel</label><input id="current-password" class="form-control" type="password" autocomplete="current-password" required/>
          <label for="new-password">Nouveau mot de passe</label><input id="new-password" class="form-control" type="password" minlength="8" autocomplete="new-password" required/>
          <label for="confirm-password">Confirmer le nouveau mot de passe</label><input id="confirm-password" class="form-control" type="password" minlength="8" autocomplete="new-password" required/>
          <p class="field-hint">Le mot de passe est vérifié et stocké de façon sécurisée.</p><div class="profile-form-actions"><button class="btn btn-primary" type="submit">${icons.lock}Mettre à jour le mot de passe</button></div>
        </form></section></div>
  </div></main>`;
}

function loginScreen() {
  return `<main class="login-screen"><section class="login-brand"><div class="login-brand-content"><div class="login-logo-line">${brandMark()}<span class="wordmark">Parc Auto<small>${state.lang === 'ar' ? 'مساحة عمل إدارية' : 'Gestion de location automobile'}</small></span></div><h1>${tr('brandSubtitle')}</h1><p>${state.lang === 'ar' ? 'منصة مرنة لإدارة الوصول وتنظيم الملفات والتواصل مع فريقك.' : 'Une plateforme flexible pour gérer les accès, organiser vos fichiers et communiquer avec votre équipe.'}</p><div class="capability-list"><div class="capability"><span class="icon-wrap">${icons.users}</span><span>${state.lang === 'ar' ? 'أدر الحسابات والصلاحيات' : 'Gérez les comptes et les permissions'}</span></div><div class="capability"><span class="icon-wrap">${icons.file}</span><span>${state.lang === 'ar' ? 'نظم الملفات وشاركها' : 'Organisez et partagez des fichiers'}</span></div><div class="capability"><span class="icon-wrap">${icons.lock}</span><span>${state.lang === 'ar' ? 'حافظ على أمان مساحة العمل' : 'Protégez votre espace de travail'}</span></div></div></div><div class="login-footer-brand">${tr('version')}</div></section><section class="login-form-side"><div class="login-card">${brandMark()}<h2>${tr('signIn')}</h2><p>${tr('signInDesc')}</p><div class="form-error" id="login-error" role="alert">${icons.error}<span>${tr('invalid')}</span></div><form id="login-form"><div class="form-group"><label for="username">${tr('username')}</label><div class="input-wrap">${icons.user}<input class="form-control" id="username" type="email" placeholder="admin@template-app.local" autocomplete="username" required /></div></div><div class="form-group"><label for="password">${tr('password')}</label><div class="input-wrap">${icons.lock}<input class="form-control" id="password" type="${state.passwordVisible ? 'text' : 'password'}" placeholder="••••••••••" autocomplete="current-password" required /><button class="password-toggle" type="button" id="password-toggle" aria-label="Afficher le mot de passe">${state.passwordVisible ? icons.eyeOff : icons.eye}</button></div></div><div class="remember-row"><label class="checkbox-label"><input type="checkbox" />${tr('remember')}</label><a href="#" class="link" data-toast="${tr('added')}">${tr('forgot')}</a></div><button class="login-submit" type="submit" id="login-submit">${tr('signInButton')}</button></form><div class="login-bottom"><span>${tr('loginFooter')}</span><span>FR / AR</span></div></div></section></main>`;
}

function lockScreen() {
  return `<main class="lock-screen"><section class="lock-card">${brandMark()}<p class="page-kicker">Parc Auto</p><h1>${tr('lockedTitle')}</h1><p>${tr('lockedDesc')}</p><p class="lock-user">${escapeHtml(state.profile.name)}</p><form id="unlock-form"><label for="unlock-password">${tr('password')}</label><input class="form-control" id="unlock-password" type="password" autocomplete="current-password" required autofocus/><div class="form-error ${state.lockError ? 'show' : ''}" role="alert">${icons.error}<span>${escapeHtml(state.lockError)}</span></div><button class="btn btn-primary" type="submit">${icons.lock}${tr('unlock')}</button></form></section></main>`;
}

function bindMaterialToolbar() {
  window.addEventListener('grh-toolbar-action', (event) => {
    const action = event.detail?.action;
    if (action === 'menu') {
      if (window.innerWidth <= 820) state.mobileOpen = !state.mobileOpen;
      else state.sidebarCollapsed = !state.sidebarCollapsed;
      render();
    } else if (action === 'home') {
      navigate(defaultLandingPage());
    } else if (action === 'mail') {
      void openLocalMail();
    } else if (action === 'language') {
      state.lang = state.lang === 'fr' ? 'ar' : 'fr';
      render();
    } else if (action === 'profile') {
      navigate('profile');
    } else if (action === 'lock') {
      lockSession();
    } else if (action === 'logout') {
      stopInactivityTracking(true); window.dispatchEvent(new CustomEvent('grh-logout')); void apiClient.logout().catch(() => {}); apiClient.clearSession(); state.user = null; state.archiveFiles = []; state.archiveLoaded = false; state.page = 'dashboard'; state.locked = false; state.login = true; state.authReady = true; render(); void activeRouter?.navigateByUrl('/login');
    } else if (action === 'messages' || action === 'notifications') {
      if (action === 'messages') void openMessages();
      else showToast(state.lang === 'ar' ? 'سيتم عرض الإشعارات المباشرة هنا.' : 'Les notifications en direct apparaîtront ici.');
    }
  });
  window.addEventListener('templateapp-notification', event => {
    const message = event.detail?.message;
    if (message) showToast(message);
  });
  window.addEventListener('templateapp-direct-message', event => {
    const message = event.detail;
    if (!message) return;
    if (state.messagesOpen && (message.senderId === state.messageContactId || message.recipientId === state.messageContactId)) {
      void reloadMessageThread();
    } else if (!state.messagesOpen && message.senderId !== state.user?.id) {
      showToast(`${state.lang === 'ar' ? 'رسالة جديدة من' : 'Nouveau message de'} ${message.senderName}`);
    }
  });
  window.addEventListener('templateapp-local-mail', event => {
    const mail = event.detail;
    if (state.mailOpen && state.mailMode === 'inbox') void refreshLocalMail();
    else showToast(`${state.lang === 'ar' ? 'بريد جديد من' : 'Nouveau courrier de'} ${mail?.senderName || ''} · ${mail?.subject || ''}`);
  });
  window.addEventListener('templateapp-file-shared', event => {
    const name = event.detail?.name || '';
    showToast(state.lang === 'ar' ? `تمت مشاركة الملف: ${name}` : `Fichier partagé : ${name}`);
  });
  window.addEventListener('templateapp-archive-changed', () => window.dispatchEvent(new CustomEvent('grh-archive-reload')));
  window.addEventListener('templateapp-connection-error', () => showToast(state.lang === 'ar' ? 'الاتصال المباشر غير متاح. تحقق من تشغيل الخادم.' : 'Connexion temps réel indisponible. Vérifiez que le serveur est démarré.'));
}

function bindEvents() {
  document.querySelectorAll('[data-vehicle-panel]').forEach(button => button.addEventListener('click', () => {
    const editor = button.closest('.vehicle-editor');
    editor.dataset.vehicleView = button.dataset.vehiclePanel;
    editor.querySelectorAll('[data-vehicle-panel]').forEach(tab => tab.setAttribute('aria-pressed', String(tab === button)));
  }));
  document.querySelector('#back-to-app')?.remove();
  document.querySelectorAll('[data-vehicle-view]').forEach(button => button.addEventListener('click', () => {
    state.vehicleView = button.dataset.vehicleView;
    localStorage.setItem('template-app-vehicle-view', state.vehicleView);
    render();
  }));
  document.querySelector('#fleet-alert-settings-form')?.addEventListener('submit', async event => {
    event.preventDefault(); const form = event.currentTarget; const value = Object.fromEntries(new FormData(form).entries());
    for (const key of ['maintenanceNotifyDaysBefore','consumableNotifyKmBefore','consumableNotifyDaysBefore','inactivityDays']) value[key] = Number(value[key]);
    try { state.alertSettings = await apiClient.saveFleetAlertSettings(value); showToast('Seuils d’alerte enregistrés.'); }
    catch (error) { showToast(error.message || 'Impossible d’enregistrer les seuils.'); }
  });
  const openRentalModal = async (kind, item = null) => {
    try {
      if (kind === 'contracts' || kind === 'fleet') {
        state.vehicles = await apiClient.vehicles();
        if (kind === 'contracts') state.clients = await apiClient.clients();
      }
      state.rentalModal = { kind, item: item ? { ...item } : null };
      render();
      document.querySelector('#rental-form input, #rental-form select')?.focus();
    } catch (error) { showToast(error.message || 'Impossible de préparer le formulaire.'); }
  };
  document.querySelector('#new-contract-shortcut')?.addEventListener('click', () => { navigate('contracts'); void openRentalModal('contracts'); });
  document.querySelector('[data-create-contract]')?.addEventListener('click', () => { navigate('contracts'); void openRentalModal('contracts'); });
  document.querySelectorAll('[data-rental-create]').forEach(button => button.addEventListener('click', () => void openRentalModal(button.dataset.rentalCreate, button.dataset.kindPreset ? { kind: button.dataset.kindPreset, status: button.dataset.statusPreset } : null)));
  document.querySelectorAll('[data-contract-cancel]').forEach(button => button.addEventListener('click', async () => {
    const id = Number(button.dataset.contractCancel);
    if (!await showConfirmDialog('Annuler ce brouillon de contrat ?', { title: 'Confirmer l’annulation', confirmLabel: 'Annuler le contrat' })) return;
    try { await apiClient.cancelContract(id); await loadRentalPage(); showToast('Contrat annulé. Le véhicule est de nouveau disponible.'); }
    catch (error) { showToast(error.message || 'Impossible d’annuler ce contrat.'); }
  }));
  document.querySelectorAll('[data-consumable-delete]').forEach(button => button.addEventListener('click', async () => {
    const id = Number(button.dataset.consumableDelete);
    if (!await showConfirmDialog('Supprimer cette fréquence de remplacement ?', { title: 'Confirmer la suppression', confirmLabel: 'Supprimer' })) return;
    try { await apiClient.deleteConsumableConfig(id); await loadRentalPage(); showToast('Fréquence supprimée.'); }
    catch (error) { showToast(error.message || 'Impossible de supprimer cette fréquence.'); }
  }));
  document.querySelector('#consumable-config-form')?.addEventListener('submit', async event => {
    event.preventDefault(); const value = Object.fromEntries(new FormData(event.currentTarget).entries()); value.vehicleId = Number(value.vehicleId); value.intervalKm = Number(value.intervalKm || 0); value.intervalMonths = Number(value.intervalMonths || 0);
    try { await apiClient.saveConsumableConfig(value); await loadRentalPage(); showToast('Intervalle enregistré.'); }
    catch (error) { showToast(error.message || 'Impossible d’enregistrer cet intervalle.'); }
  });
  document.querySelector('#fuel-entry-form')?.addEventListener('submit', async event => {
    event.preventDefault(); const form = event.currentTarget; const value = Object.fromEntries(new FormData(form).entries()); value.vehicleId = Number(value.vehicleId); value.odometer = Number(value.odometer); value.liters = Number(value.liters); value.cost = Number(value.cost); value.isFullTank = form.elements.isFullTank.checked; value.notes = '';
    const submit = form.querySelector('[type="submit"]'); submit.disabled = true;
    try { await apiClient.saveFuelEntry(value, value.entryId ? Number(value.entryId) : undefined); await loadRentalPage(); showToast(value.entryId ? 'Plein mis à jour.' : 'Plein enregistré. La consommation sera calculée au prochain plein complet.'); }
    catch (error) { submit.disabled = false; showToast(error.message || 'Impossible d’enregistrer ce plein.'); }
  });
  document.querySelectorAll('[data-fuel-edit]').forEach(button => button.addEventListener('click', () => {
    const entry = state.fuelEntries.find(item => item.id === Number(button.dataset.fuelEdit));
    const form = document.querySelector('#fuel-entry-form');
    if (!entry || !form) return;
    form.elements.entryId.value = entry.id;
    form.elements.vehicleId.value = entry.vehicleId;
    form.elements.occurredOn.value = entry.occurredOn;
    form.elements.odometer.value = entry.odometer;
    form.elements.liters.value = entry.liters;
    form.elements.cost.value = entry.cost;
    form.elements.station.value = entry.station || '';
    form.elements.isFullTank.checked = Boolean(entry.isFullTank);
    form.querySelector('.panel-title').textContent = 'Modifier le plein';
    form.querySelector('[type="submit"]').innerHTML = `${icons.check}Enregistrer les modifications`;
    form.scrollIntoView({ behavior: 'smooth', block: 'center' });
  }));
  document.querySelector('#mileage-entry-form')?.addEventListener('submit', async event => {
    event.preventDefault(); const value = Object.fromEntries(new FormData(event.currentTarget).entries());
    value.vehicleId = Number(value.vehicleId); value.mileage = Number(value.mileage); value.kind = 'mileage'; value.dueOn = null; value.amount = null; value.status = 'completed'; value.provider = ''; value.reference = ''; value.notes = '';
    try { await apiClient.saveFleetRecord(value); await loadRentalPage(); showToast('Kilométrage enregistré.'); }
    catch (error) { showToast(error.message || 'Impossible d’enregistrer ce relevé.'); }
  });
  document.querySelectorAll('[data-fuel-delete]').forEach(button => button.addEventListener('click', async () => {
    if (!await showConfirmDialog('Supprimer cet enregistrement de carburant ?', { title: 'Confirmer la suppression', confirmLabel: 'Supprimer' })) return;
    try { await apiClient.deleteFuelEntry(Number(button.dataset.fuelDelete)); await loadRentalPage(); showToast('Plein supprimé.'); }
    catch (error) { showToast(error.message || 'Impossible de supprimer ce plein.'); }
  }));
  document.querySelector('[data-alert-export]')?.addEventListener('click', () => downloadCsv('alertes-parc.csv', [['Priorité','Échéance','Élément','Véhicule / client','Type'], ...state.rentalAlerts.map(a=>[a.severity,a.dueOn,a.title,a.vehicle,a.kind])]));
  document.querySelectorAll('[data-rental-edit]').forEach(button => button.addEventListener('click', () => {
    const [kind, rawId] = button.dataset.rentalEdit.split(':'); const id = Number(rawId);
    const modalKind = ({ vehicle: 'vehicles', client: 'clients', contract: 'contracts', record: 'fleet' })[kind];
    const collection = kind === 'record' ? state.fleetRecords : state[modalKind];
    const item = (collection || []).find(entry => entry.id === id);
    if (item && modalKind) void openRentalModal(modalKind, item);
  }));
  document.querySelectorAll('[data-rental-delete]').forEach(button => button.addEventListener('click', async () => {
    const [kind, rawId] = button.dataset.rentalDelete.split(':'); const id = Number(rawId);
    const label = ({ vehicle: 'ce véhicule', client: 'ce client', contract: 'ce contrat', record: 'cette opération' })[kind];
    if (!await showConfirmDialog(`Supprimer ${label} ?`, { title: 'Confirmer la suppression', confirmLabel: 'Supprimer' })) return;
    try { if (kind === 'vehicle') await apiClient.deleteVehicle(id); else if (kind === 'client') await apiClient.deleteClient(id); else if (kind === 'contract') await apiClient.deleteContract(id); else await apiClient.deleteFleetRecord(id); await loadRentalPage(); showToast('Suppression effectuée.'); }
    catch (error) { showToast(error.message || 'La suppression a échoué.'); }
  }));
  document.querySelectorAll('[data-return-contract]').forEach(button => button.addEventListener('click', () => {
    if (!can('contracts.return')) { showToast(state.lang === 'ar' ? 'ليس لديك إذن لتسجيل الإرجاع.' : 'Votre rôle ne permet pas d’enregistrer les retours.'); return; }
    state.returnContractId = Number(button.dataset.returnContract);
    render();
    document.querySelector('#rental-return-form input[name="mileageIn"]')?.focus();
  }));
  const closeReturnDialog = () => { state.returnContractId = null; render(); };
  document.querySelector('#close-rental-return')?.addEventListener('click', closeReturnDialog);
  document.querySelector('#cancel-rental-return')?.addEventListener('click', closeReturnDialog);
  document.querySelector('#rental-return-form')?.addEventListener('submit', async event => {
    event.preventDefault();
    const form = event.currentTarget;
    const contract = state.contracts.find(item => item.id === Number(form.dataset.contractId));
    if (!contract || !can('contracts.return')) return;
    const formData = new FormData(form);
    const mileageIn = Number(formData.get('mileageIn'));
    const extraCharges = Number(formData.get('extraCharges'));
    const amountPaid = Number(formData.get('amountPaid'));
    if (!Number.isSafeInteger(mileageIn) || mileageIn < contract.mileageOut || !Number.isFinite(extraCharges) || extraCharges < 0 || !Number.isFinite(amountPaid) || amountPaid < 0) {
      showToast(state.lang === 'ar' ? 'تحقق من العداد والمبالغ المدخلة.' : 'Vérifiez le kilométrage et les montants saisis.');
      return;
    }
    const submit = form.querySelector('[type="submit"]'); submit.disabled = true;
    try {
      await apiClient.returnContract(contract.id, { mileageIn, extraCharges, amountPaid });
      state.returnContractId = null;
      await loadRentalPage();
      showToast(state.lang === 'ar' ? 'تم تسجيل الإرجاع وأصبحت المركبة متاحة.' : 'Retour enregistré. Le véhicule est à nouveau disponible.');
    } catch (error) { submit.disabled = false; showToast(error.message || (state.lang === 'ar' ? 'تعذر تسجيل الإرجاع.' : 'Impossible d’enregistrer le retour.')); }
  });
  const closeRentalModal = () => { state.rentalModal = null; render(); };
  document.querySelector('#close-rental-modal')?.addEventListener('click', closeRentalModal);
  document.querySelector('#cancel-rental-modal')?.addEventListener('click', closeRentalModal);
  // Keep rental forms open until the user chooses an explicit close or cancel action.
  document.querySelector('#rental-form')?.addEventListener('submit', async event => {
    event.preventDefault(); const form = event.currentTarget; const kind = form.dataset.kind; const id = form.dataset.id ? Number(form.dataset.id) : null;
    const value = Object.fromEntries(new FormData(form).entries());
    try {
      if (kind === 'clients') { value.driverLicenseExpiresOn ||= null; await apiClient.saveClient(value,id); }
      else if (kind === 'contracts') { for (const key of ['clientId','vehicleId','mileageOut']) value[key] = Number(value[key] || 0); for (const key of ['dailyRate','charges','deposit','amountPaid']) value[key] = Number(value[key] || 0); await apiClient.saveContract(value,id); }
      else { value.vehicleId = Number(value.vehicleId); value.mileage = value.mileage === '' ? null : Number(value.mileage); value.amount = value.amount === '' ? null : Number(value.amount); value.dueOn ||= null; await apiClient.saveFleetRecord(value,id); }
      state.rentalModal = null; await loadRentalPage(); showToast('Modifications enregistrées.');
    } catch (error) { showToast(error.message || 'Impossible d’enregistrer les modifications.'); }
  });
  document.querySelector('#rental-form select[name="vehicleId"]')?.addEventListener('change', event => {
    if (state.rentalModal?.kind !== 'contracts') return;
    const vehicle = state.vehicles.find(item => item.id === Number(event.target.value));
    const rateInput = document.querySelector('#rental-form input[name="dailyRate"]');
    if (vehicle && rateInput) rateInput.value = String(vehicle.dailyRate);
  });
  let rentalSearchTimer;
  document.querySelector('#rental-search')?.addEventListener('input', event => { state.rentalQuery = event.target.value; clearTimeout(rentalSearchTimer); rentalSearchTimer = setTimeout(() => void loadRentalPage(), 240); });
  document.querySelector('#rental-status')?.addEventListener('change', event => { state.rentalStatus = event.target.value; void loadRentalPage(); });
  document.querySelector('#fleet-kind')?.addEventListener('change', event => { state.rentalKind = event.target.value; void loadRentalPage(); });
  document.querySelectorAll('[data-retry-rental]').forEach(button => button.addEventListener('click', () => void loadRentalPage()));
  document.querySelector('[data-rental-export]')?.addEventListener('click', () => {
    if (state.page === 'vehicles') downloadCsv('vehicules.csv', [['Immatriculation','Marque','Modèle','Année','Catégorie','Kilométrage','Tarif journalier','État'], ...state.vehicles.map(v=>[v.registration,v.make,v.model,v.year,v.category,v.mileage,v.dailyRate,v.status])]);
    if (state.page === 'clients') downloadCsv('clients.csv', [['Nom','E-mail','Téléphone','Permis','Expiration','Locations'], ...state.clients.map(c=>[c.name,c.email,c.phone,c.driverLicenseNumber,c.driverLicenseExpiresOn,c.rentalCount])]);
    if (state.page === 'contracts') downloadCsv('contrats.csv', [['N°','Client','Véhicule','Début','Fin','Tarif jour','Solde','État'], ...state.contracts.map(c=>[c.number,c.clientName,c.registration,c.startDate,c.endDate,c.dailyRate,c.balance,c.status])]);
  });
  document.querySelector('[data-rental-export-alerts]')?.addEventListener('click', () => downloadCsv('alertes-parc.csv', [['Priorité','Échéance','Élément','Véhicule / client','Type'], ...state.rentalAlerts.map(a=>[a.severity,a.dueOn,a.title,a.vehicle,a.kind])]));
  document.querySelector('[data-cost-export]')?.addEventListener('click', () => {
    const costs = state.rentalReport?.vehicleCosts || [];
    downloadCsv('cout-total-flotte.csv', [['Immatriculation','Véhicule','Utilisation %','Prix achat','Maintenance','Consommables','Assurance','Carburant','Coût total','Recettes encaissées','Net'], ...costs.map(item=>[item.registration,item.vehicleName,item.utilizationRate,item.purchasePrice,item.maintenanceCost,item.consumableCost,item.insuranceCost,item.fuelCost,item.totalCost,item.revenue,item.net])]);
  });
  const closeMail = () => { state.mailOpen = false; state.mailComposing = false; state.mailAttachment = null; render(); };
  document.querySelector('[data-mail-close]')?.addEventListener('click', closeMail);
  document.querySelector('[data-mail-backdrop]')?.addEventListener('click', event => { if (event.target.matches('[data-mail-backdrop]')) closeMail(); });
  document.querySelectorAll('[data-mail-mode]').forEach(button => button.addEventListener('click', () => {
    state.mailMode = button.dataset.mailMode;
    state.mailComposing = false;
    state.mailSelectedId = null;
    void refreshLocalMail();
  }));
  document.querySelector('[data-mail-compose]')?.addEventListener('click', () => {
    state.mailComposing = true;
    state.mailRecipientId = '';
    state.mailRecipientQuery = '';
    state.mailContacts = [];
    state.mailSubject = '';
    state.mailBody = '';
    state.mailAttachment = null;
    render();
    document.querySelector('#mail-recipient')?.focus();
  });
  document.querySelectorAll('[data-local-mail-id]').forEach(button => button.addEventListener('click', async () => {
    const email = state.mailItems.find(item => item.id === Number(button.dataset.localMailId));
    if (!email) return;
    state.mailComposing = false;
    state.mailSelectedId = email.id;
    if (state.mailMode === 'inbox' && !email.isRead) {
      email.isRead = true;
      try { await apiClient.markLocalMailRead(email.id); }
      catch (error) { showToast(error.message || 'Impossible de marquer le courrier comme lu.'); }
    }
    render();
  }));
  document.querySelector('[data-mail-attachment]')?.addEventListener('click', () => downloadLocalMailAttachment(Number(document.querySelector('[data-mail-attachment]').dataset.mailAttachment)));
  document.querySelector('#mail-recipient')?.addEventListener('input', event => searchLocalMailRecipients(event.target.value));
  document.querySelector('#mail-subject')?.addEventListener('input', event => { state.mailSubject = event.target.value; });
  document.querySelector('#mail-body')?.addEventListener('input', event => { state.mailBody = event.target.value; });
  document.querySelector('#mail-attachment-input')?.addEventListener('change', event => {
    const file = event.target.files?.[0] || null;
    if (file?.size > 10 * 1024 * 1024) { showToast(localMailLabels().fileLimit); return; }
    state.mailRecipientQuery = document.querySelector('#mail-recipient')?.value || '';
    state.mailSubject = document.querySelector('#mail-subject')?.value || '';
    state.mailBody = document.querySelector('#mail-body')?.value || '';
    state.mailAttachment = file;
    render();
  });
  document.querySelector('[data-mail-remove-file]')?.addEventListener('click', () => {
    state.mailRecipientQuery = document.querySelector('#mail-recipient')?.value || '';
    state.mailSubject = document.querySelector('#mail-subject')?.value || '';
    state.mailBody = document.querySelector('#mail-body')?.value || '';
    state.mailAttachment = null;
    render();
  });
  document.querySelector('#local-mail-form')?.addEventListener('submit', async event => {
    event.preventDefault();
    if (state.mailSending) return;
    if (!state.mailRecipientId) {
      showToast(localMailLabels().chooseMatch);
      document.querySelector('#mail-recipient')?.focus();
      return;
    }
    state.mailRecipientQuery = document.querySelector('#mail-recipient')?.value || '';
    state.mailSubject = document.querySelector('#mail-subject')?.value || '';
    state.mailBody = document.querySelector('#mail-body')?.value || '';
    const file = state.mailAttachment;
    const button = event.currentTarget.querySelector('[type="submit"]');
    state.mailSending = true;
    button.disabled = true;
    button.querySelector('span:last-child').textContent = state.lang === 'ar' ? 'جارٍ الإرسال…' : 'Envoi…';
    try {
      let attachmentContentBase64 = null;
      if (file) {
        const bytes = new Uint8Array(await file.arrayBuffer());
        let binary = '';
        for (let offset = 0; offset < bytes.length; offset += 0x8000) binary += String.fromCharCode(...bytes.subarray(offset, offset + 0x8000));
        attachmentContentBase64 = btoa(binary);
      }
      const sent = await apiClient.sendLocalMail({ recipientId: Number(state.mailRecipientId), subject: state.mailSubject, body: state.mailBody, attachmentName: file?.name || null, attachmentContentType: file?.type || null, attachmentContentBase64 });
      state.mailMode = 'sent';
      state.mailComposing = false;
      state.mailSelectedId = sent.id;
      state.mailAttachment = null;
      state.mailRecipientId = '';
      state.mailRecipientQuery = '';
      state.mailSubject = '';
      state.mailBody = '';
      state.mailSending = false;
      state.mailItems = await apiClient.localMailSent();
      render();
      showToast(localMailLabels().sentNotice);
    } catch (error) {
      state.mailSending = false;
      button.disabled = false;
      button.querySelector('span:last-child').textContent = localMailLabels().send;
      showToast(error.message || 'Impossible d’envoyer le courrier.');
    }
  });
  const closeMessages = () => { state.messagesOpen = false; state.messageAttachment = null; state.messageDraft = ''; render(); };
  document.querySelector('[data-messages-close]')?.addEventListener('click', closeMessages);
  document.querySelector('[data-messages-backdrop]')?.addEventListener('click', event => { if (event.target.matches('[data-messages-backdrop]')) closeMessages(); });
  document.querySelectorAll('[data-message-contact]').forEach(button => button.addEventListener('click', async () => {
    state.messageContactId = Number(button.dataset.messageContact);
    state.messageThread = [];
    state.messageDraft = '';
    state.messageAttachment = null;
    state.messageLoading = true;
    render();
    try { state.messageThread = await apiClient.directMessages(state.messageContactId); }
    catch (error) { showToast(error.message || 'Impossible de charger la conversation.'); }
    finally { state.messageLoading = false; if (state.messagesOpen) render(); }
  }));
  document.querySelector('#message-compose-text')?.addEventListener('input', event => { state.messageDraft = event.target.value; });
  document.querySelector('#message-attachment-input')?.addEventListener('change', event => {
    const file = event.target.files?.[0] || null;
    if (file?.size > 10 * 1024 * 1024) { showToast(messageLabels().fileTooLarge); return; }
    state.messageDraft = document.querySelector('#message-compose-text')?.value || state.messageDraft;
    state.messageAttachment = file;
    render();
    document.querySelector('#message-compose-text')?.focus();
  });
  document.querySelector('[data-message-remove-file]')?.addEventListener('click', () => {
    state.messageDraft = document.querySelector('#message-compose-text')?.value || state.messageDraft;
    state.messageAttachment = null;
    render();
  });
  document.querySelectorAll('[data-message-attachment]').forEach(button => button.addEventListener('click', () => sendMessageAttachment(Number(button.dataset.messageAttachment))));
  document.querySelector('#message-compose-form')?.addEventListener('submit', async event => {
    event.preventDefault();
    if (!state.messageContactId || state.messageSending) return;
    const text = document.querySelector('#message-compose-text')?.value.trim() || '';
    const file = state.messageAttachment;
    if (!text && !file) return;
    const submit = event.currentTarget.querySelector('[type="submit"]');
    state.messageSending = true;
    submit.disabled = true;
    submit.querySelector('span:last-child').textContent = state.lang === 'ar' ? 'جارٍ الإرسال…' : 'Envoi…';
    try {
      let attachmentContentBase64 = null;
      if (file) {
        const bytes = new Uint8Array(await file.arrayBuffer());
        let binary = '';
        for (let offset = 0; offset < bytes.length; offset += 0x8000) binary += String.fromCharCode(...bytes.subarray(offset, offset + 0x8000));
        attachmentContentBase64 = btoa(binary);
      }
      await apiClient.sendDirectMessage({ recipientId: state.messageContactId, text, attachmentName: file?.name || null, attachmentContentType: file?.type || null, attachmentContentBase64 });
      state.messageDraft = '';
      state.messageAttachment = null;
      state.messageThread = await apiClient.directMessages(state.messageContactId);
      state.messageSending = false;
      render();
    } catch (error) {
      state.messageSending = false;
      submit.disabled = false;
      submit.querySelector('span:last-child').textContent = messageLabels().send;
      showToast(error.message || 'Impossible d’envoyer le message.');
    }
  });
  document.querySelector('#nav-search')?.addEventListener('input', e => {
    const query = e.target.value.trim().toLocaleLowerCase();
    document.querySelectorAll('.sidebar-section').forEach(section => {
      const matches = [...section.querySelectorAll('.nav-item, .nav-subitem')].some(item => item.textContent.toLocaleLowerCase().includes(query));
      section.hidden = Boolean(query) && !matches;
    });
  });
  const persistTheme = () => {
    localStorage.setItem('grh-theme', JSON.stringify({ primary: state.primaryColor, secondary: state.secondaryColor }));
    applyThemeColors();
  };
  document.querySelector('#primary-color')?.addEventListener('input', e => { state.primaryColor = e.target.value; persistTheme(); });
  document.querySelector('#secondary-color')?.addEventListener('input', e => { state.secondaryColor = e.target.value; persistTheme(); });
  document.querySelector('#reset-theme')?.addEventListener('click', () => {
    state.primaryColor = '#0D47A1';
    state.secondaryColor = '#0D9488';
    localStorage.removeItem('grh-theme');
    render();
  });
  document.querySelectorAll('[data-select-role]').forEach(button => button.addEventListener('click', () => { state.selectedRoleId = button.dataset.selectRole; render(); }));
  document.querySelector('#create-role')?.addEventListener('click', () => {
    apiClient.createRole({ name: 'Nouveau rôle', description: '' }).then(async role => { await loadRoles(); state.selectedRoleId = role.id; render(); document.querySelector('#role-name')?.focus(); document.querySelector('#role-name')?.select(); }).catch(error => showToast(error.message));
  });
  document.querySelector('#role-name')?.addEventListener('input', event => {
    const role = state.roles.find(item => String(item.id) === String(state.selectedRoleId));
    if (role) role.name = event.target.value;
    const activeItem = document.querySelector(`[data-select-role="${CSS.escape(state.selectedRoleId)}"] strong`);
    if (activeItem) activeItem.textContent = event.target.value || 'Nouveau rôle';
  });
  document.querySelector('#role-description')?.addEventListener('input', event => {
    const role = state.roles.find(item => String(item.id) === String(state.selectedRoleId));
    if (role) role.description = event.target.value;
  });
  document.querySelectorAll('.permission-check:not(:disabled)').forEach(input => input.addEventListener('change', () => {
    const role = state.roles.find(item => String(item.id) === String(state.selectedRoleId));
    if (role) {
      role.permissions[input.dataset.resource] ||= {};
      role.permissions[input.dataset.resource][input.dataset.action] = input.checked;
    }
  }));
  document.querySelector('#save-roles')?.addEventListener('click', async () => {
    const role = state.roles.find(item => String(item.id) === String(state.selectedRoleId));
    if (!role) return;
    const permissions = Object.entries(role.permissions || {}).flatMap(([resource, actions]) => Object.entries(actions).filter(([, enabled]) => enabled).map(([action]) => `${resource}.${action}`));
    try { await apiClient.updateRole(role.id, { name: role.name, description: role.description }); await apiClient.updateRolePermissions(role.id, permissions); showToast('Rôles et permissions enregistrés.'); await loadRoles(); }
    catch (error) { showToast(error.message); }
  });
  document.querySelector('#profile-photo')?.addEventListener('change', event => {
    const file = event.target.files?.[0];
    if (!file) return;
    if (!file.type.startsWith('image/') || file.size > 1024 * 1024) { showToast('Choisissez une image de 1 Mo maximum.'); event.target.value = ''; return; }
    const reader = new FileReader();
    reader.onload = () => { state.profile.image = String(reader.result || ''); render(); };
    reader.readAsDataURL(file);
  });
  document.querySelector('#profile-form')?.addEventListener('submit', async event => {
    event.preventDefault();
    state.profile.name = document.querySelector('#profile-name').value.trim();
    state.profile.email = document.querySelector('#profile-email').value.trim();
    state.profile.phone = document.querySelector('#profile-phone').value.trim();
    try { state.user = await apiClient.updateProfile(state.profile); localStorage.setItem('template-app-profile', JSON.stringify(state.profile)); render(); showToast('Profil enregistré.'); }
    catch (error) { showToast(error.message); }
  });
  document.querySelector('#profile-password-form')?.addEventListener('submit', async event => {
    event.preventDefault();
    const current = document.querySelector('#current-password').value;
    const next = document.querySelector('#new-password').value;
    const confirmation = document.querySelector('#confirm-password').value;
    if (!current || next.length < 8 || next !== confirmation) { showToast(next !== confirmation ? 'Les nouveaux mots de passe ne correspondent pas.' : 'Le nouveau mot de passe doit contenir au moins 8 caractères.'); return; }
    try { await apiClient.updatePassword(current, next); event.currentTarget.reset(); showToast('Mot de passe mis à jour.'); }
    catch (error) { showToast(error.message); }
  });
  document.querySelector('#menu-toggle')?.addEventListener('click', () => { if (window.innerWidth <= 820) state.mobileOpen = !state.mobileOpen; else state.sidebarCollapsed = !state.sidebarCollapsed; render(); });
  document.querySelector('#mobile-overlay')?.addEventListener('click', () => { state.mobileOpen = false; render(); });
  document.querySelector('#brand-home')?.addEventListener('click', e => { e.preventDefault(); navigate(defaultLandingPage()); });
  document.querySelector('#home-button')?.addEventListener('click', () => navigate(defaultLandingPage()));
  document.querySelector('#language-toggle')?.addEventListener('click', () => { state.lang = state.lang === 'fr' ? 'ar' : 'fr'; document.documentElement.lang = state.lang === 'ar' ? 'ar-DZ' : 'fr'; document.documentElement.dir = isRtl() ? 'rtl' : 'ltr'; render(); });
  document.querySelector('#profile-button')?.addEventListener('click', () => navigate('profile'));
  document.querySelectorAll('[data-page]').forEach(el => el.addEventListener('click', e => { e.preventDefault(); navigate(el.dataset.page); }));
  document.querySelectorAll('[data-toast]').forEach(el => el.addEventListener('click', e => { e.preventDefault(); showToast(el.dataset.toast); }));
  document.querySelector('#export-button')?.addEventListener('click', () => {
    if (state.page === 'dashboard') { navigate('reports'); return; }
    if (state.page === 'employees') {
      downloadCsv('employes.csv', [['Nom', 'Poste', 'Département', 'Contrat', 'Statut'], ...state.employees.map(employee => [employee.name, employee.title, employee.department, employee.contract, employee.status])]);
      return;
    }
    showToast(tr('exported'));
  });
  const closeEmployeeDialog = () => { state.employeeModal = null; render(); };
  document.querySelector('#add-button')?.addEventListener('click', () => { if (state.page !== 'employees') { navigate('employees'); return; } state.employeeModal = {}; render(); document.querySelector('#employee-form [name="name"]')?.focus(); });
  document.querySelector('#close-employee-dialog')?.addEventListener('click', closeEmployeeDialog);
  document.querySelector('#cancel-employee-dialog')?.addEventListener('click', closeEmployeeDialog);
  document.querySelector('#employee-form')?.addEventListener('submit', async event => {
    event.preventDefault(); const form = new FormData(event.currentTarget); const value = Object.fromEntries(form.entries());
    try { if (event.currentTarget.dataset.id) await apiClient.updateEmployee(Number(event.currentTarget.dataset.id), value); else await apiClient.createEmployee(value); state.employeeModal = null; await loadEmployees(); showToast('Dossier employé enregistré.'); }
    catch (error) { showToast(error.message); }
  });
  document.querySelectorAll('[data-edit-employee]').forEach(button => button.addEventListener('click', () => { state.employeeModal = state.employees.find(employee => employee.id === Number(button.dataset.editEmployee)); render(); }));
  document.querySelectorAll('[data-delete-employee]').forEach(button => button.addEventListener('click', async () => { if (!await showConfirmDialog('Supprimer ce dossier employé ?', { title: 'Supprimer le dossier', confirmLabel: 'Supprimer' })) return; try { await apiClient.deleteEmployee(Number(button.dataset.deleteEmployee)); await loadEmployees(); showToast('Dossier employé supprimé.'); } catch (error) { showToast(error.message); } }));
  document.querySelector('#employee-status-filter')?.addEventListener('change', event => { const status = event.target.value; document.querySelectorAll('#employee-rows tr').forEach(row => { row.hidden = status !== 'all' && !row.querySelector(`.status-${status}`); }); });
  document.querySelector('#see-all')?.addEventListener('click', () => navigate('employees'));
  document.querySelector('#employee-search')?.addEventListener('input', e => { const q = e.target.value.toLowerCase(); document.querySelectorAll('#employee-rows tr').forEach(row => { row.hidden = !row.textContent.toLowerCase().includes(q); }); });
  document.querySelector('#leave-form')?.addEventListener('submit', async event => { event.preventDefault(); const input = Object.fromEntries(new FormData(event.currentTarget).entries()); input.employeeId = Number(input.employeeId); try { await apiClient.createLeave(input); event.currentTarget.reset(); await loadLeaveRequests(); showToast('Demande de congé créée.'); } catch (error) { showToast(error.message); } });
  document.querySelectorAll('.leave-decision').forEach(button => button.addEventListener('click', async () => { try { await apiClient.decideLeave(Number(button.dataset.leaveId), button.dataset.decision); await loadLeaveRequests(); showToast(button.dataset.decision === 'approved' ? 'Demande approuvée.' : 'Demande refusée.'); } catch (error) { showToast(error.message); } }));
  document.querySelector('#export-report')?.addEventListener('click', () => {
    if (!state.report) return;
    const rows = [['Département', 'Effectif', 'Actifs'], ...state.report.departments.map(row => [row.department, row.total, row.active])];
    downloadCsv('rapport-rh.csv', rows);
  });
  document.querySelector('#password-toggle')?.addEventListener('click', () => { state.passwordVisible = !state.passwordVisible; render(); document.querySelector('#password')?.focus(); });
  document.querySelector('#unlock-form')?.addEventListener('submit', async event => {
    event.preventDefault(); state.lockError = '';
    try { state.user = await apiClient.login(state.user.email, document.querySelector('#unlock-password').value); state.profile.name = state.user.name; state.locked = false; startInactivityTracking(true); render(); window.dispatchEvent(new CustomEvent('grh-authenticated')); }
    catch (error) { state.lockError = error.message; render(); document.querySelector('#unlock-password')?.focus(); }
  });
  document.querySelector('#login-form')?.addEventListener('submit', async e => {
    e.preventDefault(); const button = document.querySelector('#login-submit'); const error = document.querySelector('#login-error'); button.disabled = true; button.textContent = state.lang === 'ar' ? 'جارٍ التحقق…' : 'Vérification…'; error.classList.remove('show');
    try { state.user = await apiClient.login(document.querySelector('#username').value.trim(), document.querySelector('#password').value); state.profile.name = state.user.name; state.profile.email = state.user.email; state.profile.phone = state.user.phone || ''; const requestedPage = pendingRoutePage; pendingRoutePage = ''; state.login = false; state.page = defaultLandingPage(); startInactivityTracking(true); render(); window.dispatchEvent(new CustomEvent('grh-authenticated')); if (requestedPage) navigate(requestedPage); else if (state.page === 'dashboard') loadRentalPage('dashboard'); else if (state.page === 'returns' || ['vehicles','clients','contracts','fleet','reports'].includes(state.page)) loadRentalPage(state.page); }
    catch (failure) { error.querySelector('span').textContent = failure.message; error.classList.add('show'); button.disabled = false; button.textContent = tr('signInButton'); }
  });
  const closeUserDialog = () => { state.userModal = false; render(); };
  document.querySelector('#create-user')?.addEventListener('click', () => { state.userModal = true; render(); });
  document.querySelector('#close-user-dialog')?.addEventListener('click', closeUserDialog);
  document.querySelector('#cancel-user-dialog')?.addEventListener('click', closeUserDialog);
  document.querySelector('#user-form')?.addEventListener('submit', async event => { event.preventDefault(); const value = Object.fromEntries(new FormData(event.currentTarget).entries()); value.roleId = Number(value.roleId); try { await apiClient.createUser(value); state.userModal = false; await loadUsers(); showToast('Compte utilisateur créé.'); } catch (error) { showToast(error.message); } });
}

function render() {
  document.documentElement.lang = state.lang === 'ar' ? 'ar-DZ' : 'fr';
  document.documentElement.dir = isRtl() ? 'rtl' : 'ltr';
  document.body.classList.toggle('archive-open', state.authReady && state.page === 'archive' && !state.login && !state.locked);
  applyThemeColors();
  const pageContent = !state.authReady
    ? `<div class="auth-boot-screen" role="status" aria-label="Chargement de la session"><span class="auth-boot-spinner" aria-hidden="true"></span></div>`
    : state.login ? loginScreen()
      : state.locked ? lockScreen()
        : state.page === 'archive'
          ? ''
        : `<div class="shell-body">${sidebar()}${state.page === 'profile' ? profilePage() : state.page === 'roles' ? roleAccessPage() : state.page === 'users' ? usersPage() : state.page === 'settings' ? themeSettingsPage() : state.page === 'employees' ? employeePage() : state.page === 'leaves' ? leavePage() : state.page === 'returns' ? rentalReturnsPage() : ['maintenance','consumables','coverage','fuel','alerts','audit'].includes(state.page) ? fleetEnhancementPage() : ['vehicles','clients','contracts','fleet'].includes(state.page) ? rentalPage() : state.page === 'reports' ? rentalAlertsPage(['Rapports et alertes','Suivez les échéances administratives et les opérations à traiter.']) : dashboard()}</div>`;
  document.querySelector('#app').innerHTML = pageContent
    + (state.authReady && !state.login && !state.locked && state.messagesOpen ? messagesDialog() : '')
    + (state.authReady && !state.login && !state.locked && state.mailOpen ? localMailDialog() : '');
  window.dispatchEvent(new CustomEvent('grh-view', { detail: { authReady: state.authReady, login: state.login, locked: state.locked, page: state.page, lang: state.lang, sidebarCollapsed: state.sidebarCollapsed, profileName: state.profile.name, profileImage: state.profile.image, userId: state.user?.id, permissions: state.user?.permissions || [], vehicleDialog: state.rentalModal?.kind === 'vehicles' ? { ...(state.rentalModal.item || {}) } : null } }));
  bindEvents();
  const thread = document.querySelector('#message-thread');
  if (thread) thread.scrollTop = thread.scrollHeight;
  if (state.locked) document.querySelector('#unlock-password')?.focus();
}

let workspaceMounted = false;
@Component({ selector: 'grh-workspace', standalone: true, imports: [VehicleDialogComponent], templateUrl: './workspace.component.html', styleUrl: './workspace.component.scss', changeDetection: ChangeDetectionStrategy.OnPush })
export class WorkspaceComponent implements AfterViewInit {
  @ViewChild(VehicleDialogComponent) private vehicleForm?: VehicleDialogComponent;
  readonly vehicleDialog = signal<Record<string, any> | null>(null);

  constructor(private readonly router: Router) { activeRouter = router; }

  closeVehicleDialog(): void { state.rentalModal = null; this.vehicleDialog.set(null); render(); }

  async saveVehicle(value): Promise<void> {
    const id = state.rentalModal?.item?.id ? Number(state.rentalModal.item.id) : null;
    this.vehicleForm?.setSaving(true);
    try {
      await apiClient.saveVehicle(value, id);
      state.rentalModal = null;
      this.vehicleDialog.set(null);
      await loadRentalPage();
      showToast(id ? 'Modifications enregistrées.' : 'Véhicule ajouté.');
    } catch (error) {
      this.vehicleForm?.setSaving(false);
      showToast(error.message || 'Impossible d’enregistrer le véhicule.');
    }
  }

  ngAfterViewInit(): void {
    if (workspaceMounted) return;
    workspaceMounted = true;
    bindMaterialToolbar();
    initializeInactivityTracking();
    window.addEventListener('grh-view', ((event: CustomEvent) => this.vehicleDialog.set(event.detail.vehicleDialog || null)) as EventListener);
    window.addEventListener('grh-route-request', event => {
      const page = (event as CustomEvent<string>).detail;
      if (!page || !routePages.includes(page)) return;
      if (state.user) navigate(page, false); else pendingRoutePage = page;
    });
    window.addEventListener('grh-archive-home', () => navigate(defaultLandingPage()));
    window.addEventListener('grh-toast', event => showToast(event.detail));
    render();
    void restoreSession();
  }
}


