/* =============================================
   USER ANALYTICS — user_analytics.js
   Fetches REAL data from the citizen's issues
   ============================================= */
'use strict';

const ANALYTICS_API = window.API_BASE || 'http://localhost:5001/api';
let charts = {};

function authFetch(path) {
  const session = Auth.getSession();
  return fetch(ANALYTICS_API + path, {
    headers: { 'Authorization': 'Bearer ' + (session ? session.token : '') }
  }).then(res => res.ok ? res.json() : Promise.reject(new Error('Error ' + res.status)));
}

function getColors() {
  const isDark = document.documentElement.getAttribute('data-theme') === 'dark';
  return {
    grid:  isDark ? 'rgba(255,255,255,0.07)' : 'rgba(0,0,0,0.07)',
    label: isDark ? '#94a3b8' : '#64748b'
  };
}

// ── Animated counter ─────────────────────────
function animCount(el, target, suffix = '') {
  if (!el) return;
  const dur = 1000, start = performance.now();
  const step = now => {
    const t = Math.min((now - start) / dur, 1);
    el.textContent = Math.round((1 - Math.pow(1-t, 3)) * target) + suffix;
    if (t < 1) requestAnimationFrame(step);
  };
  requestAnimationFrame(step);
}

// ── Main loader ───────────────────────────────
async function loadAnalytics() {
  try {
    const raw  = await authFetch('/issues/my-issues');
    const data = Array.isArray(raw) ? raw : (raw && Array.isArray(raw.value) ? raw.value : []);

    if (!data.length) {
      renderEmpty();
      return;
    }

    // ── KPI Cards ────────────────────────────
    const total    = data.length;
    const resolved = data.filter(i => (i.Status || i.status) === 'Resolved').length;
    const pending  = data.filter(i => (i.Status || i.status) === 'Pending').length;
    const inProg   = data.filter(i => (i.Status || i.status) === 'In Progress').length;
    const resolvedPct = total ? Math.round((resolved / total) * 100) : 0;

    // Rank based on total reports
    const rank = total >= 10 ? 'Gold 🥇' : total >= 5 ? 'Silver 🥈' : total >= 1 ? 'Bronze 🥉' : 'New 🌱';

    // Avg resolution: days between DateReported and now for resolved issues (rough estimate)
    let avgDays = '—';
    const resDates = data
      .filter(i => (i.Status || i.status) === 'Resolved' && (i.DateReported || i.dateReported))
      .map(i => (Date.now() - new Date(i.DateReported || i.dateReported).getTime()) / 86400000);
    if (resDates.length) avgDays = (resDates.reduce((a,b) => a+b, 0) / resDates.length).toFixed(1) + ' Days';

    // Update KPI cards
    const statEls = document.querySelectorAll('.stat-value');
    if (statEls[0]) statEls[0].textContent = rank;
    if (statEls[1]) statEls[1].textContent = avgDays;
    if (statEls[2]) animCount(statEls[2], total);

    // Update summary bar
    document.querySelectorAll('.kpi-stat').forEach(el => {
      const key = el.dataset.key;
      if (key === 'total')    animCount(el, total);
      if (key === 'resolved') animCount(el, resolved);
      if (key === 'pending')  animCount(el, pending);
      if (key === 'inprog')   animCount(el, inProg);
      if (key === 'pct')      animCount(el, resolvedPct, '%');
    });

    // ── Trend Chart (monthly) ─────────────
    const monthCounts = {};
    data.forEach(i => {
      const d = new Date(i.DateReported || i.dateReported || Date.now());
      const key = d.toLocaleString('en-US', { month: 'short', year: '2-digit' });
      monthCounts[key] = (monthCounts[key] || 0) + 1;
    });
    const trendLabels = Object.keys(monthCounts);
    const trendData   = Object.values(monthCounts);
    renderTrendChart(trendLabels, trendData);

    // ── Priority Pie ──────────────────────
    const high   = data.filter(i => (i.Priority || i.priority) === 'High').length;
    const medium = data.filter(i => (i.Priority || i.priority) === 'Medium').length;
    const low    = data.filter(i => (i.Priority || i.priority) === 'Low').length;
    renderPriorityChart(high, medium, low);

    // ── Area Bar ──────────────────────────
    const areaCounts = {};
    data.forEach(i => {
      const a = i.Area || i.area || 'Unknown';
      areaCounts[a] = (areaCounts[a] || 0) + 1;
    });
    const areaLabels = Object.keys(areaCounts);
    const areaData   = Object.values(areaCounts);
    renderAreaChart(areaLabels, areaData);

    // ── Status breakdown badges ───────────
    const statusEl = document.getElementById('status-breakdown');
    if (statusEl) {
      statusEl.innerHTML = `
        <div class="d-flex gap-12 flex-wrap" style="margin-top:12px">
          <span class="badge-status badge-pending">⏳ Pending: ${pending}</span>
          <span class="badge-status badge-in-progress">🔧 In Progress: ${inProg}</span>
          <span class="badge-status badge-resolved">✅ Resolved: ${resolved}</span>
        </div>`;
    }

  } catch(err) {
    console.error('Analytics load error:', err);
  }
}

