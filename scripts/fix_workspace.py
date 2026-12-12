# -*- coding: utf-8 -*-
"""One-shot UX fix script for the Parc Auto workspace component (FTH.Template).

Run from the repository root on branch fix/ux-screen-clarity:
    python scripts/fix_workspace.py

On success it removes itself, so commit and push everything with:
    git add -A && git commit -m "fix(angular): workspace navigation, login copy and Arabic titles" && git push
"""
import os, re, sys, io

WS_PATH = 'angular/src/app/features/workspace/workspace.component.ts'
if not os.path.isfile(WS_PATH):
    sys.exit(f'ERROR: {WS_PATH} not found - run this script from the repository root.')

def load(p):
    with io.open(p, encoding='utf-8') as f: return f.read()

def save(p, s):
    with io.open(p, 'w', encoding='utf-8') as f: f.write(s)

failures = []

def rep(text, old, new, desc, count=1):
    n = text.count(old)
    if n != count:
        failures.append(f'{desc}: expected {count} match(es), found {n}')
        return text
    return text.replace(old, new)

def regex_sub(text, pattern, repl, desc, count=1):
    new, n = re.subn(pattern, repl, text, count=count, flags=re.S)
    if n != count:
        failures.append(f'{desc}: regex matched {n} (expected {count})')
        return text
    return new

# ---------------- workspace.component.ts ----------------
ws = load(WS_PATH)

# 4.0 add car + doc icons (insert after the `home:` icon entry)
ws = regex_sub(ws,
    r"(  home: '<svg class=\"icon\" viewBox=\"0 0 24 24\"><path d=\"m3 10 9-7 9 7v10a1 1 0 0 1-1 1H4a1 1 0 0 1-1-1Z\"/><path d=\"M9 21v-6h6v6\"/></svg>',\n)",
    r"\1"
    "  car: '<svg class=\"icon\" viewBox=\"0 0 24 24\"><path d=\"M4 11 5.7 6.4A1.5 1.5 0 0 1 7.1 5.5h9.8a1.5 1.5 0 0 1 1.4.9L20 11\"/><path d=\"M4 11h16a1 1 0 0 1 1 1v6h-2v-2h-2v2H7v-2H5v2H3v-6a1 1 0 0 1 1-1Z\"/><path d=\"M7.5 14.5h.01M16.5 14.5h.01\"/></svg>',\n"
    "  doc: '<svg class=\"icon\" viewBox=\"0 0 24 24\"><path d=\"M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8Z\"/><path d=\"M14 2v6h6\"/><path d=\"M9 13h6M9 17h6\"/></svg>',\n",
    'icons: add car + doc entries')

# 4.1 dictionaries: fix typos / wrong-domain copy
ws = rep(ws,
    "signInDesc: 'Accédez à votre espace d’gestion du parc automobile.'",
    "signInDesc: 'Accédez à votre espace de gestion du parc automobile.'",
    'fr dict: fix signInDesc typo')
ws = rep(ws,
    "brandSubtitle: 'L’gestion du parc automobile claire, fiable et connectée.'",
    "brandSubtitle: 'La gestion du parc automobile, claire, fiable et connectée.'",
    'fr dict: fix brandSubtitle typo')
ws = rep(ws,
    "signInDesc: 'ادخل إلى مساحة إدارة الموارد البشرية.'",
    "signInDesc: 'ادخل إلى مساحة إدارة تأجير المركبات.'",
    'ar dict: signInDesc domain fix')
ws = rep(ws,
    "brandSubtitle: 'إدارة موارد بشرية واضحة وموثوقة ومترابطة.'",
    "brandSubtitle: 'إدارة تأجير المركبات بوضوح وموثوقية وترابط.'",
    'ar dict: brandSubtitle domain fix')
ws = rep(ws,
    "dashboardDesc: 'إليك حالة إدارة الموارد البشرية لهذا اليوم.'",
    "dashboardDesc: 'إليك حالة أسطول المركبات لهذا اليوم.'",
    'ar dict: dashboardDesc domain fix')
