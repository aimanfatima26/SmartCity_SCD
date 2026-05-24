/* =============================================
   ADMIN DASHBOARD JS — dashboard.js v14
   ============================================= */
'use strict';

const getBase = () => window.API_BASE || 'http://localhost:5001/api';

async function dFetch(path) {
  const session = window.Auth ? Auth.getSession() : null;
  const token = session ? session.token : '';
  
  if (!token) {
    console.warn('No token found, redirecting to login.');
    if (window.Auth) Auth.logout();
    throw new Error('Not logged in.');
  }

  const res = await fetch(getBase() + path, {
    headers: { 'Authorization': 'Bearer ' + token }
  });
  
  if (res.status === 401) {
    if (window.Auth) Auth.logout();
    throw new Error('Session expired. Please log in again.');
  }

  if (!res.ok) {
    const errorBody = await res.json().catch(() => ({}));
    throw new Error(errorBody.message || `Server error (${res.status})`);
  }
  return res.json();
}

function animateCount(id, target, suffix = '') {
  const el = document.getElementById(id);
  if (!el) return;
  const dur = 1000, start = performance.now();
  const targetNum = Number(target) || 0;
  
  const step = now => {
    const t = Math.min((now - start) / dur, 1);
    const ease = 1 - Math.pow(1 - t, 3);
    el.textContent = Math.round(ease * targetNum) + suffix;
    if (t < 1) requestAnimationFrame(step);
  };
  requestAnimationFrame(step);
}

