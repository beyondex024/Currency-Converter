import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { LoginPage } from '../../pages/LoginPage';
import * as authApi from '../../services/api/authApi';
import { MemoryRouter, Routes, Route } from 'react-router-dom';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { ToastProvider } from '../../contexts/ToastContext';
import React from 'react';

// Mock the auth API
vi.mock('../../services/api/authApi', () => ({
  authApi: {
    login: vi.fn(),
  },
}));

// Mock HomePage to verify navigation
const MockHomePage = () => <div>Home Page</div>;

// Helper to render with all providers
const renderWithProviders = (ui: React.ReactElement, initialEntries = ['/login']) => {
  const queryClient = new QueryClient({
    defaultOptions: {
      queries: { retry: false, cacheTime: 0 },
    },
  });

  return render(
    <QueryClientProvider client={queryClient}>
      <MemoryRouter initialEntries={initialEntries}>
        <ToastProvider>
          {ui}
        </ToastProvider>
      </MemoryRouter>
    </QueryClientProvider>
  );
};

describe('Login Flow Integration', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    localStorage.clear();
  });

  it('completes full login flow and navigates to home', async () => {
    const user = userEvent.setup();
    const mockResponse = {
      token: 'test-token-123',
      username: 'testuser',
      role: 'User',
      expiresIn: 3600,
    };

    vi.mocked(authApi.authApi.login).mockResolvedValue(mockResponse);

    renderWithProviders(
      <Routes>
        <Route path="/login" element={<LoginPage />} />
        <Route path="/" element={<MockHomePage />} />
      </Routes>,
      ['/login']
    );

    // Wait for login form to be visible
    await waitFor(() => {
      expect(screen.getByLabelText('Username')).toBeInTheDocument();
    });

    // Fill in login form
    await user.type(screen.getByLabelText('Username'), 'testuser');
    await user.type(screen.getByLabelText('Password'), 'password123');
    await user.click(screen.getByRole('button', { name: /login/i }));

    // Wait for navigation
    await waitFor(() => {
      expect(screen.getByText('Home Page')).toBeInTheDocument();
    });

    // Verify token is stored
    expect(localStorage.getItem('authToken')).toBe('test-token-123');
    expect(localStorage.getItem('userInfo')).toBe(JSON.stringify({ username: 'testuser', role: 'User' }));
  });

  it('handles login failure and shows error', async () => {
    const user = userEvent.setup();
    vi.mocked(authApi.authApi.login).mockRejectedValue({
      response: { data: { error: 'Invalid credentials' } },
    });

    renderWithProviders(
      <Routes>
        <Route path="/login" element={<LoginPage />} />
      </Routes>,
      ['/login']
    );

    // Wait for login form to be visible
    await waitFor(() => {
      expect(screen.getByLabelText('Username')).toBeInTheDocument();
    });

    await user.type(screen.getByLabelText('Username'), 'wronguser');
    await user.type(screen.getByLabelText('Password'), 'wrongpass');
    await user.click(screen.getByRole('button', { name: /login/i }));

    await waitFor(() => {
      expect(screen.getByText('Invalid credentials')).toBeInTheDocument();
    });

    // Should not navigate
    expect(screen.queryByText('Home Page')).not.toBeInTheDocument();
  });

  it('persists authentication state after page reload', async () => {
    // Simulate existing authentication
    localStorage.setItem('authToken', 'existing-token');
    localStorage.setItem('userInfo', JSON.stringify({ username: 'existinguser', role: 'Admin' }));

    const { useAuth } = await import('../../hooks/useAuth');
    const { renderHook } = await import('@testing-library/react');
    
    const { result: hookResult } = renderHook(() => useAuth());

    await waitFor(() => {
      expect(hookResult.current.isLoading).toBe(false);
    });

    expect(hookResult.current.isAuthenticated).toBe(true);
    expect(hookResult.current.user).toEqual({ username: 'existinguser', role: 'Admin' });
  });
});