ws = rep(ws,
    "exported: 'Export préparé avec succès.' }",
    "exported: 'Export préparé avec succès.', forgotHint: 'Contactez un administrateur pour réinitialiser votre mot de passe.' }",
    'fr dict: add forgotHint')
ws = rep(ws,
    "exported: 'تم تجهيز التصدير بنجاح.' }",
    "exported: 'تم تجهيز التصدير بنجاح.', forgotHint: 'اتصل بمدير النظام لإعادة تعيين كلمة المرور.' }",
    'ar dict: add forgotHint')

# 4.2 login screen: marketing copy, capabilities, forgot toast, demo hint
ws = rep(ws,
    "<p>${state.lang === 'ar' ? 'منصة مرنة لإدارة الوصول وتنظيم الملفات والتواصل مع فريقك.' : 'Une plateforme flexible pour gérer les accès, organiser vos fichiers et communiquer avec votre équipe.'}</p>",
    "<p>${state.lang === 'ar' ? 'أدر أسطولك وعملاءك وعقود الإيجار في مساحة واحدة.' : 'Gérez votre flotte, vos clients et vos contrats de location dans un seul espace.'}</p>",
    'login: brand pitch copy')
ws = rep(ws,
    '<div class="capability"><span class="icon-wrap">${icons.users}</span><span>${state.lang === \'ar\' ? \'أدر الحسابات والصلاحيات\' : \'Gérez les comptes et les permissions\'}</span></div>',
    '<div class="capability"><span class="icon-wrap">${icons.car}</span><span>${state.lang === \'ar\' ? \'تابع توفر مركباتك\' : \'Suivez la disponibilité de vos véhicules\'}</span></div>',
    'login: capability 1')
ws = rep(ws,
    '<div class="capability"><span class="icon-wrap">${icons.file}</span><span>${state.lang === \'ar\' ? \'نظم الملفات وشاركها\' : \'Organisez et partagez des fichiers\'}</span></div>',
    '<div class="capability"><span class="icon-wrap">${icons.doc}</span><span>${state.lang === \'ar\' ? \'أنشئ العقود وتابع المدفوعات\' : \'Créez des contrats et suivez les paiements\'}</span></div>',
    'login: capability 2')
ws = rep(ws,
    '<div class="capability"><span class="icon-wrap">${icons.lock}</span><span>${state.lang === \'ar\' ? \'حافظ على أمان مساحة العمل\' : \'Protégez votre espace de travail\'}</span></div>',
    '<div class="capability"><span class="icon-wrap">${icons.bell}</span><span>${state.lang === \'ar\' ? \'راقب المواعيد والتنبيهات\' : \'Surveillez les échéances et les alertes\'}</span></div>',
    'login: capability 3')
ws = rep(ws, 'data-toast="${tr(\'added\')}"', 'data-toast="${tr(\'forgotHint\')}"',
          'login: forgot-password toast message')
ws = rep(ws,
    '<div class="login-bottom"><span>${tr(\'loginFooter\')}</span><span>FR / AR</span></div>',
    '<p style="margin:14px 0 0;font-size:12.5px;line-height:1.5;color:#6b7280;text-align:center;">${state.lang === \'ar\' ? \'أول استخدام؟ الحساب الأولي هو admin@template-app.local، وكلمة المرور تُحدَّد عند تهيئة قاعدة البيانات (ChangeMe123! في وضع التطوير).\' : \'Première utilisation ? Le compte initial est admin@template-app.local ; le mot de passe est défini à l’initialisation (ChangeMe123! en développement).\'}</p><div class="login-bottom"><span>${tr(\'loginFooter\')}</span><span>FR / AR</span></div>',
    'login: demo account hint')

