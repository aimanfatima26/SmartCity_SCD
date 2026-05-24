/* =============================================
   SETTINGS — settings.js
   ============================================= */
'use strict';

const { API_BASE, apiFetch, showNotif, setButtonLoading } = SC;

let currentSettings = [];

// Map frontend IDs to Backend Keys
const SETTING_MAP = {
  's-system-name':         'SystemName',
  's-timezone':            'Timezone',
  's-high-threshold':      'HighPriorityThreshold',
  's-default-priority':    'DefaultPriority',
  's-default-status':      'DefaultStatus',
  's-alert-email':         'AlertEmail',
  's-auto-resolve-days':   'AutoResolveAfterDays',
  's-max-open-issues':     'MaxOpenIssues',
  's-enable-email-alerts': 'EnableEmailAlerts',
  's-enable-sms-alerts':   'EnableSmsAlerts'
};

// ── Load Settings ─────────────────────────────
async function loadSettings() {
  try {
    const settings = await apiFetch(`${API_BASE}/settings`);
    currentSettings = settings;
    populateForm(settings);
  } catch (err) {
    showNotif('Failed to load settings: ' + err.message, 'error');
  }
}

function populateForm(settings) {
  const findValue = (key) => settings.find(s => s.Key === key)?.Value;
  
  const set = (id, key) => { 
    const val = findValue(key);
    const el = document.getElementById(id); 
    if (el && val !== undefined) { 
      if (el.type === 'checkbox') el.checked = (val.toLowerCase() === 'true'); 
      else el.value = val; 
    } 
  };

  Object.entries(SETTING_MAP).forEach(([id, key]) => set(id, key));
}

// ── Save Settings ─────────────────────────────
async function saveSettings(e) {
  e.preventDefault();
  const btn = document.getElementById('save-settings-btn');
  setButtonLoading(btn, true);

  const updates = [];
  
  Object.entries(SETTING_MAP).forEach(([id, key]) => {
    const el = document.getElementById(id);
    if (!el) return;
    
    const newVal = el.type === 'checkbox' ? el.checked.toString() : el.value;
    const oldVal = currentSettings.find(s => s.Key === key)?.Value;
    
    if (newVal !== oldVal) {
      updates.push({ key, value: newVal });
    }
  });

  if (updates.length === 0) {
    showNotif('No changes detected', 'info');
    setButtonLoading(btn, false);
    return;
  }

  try {
    // Backend API handles per-key updates
    await Promise.all(updates.map(u => 
        apiFetch(`${API_BASE}/settings/${u.key}`, { 
            method: 'PUT', 
            body: JSON.stringify({ Value: u.value }) 
        })
    ));

    // Refresh sequence
    showNotif(`Successfully updated ${updates.length} setting(s)`, 'success');
    
    const indicator = document.getElementById('save-indicator');
    if (indicator) {
      indicator.classList.add('show');
      setTimeout(() => indicator.classList.remove('show'), 3000);
    }
    
    loadSettings(); // Reload to sync
  } catch (err) {
    showNotif('Failed to save settings: ' + err.message, 'error');
  } finally {
    setButtonLoading(btn, false);
  }
}

// ── Reset to defaults ─────────────────────────
function resetSettings() {
  if (!confirm('Re-sync with server values?')) return;
  loadSettings();
}

document.addEventListener('DOMContentLoaded', () => {
  loadSettings();
  const form = document.getElementById('settings-form');
  if (form) form.addEventListener('submit', saveSettings);
});
