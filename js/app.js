/* =============================================
   SHARED UTILITIES — app.js
   Smart City Issue Management Admin Panel
   ============================================= */
const API_BASE = window.API_BASE || 'http://localhost:5001/api';

// ── Global API Wrapper ────────────────────────
async function apiFetch(endpoint, options = {}) {
  const session = Auth.getSession();
  const headers = { 
    'Content-Type': 'application/json',
    ...(session && session.token ? { 'Authorization': `Bearer ${session.token}` } : {}),
    ...options.headers 
  };
  
  const response = await fetch(endpoint, { ...options, headers });
  if (!response.ok) {
    if (response.status === 401) Auth.logout(); // Auto-logout on token expiry
    const error = await response.json().catch(() => ({ message: 'API request failed.' }));
    throw new Error(error.message || 'API request failed.');
  }
  return response.status === 204 ? null : response.json();
}
const ISSUE_STORE_KEY = 'sc_issues_v1';

const DEFAULT_ISSUES = [
  { id: 'ISS-001', type: 'Broken Street Light', area: 'Downtown', priority: 'Medium', status: 'Pending', date: '2026-03-24', description: 'The light at 5th and Main is flickering.' },
  { id: 'ISS-002', type: 'Pothole', area: 'Westside', priority: 'High', status: 'In Progress', date: '2026-03-25', description: 'Large pothole on 12th Ave.' },
  { id: 'ISS-003', type: 'Water Leak', area: 'Eastgate', priority: 'High', status: 'Resolved', date: '2026-03-23', description: 'Main pipe burst near the park.' },
  { id: 'ISS-004', type: 'Graffiti', area: 'Midtown', priority: 'Low', status: 'Pending', date: '2026-03-26', description: 'Vandalism on the community wall.' },
  { id: 'ISS-005', type: 'Overgrown Tree', area: 'Sector B', priority: 'Medium', status: 'Resolved', date: '2026-03-22', description: 'Branches blocking sidewalk.' },
];

function getStoredIssues() {
  const stored = localStorage.getItem(ISSUE_STORE_KEY);
  if (!stored) {
    localStorage.setItem(ISSUE_STORE_KEY, JSON.stringify(DEFAULT_ISSUES));
    return DEFAULT_ISSUES;
  }
  return JSON.parse(stored);
}

function saveStoredIssue(issue) {
  const issues = getStoredIssues();
  const idx = issues.findIndex(i => i.id === issue.id);
  if (idx > -1) issues[idx] = issue;
  else issues.unshift(issue);
  localStorage.setItem(ISSUE_STORE_KEY, JSON.stringify(issues));
}

function deleteStoredIssue(id) {
  const issues = getStoredIssues().filter(i => i.id !== id);
  localStorage.setItem(ISSUE_STORE_KEY, JSON.stringify(issues));
}

// ── Auth & Session ────────────────────────────
function syncSessionToUI() {
  const session = Auth.getSession();
  if (!session) return;
  
  const nameEls = document.querySelectorAll('.profile-name, .admin-name, #nav-profile-name');
  const roleEls = document.querySelectorAll('.profile-role, .admin-role, #nav-profile-role');
  
  nameEls.forEach(el => el.textContent = session.name);
  roleEls.forEach(el => el.textContent = session.role);
}

// Run immediately for scripts loaded after DOM is ready,
// AND on DOMContentLoaded for scripts loaded in <head>
function initApp() {
  syncSessionToUI();
  document.body.classList.remove('is-loading');
}

if (document.readyState === 'loading') {
  document.addEventListener('DOMContentLoaded', initApp);
} else {
  initApp(); // DOM already ready
}

// ── Notification System ───────────────────────
(function initNotifications() {
  const stack = document.createElement('div');
  stack.className = 'notif-stack';
  stack.id = 'notif-stack';
  document.body.appendChild(stack);

  // Poll for notifications
  if (Auth.getSession()) {
    fetchBackendNotifications();
    setInterval(fetchBackendNotifications, 15000); // Check every 15s
  }
})();