# 4.3 sidebar: dashboard label rename
ws = rep(ws,
    'data-page="dashboard">${sideIcon(\'dashboard\')}<span class="nav-label">${state.lang === \'ar\' ? \'لوحة الأسطول\' : \'Vue de flotte\'}</span>',
    'data-page="dashboard">${sideIcon(\'dashboard\')}<span class="nav-label">${state.lang === \'ar\' ? \'لوحة التحكم\' : \'Tableau de bord\'}</span>',
    'sidebar: rename dashboard label')

# 4.4 sidebar: section regrouping via line-level splice
lines = ws.split('\n')

def find_line(sub, start=0):
    for i in range(start, len(lines)):
        if sub in lines[i]:
            return i
    return -1

idx_returns = find_line('data-page="returns"')
assert idx_returns > 0, 'returns nav line not found'
indent = lines[idx_returns][:len(lines[idx_returns]) - len(lines[idx_returns].lstrip())]
lines.insert(idx_returns + 1, f'{indent}</div>')
lines.insert(idx_returns + 2, f'{indent}<div class="sidebar-section"><div class="sidebar-section-label">${{state.lang === \'ar\' ? \'الأسطول\' : \'Flotte\'}}</div>')

idx_reports = find_line('data-page="reports"')
idx_audit = find_line('data-page="audit"')
assert idx_reports > 0 and idx_audit > 0, 'reports/audit nav lines not found'
assert idx_audit == idx_reports + 1, f'unexpected order: reports={idx_reports}, audit={idx_audit}'
reports_line = lines.pop(idx_reports)
lines.insert(idx_reports + 1, f'{indent}</div>')
lines.insert(idx_reports + 2, f'{indent}<div class="sidebar-section"><div class="sidebar-section-label">${{state.lang === \'ar\' ? \'التحليلات\' : \'Analyses\'}}</div>')
lines.insert(idx_reports + 3, reports_line)
ws = '\n'.join(lines)

ws = rep(ws,
    '<div class="sidebar-section"><div class="sidebar-section-label">${state.lang === \'ar\' ? \'التأجير\' : \'Parc automobile\'}</div>',
    '<div class="sidebar-section"><div class="sidebar-section-label">${state.lang === \'ar\' ? \'التأجير\' : \'Location\'}</div>',
    'sidebar: section 1 label -> Location')

# 4.5 sidebar: translate remaining labels
ws = rep(ws,
    '<div class="sidebar-section-label">Documents</div>',
    '<div class="sidebar-section-label">${state.lang === \'ar\' ? \'الوثائق\' : \'Documents\'}</div>',
    'sidebar: Documents label AR')
ws = rep(ws,
    'data-page="archive">${sideIcon(\'inventory_2\')}<span class="nav-label">Archive</span>',
    'data-page="archive">${sideIcon(\'inventory_2\')}<span class="nav-label">${state.lang === \'ar\' ? \'الأرشيف\' : \'Archive\'}</span>',
    'sidebar: Archive label AR')
ws = rep(ws,
    '<div class="sidebar-section-label">${state.lang === \'ar\' ? \'Paramètres\' : \'Paramètres\'}</div>',
    '<div class="sidebar-section-label">${state.lang === \'ar\' ? \'الإعدادات\' : \'Paramètres\'}</div>',
    'sidebar: Paramètres section label AR')
ws = rep(ws,
    'data-page="settings">${sideIcon(\'palette\')}<span class="nav-label">${state.lang === \'ar\' ? \'الألوان\' : \'Couleurs\'}</span>',
    'data-page="settings">${sideIcon(\'palette\')}<span class="nav-label">${state.lang === \'ar\' ? \'الإعدادات\' : \'Paramètres\'}</span>',
    'sidebar: settings item label -> Paramètres')
ws = rep(ws,
    '<div class="sidebar-section-label">${state.lang === \'ar\' ? \'Administration\' : \'Administration\'}</div>',
    '<div class="sidebar-section-label">${state.lang === \'ar\' ? \'الإدارة\' : \'Administration\'}</div>',
    'sidebar: Administration section label AR')
