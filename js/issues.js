/* =============================================
   ADMIN ISSUES MANAGEMENT — issues.js v10
   Uses raw fetch() — zero SC dependency at load time
   ============================================= */
'use strict';

const ADMIN_API = window.API_BASE || 'http://localhost:5001/api';

function adminFetch(path, opts) {
  const session = Auth.getSession();
  const token   = session ? session.token : '';
  return fetch(ADMIN_API + path, {
    ...opts,
    headers: {
      'Content-Type': 'application/json',
      'Authorization': 'Bearer ' + token,
      ...(opts && opts.headers)
    }
  }).then(res => {
    if (!res.ok) return res.json().catch(() => ({})).then(e => { throw new Error(e.message || 'Error ' + res.status); });
    return res.status === 204 ? null : res.json();
  });
}

function toast(msg, type) {
  // Use SC.showNotif if available, else alert
  if (window.SC && SC.showNotif) SC.showNotif(msg, type);
  else console.log('[' + (type || 'info') + '] ' + msg);
}

let allIssues    = [];
let filteredData = [];
let editingId    = null;
let deleteTarget = null;

// ── Render ────────────────────────────────────
function renderTable(data) {
  const tbody = document.getElementById('issues-tbody');
  if (!tbody) return;

  if (!data || !data.length) {
    tbody.innerHTML = `<tr><td colspan="9"><div class="empty-state"><i class="bi bi-inbox"></i> No issues found.</div></td></tr>`;
    const cnt = document.getElementById('issues-count');
    if (cnt) cnt.textContent = '0 issues';
    return;
  }

  const esc = v => String(v == null ? '' : v).replace(/[&<>"']/g, m => ({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[m]));
  const fmtDate = d => d ? new Date(d).toLocaleDateString('en-GB',{day:'2-digit',month:'short',year:'numeric'}) : '—';
  const pBadge = p => { const c={High:'badge-high',Medium:'badge-medium',Low:'badge-low'}; const i={High:'🔥',Medium:'🔮',Low:'🧊'}; return `<span class="badge-priority ${c[p]||'badge-low'}">${i[p]||'⚪'} ${p||'—'}</span>`; };
  const sBadge = s => { const c={Pending:'badge-pending','In Progress':'badge-in-progress',Resolved:'badge-resolved'}; const i={Pending:'⏳','In Progress':'🔧',Resolved:'✅'}; return `<span class="badge-status ${c[s]||'badge-pending'}">${i[s]||'❓'} ${s||'—'}</span>`; };

  tbody.innerHTML = data.map((iss, idx) => `
    <tr style="animation: cardEntrance 0.35s ease ${idx*0.04}s both">
      <td><span class="fw-600 text-primary" style="font-size:0.78rem">${esc(String(iss.id||'').split('-')[0].toUpperCase())}</span></td>
      <td>${esc(iss.type)}</td>
      <td>${esc(iss.area)}</td>
      <td>
        <select class="sc-input sc-select" style="padding:4px 8px;font-size:0.8rem"
                onchange="inlineUpdatePriority('${esc(iss.id)}',this.value)">
          ${['High','Medium','Low'].map(p=>`<option value="${p}"${iss.priority===p?' selected':''}>${p}</option>`).join('')}
        </select>
      </td>
      <td>
        <select class="sc-input sc-select" style="padding:4px 8px;font-size:0.8rem"
                onchange="inlineUpdateStatus('${esc(iss.id)}',this.value)">
          ${['Pending','In Progress','Resolved'].map(s=>`<option value="${s}"${iss.status===s?' selected':''}>${s}</option>`).join('')}
        </select>
      </td>
      <td>${pBadge(iss.priority)}</td>
      <td>${sBadge(iss.status)}</td>
      <td class="text-muted" style="font-size:0.82rem">${fmtDate(iss.date)}</td>
      <td>
        <div class="d-flex gap-8">
          <button class="sc-btn sc-btn-sm sc-btn-primary" onclick="openEditModal('${esc(iss.id)}')" title="Edit"><i class="bi bi-pencil-fill"></i></button>
          <button class="sc-btn sc-btn-sm sc-btn-danger" onclick="openDeleteModal('${esc(iss.id)}')" title="Delete"><i class="bi bi-trash-fill"></i></button>
        </div>
      </td>
    </tr>
  `).join('');

  const cnt = document.getElementById('issues-count');
  if (cnt) cnt.textContent = data.length + ' issues';
}

// ── Inline Updates ────────────────────────────
function inlineUpdatePriority(id, value) {
  patchIssue(id, { Priority: value }, null);
}

function inlineUpdateStatus(id, value) {
  patchIssue(id, { Status: value }, function() {
    if (value === 'Resolved') toast('Issue resolved — citizen notified! ✅', 'success');
    else toast('Status updated to "' + value + '"', 'info');
  });
}

async function patchIssue(id, fields, callback) {
  const issue = allIssues.find(i => i.id === id);
  if (!issue) return;
  const payload = {
    Type:        issue.type,
    Area:        issue.area,
    Priority:    fields.Priority || issue.priority,
    Status:      fields.Status   || issue.status,
    Description: issue.desc || ''
  };
  try {
    await adminFetch('/issues/' + id, { method: 'PUT', body: JSON.stringify(payload) });
    issue.priority = payload.Priority;
    issue.status   = payload.Status;
    renderTable(filteredData);
    if (callback) callback();
  } catch(err) {
    toast('Update failed: ' + err.message, 'error');
  }
}

// ── Edit Modal ────────────────────────────────
function openEditModal(id) {
  const iss = allIssues.find(i => i.id === id);
  if (!iss) return;
  editingId = id;
  const set = (elId, val) => { const el = document.getElementById(elId); if(el) el.value = val || ''; };
  document.getElementById('issue-modal-title').textContent = 'Edit Issue';
  set('issue-id-field', iss.id);
  set('issue-type', iss.type);
  set('issue-area', iss.area);
  set('issue-priority', iss.priority);
  set('issue-status', iss.status);
  set('issue-description', iss.desc);
  const modal = document.getElementById('issue-modal');
  if (modal) modal.classList.add('show');
}


async function saveIssue() {
  const btn   = document.getElementById('save-issue-btn');
  const type  = (document.getElementById('issue-type')?.value || '').trim();
  const area  = (document.getElementById('issue-area')?.value || '').trim();
  const newStatus = document.getElementById('issue-status')?.value;
  if (!type || !area) { toast('Type and Area are required.', 'warning'); return; }

  const payload = {
    Title: type, Type: type, Area: area,
    Priority: document.getElementById('issue-priority')?.value,
    Status: newStatus,
    Description: (document.getElementById('issue-description')?.value || '').trim()
  };

  if (btn) { btn.disabled = true; btn.innerHTML = '<div class="sc-spinner-inline"></div> Saving…'; }
  try {
    if (editingId) {
      await adminFetch('/issues/' + editingId, { method: 'PUT', body: JSON.stringify(payload) });
      toast('Issue updated!', 'success');
      if (newStatus === 'Resolved') toast('Citizen has been notified! 🔔', 'info');
    } else {
      await adminFetch('/issues', { method: 'POST', body: JSON.stringify(payload) });
      toast('Issue added!', 'success');
    }
    document.getElementById('issue-modal')?.classList.remove('show');
    editingId = null;
    loadIssues();
  } catch(err) {
    toast('Save failed: ' + err.message, 'error');
  } finally {
    if (btn) { btn.disabled = false; btn.innerHTML = '<i class="bi bi-check-lg"></i> Save Issue'; }
  }
}

// ── Delete Modal ──────────────────────────────
function openDeleteModal(id) {
  deleteTarget = id;
  const el = document.getElementById('delete-issue-id');
  if (el) el.textContent = String(id).split('-')[0].toUpperCase();
  document.getElementById('delete-modal')?.classList.add('show');
}

async function confirmDelete() {
  if (!deleteTarget) return;
  const btn = document.getElementById('confirm-delete-btn');
  if (btn) { btn.disabled = true; btn.innerHTML = '<div class="sc-spinner-inline"></div> Deleting…'; }
  try {
    await adminFetch('/issues/' + deleteTarget, { method: 'DELETE' });
    toast('Issue deleted', 'success');
    document.getElementById('delete-modal')?.classList.remove('show');
    loadIssues();
  } catch(err) {
    toast('Delete failed: ' + err.message, 'error');
  } finally {
    if (btn) { btn.disabled = false; btn.innerHTML = '<i class="bi bi-trash3-fill"></i> Delete'; }
    deleteTarget = null;
  }
}

// ── Filters ───────────────────────────────────
function applyIssueFilters() {
  const search   = (document.getElementById('iss-search')?.value || '').toLowerCase();
  const priority = document.getElementById('iss-priority')?.value || '';
  const status   = document.getElementById('iss-status')?.value   || '';
  const area     = document.getElementById('iss-area')?.value     || '';

  filteredData = allIssues.filter(i => {
    const ms  = !search   || [i.id,i.type,i.area,i.desc].some(v => v && String(v).toLowerCase().includes(search));
    const mp  = !priority || i.priority === priority;
    const ms2 = !status   || i.status   === status;
    const ma  = !area     || i.area     === area;
    return ms && mp && ms2 && ma;
  });
  renderTable(filteredData);
}

// ── MAIN LOAD ─────────────────────────────────
async function loadIssues() {
  const tbody = document.getElementById('issues-tbody');
  if (tbody) tbody.innerHTML = `<tr><td colspan="9"><div class="empty-state"><i class="bi bi-hourglass-split"></i> Loading issues…</div></td></tr>`;

  try {
    const data = await adminFetch('/issues');

    // Backend may return { value: [...], Count: N } or a plain array
    const raw = Array.isArray(data) ? data : (data && Array.isArray(data.value) ? data.value : []);

    allIssues = raw.map(i => ({
      id:       i.IssueID      || i.issueID,
      type:     i.Type         || i.type     || '—',
      area:     i.Area         || i.area     || '—',
      priority: i.Priority     || i.priority || 'Low',
      status:   i.Status       || i.status   || 'Pending',
      date:     i.DateReported || i.dateReported,
      desc:     i.Description  || i.description || ''
    }));

    filteredData = [...allIssues];
    renderTable(filteredData);

  } catch(err) {
    console.error('loadIssues error:', err);
    if (tbody) tbody.innerHTML = `<tr><td colspan="9"><div class="empty-state" style="color:var(--danger)"><i class="bi bi-exclamation-circle"></i> ${err.message}</div></td></tr>`;
  }
}

// ── Wire up globals + filters ─────────────────
window.inlineUpdatePriority = inlineUpdatePriority;
window.inlineUpdateStatus   = inlineUpdateStatus;
window.openEditModal        = openEditModal;
window.saveIssue            = saveIssue;
window.openDeleteModal      = openDeleteModal;
window.confirmDelete        = confirmDelete;

['iss-search','iss-priority','iss-status','iss-area'].forEach(id => {
  document.getElementById(id)?.addEventListener('input', applyIssueFilters);
});

// Load immediately — no DOMContentLoaded needed (scripts at bottom of body)
loadIssues();
