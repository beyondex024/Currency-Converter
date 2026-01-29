import { useState, useEffect } from 'react';
import { authApi } from '../services/api/authApi';
import { apiClient } from '../services/api/client';
import { LoginRequest } from '../types/api.types';

export const useAuth = () => {
  const [isAuthenticated, setIsAuthenticated] = useState(false);
  const [isLoading, setIsLoading] = useState(true);
  const [user, setUser] = useState<{ username: string; role: string } | null>(null);

  useEffect(() => {
    const token = localStorage.getItem('authToken');
    const storedUser = localStorage.getItem('userInfo');
    
    if (token && storedUser) {
      try {
        const userInfo = JSON.parse(storedUser);
        setUser(userInfo);
        setIsAuthenticated(true);
      } catch (error) {
        // Invalid stored data, clear it
        localStorage.removeItem('authToken');
        localStorage.removeItem('userInfo');
      }
    }
    setIsLoading(false);
  }, []);

  const login = async (credentials: LoginRequest) => {
    try {
      const response = await authApi.login(credentials);
      apiClient.setAuthToken(response.token);
      const userInfo = { username: response.username, role: response.role };
      setUser(userInfo);
      setIsAuthenticated(true);
      
      // Store user info in localStorage
      localStorage.setItem('userInfo', JSON.stringify(userInfo));
      
      return response;
    } catch (error) {
      throw error;
    }
  };

  const logout = () => {
    apiClient.clearAuthToken();
    localStorage.removeItem('userInfo');
    setIsAuthenticated(false);
    setUser(null);
  };

  return {
    isAuthenticated,
    isLoading,
    user,
    login,
    logout,
  };
};