ws = rep(ws,
    'data-page="users">${sideIcon(\'group\')}<span class="nav-label">Utilisateurs</span>',
    'data-page="users">${sideIcon(\'group\')}<span class="nav-label">${state.lang === \'ar\' ? \'المستخدمون\' : \'Utilisateurs\'}</span>',
    'sidebar: users label AR')
ws = rep(ws,
    'data-page="roles">${sideIcon(\'manage_accounts\')}<span class="nav-label">Rôles et accès</span>',
    'data-page="roles">${sideIcon(\'manage_accounts\')}<span class="nav-label">${state.lang === \'ar\' ? \'الأدوار والصلاحيات\' : \'Rôles et accès\'}</span>',
    'sidebar: roles label AR')

# 4.6 data-page click handler: support anchor scrolling
ws = rep(ws,
    "document.querySelectorAll('[data-page]').forEach(el => el.addEventListener('click', e => { e.preventDefault(); navigate(el.dataset.page); }));",
    "document.querySelectorAll('[data-page]').forEach(el => el.addEventListener('click', e => { e.preventDefault(); navigate(el.dataset.page); if (el.dataset.anchor) window.setTimeout(() => document.getElementById(el.dataset.anchor)?.scrollIntoView({ behavior: 'smooth', block: 'start' }), 80); }));",
    'data-page handler: anchor scroll support')

# 4.7 alerts page: deep-link button to thresholds
ws = rep(ws,
    '<button class="btn btn-secondary" data-page="settings">${icons.settings}Régler les seuils</button>',
    '<button class="btn btn-secondary" data-page="settings" data-anchor="fleet-alert-settings">${icons.settings}Régler les seuils</button>',
    'alerts page: anchor on Régler les seuils')

# 4.8 settings page: H1 + theme panel header + section id + panel titles AR
ws = rep(ws,
    '<h1>${isArabic ? \'ألوان المظهر\' : \'Couleurs du thème\'}</h1><p class="page-subtitle">${isArabic ? \'غيّر اللون الرئيسي والثانوي لواجهة الإدارة.\' : \'Choisissez les couleurs principales de votre espace.\'}</p>',
    '<h1>${isArabic ? \'الإعدادات\' : \'Paramètres\'}</h1><p class="page-subtitle">${isArabic ? \'خصّص مظهر المساحة واضبط عتبات تنبيهات الأسطول.\' : \'Personnalisez l’apparence et réglez les seuils d’alerte de flotte.\'}</p>',
    'settings: H1 -> Paramètres')
ws = rep(ws,
    '<section class="theme-settings"><div class="theme-settings-grid">',
    '<section class="theme-settings"><div class="panel-header"><div><div class="panel-title">${isArabic ? \'ألوان المظهر\' : \'Couleurs du thème\'}</div><div class="panel-meta">${isArabic ? \'اللونان الرئيسي والثانوي للواجهة.\' : \'Les deux couleurs principales de l’interface.\'}</div></div></div><div class="theme-settings-grid">',
    'settings: theme panel header')
ws = rep(ws,
    '<section class="panel fleet-alert-settings">',
    '<section class="panel fleet-alert-settings" id="fleet-alert-settings">',
    'settings: id on thresholds section')
ws = rep(ws,
    '<div class="panel-title">Seuils des alertes de flotte</div><div class="panel-meta">Choisissez les délais d’avertissement et le seuil d’inactivité du véhicule.</div>',
    '<div class="panel-title">${isArabic ? \'عتبات تنبيهات الأسطول\' : \'Seuils des alertes de flotte\'}</div><div class="panel-meta">${isArabic ? \'حدّد مهل التحذير المسبق ومدة عدم نشاط المركبة.\' : \'Choisissez les délais d’avertissement et le seuil d’inactivité du véhicule.\'}</div>',
    'settings: thresholds panel titles AR')