async function fetchBackendNotifications() {
  try {
    const session = Auth.getSession();
    const notifs = await apiFetch(`${API_BASE}/notifications/my-notifications`);
    const unread = notifs.filter(n => !n.IsRead);
    
    // Update red dot
    const dots = document.querySelectorAll('.notif-dot');
    dots.forEach(dot => {
      dot.style.display = unread.length > 0 ? 'flex' : 'none';
      if (unread.length > 0) {
        dot.textContent = unread.length > 9 ? '9+' : unread.length;
      }
    });

    // Detect new notifications to show toast
    const lastCount = parseInt(sessionStorage.getItem('sc_last_notif_count') || '0');
    if (unread.length > lastCount) {
      // Find the newest ones
      const newNotifs = unread.slice(0, unread.length - lastCount);
      newNotifs.forEach(n => {
        showNotif(n.Title + ': ' + n.Message, 'info', 5000);
      });
    }
    sessionStorage.setItem('sc_last_notif_count', unread.length);

    // Update Sidebar Issues Badge (Admin/Staff only)
    if (session && session.role !== 'Citizen') {
      const issuesRaw = await apiFetch(`${API_BASE}/issues`);
      const issues = Array.isArray(issuesRaw) ? issuesRaw : (issuesRaw && Array.isArray(issuesRaw.value) ? issuesRaw.value : []);
      const pendingCount = issues.filter(i => {
         const s = i.Status || i.status;
         return s === 'Pending' || s === 'In Progress';
      }).length;
      
      const badge = document.getElementById('sidebar-issues-badge');
      if (badge) {
        if (pendingCount > 0) {
          badge.textContent = pendingCount;
          badge.style.display = 'inline-block';
        } else {
          badge.style.display = 'none';
        }
      }
    }
  } catch (err) {
    // silently fail polling
  }
}

function showNotif(message, type = 'info', duration = 3500) {
  const icons = { success: 'bi-check-circle-fill', error: 'bi-x-circle-fill', warning: 'bi-exclamation-triangle-fill', info: 'bi-info-circle-fill' };
  const stack = document.getElementById('notif-stack');
  const notif = document.createElement('div');
  notif.className = `notif notif-${type}`;
  notif.innerHTML = `<i class="bi ${icons[type] || icons.info}"></i><span>${message}</span>`;
  stack.appendChild(notif);
  setTimeout(() => {
    notif.classList.add('removing');
    notif.addEventListener('animationend', () => notif.remove());
  }, duration);
}

// ── Dark/Light Mode ───────────────────────────
(function initTheme() {
  const saved = localStorage.getItem('sc-theme') || 'light';
  applyTheme(saved);
})();

function applyTheme(theme) {
  document.documentElement.setAttribute('data-theme', theme);
  localStorage.setItem('sc-theme', theme);
  const btn = document.getElementById('theme-toggle');
  if (btn) {
    btn.querySelector('i').className = theme === 'dark' ? 'bi bi-sun-fill' : 'bi bi-moon-fill';
  }
}

function toggleTheme() {
  const current = document.documentElement.getAttribute('data-theme') || 'light';
  applyTheme(current === 'dark' ? 'light' : 'dark');
}

// ── Sidebar Toggle ────────────────────────────
(function initSidebar() {
  const sidebar   = document.getElementById('sidebar');
  const navbar    = document.getElementById('top-navbar');
  const content   = document.getElementById('main-content');
  const overlay   = document.getElementById('sidebar-overlay');
  const toggleBtn = document.getElementById('sidebar-toggle');

  if (!sidebar) return;

  const isMobile = () => window.innerWidth < 992;

  function openMobile() {
    sidebar.classList.add('mobile-open');
    overlay && overlay.classList.add('show');
  }
  function closeMobile() {
    sidebar.classList.remove('mobile-open');
    overlay && overlay.classList.remove('show');
  }
  function toggleDesktop() {
    sidebar.classList.toggle('collapsed');
    navbar  && navbar.classList.toggle('expanded');
    content && content.classList.toggle('expanded');
    localStorage.setItem('sc-sidebar-collapsed', sidebar.classList.contains('collapsed'));
  }

  // Restore desktop collapse state
  if (!isMobile() && localStorage.getItem('sc-sidebar-collapsed') === 'true') {
    sidebar.classList.add('collapsed');
    navbar  && navbar.classList.add('expanded');
    content && content.classList.add('expanded');
  }

  if (toggleBtn) {
    toggleBtn.addEventListener('click', () => {
      if (isMobile()) {
        sidebar.classList.contains('mobile-open') ? closeMobile() : openMobile();
      } else {
        toggleDesktop();
      }
    });
  }

  overlay && overlay.addEventListener('click', closeMobile);

  window.addEventListener('resize', () => {
    if (!isMobile()) { closeMobile(); }
  });
})();

