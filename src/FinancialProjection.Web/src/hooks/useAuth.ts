import { useMemo } from 'react';
import type { User } from '../types';

/* eslint-disable react-hooks/purity */

function parseJwtPayload(token: string): Record<string, string> | null {
  try {
    const [, payload] = token.split('.');
    return JSON.parse(atob(payload.replace(/-/g, '+').replace(/_/g, '/')));
  } catch {
    return null;
  }
}

export function useAuth() {
  const token = localStorage.getItem('token');

  const user: User | null = useMemo(() => {
    if (!token) return null;
    const payload = parseJwtPayload(token);
    if (!payload) return null;

    const exp = Number(payload['exp']);
    if (exp && Date.now() / 1000 > exp) {
      localStorage.removeItem('token');
      return null;
    }

    return {
      id: payload['sub'] ?? '',
      email: payload['email'] ?? '',
      displayName: payload['name'] ?? null,
    };
  }, [token]);

  const isAuthenticated = user !== null;

  function logout() {
    localStorage.removeItem('token');
    window.location.href = '/login';
  }

  return { user, isAuthenticated, logout };
}
