import { useState } from 'react';
import { NavLink, useLocation } from 'react-router-dom';
import type { ReactNode } from 'react';
import { useAuth } from '../../hooks/useAuth';
import { LangToggle } from '../LangToggle';
import { useLocale } from '../../stores/useLocale';
import './Layout.css';

const NAV_ITEMS = [
  {
    href: '/dashboard',
    label: 'Dashboard',
    icon: (
      <svg className="nav-icon" viewBox="0 0 16 16" fill="none" stroke="currentColor" strokeWidth="1.5">
        <rect x="1" y="1" width="6" height="6" rx="1" />
        <rect x="9" y="1" width="6" height="6" rx="1" />
        <rect x="1" y="9" width="6" height="6" rx="1" />
        <rect x="9" y="9" width="6" height="6" rx="1" />
      </svg>
    ),
  },
  {
    href: '/entries',
    label: 'Data Entry',
    icon: (
      <svg className="nav-icon" viewBox="0 0 16 16" fill="none" stroke="currentColor" strokeWidth="1.5">
        <rect x="1" y="1" width="14" height="14" rx="1.5" />
        <line x1="1" y1="5" x2="15" y2="5" />
        <line x1="1" y1="9" x2="15" y2="9" />
        <line x1="5" y1="5" x2="5" y2="15" />
      </svg>
    ),
  },
  {
    href: '/projection',
    label: 'Projection',
    icon: (
      <svg className="nav-icon" viewBox="0 0 16 16" fill="none" stroke="currentColor" strokeWidth="1.5">
        <polyline points="1,13 5,8 9,10 15,3" />
        <line x1="11" y1="3" x2="15" y2="3" />
        <line x1="15" y1="3" x2="15" y2="7" />
      </svg>
    ),
  },
  {
    href: '/settings',
    label: 'Settings',
    icon: (
      <svg className="nav-icon" viewBox="0 0 16 16" fill="none" stroke="currentColor" strokeWidth="1.5">
        <circle cx="8" cy="8" r="2.2" />
        <path d="M8 1.5v2M8 12.5v2M2.4 4.2l1.7 1M11.9 10.8l1.7 1M1.8 8h2M12.2 8h2M2.4 11.8l1.7-1M11.9 5.2l1.7-1" />
      </svg>
    ),
  },
];

interface Props {
  children: ReactNode;
}

export function Layout({ children }: Props) {
  const { user, logout } = useAuth();
  const { t } = useLocale();
  const location = useLocation();
  const [isSidebarOpen, setIsSidebarOpen] = useState(false);
  const closeSidebar = () => setIsSidebarOpen(false);

  const NAV_LABELS: Record<string, string> = {
    '/dashboard':  t('page.dashboard'),
    '/entries':    t('page.dataentry'),
    '/projection': t('page.projection'),
    '/settings':   'Settings',
  };
  const pageLabel = NAV_LABELS[location.pathname] ?? '';
  const initials = (user?.displayName ?? user?.email ?? 'U')
    .split(' ')
    .map((w) => w[0])
    .slice(0, 2)
    .join('')
    .toUpperCase();

  return (
    <div className="app-shell">
      {/* Sidebar */}
      <aside className={`sidebar${isSidebarOpen ? ' open' : ''}`}>
        <div className="sidebar-brand">
          <div className="sidebar-logo">
            <span className="sidebar-logo-mark">
              FP<span className="sidebar-logo-accent">.</span>
            </span>
          </div>
          <p className="sidebar-tagline">Financial Projection</p>
        </div>

        <nav className="sidebar-nav" aria-label="Main navigation">
          <p className="nav-section-label">Workspace</p>
          {NAV_ITEMS.map((item) => (
            <NavLink
              key={item.href}
              to={item.href}
              className={({ isActive }) => `nav-item${isActive ? ' active' : ''}`}
              onClick={closeSidebar}
            >
              {item.icon}
              {NAV_LABELS[item.href] ?? item.label}
            </NavLink>
          ))}
        </nav>

        <div className="sidebar-footer">
          <div className="user-pill">
            <div className="user-avatar" aria-hidden="true">{initials}</div>
            <div className="user-info">
              <div className="user-name">{user?.displayName ?? 'User'}</div>
              <div className="user-email">{user?.email}</div>
            </div>
            <button type="button" className="logout-btn" onClick={logout} title="Logout" aria-label="Logout">
              <svg width="14" height="14" viewBox="0 0 16 16" fill="none" stroke="currentColor" strokeWidth="1.5">
                <path d="M6 14H3a1 1 0 0 1-1-1V3a1 1 0 0 1 1-1h3" />
                <polyline points="11,11 14,8 11,5" />
                <line x1="14" y1="8" x2="6" y2="8" />
              </svg>
            </button>
          </div>
        </div>
      </aside>

      {/* Mobile backdrop */}
      <div
        className={`sidebar-backdrop${isSidebarOpen ? ' visible' : ''}`}
        onClick={closeSidebar}
        aria-hidden="true"
      />

      {/* Main */}
      <div className="main-content">
        <header className="topbar">
          <button
            type="button"
            className="topbar-hamburger"
            aria-label={isSidebarOpen ? 'Close menu' : 'Open menu'}
            aria-expanded={isSidebarOpen ? 'true' : 'false'}
            onClick={() => setIsSidebarOpen((v) => !v)}
          >
            {isSidebarOpen ? (
              <svg width="18" height="18" viewBox="0 0 18 18" fill="none" stroke="currentColor" strokeWidth="2">
                <line x1="3" y1="3" x2="15" y2="15" />
                <line x1="15" y1="3" x2="3" y2="15" />
              </svg>
            ) : (
              <svg width="18" height="18" viewBox="0 0 18 18" fill="none" stroke="currentColor" strokeWidth="2">
                <line x1="2" y1="5" x2="16" y2="5" />
                <line x1="2" y1="9" x2="16" y2="9" />
                <line x1="2" y1="13" x2="16" y2="13" />
              </svg>
            )}
          </button>

          <div className="topbar-breadcrumb">
            FP<span> / {pageLabel}</span>
          </div>
          <div className="topbar-actions">
            <LangToggle />
          </div>
        </header>

        <main className="page-content">
          {children}
        </main>
      </div>
    </div>
  );
}