# 4.9 fleetEnhancementPage: bilingual page titles (fix inverted isAr branches)
ws = regex_sub(ws,
    r"const copy = \{\n    maintenance: \[[^\]]*\],\n    consumables: \[[^\]]*\],\n    coverage: \[[^\]]*\],\n    fuel: \[[^\]]*\],\n    alerts: \[[^\]]*\],\n    audit: \[[^\]]*\]\n  \}\[page\];",
    "const copy = {\n"
    "    maintenance: ['Maintenance', 'الصيانة', 'Planifiez et suivez les interventions préventives et correctives.', 'خطّط لتدخلات الصيانة الوقائية والتصحيحية وتابعها.'],\n"
    "    consumables: ['Consommables', 'المستهلكات', 'Suivez les remplacements selon les intervalles kilométriques et calendaires.', 'تابع عمليات الاستبدال حسب فترات المسافة والوقت.'],\n"
    "    coverage: ['Assurance et contrôles', 'التأمين والفحص', 'Suivez les polices et les contrôles techniques à renouveler.', 'تابع وثائق التأمين والفحوصات التقنية الواجب تجديدها.'],\n"
    "    fuel: ['Carburant et kilométrage', 'الوقود والكيلومترات', 'Enregistrez les pleins et comparez la consommation entre pleins complets.', 'سجّل عمليات التزوّد وقارن الاستهلاك بين التزوّدات الكاملة.'],\n"
    "    alerts: ['Centre d’alertes', 'مركز التنبيهات', 'Priorisez les échéances et les véhicules à vérifier.', 'رتّب الأولويات حسب المواعيد والمركبات التي تحتاج فحصاً.'],\n"
    "    audit: ['Journal des actions', 'سجل التغييرات', 'Consultez les dernières modifications apportées au parc.', 'اطّلع على آخر التعديلات التي طرأت على الأسطول.']\n"
    "  }[page];\n"
    "  const pageTitle = isAr ? copy[1] : copy[0];\n"
    "  const pageDesc = isAr ? copy[3] : copy[2];",
    'fleetEnhancementPage: bilingual copy map')
ws = regex_sub(ws,
    r'const head = `<div class="breadcrumbs">\$\{icons\.home\}<span>\$\{tr\(\'home\'\)\}</span>\$\{icons\.chevron\}<span class="current">\$\{copy\[0\]\}</span></div><div class="page-head"><div><h1>\$\{copy\[0\]\}</h1><p class="page-subtitle">\$\{copy\[1\]\}</p></div><div class="head-actions"><button class="btn btn-secondary" data-page="fleet">\$\{icons\.chevron\}Suivi de flotte</button>',
    "const head = `<div class=\"breadcrumbs\">${icons.home}<span>${tr('home')}</span>${icons.chevron}<span class=\"current\">${pageTitle}</span></div><div class=\"page-head\"><div><h1>${pageTitle}</h1><p class=\"page-subtitle\">${pageDesc}</p></div><div class=\"head-actions\"><button class=\"btn btn-secondary\" data-page=\"fleet\">${icons.chevron}${isAr ? 'متابعة الأسطول' : 'Suivi de flotte'}</button>",
    'fleetEnhancementPage: bilingual head')

# 4.10 fleetRecordTable: bilingual headers
ws = rep(ws,
    '<table><thead><tr><th>Opération</th><th>Véhicule</th><th>Prochaine échéance</th><th>Odomètre</th><th>Coût</th><th>Actions</th></tr></thead>',
    "<table><thead><tr>${state.lang === 'ar' ? '<th>العملية</th><th>المركبة</th><th>الموعد القادم</th><th>العدّاد</th><th>التكلفة</th><th>الإجراءات</th>' : '<th>Opération</th><th>Véhicule</th><th>Prochaine échéance</th><th>Odomètre</th><th>Coût</th><th>Actions</th>'}</tr></thead>",
    'fleetRecordTable: bilingual headers')