function renderEmpty() {
  ['user-monthly-trend','user-priority-pie','user-area-bar'].forEach(id => {
    const ctx = document.getElementById(id);
    if (ctx && ctx.parentElement) {
      ctx.parentElement.innerHTML = '<div class="empty-state" style="height:200px;display:flex;align-items:center;justify-content:center"><i class="bi bi-bar-chart-line" style="margin-right:8px"></i> No issues reported yet.</div>';
    }
  });
}

// ── Charts ────────────────────────────────────
function renderTrendChart(labels, data) {
  const ctx = document.getElementById('user-monthly-trend');
  if (!ctx) return;
  if (charts.trend) charts.trend.destroy();
  const c = getColors();
  charts.trend = new Chart(ctx, {
    type: 'line',
    data: {
      labels,
      datasets: [{
        label: 'Issues Reported', data,
        borderColor: '#2563eb', backgroundColor: 'rgba(37,99,235,0.08)',
        fill: true, tension: 0.4, borderWidth: 3,
        pointBackgroundColor: '#2563eb', pointRadius: 5
      }]
    },
    options: {
      responsive: true, maintainAspectRatio: false,
      plugins: { legend: { display: false } },
      scales: {
        x: { grid: { color: c.grid }, ticks: { color: c.label } },
        y: { grid: { color: c.grid }, ticks: { color: c.label }, beginAtZero: true, ticks: { precision: 0 } }
      }
    }
  });
}

function renderPriorityChart(high, medium, low) {
  const ctx = document.getElementById('user-priority-pie');
  if (!ctx) return;
  if (charts.priority) charts.priority.destroy();
  charts.priority = new Chart(ctx, {
    type: 'doughnut',
    data: {
      labels: ['High 🔥', 'Medium 🔮', 'Low 🧊'],
      datasets: [{ data: [high, medium, low], backgroundColor: ['#ef4444','#f59e0b','#10b981'], borderWidth: 0, hoverOffset: 15 }]
    },
    options: {
      responsive: true, maintainAspectRatio: false, cutout: '70%',
      plugins: { legend: { position: 'bottom', labels: { padding: 20, color: getColors().label } } }
    }
  });
}

function renderAreaChart(labels, data) {
  const ctx = document.getElementById('user-area-bar');
  if (!ctx) return;
  if (charts.area) charts.area.destroy();
  const c = getColors();
  charts.area = new Chart(ctx, {
    type: 'bar',
    data: {
      labels,
      datasets: [{ label: 'Reports', data, backgroundColor: '#0ea5e9', borderRadius: 8, maxBarThickness: 50 }]
    },
    options: {
      responsive: true, maintainAspectRatio: false,
      plugins: { legend: { display: false } },
      scales: {
        x: { grid: { display: false }, ticks: { color: c.label } },
        y: { grid: { color: c.grid }, ticks: { color: c.label, precision: 0 }, beginAtZero: true }
      }
    }
  });
}

function updateChartTheme() {
  const c = getColors();
  Object.values(charts).forEach(chart => {
    if (chart.options.scales) {
      ['x','y'].forEach(ax => {
        if (chart.options.scales[ax]) {
          if (chart.options.scales[ax].grid) chart.options.scales[ax].grid.color = c.grid;
          if (chart.options.scales[ax].ticks) chart.options.scales[ax].ticks.color = c.label;
        }
      });
    }
    if (chart.options.plugins?.legend?.labels) chart.options.plugins.legend.labels.color = c.label;
    chart.update();
  });
}

// ── Init ──────────────────────────────────────
loadAnalytics();
document.getElementById('theme-toggle')?.addEventListener('click', () => setTimeout(updateChartTheme, 100));
