/* =============================================
   USER DASHBOARD LOGIC — user_dashboard.js
   ============================================= */
'use strict';

// Helper: get values from SCU lazily (avoid crash if SCU not yet ready)
function getAPI_BASE() { return (window.SCU && SCU.API_BASE) || window.API_BASE || 'http://localhost:5001/api'; }
function doFetch(url, opts) { return (window.SCU && SCU.apiFetch) ? SCU.apiFetch(url, opts) : Promise.reject(new Error('SCU not ready')); }
function doNotif(msg, type) { if (window.SCU && SCU.showNotif) SCU.showNotif(msg, type); }

// ── Render Profile Dashboard ──────────────────
function renderProfile(session) {
  const nameEl    = document.getElementById('profile-name-display');
  const emailEl   = document.getElementById('profile-email');
  const idEl      = document.getElementById('profile-id-display');
  const avatarImg = document.getElementById('profile-avatar-img');
  const phoneEl   = document.getElementById('profile-phone');
  const addressEl = document.getElementById('profile-address');

  if (nameEl)  nameEl.textContent  = session.name || 'User';
  if (emailEl) emailEl.textContent = session.email || '';
  if (phoneEl) {
    const val = session.phone || session.Phone || '';
    phoneEl.textContent = val && val !== 'null' ? val : 'Not provided';
  }
  if (addressEl) {
    const val = session.address || session.Address || '';
    addressEl.textContent = val && val !== 'null' ? val : 'Not provided';
  }
  
  if (idEl && session.id) {
    const shortId = String(session.id).split('-')[0].toUpperCase();
    idEl.textContent = `USR-${shortId}`;
  }

  // If we want to use initials for the big avatar too
  if (avatarImg) {
    // For now we keep the gravatar or placeholder, but we could dynamic it
    avatarImg.alt = session.name;
  }
}

// ── Render KPI counters ───────────────────────
function renderKPIs(total, resolved, pending) {
  const resPct = total ? Math.round((resolved / total) * 100) : 0;
  animateCount('user-total-count',    total);
  animateCount('user-resolved-pct',   resPct, '%');
  animateCount('user-pending-count',  pending);
}

function animateCount(id, target, suffix = '') {
  const el = document.getElementById(id);
  if (!el) return;
  const duration = 1200;
  const start = performance.now();
  function step(now) {
    const t    = Math.min((now - start) / duration, 1);
    const ease = 1 - Math.pow(1 - t, 4); // Quartic ease out
    el.textContent = Math.round(ease * target) + suffix;
    if (t < 1) requestAnimationFrame(step);
  }
  requestAnimationFrame(step);
}

// ── Render Activity Feed ──────────────────────
function renderActivity(notifs) {
  const container = document.getElementById('activity-feed-container');
  if (!container) return;

  if (!notifs || !notifs.length) {
    container.innerHTML = '<div class="empty-state"><i class="bi bi-clock-history"></i> No recent activity.</div>';
    return;
  }

  // Slice to show only 5 most recent
  container.innerHTML = notifs.slice(0, 5).map(n => {
    const isResolved = n.Title.toLowerCase().includes('resolved') || n.Message.toLowerCase().includes('resolved');
    const isUpdate   = n.Title.toLowerCase().includes('updated') || n.Message.toLowerCase().includes('status');
    
    let icon = 'bi-bell';
    let color = 'rgba(99,102,241,0.1)';
    let txtColor = 'var(--info)';

    if (isResolved) {
        icon = 'bi-check-circle';
        color = 'rgba(16,185,129,0.1)';
        txtColor = 'var(--success)';
    } else if (isUpdate) {
        icon = 'bi-arrow-repeat';
        color = 'rgba(245,158,11,0.1)';
        txtColor = 'var(--warning)';
    }

    return `
      <div class="activity-item">
        <div class="activity-icon" style="background:${color};color:${txtColor}">
          <i class="bi ${icon}"></i>
        </div>
        <div>
          <div class="fw-600" style="font-size:0.9rem">${SCU ? SCU.esc(n.Title) : n.Title}</div>
          <div class="text-muted" style="font-size:0.75rem; line-height: 1.2; margin-top:2px">${SCU ? SCU.esc(n.Message) : n.Message}</div>
          <div class="text-muted" style="font-size:0.7rem; margin-top:4px; opacity:0.6">${fmtTimeAgo(n.CreatedAt)}</div>
        </div>
      </div>
    `;
  }).join('');
}

