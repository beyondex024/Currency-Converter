import { describe, it, expect, beforeEach, vi } from 'vitest';
import { renderHook, waitFor } from '@testing-library/react';
import { useAuth } from './useAuth';
import * as authApi from '../services/api/authApi';
import { apiClient } from '../services/api/client';

// Mock the auth API
vi.mock('../services/api/authApi', () => ({
  authApi: {
    login: vi.fn(),
  },
}));

// Mock the API client
vi.mock('../services/api/client', () => ({
  apiClient: {
    setAuthToken: vi.fn(),
    clearAuthToken: vi.fn(),
  },
}));

describe('useAuth', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    localStorage.clear();
  });

  it('initializes with no authentication when no token in localStorage', async () => {
    const { result } = renderHook(() => useAuth());

    await waitFor(() => {
      expect(result.current.isLoading).toBe(false);
    });

    expect(result.current.isAuthenticated).toBe(false);
    expect(result.current.user).toBeNull();
  });

  it('initializes with authentication when token exists in localStorage', async () => {
    localStorage.setItem('authToken', 'test-token');
    localStorage.setItem('userInfo', JSON.stringify({ username: 'testuser', role: 'User' }));

    const { result } = renderHook(() => useAuth());

    await waitFor(() => {
      expect(result.current.isLoading).toBe(false);
    });

    expect(result.current.isAuthenticated).toBe(true);
    expect(result.current.user).toEqual({ username: 'testuser', role: 'User' });
  });

  it('handles invalid stored user info gracefully', async () => {
    localStorage.setItem('authToken', 'test-token');
    localStorage.setItem('userInfo', 'invalid-json');

    const { result } = renderHook(() => useAuth());

    await waitFor(() => {
      expect(result.current.isLoading).toBe(false);
    });

    expect(result.current.isAuthenticated).toBe(false);
    expect(localStorage.getItem('authToken')).toBeNull();
    expect(localStorage.getItem('userInfo')).toBeNull();
  });

  it('login sets authentication state and stores token', async () => {
    const mockResponse = {
      token: 'new-token',
      username: 'newuser',
      role: 'Admin',
      expiresIn: 3600,
    };

    vi.mocked(authApi.authApi.login).mockResolvedValue(mockResponse);

    const { result } = renderHook(() => useAuth());

    await result.current.login({ username: 'newuser', password: 'password' });

    await waitFor(() => {
      expect(result.current.isAuthenticated).toBe(true);
    });

    expect(result.current.user).toEqual({ username: 'newuser', role: 'Admin' });
    expect(apiClient.setAuthToken).toHaveBeenCalledWith('new-token');
    expect(localStorage.getItem('userInfo')).toBe(JSON.stringify({ username: 'newuser', role: 'Admin' }));
  });

  it('logout clears authentication state and token', async () => {
    localStorage.setItem('authToken', 'test-token');
    localStorage.setItem('userInfo', JSON.stringify({ username: 'testuser', role: 'User' }));

    const { result } = renderHook(() => useAuth());

    await waitFor(() => {
      expect(result.current.isAuthenticated).toBe(true);
    });

    result.current.logout();

    await waitFor(() => {
      expect(result.current.isAuthenticated).toBe(false);
    });

    expect(result.current.user).toBeNull();
    expect(apiClient.clearAuthToken).toHaveBeenCalled();
    expect(localStorage.getItem('userInfo')).toBeNull();
  });

  it('login throws error on failure', async () => {
    const error = new Error('Login failed');
    vi.mocked(authApi.authApi.login).mockRejectedValue(error);

    const { result } = renderHook(() => useAuth());

    await expect(
      result.current.login({ username: 'user', password: 'pass' })
    ).rejects.toThrow('Login failed');
  });
});
