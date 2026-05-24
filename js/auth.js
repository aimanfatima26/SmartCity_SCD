/* =============================================
   AUTHENTICATION & SESSION MANAGEMENT — auth.js
   ============================================= */
'use strict';

const API_BASE = 'http://localhost:5001/api';
window.API_BASE = API_BASE;
const SESSION_KEY = 'sc_session_v1';

const Auth = {
  // ── Login / Session ─────────────────────────
  /**
   * authenticates the user and creates a local session.
   * saves data to sessionStorage so the user stays logged in while browsing.
   */
  async login(email, password) {
    const response = await fetch(`${API_BASE}/auth/login`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ email, password })
    });
    
    if (!response.ok) {
        const err = await response.json();
        throw new Error(err.message || 'Invalid email or password.');
    }
    
    const result = await response.json(); // TokenResponse: { Token, UserId, FullName, Email, Role, ExpiresAt }
    
    // Fetch profile to get phone/address
    let phone = null;
    let address = null;
    try {
      const profRes = await fetch(`${API_BASE}/profile`, {
        headers: { 'Authorization': `Bearer ${result.Token}` }
      });
      if (profRes.ok) {
        const profile = await profRes.json();
        phone = profile.Phone || profile.phone;
        address = profile.Address || profile.address;
      }
    } catch(e) {}

    // Create session object containing only non-sensitive identifying data
    const sessionData = { 
      token: result.Token, // Used in the 'Authorization' header for all API calls
      id: result.UserId, 
      name: result.FullName, 
      role: result.Role, 
      email: result.Email,
      phone: phone,
      address: address,
      timestamp: Date.now() 
    };
    // Persist session to the browser's session storage
    sessionStorage.setItem(SESSION_KEY, JSON.stringify(sessionData));
    return sessionData;
  },

  async register(userData) {
    const response = await fetch(`${API_BASE}/auth/signup`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
            FullName: userData.name,
            Email: userData.email,
            Password: userData.password,
            Role: userData.role || 'Citizen',
            Phone:   userData.phone   || null,
            Address: userData.address || null
        })
    });

    if (!response.ok) {
        const err = await response.json();
        throw new Error(err.message || 'Signup failed.');
    }
    
    return await response.json();
  },

  logout() {
    sessionStorage.removeItem(SESSION_KEY);
    window.location.href = '/login.html';
  },

  getSession() {
    const session = sessionStorage.getItem(SESSION_KEY);
    return session ? JSON.parse(session) : null;
  },

  // ── Route Protection ────────────────────────
  /**
   * This is the 'Security Guard' function. 
   * It runs on every page load to ensure the user is allowed to be here.
   */
  checkAuth() {
    const session = this.getSession();
    const path = window.location.pathname;

    // Public pages
    if (path.endsWith('login.html') || path.endsWith('signup.html') || path.endsWith('/login') || path.endsWith('/signup')) {
        if (session) {
            // Redirect if already logged in
            window.location.href = session.role === 'Admin' ? '/index.html' : '/user/index.html';
        }
        return;
    }

    // Protected pages
    if (!session) {
        window.location.href = '/login.html';
        return;
    }

    // Role-based protection: 
    // Citizens shouldn't be in the admin root, and Admins shouldn't be in the /user/ subfolder.
    const isUserPath = path.includes('/user/') || path.includes('user_');
    
    if (isUserPath && session.role !== 'Citizen') {
        window.location.href = '/index.html'; // Admin trying to go to citizen pages
    } else if (!isUserPath && session.role === 'Citizen') {
        window.location.href = '/user/index.html'; // Citizen trying to go to admin pages
    }
  }
};

// Initialize protection immediately
if (typeof window !== 'undefined') {
 window.Auth = Auth;
 Auth.checkAuth();
}