# 4.11 rentalPage: bilingual titles, headers, labels, empty states
ws = rep(ws,
    "const titles = { vehicles:['Véhicules','Gérez les caractéristiques, tarifs et disponibilité du parc.'], clients:['Clients','Conservez les coordonnées et les informations de permis.'], contracts:['Contrats de location','Préparez les départs, suivez les paiements et enregistrez les retours.'], fleet:['Suivi de flotte','Historique des kilomètres, entretien, assurances et contrôles.'], reports:['Rapports et alertes','Suivez les échéances administratives et les opérations à traiter.'] };",
    "const titles = { vehicles:['Véhicules','المركبات','Gérez les caractéristiques, tarifs et disponibilité du parc.','أدر مواصفات المركبات وأسعارها وتوفرها.'], clients:['Clients','العملاء','Conservez les coordonnées et les informations de permis.','احفظ بيانات التواصل ومعلومات رخص القيادة.'], contracts:['Contrats de location','عقود الإيجار','Préparez les départs, suivez les paiements et enregistrez les retours.','جهّز عمليات التسليم وتابع المدفوعات وسجّل عمليات الإرجاع.'], fleet:['Suivi de flotte','متابعة الأسطول','Historique des kilomètres, entretien, assurances et contrôles.','سجل الكيلومترات والصيانة والتأمين والفحوصات.'], reports:['Rapports et alertes','التقارير والتنبيهات','Suivez les échéances administratives et les opérations à traiter.','تابع المواعيد الإدارية والعمليات المطلوب تنفيذها.'] };",
    'rentalPage: bilingual titles')
ws = rep(ws,
    "if (key === 'reports') return rentalAlertsPage(titles.reports);",
    "if (key === 'reports') { const r = titles.reports; return rentalAlertsPage([state.lang === 'ar' ? r[1] : r[0], state.lang === 'ar' ? r[3] : r[2]]); }",
    'rentalPage: bilingual reports call')
ws = rep(ws,
    'const [title,desc] = titles[key];',
    "const isAr = state.lang === 'ar'; const entry = titles[key]; const title = isAr ? entry[1] : entry[0]; const desc = isAr ? entry[3] : entry[2];",
    'rentalPage: bilingual title/desc destructure')
ws = rep(ws,
    "const headers = key === 'vehicles' ? ['Véhicule','Catégorie','Kilométrage','Tarif','Disponibilité',''] : key === 'clients' ? ['Client','Téléphone','Permis','Expire le','Locations',''] : key === 'contracts' ? ['Contrat','Client','Véhicule','Solde','État',''] : ['Opération','Véhicule','Prochaine échéance','Kilométrage','Coût',''];",
    "const headers = key === 'vehicles' ? (isAr ? ['المركبة','الفئة','الكيلومترات','السعر','التوفر',''] : ['Véhicule','Catégorie','Kilométrage','Tarif','Disponibilité','']) : key === 'clients' ? (isAr ? ['العميل','الهاتف','الرخصة','تنتهي في','عمليات الإيجار',''] : ['Client','Téléphone','Permis','Expire le','Locations','']) : key === 'contracts' ? (isAr ? ['العقد','العميل','المركبة','الرصيد','الحالة',''] : ['Contrat','Client','Véhicule','Solde','État','']) : (isAr ? ['العملية','المركبة','الموعد القادم','الكيلومترات','التكلفة',''] : ['Opération','Véhicule','Prochaine échéance','Kilométrage','Coût','']);",
    'rentalPage: bilingual table headers')
ws = rep(ws,
    "const createLabel = { vehicles:'Ajouter un véhicule', clients:'Ajouter un client', contracts:'Nouveau contrat', fleet:'Nouvelle opération' }[key];",
    "const createLabel = (isAr ? { vehicles:'إضافة مركبة', clients:'إضافة عميل', contracts:'عقد جديد', fleet:'عملية جديدة' } : { vehicles:'Ajouter un véhicule', clients:'Ajouter un client', contracts:'Nouveau contrat', fleet:'Nouvelle opération' })[key];",
    'rentalPage: bilingual create labels')
