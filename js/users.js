/* =============================================
   ADMIN USERS MANAGEMENT — users.js v14
   ============================================= */
'use strict';

const getBase = () => window.API_BASE || 'http://localhost:5001/api';

async function uFetch(path, opts = {}) {
  const session = window.Auth ? Auth.getSession() : null;
  const token = session ? session.token : '';
  
  if (!token) {
    if (window.Auth) Auth.logout();
    throw new Error('Not logged in.');
  }

  const res = await fetch(getBase() + path, {
    ...opts,
    headers: {
      'Content-Type': 'application/json',
      'Authorization': 'Bearer ' + token,
      ...(opts.headers || {})
    }
  });
  
  if (res.status === 401) {
    if (window.Auth) Auth.logout();
    throw new Error('Session expired.');
  }

  if (!res.ok) {
    const errorBody = await res.json().catch(() => ({}));
    throw new Error(errorBody.message || `Error ${res.status}`);
  }
  return res.status === 204 ? null : res.json();
}

let usersData = [];
let editingUserId = null;
let deleteUserTarget = null;

function userRoleBadge(role) {
  const map = { Admin: ['#7c3aed','👑'], Citizen: ['#0369a1','🧑‍🤝‍🧑'], Staff: ['#047857','🧑‍💼'] };
  const [color, icon] = map[role] || ['#64748b','👤'];
  return `<span style="display:inline-flex;align-items:center;gap:4px;padding:3px 10px;border-radius:20px;background:${color}22;color:${color};font-size:0.78rem;font-weight:600">${icon} ${role}</span>`;
}

