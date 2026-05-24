/* =============================================
   USER ISSUES LOGIC — user_issues.js
   ============================================= */
'use strict';

// Access SCU lazily so we never crash at load time
function getBase() { return (window.SCU && SCU.API_BASE) || window.API_BASE || 'http://localhost:5001/api'; }

let userIssues = [];
let deletingId = null;
let currentFiltered = [];

// ── Render Table ──────────────────────────────
function renderIssues(data) {
  const tbody = document.getElementById('user-issues-tbody');
  if (!tbody) return;

  if (!data || !data.length) {
    tbody.innerHTML = '<tr><td colspan="7"><div class="empty-state"><i class="bi bi-search"></i> No issues found. Report your first one!</div></td></tr>';
    return;
  }

  const esc = s => String(s || '').replace(/[&<>"']/g, m => ({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[m]));

  const priorityBadge = p => {
    const map = { High: 'badge-high', Medium: 'badge-medium', Low: 'badge-low' };
    const icons = { High: '🔥', Medium: '🔮', Low: '🧊' };
    return `<span class="badge-priority ${map[p] || 'badge-low'}">${icons[p] || '⚪'} ${p}</span>`;
  };

  const statusBadge = s => {
    const map = { Pending: 'badge-pending', 'In Progress': 'badge-in-progress', Resolved: 'badge-resolved' };
    const icons = { Pending: '⏳', 'In Progress': '🔧', Resolved: '✅' };
    return `<span class="badge-status ${map[s] || 'badge-pending'}">${icons[s] || '❓'} ${s}</span>`;
  };

  const fmtDate = d => d ? new Date(d).toLocaleDateString('en-GB', { day: '2-digit', month: 'short', year: 'numeric' }) : '—';

  tbody.innerHTML = data.map((iss, i) => `
    <tr style="animation: cardEntrance 0.3s ease ${i * 0.05}s both">
      <td><span class="fw-700 text-primary" style="font-size:0.78rem">${esc(String(iss.id || '').split('-')[0].toUpperCase())}</span></td>
      <td>${esc(iss.type)}</td>
      <td>${esc(iss.area)}</td>
      <td>${priorityBadge(iss.priority)}</td>
      <td>${statusBadge(iss.status)}</td>
      <td class="text-muted">${fmtDate(iss.date)}</td>
      <td>
        <button class="sc-btn sc-btn-sm sc-btn-danger" onclick="openDeleteConfirm('${iss.id}')" title="Delete"><i class="bi bi-trash-fill"></i></button>
      </td>
    </tr>
  `).join('');
}

// ── Filtering ─────────────────────────────────
function applyFilters() {
  const search   = (document.getElementById('user-iss-search')?.value   || '').toLowerCase();
  const priority = document.getElementById('user-iss-priority')?.value  || '';
  const status   = document.getElementById('user-iss-status')?.value    || '';

  currentFiltered = userIssues.filter(i => {
    const matchSearch   = !search   || [i.id, i.type, i.area, i.desc].some(v => v && String(v).toLowerCase().includes(search));
    const matchPriority = !priority || i.priority === priority;
    const matchStatus   = !status   || i.status   === status;
    return matchSearch && matchPriority && matchStatus;
  });

  renderIssues(currentFiltered);
}

// ── Delete ────────────────────────────────────
function openDeleteConfirm(id) {
  deletingId = id;
  const modal = document.getElementById('delete-confirm-modal');
  if (modal) modal.classList.add('show');
}

async function confirmDelete() {
  if (!deletingId) return;
  const btn = document.getElementById('confirm-delete-btn');
  if (btn) { btn.disabled = true; btn.textContent = 'Deleting...'; }

  try {
    const session = Auth.getSession();
    const res = await fetch(getBase() + '/issues/' + deletingId, {
      method: 'DELETE',
      headers: { 'Authorization': 'Bearer ' + (session ? session.token : '') }
    });

    const modal = document.getElementById('delete-confirm-modal');
    if (modal) modal.classList.remove('show');

    if (res.ok || res.status === 204) {
      if (window.SCU && SCU.showNotif) SCU.showNotif('Report deleted.', 'info');
      loadMyIssues();
    } else {
      alert('Could not delete: server returned ' + res.status);
    }
  } catch (err) {
    alert('Error deleting: ' + err.message);
  } finally {
    if (btn) { btn.disabled = false; btn.textContent = 'Yes, Delete'; }
    deletingId = null;
  }
}

// ── Data Loading ──────────────────────────────
async function loadMyIssues() {
  const wrap = document.getElementById('user-issues-table-wrap');
  const tbody = document.getElementById('user-issues-tbody');
  if (tbody) tbody.innerHTML = '<tr><td colspan="7"><div class="empty-state"><i class="bi bi-hourglass-split"></i> Loading...</div></td></tr>';

  try {
    const session = Auth.getSession();
    if (!session) { window.location.href = '/login.html'; return; }

    const res = await fetch(getBase() + '/issues/my-issues', {
      headers: { 'Authorization': 'Bearer ' + session.token }
    });

    if (!res.ok) throw new Error('Server error ' + res.status);
    const data = await res.json();
    // Backend may return { value: [...] } or a plain array
    const issues = Array.isArray(data) ? data : (data && Array.isArray(data.value) ? data.value : []);

    // Map response fields (PascalCase from backend)
    userIssues = issues.map(i => ({
      id:       i.IssueID  || i.issueID  || i.id,
      type:     i.Type     || i.type,
      area:     i.Area     || i.area,
      priority: i.Priority || i.priority,
      status:   i.Status   || i.status,
      date:     i.DateReported || i.dateReported,
      desc:     i.Description  || i.description
    }));

    applyFilters();

  } catch (err) {
    console.error('loadMyIssues error:', err);
    const tbody = document.getElementById('user-issues-tbody');
    if (tbody) tbody.innerHTML = `<tr><td colspan="7"><div class="empty-state" style="color:var(--danger)"><i class="bi bi-exclamation-circle"></i> ${err.message}</div></td></tr>`;
  }
}

// ── Init ──────────────────────────────────────
['user-iss-search', 'user-iss-priority', 'user-iss-status'].forEach(id => {
  const el = document.getElementById(id);
  if (el) el.addEventListener('input', applyFilters);
});

// Make globals available
window.openDeleteConfirm = openDeleteConfirm;
window.confirmDelete     = confirmDelete;

loadMyIssues();
