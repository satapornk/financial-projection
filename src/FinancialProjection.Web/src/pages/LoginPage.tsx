import './LoginPage.css';

export function LoginPage() {
  function handleLogin() {
    window.location.href = '/api/v1/auth/google';
  }

  return (
    <div className="login-shell">
      {/* Left — visual panel */}
      <div className="login-visual" aria-hidden="true">
        <div className="login-visual-content">
          <h1 className="login-display-title">
            Financial<br />
            <em>Projection</em>
          </h1>

          <div className="login-stats">
            <div className="login-stat">
              <span className="login-stat-value num">7</span>
              <span className="login-stat-label">Financial Ratios</span>
            </div>
            <div className="login-stat">
              <span className="login-stat-value num">12</span>
              <span className="login-stat-label">Monthly Data Points</span>
            </div>
            <div className="login-stat">
              <span className="login-stat-value num">10yr</span>
              <span className="login-stat-label">Projection Horizon</span>
            </div>
          </div>
        </div>
      </div>

      {/* Right — form panel */}
      <div className="login-form-panel">
        <span className="login-corner-mark">v1.0</span>

        <div className="login-form-inner">
          <p className="login-form-brand">FP.</p>

          <h2 className="login-form-heading">
            Welcome<br />back.
          </h2>
          <p className="login-form-sub">
            วางแผนการเงินส่วนตัวของคุณ<br />
            ติดตามรายรับ รายจ่าย และฉายภาพอนาคต
          </p>

          <button type="button" className="btn-google" onClick={handleLogin}>
            {/* Google colour logo */}
            <svg className="btn-google-icon" viewBox="0 0 18 18" xmlns="http://www.w3.org/2000/svg">
              <path fill="#4285F4" d="M17.64 9.2c0-.637-.057-1.251-.164-1.84H9v3.481h4.844a4.14 4.14 0 0 1-1.796 2.716v2.259h2.908c1.702-1.567 2.684-3.875 2.684-6.615z" />
              <path fill="#34A853" d="M9 18c2.43 0 4.467-.806 5.956-2.18l-2.908-2.259c-.806.54-1.837.86-3.048.86-2.344 0-4.328-1.584-5.036-3.711H.957v2.332A8.997 8.997 0 0 0 9 18z" />
              <path fill="#FBBC05" d="M3.964 10.71A5.41 5.41 0 0 1 3.682 9c0-.593.102-1.17.282-1.71V4.958H.957A8.996 8.996 0 0 0 0 9c0 1.452.348 2.827.957 4.042l3.007-2.332z" />
              <path fill="#EA4335" d="M9 3.58c1.321 0 2.508.454 3.44 1.345l2.582-2.58C13.463.891 11.426 0 9 0A8.997 8.997 0 0 0 .957 4.958L3.964 7.29C4.672 5.163 6.656 3.58 9 3.58z" />
            </svg>
            <span className="btn-google-text">เข้าสู่ระบบด้วย Google</span>
            <svg className="btn-google-arrow" width="14" height="14" viewBox="0 0 16 16" fill="none" stroke="currentColor" strokeWidth="1.5">
              <line x1="2" y1="8" x2="14" y2="8" />
              <polyline points="9,3 14,8 9,13" />
            </svg>
          </button>

          <div className="login-divider">ข้อมูลของคุณ</div>

          <p className="login-notice">
            ข้อมูลทางการเงินของคุณถูกจัดเก็บอย่างปลอดภัย
            และเชื่อมกับบัญชี Google เท่านั้น
            ไม่มีการเข้าถึงข้อมูลบัญชี Google อื่นใด
          </p>
        </div>
      </div>
    </div>
  );
}
