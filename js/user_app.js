/* =============================================
   USER SHARED UTILITIES — user_app.js
   Smart City User Profile Panel
   ============================================= */
// NOTE: API_BASE is declared in auth.js (loaded first) — do NOT redeclare here.

// ── Shared apiFetch with JWT ───────────────────
async function apiFetch(endpoint, options = {}) {
  const session = Auth.getSession();
  const headers = { 
    'Content-Type': 'application/json',
    ...(session && session.token ? { 'Authorization': `Bearer ${session.token}` } : {}),
    ...options.headers 
  };
  const response = await fetch(endpoint, { ...options, headers });
  if (!response.ok) {
    if (response.status === 401) Auth.logout();
    const error = await response.json().catch(() => ({ message: 'API request failed.' }));
    throw new Error(error.message || 'API request failed.');
  }
  return response.status === 204 ? null : response.json();
}

// ── Get current logged-in user from session ────
function getCurrentUser() {
  return Auth.getSession();
}

// ── Export ────────────────────────────────────
window.SCU = {
  API_BASE,
  apiFetch,
  getCurrentUser,
  showNotif, toggleTheme,
  openModal, closeModal,
  showSpinner, hideSpinner, setBtnLoading,
  priorityBadge, statusBadge,
  fmtDate, esc,
  markRead, markAllRead
};

// ── Auth & Session → Sync UI ──────────────────
function syncSessionToUI() {
  const session = getCurrentUser();
  if (!session) return;

  // Name
  document.querySelectorAll('.profile-name, #nav-profile-name, #profile-name-display')
    .forEach(el => { if(el) el.textContent = session.name || ''; });

  // Role/badge
  document.querySelectorAll('.profile-role, #nav-profile-role')
    .forEach(el => { if(el) el.textContent = session.role || 'Citizen'; });

  // Email
  document.querySelectorAll('#profile-email').forEach(el => {
    el.textContent = session.email || '';
  });

  // User ID (formatted)
  const idEl = document.getElementById('profile-id-display');
  if (idEl && session.id) {
    const shortId = String(session.id).split('-')[0].toUpperCase();
    idEl.textContent = `USR-${shortId}`;
  }

  // Avatar initials fallback
  document.querySelectorAll('.avatar-initials').forEach(el => {
    const parts = String(session.name || 'U').split(' ');
    el.textContent = (parts[0][0] + (parts[1] ? parts[1][0] : '')).toUpperCase();
  });
}

syncSessionToUI();
document.body.classList.remove('is-loading');

// ── Notification System ───────────────────────
let allNotifs = [];

(function initNotifications() {
  if (document.getElementById('notif-stack')) return;
  const stack = document.createElement('div');
  stack.className = 'notif-stack';
  stack.id = 'notif-stack';
  document.body.appendChild(stack);

  // Toggle dropdown
  document.addEventListener('click', e => {
    const btn = document.getElementById('notif-btn');
    const drop = document.getElementById('notif-dropdown');
    if (!btn || !drop) return;
    
    if (btn.contains(e.target)) {
      drop.classList.toggle('show');
    } else if (!drop.contains(e.target)) {
      drop.classList.remove('show');
    }
  });

  // Poll for notifications
  if (Auth.getSession()) {
    fetchBackendNotifications();
    setInterval(fetchBackendNotifications, 15000); // Check every 15s
  }
})();

async function fetchBackendNotifications() {
  try {
    const notifs = await apiFetch(`${API_BASE}/notifications/my-notifications`);
    allNotifs = notifs;
    const unread = notifs.filter(n => !n.IsRead);
    
    // Update red dot
    const dots = document.querySelectorAll('.notif-dot');
    dots.forEach(dot => {
      dot.style.display = unread.length > 0 ? 'flex' : 'none';
      if (unread.length > 0) {
        dot.textContent = unread.length > 9 ? '9+' : unread.length;
      }
    });

    renderNotifList(notifs);

  } catch (err) {
    // silently fail polling
  }
}

function renderNotifList(notifs) {
  const list = document.getElementById('notif-list');
  if (!list) return;

  if (!notifs.length) {
    list.innerHTML = '<div class="notif-empty">No notifications yet.</div>';
    return;
  }

  list.innerHTML = notifs.map(n => `
    <div class="notif-item ${n.IsRead ? '' : 'unread'}" onclick="SCU.markRead('${n.Id}')">
      <div class="notif-item-icon"><i class="bi bi-info-circle"></i></div>
      <div class="notif-item-content">
        <div class="notif-item-title">${esc(n.Title)}</div>
        <div class="notif-item-msg">${esc(n.Message)}</div>
        <div class="notif-item-time">${fmtTimeAgo(n.CreatedAt)}</div>
      </div>
    </div>
  `).join('');
}

async function markRead(id) {
  try {
    await apiFetch(`${API_BASE}/notifications/${id}/read`, { method: 'PUT' });
    fetchBackendNotifications();
  } catch (err) {
    showNotif('Failed to mark notification as read', 'error');
  }
}