function renderRecentTable(issues) {
  const tbody = document.getElementById('recent-issues-tbody');
  if (!tbody) return;

  if (!issues || !issues.length) {
    tbody.innerHTML = `<tr><td colspan="7"><div class="empty-state"><i class="bi bi-inbox"></i> No recent issues found.</div></td></tr>`;
    return;
  }

  const esc = v => String(v == null ? '' : v).replace(/[&<>"']/g, m => ({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[m]));
  const fmtDate = d => d ? new Date(d).toLocaleDateString('en-GB',{day:'2-digit',month:'short',year:'numeric'}) : '—';
  
  tbody.innerHTML = issues.map((iss, i) => {
    const id = (iss.id || iss.IssueID || '').split('-')[0].toUpperCase();
    const prio = (iss.priority || iss.Priority || 'Low');
    const stat = (iss.status || iss.Status || 'Pending');
    
    const prioCls = { High: 'badge-high', Medium: 'badge-medium', Low: 'badge-low' }[prio] || 'badge-low';
    const statCls = { Pending: 'badge-pending', 'In Progress': 'badge-in-progress', Resolved: 'badge-resolved' }[stat] || 'badge-pending';
    
    return `
    <tr style="animation: cardEntrance 0.4s ease ${i * 0.05}s both">
      <td><span class="fw-600 text-primary" style="font-size:0.75rem">${esc(id)}</span></td>
      <td>${esc(iss.type || iss.Type)}</td>
      <td><span class="fw-600">${esc(iss.area || iss.Area)}</span></td>
      <td><span class="badge-priority ${prioCls}">${prio}</span></td>
      <td><span class="badge-status ${statCls}">${stat}</span></td>
      <td class="text-muted" style="font-size:0.82rem">${fmtDate(iss.date || iss.DateReported)}</td>
      <td>
        <button class="sc-btn sc-btn-sm sc-btn-primary" onclick="window.location='issues.html'" title="View">
          <i class="bi bi-eye"></i> View
        </button>
      </td>
    </tr>`;
  }).join('');
}

function renderCharts(dash) {
  const getThemeColors = () => {
    const isDark = document.documentElement.getAttribute('data-theme') === 'dark';
    return { grid: isDark ? 'rgba(255,255,255,0.07)' : 'rgba(0,0,0,0.07)', label: isDark ? '#94a3b8' : '#64748b' };
  };

  // Trend Chart
  const trendCtx = document.getElementById('trend-chart');
  if (trendCtx) {
    if (window.trendChartInst) window.trendChartInst.destroy();
    const trend = dash.Last7DaysTrend || [];
    window.trendChartInst = new Chart(trendCtx, {
      type: 'line',
      data: {
        labels: trend.map(p => p.Date),
        datasets: [{
          label: 'Issues', data: trend.map(p => p.IssueCount),
          borderColor: '#0d6efd', backgroundColor: 'rgba(13, 110, 253, 0.1)',
          tension: 0.4, fill: true
        }]
      },
      options: {
        responsive: true, maintainAspectRatio: false,
        plugins: { legend: { display: false } },
        scales: {
          y: { beginAtZero: true, grid: { color: getThemeColors().grid }, ticks: { color: getThemeColors().label, stepSize: 1 } },
          x: { grid: { display: false }, ticks: { color: getThemeColors().label } }
        }
      }
    });
  }

  // Area Chart
  const areaCtx = document.getElementById('area-chart');
  if (areaCtx) {
    if (window.areaChartInst) window.areaChartInst.destroy();
    const areas = dash.TopAreasBySeverity || [];
    window.areaChartInst = new Chart(areaCtx, {
      type: 'bar',
      data: {
        labels: areas.map(a => a.Area),
        datasets: [{ 
          label: 'Issues', data: areas.map(a => a.IssueCount), 
          backgroundColor: ['#2563eb','#3b82f6','#0ea5e9','#06b6d4','#10b981'], 
          borderRadius: 6 
        }]
      },
      options: {
        indexAxis: 'y', responsive: true, maintainAspectRatio: false,
        plugins: { legend: { display: false } },
        scales: {
          x: { beginAtZero: true, grid: { color: getThemeColors().grid }, ticks: { color: getThemeColors().label, precision: 0 } },
          y: { grid: { display: false }, ticks: { color: getThemeColors().label } }
        }
      }
    });
  }
}

async function loadDashboard() {
  // We only show the full loading state on the very first load
  const tbody = document.getElementById('recent-issues-tbody');
  const isInitialLoad = !window.hasLoadedOnce;
  
  if (isInitialLoad && tbody) {
    tbody.innerHTML = `<tr><td colspan="7"><div class="empty-state"><i class="bi bi-hourglass-split sc-spin"></i> Loading live data…</div></td></tr>`;
  }

  try {
    const [dash, issuesRaw] = await Promise.all([
      dFetch('/dashboard'),
      dFetch('/issues')
    ]);

    if (!dash || !dash.Summary) throw new Error("Dashboard data is missing or malformed.");
    window.hasLoadedOnce = true;

    // Update KPIs with animation
    const s = dash.Summary;
    animateCount('kpi-total', s.TotalIssues);
    animateCount('kpi-resolved', Math.round(s.ResolvedPercentage), '%');
    animateCount('kpi-high', s.HighPriorityCount);
    animateCount('kpi-pending', s.PendingCount + s.InProgressCount);

    // High Priority Alert
    const alertBox = document.getElementById('high-priority-alert');
    if (alertBox) {
      if (s.HighPriorityCount > 0) {
        alertBox.style.display = 'flex';
        const cnt = alertBox.querySelector('.alert-count');
        if (cnt) cnt.textContent = s.HighPriorityCount;
      } else {
        alertBox.style.display = 'none';
      }
    }

    // Recent Issues Table
    const issues = Array.isArray(issuesRaw) ? issuesRaw : (issuesRaw && issuesRaw.value ? issuesRaw.value : []);
    renderRecentTable(issues.slice(0, 8));

    // Charts
    renderCharts(dash);

    // Update 'Live' timestamp if we have a spot for it
    const liveIndicator = document.querySelector('.live-indicator-time');
    if (liveIndicator) {
      liveIndicator.textContent = 'Updated: ' + new Date().toLocaleTimeString([], { hour: '2-digit', minute: '2-digit', second: '2-digit' });
    }

  } catch (err) {
    console.error('Dashboard Error:', err);
    // Only show big error on initial load failure; otherwise just log it
    if (isInitialLoad && tbody) {
      tbody.innerHTML = `<tr><td colspan="7">
        <div class="empty-state text-danger">
          <i class="bi bi-exclamation-octagon-fill" style="font-size:2rem"></i>
          <div class="fw-bold mt-2">Failed to load dashboard</div>
          <div style="font-size:0.8rem">${err.message}</div>
          <button class="sc-btn sc-btn-sm sc-btn-outline-danger mt-3" onclick="loadDashboard()">
            <i class="bi bi-arrow-clockwise"></i> Try Again
          </button>
        </div>
      </td></tr>`;
    }
  }
}

// ... (existing listeners)

// Run & Poll
if (document.readyState === 'loading') {
  document.addEventListener('DOMContentLoaded', () => {
    loadDashboard();
    setInterval(loadDashboard, 5000); // Poll every 5s
  });
} else {
  loadDashboard();
  setInterval(loadDashboard, 5000); // Poll every 5s
}
