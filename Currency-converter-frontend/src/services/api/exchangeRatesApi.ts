import { apiClient } from './client';
import { ExchangeRateResponse } from '../../types/api.types';

export const exchangeRatesApi = {
  getLatestRates: async (baseCurrency: string = 'EUR'): Promise<ExchangeRateResponse> => {
    const response = await apiClient.instance.get<ExchangeRateResponse>(
      `/exchangerates/latest?baseCurrency=${baseCurrency}`
    );
    return response.data;
  },
};