async function markAllRead() {
  const unread = allNotifs.filter(n => !n.IsRead);
  for (const n of unread) {
    await apiFetch(`${API_BASE}/notifications/${n.Id}/read`, { method: 'PUT' });
  }
  fetchBackendNotifications();
}

function fmtTimeAgo(dateStr) {
  const diff = Date.now() - new Date(dateStr).getTime();
  const mins = Math.floor(diff / 60000);
  if (mins < 1)  return 'just now';
  if (mins < 60) return mins + 'm ago';
  const hrs = Math.floor(mins / 60);
  if (hrs < 24)  return hrs + 'h ago';
  return Math.floor(hrs / 24) + 'd ago';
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
function applyTheme(theme) {
  document.documentElement.setAttribute('data-theme', theme);
  localStorage.setItem('sc-theme', theme);
  const btn = document.getElementById('theme-toggle');
  if (btn) btn.querySelector('i').className = theme === 'dark' ? 'bi bi-sun-fill' : 'bi bi-moon-fill';
}
function toggleTheme() {
  const current = document.documentElement.getAttribute('data-theme') || 'light';
  applyTheme(current === 'dark' ? 'light' : 'dark');
}
(function initTheme() { applyTheme(localStorage.getItem('sc-theme') || 'light'); })();

// ── Sidebar Toggle ────────────────────────────
(function initSidebar() {
  const sidebar   = document.getElementById('sidebar');
  const navbar    = document.getElementById('top-navbar');
  const content   = document.getElementById('main-content');
  const overlay   = document.getElementById('sidebar-overlay');
  const toggleBtn = document.getElementById('sidebar-toggle');
  if (!sidebar) return;
  const isMobile = () => window.innerWidth < 992;
  const openMobile  = () => { sidebar.classList.add('mobile-open'); overlay && overlay.classList.add('show'); };
  const closeMobile = () => { sidebar.classList.remove('mobile-open'); overlay && overlay.classList.remove('show'); };
  const toggleDesktop = () => {
    sidebar.classList.toggle('collapsed');
    navbar  && navbar.classList.toggle('expanded');
    content && content.classList.toggle('expanded');
    localStorage.setItem('sc-sidebar-collapsed', sidebar.classList.contains('collapsed'));
  };
  if (toggleBtn) {
    toggleBtn.addEventListener('click', () => isMobile() ? (sidebar.classList.contains('mobile-open') ? closeMobile() : openMobile()) : toggleDesktop());
  }
  overlay && overlay.addEventListener('click', closeMobile);
  if (!isMobile() && localStorage.getItem('sc-sidebar-collapsed') === 'true') {
    sidebar.classList.add('collapsed');
    navbar  && navbar.classList.add('expanded');
    content && content.classList.add('expanded');
  }
})();

// ── Active Nav ────────────────────────────────
(function setActiveNav() {
  const page = window.location.pathname.split('/').pop() || 'index.html';
  document.querySelectorAll('.nav-item[data-page]').forEach(item => {
    if (item.getAttribute('data-page') === page) item.classList.add('active');
  });
})();

// ── UI Helpers ────────────────────────────────
function showSpinner(wrapperId) {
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
function hideSpinner(wrapperId) {
  const el = document.getElementById(wrapperId);
  if (!el) return;
  el.classList.remove('table-loading');
  const ov = el.querySelector('.sc-spinner-overlay');
  if (ov) ov.remove();
}
function setBtnLoading(btn, loading) {
  if (!btn) return;
  if (loading) { btn.dataset.orig = btn.innerHTML; btn.innerHTML = '<div class="sc-spinner-inline"></div> Loading...'; btn.disabled = true; }
  else { btn.innerHTML = btn.dataset.orig || btn.innerHTML; btn.disabled = false; }
}

// ── Badge Helpers ─────────────────────────────
function priorityBadge(priority) {
  const map = { High: 'badge-high', Medium: 'badge-medium', Low: 'badge-low' };
  const icons = { High: '🔥', Medium: '🔮', Low: '🧊' };
  return `<span class="badge-priority ${map[priority] || 'badge-low'}">${icons[priority] || '⚪'} ${priority}</span>`;
}
function statusBadge(status) {
  const map = { Pending: 'badge-pending', 'In Progress': 'badge-in-progress', Resolved: 'badge-resolved' };
  const icons = { Pending: '⏳', 'In Progress': '🔧', Resolved: '✅' };
  return `<span class="badge-status ${map[status] || 'badge-pending'}">${icons[status] || '❓'} ${status}</span>`;
}

// ── Formatters ────────────────────────────────
function fmtDate(dateStr) {
  return new Date(dateStr).toLocaleDateString('en-GB', { day: '2-digit', month: 'short', year: 'numeric' });
}
function esc(str) {
  if (!str) return '';
  return String(str).replace(/[&<>"']/g, m => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[m]));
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
document.addEventListener('click', e => {
  if (e.target.classList.contains('sc-modal-backdrop')) e.target.classList.remove('show');
});
document.addEventListener('keydown', e => {
  if (e.key === 'Escape') document.querySelectorAll('.sc-modal-backdrop.show').forEach(m => m.classList.remove('show'));
});