ws = rep(ws,
    'placeholder="${key === \'vehicles\' ? \'Immatriculation, marque ou modèle\' : key === \'clients\' ? \'Nom, téléphone ou permis\' : key === \'contracts\' ? \'N° contrat, client ou immatriculation\' : \'Rechercher\'}" aria-label="Rechercher"/>',
    'placeholder="${isAr ? (key === \'vehicles\' ? \'لوحة التسجيل، الماركة أو الطراز\' : key === \'clients\' ? \'الاسم، الهاتف أو رقم الرخصة\' : key === \'contracts\' ? \'رقم العقد، العميل أو لوحة التسجيل\' : \'بحث\') : (key === \'vehicles\' ? \'Immatriculation, marque ou modèle\' : key === \'clients\' ? \'Nom, téléphone ou permis\' : key === \'contracts\' ? \'N° contrat, client ou immatriculation\' : \'Rechercher\')}" aria-label="${isAr ? \'بحث\' : \'Rechercher\'}"/>',
    'rentalPage: bilingual search placeholder')
ws = rep(ws,
    '<option value="all">Tous les états</option>',
    '<option value="all">${isAr ? \'كل الحالات\' : \'Tous les états\'}</option>',
    'rentalPage: bilingual status filter')
ws = rep(ws,
    '<option value="all">Tous les types</option>',
    '<option value="all">${isAr ? \'كل الأنواع\' : \'Tous les types\'}</option>',
    'rentalPage: bilingual fleet kind filter')
ws = rep(ws,
    "${({maintenance:'Entretien',consumable:'Consommable',insurance:'Assurance',inspection:'Contrôle technique',mileage:'Kilométrage'})[k]}",
    "${(isAr ? {maintenance:'صيانة',consumable:'مستهلك',insurance:'تأمين',inspection:'فحص تقني',mileage:'كيلومترات'} : {maintenance:'Entretien',consumable:'Consommable',insurance:'Assurance',inspection:'Contrôle technique',mileage:'Kilométrage'})[k]}",
    'rentalPage: bilingual fleet kind options')
ws = rep(ws,
    '<button class="btn btn-secondary" data-rental-export>${icons.download}Exporter CSV</button>',
    "<button class=\"btn btn-secondary\" data-rental-export>${icons.download}${isAr ? 'تصدير CSV' : 'Exporter CSV'}</button>",
    'rentalPage: bilingual export button')
ws = rep(ws,
    'data-vehicle-view="table" aria-pressed="${state.vehicleView===\'table\'}">Liste</button>',
    "data-vehicle-view=\"table\" aria-pressed=\"${state.vehicleView==='table'}\">${isAr ? 'قائمة' : 'Liste'}</button>",
    'rentalPage: bilingual view toggle Liste')
ws = rep(ws,
    ">${icons.grid}Cartes</button>",
    ">${icons.grid}${isAr ? 'بطاقات' : 'Cartes'}</button>",
    'rentalPage: bilingual view toggle Cartes')
ws = rep(ws,
    "class=\"rental-result-count\">${state.rentalLoading?'Chargement…':`${key==='vehicles'?state.vehicles.length:key==='clients'?state.clients.length:key==='contracts'?state.contracts.length:state.fleetRecords.length} résultat(s)`}</span>",
    "class=\"rental-result-count\">${state.rentalLoading?(isAr?'جارٍ التحميل…':'Chargement…'):`${key==='vehicles'?state.vehicles.length:key==='clients'?state.clients.length:key==='contracts'?state.contracts.length:state.fleetRecords.length} ${isAr?'نتيجة':'résultat(s)'}`}</span>",
    'rentalPage: bilingual result count')
ws = rep(ws,
    '<div class="vehicle-grid-empty">Chargement des véhicules…</div>',
    "<div class=\"vehicle-grid-empty\">${isAr ? 'جارٍ تحميل المركبات…' : 'Chargement des véhicules…'}</div>",
    'rentalPage: AR vehicle grid loading')
