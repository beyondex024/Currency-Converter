import axios from 'axios';
import { LoginRequest, LoginResponse } from '../../types/api.types';

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000';

export const authApi = {
  login: async (request: LoginRequest): Promise<LoginResponse> => {
    const response = await axios.post<LoginResponse>(
      `${API_BASE_URL}/api/auth/login`,
      request
    );
    return response.data;
  },
};