function fmtTimeAgo(dateStr) {
  const diff = Date.now() - new Date(dateStr).getTime();
  const mins = Math.floor(diff / 60000);
  if (mins < 1)   return 'just now';
  if (mins < 60)  return mins + ' mins ago';
  const hrs = Math.floor(mins / 60);
  if (hrs  < 24)  return hrs  + ' hours ago';
  return Math.floor(hrs / 24) + ' days ago';
}

// ── Trend Chart (uses the canvas in user/index.html) ─
let trendChart = null;
function renderTrendChart(trendPoints) {
  const ctx = document.getElementById('user-trend-chart');
  if (!ctx) return;
  if (trendChart) trendChart.destroy();

  const isDark     = document.documentElement.getAttribute('data-theme') === 'dark';
  const gridColor  = isDark ? 'rgba(255,255,255,0.07)' : 'rgba(0,0,0,0.07)';
  const labelColor = isDark ? '#94a3b8' : '#64748b';

  // trendPoints: array of { Date, IssueCount } from backend, or null for fallback
  const labels = trendPoints ? trendPoints.map(p => p.Date)       : ['Mon','Tue','Wed','Thu','Fri','Sat','Sun'];
  const data   = trendPoints ? trendPoints.map(p => p.IssueCount) : [1, 2, 0, 4, 1, 3, 1];

  trendChart = new Chart(ctx, {
    type: 'line',
    data: {
      labels,
      datasets: [{
        label: 'Reports Filed',
        data,
        borderColor: '#2563eb',
        backgroundColor: 'rgba(37,99,235,0.1)',
        borderWidth: 3,
        pointRadius: 4,
        tension: 0.4,
        fill: true
      }]
    },
    options: {
      responsive: true,
      maintainAspectRatio: false,
      plugins: { legend: { display: false } },
      scales: {
        x: { grid: { color: gridColor },  ticks: { color: labelColor } },
        y: { grid: { color: gridColor },  ticks: { color: labelColor }, beginAtZero: true }
      }
    }
  });
}

// ── Main init ─────────────────────────────────
async function loadDashboard() {
  const session = Auth.getSession();
  if (session) renderProfile(session);

  // Render chart immediately with fallback data
  renderTrendChart(null);

  try {
    // 0. Fetch full profile for phone and address
    try {
      const userProfile = await doFetch(getAPI_BASE() + '/profile');
      if (userProfile) {
         session.phone = userProfile.Phone || userProfile.phone;
         session.address = userProfile.Address || userProfile.address;
         session.name = userProfile.FullName || userProfile.fullName;
         renderProfile(session);

         // Persist fetched phone/address/name back to sessionStorage
         const SESSION_KEY = 'sc_session_v1';
         const raw = sessionStorage.getItem(SESSION_KEY);
         if (raw) {
             try {
                 const data = JSON.parse(raw);
                 data.phone = session.phone;
                 data.address = session.address;
                 data.name = session.name;
                 sessionStorage.setItem(SESSION_KEY, JSON.stringify(data));
             } catch(e) { console.error('Session sync error:', e); }
         }
      }
    } catch(e) { console.error('Failed to load profile details', e); }

    // 1. Fetch user's own issues for KPIs
    const issues = await doFetch(getAPI_BASE() + '/issues/my-issues');
    const total    = issues.length;
    const resolved = issues.filter(i => i.Status === 'Resolved').length;
    const pending  = issues.filter(i => i.Status !== 'Resolved').length;
    renderKPIs(total, resolved, pending);

    // 2. Fetch notifications for activity feed
    const notifs = await doFetch(getAPI_BASE() + '/notifications/my-notifications');
    renderActivity(notifs);

    // 3. Fetch dashboard trend data and re-draw chart
    const dash = await doFetch(getAPI_BASE() + '/dashboard');
    renderTrendChart(dash.Last7DaysTrend);

  } catch (err) {
    doNotif('Could not load dashboard data: ' + err.message, 'warning');
    renderKPIs(0, 0, 0);
  }
}

loadDashboard();

// Re-render chart on theme toggle
document.getElementById('theme-toggle')?.addEventListener('click', () => {
  setTimeout(() => renderTrendChart(null), 100);
});