function renderUsersTable(data) {
  const tbody = document.getElementById('users-tbody');
  if (!tbody) return;

  if (!data || !data.length) {
    tbody.innerHTML = `<tr><td colspan="6"><div class="empty-state"><i class="bi bi-people"></i> No users found.</div></td></tr>`;
    return;
  }

  const esc = v => String(v == null ? '' : v).replace(/[&<>"']/g, m => ({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[m]));
  const fmtDate = d => d ? new Date(d).toLocaleDateString('en-GB', {day:'2-digit',month:'short',year:'numeric'}) : '—';

  tbody.innerHTML = data.map((u, i) => {
    const initials = (u.name || '?').split(' ').map(w => w[0]).join('').toUpperCase().slice(0,2);
    const isActive = u.status === 'Active';
    return `
    <tr style="animation: cardEntrance 0.35s ease ${i * 0.05}s both">
      <td>
        <div class="d-flex align-center gap-8">
          <div style="width:36px;height:36px;border-radius:50%;background:var(--primary);color:#fff;display:flex;align-items:center;justify-content:center;font-weight:700;font-size:0.8rem;flex-shrink:0">${esc(initials)}</div>
          <div>
            <div class="fw-600">${esc(u.name)}</div>
            <div class="text-muted" style="font-size:0.75rem">${esc(u.email)}</div>
          </div>
        </div>
      </td>
      <td>${userRoleBadge(u.role)}</td>
      <td>
        <span class="badge-status ${isActive ? 'badge-resolved' : 'badge-pending'}">
          ${isActive ? '✅ Active' : '⏸️ Inactive'}
        </span>
      </td>
      <td class="text-muted" style="font-size:0.82rem">${fmtDate(u.joined)}</td>
      <td class="text-muted" style="font-size:0.82rem">${fmtDate(u.lastLogin)}</td>
      <td>
        <div class="d-flex gap-8">
          <button class="sc-btn sc-btn-sm sc-btn-primary" onclick="openEditUserModal('${esc(u.id)}')" title="Edit"><i class="bi bi-pencil-fill"></i></button>
          <button class="sc-btn sc-btn-sm sc-btn-danger" onclick="openDeleteUserModal('${esc(u.id)}')" title="Delete"><i class="bi bi-trash-fill"></i></button>
        </div>
      </td>
    </tr>`;
  }).join('');
}

function updateKPIs(data) {
  const admins   = data.filter(u => u.role === 'Admin').length;
  const citizens = data.filter(u => u.role === 'Citizen').length;
  const active   = data.filter(u => u.status === 'Active').length;
  const inactive = data.filter(u => u.status === 'Inactive').length;

  const set = (id, val) => { const el = document.getElementById(id); if (el) el.textContent = val; };
  set('kpi-admins',   admins);
  set('kpi-citizens', citizens);
  set('kpi-active',   active);
  set('kpi-inactive', inactive);
}

function applyUserFilters() {
  const search = (document.getElementById('user-search')?.value || '').toLowerCase();
  const role   = document.getElementById('user-role-filter')?.value || '';

  const filtered = usersData.filter(u => {
    const ms = !search || [u.name, u.email].some(v => v && v.toLowerCase().includes(search));
    const mr = !role   || u.role === role;
    return ms && mr;
  });

  renderUsersTable(filtered);
  const cnt = document.getElementById('users-count');
  if (cnt) cnt.textContent = filtered.length + ' users';
}

// ── Modals ────────────────────────────────────
function openAddUserModal() {
  console.log("Opening Add User Modal...");
  editingUserId = null;
  const title = document.getElementById('user-modal-title');
  const form  = document.getElementById('user-form');
  const passGroup = document.getElementById('user-password-group');
  
  if (title) title.textContent = 'Add New User';
  if (form) form.reset();
  if (passGroup) passGroup.style.display = 'block';
  
  const modal = document.getElementById('user-modal');
  if (modal) modal.classList.add('show');
}

function openEditUserModal(id) {
  const u = usersData.find(u => u.id === id);
  if (!u) return;
  editingUserId = id;
  
  const title = document.getElementById('user-modal-title');
  if (title) title.textContent = 'Edit User';
  
  document.getElementById('user-name').value   = u.name || '';
  document.getElementById('user-email').value  = u.email || '';
  document.getElementById('user-role').value   = u.role || 'Citizen';
  document.getElementById('user-status').value = u.status || 'Active';
  
  const passGroup = document.getElementById('user-password-group');
  if (passGroup) passGroup.style.display = 'none';
  
  document.getElementById('user-modal')?.classList.add('show');
}

async function saveUser() {
  const btn = document.getElementById('save-user-btn');
  const name  = (document.getElementById('user-name')?.value || '').trim();
  const email = (document.getElementById('user-email')?.value || '').trim();
  const role  = document.getElementById('user-role')?.value;
  const isActive = document.getElementById('user-status')?.value === 'Active';
  const password = document.getElementById('user-password')?.value || '';

  if (!name || !email) { 
    if (window.SC && SC.showNotif) SC.showNotif('Name and Email are required.', 'warning'); 
    return; 
  }

  if (btn) { btn.disabled = true; btn.innerHTML = '<div class="sc-spinner-inline"></div> Saving…'; }
  try {
    if (editingUserId) {
      await uFetch('/users/' + editingUserId, { method: 'PUT', body: JSON.stringify({ FullName: name, Email: email, Role: role, IsActive: isActive }) });
      if (window.SC) SC.showNotif('User updated!', 'success');
    } else {
      if (password.length < 6) { 
        if (window.SC) SC.showNotif('Password must be at least 6 characters.', 'warning'); 
        if (btn) { btn.disabled = false; btn.innerHTML = '<i class="bi bi-check-lg"></i> Save User'; }
        return; 
      }
      await uFetch('/users', { method: 'POST', body: JSON.stringify({ FullName: name, Email: email, Role: role, Password: password }) });
      if (window.SC) SC.showNotif('User added!', 'success');
    }
    document.getElementById('user-modal')?.classList.remove('show');
    editingUserId = null;
    loadUsers();
  } catch(err) {
    if (window.SC) SC.showNotif('Save failed: ' + err.message, 'error');
  } finally {
    if (btn) { btn.disabled = false; btn.innerHTML = '<i class="bi bi-check-lg"></i> Save User'; }
  }
}

function openDeleteUserModal(id) {
  deleteUserTarget = id;
  const u = usersData.find(u => u.id === id);
  const el = document.getElementById('delete-user-name');
  if (el) el.textContent = u ? u.name : id;
  document.getElementById('delete-user-modal')?.classList.add('show');
}

async function confirmDeleteUser() {
  if (!deleteUserTarget) return;
  const btn = document.getElementById('confirm-delete-user-btn');
  if (btn) { btn.disabled = true; btn.innerHTML = '<div class="sc-spinner-inline"></div> Removing…'; }
  try {
    await uFetch('/users/' + deleteUserTarget, { method: 'DELETE' });
    if (window.SC) SC.showNotif('User removed.', 'success');
    document.getElementById('delete-user-modal')?.classList.remove('show');
    loadUsers();
  } catch(err) {
    if (window.SC) SC.showNotif('Delete failed: ' + err.message, 'error');
  } finally {
    if (btn) { btn.disabled = false; btn.innerHTML = '<i class="bi bi-person-x-fill"></i> Remove User'; }
    deleteUserTarget = null;
  }
}

async function loadUsers() {
  const tbody = document.getElementById('users-tbody');
  if (tbody) tbody.innerHTML = `<tr><td colspan="6"><div class="empty-state"><i class="bi bi-hourglass-split sc-spin"></i> Loading users…</div></td></tr>`;

  try {
    const raw = await uFetch('/users');
    const list = Array.isArray(raw) ? raw : (raw && raw.value ? raw.value : []);

    usersData = list.map(u => ({
      id:        u.Id        || u.id,
      name:      u.FullName  || u.fullName  || '—',
      email:     u.Email     || u.email     || '—',
      role:      u.Role      || u.role      || 'Citizen',
      status:    u.IsActive  ?? u.isActive  ? 'Active' : 'Inactive',
      joined:    u.CreatedAt || u.createdAt,
      lastLogin: u.LastLogin || u.lastLogin
    }));

    updateKPIs(usersData);
    applyUserFilters();
  } catch(err) {
    console.error('loadUsers error:', err);
    if (tbody) tbody.innerHTML = `<tr><td colspan="6"><div class="empty-state text-danger"><i class="bi bi-exclamation-circle"></i> ${err.message}</div></td></tr>`;
  }
}

// Wire up globals
window.openAddUserModal    = openAddUserModal;
window.openEditUserModal   = openEditUserModal;
window.saveUser            = saveUser;
window.openDeleteUserModal = openDeleteUserModal;
window.confirmDeleteUser   = confirmDeleteUser;

// Events
['user-search','user-role-filter'].forEach(id => {
  document.getElementById(id)?.addEventListener('input', applyUserFilters);
});

// Run
if (document.readyState === 'loading') {
  document.addEventListener('DOMContentLoaded', () => {
    loadUsers();
    if (new URLSearchParams(window.location.search).get('add') === '1') {
       window.history.replaceState({}, document.title, window.location.pathname);
       openAddUserModal();
    }
  });
} else {
  loadUsers();
  if (new URLSearchParams(window.location.search).get('add') === '1') {
     window.history.replaceState({}, document.title, window.location.pathname);
     openAddUserModal();
  }
}
