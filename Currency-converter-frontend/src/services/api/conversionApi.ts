import { apiClient } from './client';
import { ConversionRequest, ConversionResponse } from '../../types/api.types';

export const conversionApi = {
  convertCurrency: async (request: ConversionRequest): Promise<ConversionResponse> => {
    const response = await apiClient.instance.post<ConversionResponse>(
      '/currency/convert',
      request
    );
    return response.data;
  },
};
