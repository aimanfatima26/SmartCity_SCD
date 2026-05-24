/* =============================================
   USER SETTINGS LOGIC — user_settings.js
   ============================================= */
'use strict';

const { API_BASE, apiFetch, showNotif, setBtnLoading, getCurrentUser } = SCU;

// ── Load Current User Data from Backend ────────
async function loadUserData() {
  const session = getCurrentUser();
  if (!session || !session.id) { showNotif('Not logged in.', 'error'); return; }

  try {
    // Use the self-service /api/profile endpoint (works for all roles)
    const user = await apiFetch(`${API_BASE}/profile`);

    // Profile form is removed per request

    // Sync displayed name/role everywhere
    document.querySelectorAll('.profile-name, #nav-profile-name, #profile-name-display')
        .forEach(el => { if(el) el.textContent = user.FullName; });
    document.querySelectorAll('.profile-role, #nav-profile-role')
        .forEach(el => { if(el) el.textContent = user.Role; });

    // Update avatar initials
    document.querySelectorAll('.avatar-initials').forEach(el => {
      const parts = (user.FullName || 'U').split(' ');
      el.textContent = (parts[0][0] + (parts[1] ? parts[1][0] : '')).toUpperCase();
    });

    // Keep session address/phone for profile card
    updateSessionExtras(user.FullName, user.Phone, user.Address);

  } catch (err) {
    // Graceful fallback from session
    showNotif('Could not load profile from server. Showing cached data.', 'warning');
  }
}

// ── Save Profile (name, phone, address) ───────
async function handleProfileUpdate(e) {
  e.preventDefault();
  const btn = document.getElementById('save-profile-btn');
  const session = getCurrentUser();
  if (!session || !session.id) { showNotif('Not logged in.', 'error'); return; }

  const fullName = document.getElementById('set-name').value.trim();
  const phone    = document.getElementById('set-phone').value.trim();
  const address  = document.getElementById('set-address').value.trim();

  if (!fullName) { showNotif('Full name is required.', 'warning'); return; }

  setBtnLoading(btn, true);
  try {
    const updated = await apiFetch(`${API_BASE}/profile`, {
      method: 'PUT',
      body: JSON.stringify({ FullName: fullName, Phone: phone, Address: address })
    });

    // Immediately update all name displays across the page
    document.querySelectorAll('.profile-name, #nav-profile-name, #profile-name-display')
        .forEach(el => { if(el) el.textContent = updated.FullName; });

    // Update avatar initials
    document.querySelectorAll('.avatar-initials').forEach(el => {
      const parts = (updated.FullName || 'U').split(' ');
      el.textContent = (parts[0][0] + (parts[1] ? parts[1][0] : '')).toUpperCase();
    });

    // Persist extras to session for profile card access
    updateSessionExtras(updated.FullName, updated.Phone, updated.Address);

    // Also update the profile card on index page if navigated there
    const phoneEl   = document.getElementById('profile-phone');
    const addressEl = document.getElementById('profile-address');
    if (phoneEl)   phoneEl.textContent   = updated.Phone   || '+1 (000) 000-0000';
    if (addressEl) addressEl.textContent = updated.Address || 'Residential Address';

    showSuccessIndicator();
    showNotif('Profile updated successfully!', 'success');

  } catch (err) {
    showNotif('Update failed: ' + err.message, 'error');
  } finally {
    setBtnLoading(btn, false);
  }
}

// ── Change Password ────────────────────────────
async function handlePasswordChange(e) {
  e.preventDefault();
  const btn = document.getElementById('save-pass-btn');
  const cur = document.getElementById('pass-current').value;
  const n1  = document.getElementById('pass-new').value;
  const n2  = document.getElementById('pass-confirm').value;

  if (!cur || !n1)  { showNotif('Please fill in all password fields.', 'warning'); return; }
  if (n1 !== n2)    { showNotif('New passwords do not match!', 'error'); return; }
  if (n1.length < 6){ showNotif('Password must be at least 6 characters.', 'warning'); return; }

  const session = getCurrentUser();
  if (!session || !session.id) { showNotif('Not logged in.', 'error'); return; }

  setBtnLoading(btn, true);
  try {
    // Step 1: verify old password
    await apiFetch(`${API_BASE}/auth/login`, {
      method: 'POST',
      body: JSON.stringify({ Email: session.email, Password: cur })
    });

    // Step 2: update password via admin endpoint (user is owner)
    await apiFetch(`${API_BASE}/users/${session.id}`, {
      method: 'PUT',
      body: JSON.stringify({ Password: n1 })
    });

    showSuccessIndicator();
    showNotif('Password changed successfully!', 'success');
    e.target.reset();
  } catch (err) {
    showNotif('Failed: ' + (err.message.includes('Invalid') ? 'Current password is incorrect.' : err.message), 'error');
  } finally {
    setBtnLoading(btn, false);
  }
}

// ── Persist extras (phone, address, name) in session ─
function updateSessionExtras(name, phone, address) {
  const SESSION_KEY = 'sc_session_v1';
  const raw = sessionStorage.getItem(SESSION_KEY);
  if (!raw) return;
  const data = JSON.parse(raw);
  if (name    !== undefined) data.name    = name;
  if (phone   !== undefined) data.phone   = phone;
  if (address !== undefined) data.address = address;
  sessionStorage.setItem(SESSION_KEY, JSON.stringify(data));
}

// ── Success Animation ─────────────────────────
function showSuccessIndicator() {
  const el = document.getElementById('save-indicator');
  if (el) {
    el.classList.add('show');
    setTimeout(() => el.classList.remove('show'), 3000);
  }
}

// ── Init ──────────────────────────────────────
loadUserData();
const pf  = document.getElementById('profile-form');
const pwf = document.getElementById('password-form');
if (pf)  pf.addEventListener('submit', handleProfileUpdate);
if (pwf) pwf.addEventListener('submit', handlePasswordChange);
