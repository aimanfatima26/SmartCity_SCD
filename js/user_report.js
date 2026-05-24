/* =============================================
   USER REPORTING LOGIC — user_report.js
   ============================================= */
'use strict';

let currentSection = 1;

// ── Step / Section Navigation ─────────────────
function nextSection(target) {
  // Switch step indicator circles
  document.querySelectorAll('.step[data-step]').forEach(function(step) {
    var n = parseInt(step.dataset.step);
    step.classList.toggle('active', n === target);
    if (n < target) step.classList.add('completed');
    else if (n > target) step.classList.remove('completed');
  });

  // Show correct section, hide others
  document.querySelectorAll('.form-section').forEach(function(sec) {
    sec.classList.toggle('active', parseInt(sec.dataset.section) === target);
  });

  currentSection = target;
  window.scrollTo(0, 0);

  // Populate review when reaching step 3
  if (target === 3) {
    var typeEl = document.getElementById('rep-type');
    var areaEl = document.getElementById('rep-area');
    var descEl = document.getElementById('rep-desc');
    var prioEl = document.querySelector('input[name="priority"]:checked');

    var type     = typeEl     ? typeEl.value          : '—';
    var area     = areaEl     ? areaEl.value.trim()   : '—';
    var desc     = descEl     ? descEl.value.trim()   : '—';
    var priority = prioEl     ? prioEl.value          : 'Medium';

    var r = document.getElementById.bind(document);
    if (r('rev-type'))     r('rev-type').textContent     = type     || '—';
    if (r('rev-area'))     r('rev-area').textContent     = area     || '—';
    if (r('rev-priority')) r('rev-priority').textContent = priority || '—';
    if (r('rev-desc'))     r('rev-desc').textContent     = desc     || '—';
  }
}

// ── Form Submission ───────────────────────────
async function submitReport() {
  var btn      = document.getElementById('submit-btn');
  var typeEl   = document.getElementById('rep-type');
  var areaEl   = document.getElementById('rep-area');
  var descEl   = document.getElementById('rep-desc');
  var prioEl   = document.querySelector('input[name="priority"]:checked');

  var type     = typeEl   ? typeEl.value         : '';
  var area     = areaEl   ? areaEl.value.trim()  : '';
  var desc     = descEl   ? descEl.value.trim()  : '';
  var priority = prioEl   ? prioEl.value         : 'Medium';

  // Get session
  var session = Auth.getSession();
  var apiBase = window.API_BASE || 'http://localhost:5001/api';

  if (!type || !area) {
    alert('Please fill in the issue type and area before submitting.');
    return;
  }

  if (btn) {
    btn.disabled = true;
    btn.innerHTML = '<i class="bi bi-hourglass-split"></i> Submitting...';
  }

  try {
    var token = session ? session.token : null;
    var response = await fetch(apiBase + '/issues', {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        ...(token ? { 'Authorization': 'Bearer ' + token } : {})
      },
      body: JSON.stringify({
        Title:       type,
        Type:        type,
        Area:        area,
        Priority:    priority,
        Description: desc
        // NOTE: Do NOT send ReportedByUserId — backend extracts it from JWT
      })
    });

    if (!response.ok) {
      var errData = await response.json().catch(function() { return {}; });
      throw new Error(errData.message || 'Server error ' + response.status);
    }

    // Success
    var formCard = document.getElementById('form-card');
    var successCard = document.getElementById('success-card');
    if (formCard)    formCard.style.display    = 'none';
    if (successCard) successCard.style.display = 'block';

    if (window.SCU && typeof SCU.showNotif === 'function') {
      SCU.showNotif('Issue reported successfully!', 'success');
    }

  } catch (err) {
    alert('Submission failed: ' + (err.message || 'Unknown error'));
    if (btn) {
      btn.disabled = false;
      btn.innerHTML = '<i class="bi bi-check-circle-fill"></i> Submit Official Report';
    }
  }
}

// ── Make globally available ───────────────────
window.nextSection   = nextSection;
window.submitReport  = submitReport;

// Start on section 1
nextSection(1);