# fix quoting: the vehicle-grid loading branch is a plain string inside a ternary,
# so the ${} interpolation needs backticks around it, not single quotes
ws = rep(ws,
    "'<div class=\"vehicle-grid-empty\">${isAr ? 'جارٍ تحميل المركبات…' : 'Chargement des véhicules…'}</div>'",
    '`<div class="vehicle-grid-empty">${isAr ? \'جارٍ تحميل المركبات…\' : \'Chargement des véhicules…\'}</div>`',
    'rentalPage: fix vehicle-grid quoting to backticks')
ws = rep(ws,
    '<strong>Aucun véhicule pour le moment</strong><span>Ajoutez une fiche pour commencer à suivre votre parc.</span>',
    "<strong>${isAr ? 'لا توجد مركبات حالياً' : 'Aucun véhicule pour le moment'}</strong><span>${isAr ? 'أضف بطاقة لبدء تتبّع أسطولك.' : 'Ajoutez une fiche pour commencer à suivre votre parc.'}</span>",
    'rentalPage: AR vehicle grid empty state')
ws = rep(ws,
    '${state.rentalLoading?`<tr><td colspan="${headers.length}" class="rental-empty">Chargement des données…</td></tr>',
    "${state.rentalLoading?`<tr><td colspan=\"${headers.length}\" class=\"rental-empty\">${isAr?'جارٍ تحميل البيانات…':'Chargement des données…'}</td></tr>",
    'rentalPage: AR table loading')
ws = rep(ws,
    "<strong>${key==='vehicles'?'Aucun véhicule pour le moment':key==='clients'?'Aucun client enregistré':key==='contracts'?'Aucun contrat trouvé':'Aucune opération enregistrée'}</strong><span>Ajoutez une fiche pour commencer à suivre votre activité.</span>",
    "<strong>${isAr?(key==='vehicles'?'لا توجد مركبات حالياً':key==='clients'?'لا يوجد عملاء مسجلون':key==='contracts'?'لا توجد عقود مطابقة':'لا توجد عمليات مسجلة'):(key==='vehicles'?'Aucun véhicule pour le moment':key==='clients'?'Aucun client enregistré':key==='contracts'?'Aucun contrat trouvé':'Aucune opération enregistrée')}</strong><span>${isAr?'أضف بطاقة لبدء تتبّع نشاطك.':'Ajoutez une fiche pour commencer à suivre votre activité.'}</span>",
    'rentalPage: bilingual empty states')
ws = rep(ws,
    '<span>Tarif journalier</span>',
    "<span>${isAr ? 'السعر اليومي' : 'Tarif journalier'}</span>",
    'rentalPage: AR vehicle card rate label')
ws = rep(ws,
    '<span>Photo à ajouter</span>',
    "<span>${isAr ? 'أضف صورة' : 'Photo à ajouter'}</span>",
    'rentalPage: AR vehicle card photo placeholder')
ws = rep(ws,
    'data-return-contract="${c.id}">Enregistrer le retour</button>',
    "data-return-contract=\"${c.id}\">${isAr ? 'تسجيل الإرجاع' : 'Enregistrer le retour'}</button>",
    'rentalPage: AR return button in contracts table')

# 4.11b render(): bilingual reports fallback
ws = rep(ws,
    "state.page === 'reports' ? rentalAlertsPage(['Rapports et alertes','Suivez les échéances administratives et les opérations à traiter.'])",
    "state.page === 'reports' ? rentalAlertsPage(state.lang === 'ar' ? ['التقارير والتنبيهات','تابع المواعيد الإدارية والعمليات المطلوب تنفيذها.'] : ['Rapports et alertes','Suivez les échéances administratives et les opérations à traiter.'])",
    'render: bilingual reports fallback')

save(WS_PATH, ws)

print('--- RESULT ---')
if failures:
    print(f'{len(failures)} FAILURES:')
    for f in failures: print(' -', f)
    sys.exit(1)
print('All replacements applied successfully.')
print('ws size:', len(ws))
os.remove(__file__)
print('Removed the patch script itself - now run: git add -A && git commit -m "fix(angular): workspace navigation, login copy and Arabic titles" && git push')