// ── Active Nav Item ───────────────────────────
(function setActiveNav() {
  const page = window.location.pathname.split('/').pop() || 'index.html';
  document.querySelectorAll('.nav-item[data-page]').forEach(item => {
    if (item.dataset.page === page) item.classList.add('active');
  });
})();

// ── Spinner Helpers ───────────────────────────
function showTableSpinner(wrapperId) {
  const el = document.getElementById(wrapperId);
  if (!el) return;
  el.classList.add('table-loading');
  if (!el.querySelector('.sc-spinner-overlay')) {
    const ov = document.createElement('div');
    ov.className = 'sc-spinner-overlay';
    ov.innerHTML = '<div class="sc-spinner"></div>';
    el.appendChild(ov);
  }
}
function hideTableSpinner(wrapperId) {
  const el = document.getElementById(wrapperId);
  if (!el) return;
  el.classList.remove('table-loading');
  const ov = el.querySelector('.sc-spinner-overlay');
  if (ov) ov.remove();
}

function setButtonLoading(btn, loading) {
  if (!btn) return;
  if (loading) {
    btn.dataset.origText = btn.innerHTML;
    btn.innerHTML = '<div class="sc-spinner-inline"></div> Loading…';
    btn.disabled = true;
  } else {
    btn.innerHTML = btn.dataset.origText || btn.innerHTML;
    btn.disabled = false;
  }
}

// ── Modal Helpers ─────────────────────────────
function openModal(id) {
  const el = document.getElementById(id);
  if (el) el.classList.add('show');
}
function closeModal(id) {
  const el = document.getElementById(id);
  if (el) el.classList.remove('show');
}

// Close modal on backdrop click
document.addEventListener('click', e => {
  if (e.target.classList.contains('sc-modal-backdrop')) {
    e.target.classList.remove('show');
  }
});
// Close modal on Escape
document.addEventListener('keydown', e => {
  if (e.key === 'Escape') {
    document.querySelectorAll('.sc-modal-backdrop.show').forEach(m => m.classList.remove('show'));
  }
});

// ── Badge Renderers ───────────────────────────
function priorityBadge(priority) {
  const map = {
    High:   { cls: 'badge-high',   icon: '🔥' },
    Medium: { cls: 'badge-medium', icon: '🔮' },
    Low:    { cls: 'badge-low',    icon: '🧊' },
  };
  const v = map[priority] || { cls: 'badge-low', icon: '⚪' };
  return `<span class="badge-priority ${v.cls}">${v.icon} ${priority}</span>`;
}

function statusBadge(status) {
  const map = {
    Pending:      { cls: 'badge-pending',     icon: '⏳' },
    'In Progress':{ cls: 'badge-in-progress', icon: '🔧' },
    Resolved:     { cls: 'badge-resolved',    icon: '✅' },
  };
  const v = map[status] || { cls: 'badge-pending', icon: '❓' };
  return `<span class="badge-status ${v.cls}">${v.icon} ${status}</span>`;
}

function roleBadge(role) {
  const cls = role === 'Admin' ? 'badge-admin' : 'badge-staff';
  const icon = role === 'Admin' ? '👑' : '🧑‍💼';
  return `<span class="badge-priority ${cls}">${icon} ${role}</span>`;
}

// ── Format Date ───────────────────────────────
function fmtDate(dateStr) {
  const d = new Date(dateStr);
  return d.toLocaleDateString('en-GB', { day: '2-digit', month: 'short', year: 'numeric' });
}

// ── Escape HTML ───────────────────────────────
function esc(v) {
  if (v == null) return '';
  return String(v).replace(/&/g,'&amp;').replace(/</g,'&lt;').replace(/>/g,'&gt;').replace(/"/g,'&quot;');
}

// ── Expose globals ────────────────────────────
window.SC = {
  API_BASE, apiFetch,
  showNotif, openModal, closeModal,
  showTableSpinner, hideTableSpinner, setButtonLoading,
  priorityBadge, statusBadge, roleBadge,
  fmtDate, esc, toggleTheme
};
