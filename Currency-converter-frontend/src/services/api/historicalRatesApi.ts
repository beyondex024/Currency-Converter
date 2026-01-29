import { apiClient } from './client';
import { HistoricalRatesRequest, HistoricalRatesResponse } from '../../types/api.types';

export const historicalRatesApi = {
  getHistoricalRates: async (request: HistoricalRatesRequest): Promise<HistoricalRatesResponse> => {
    const params = new URLSearchParams({
      baseCurrency: request.baseCurrency,
      startDate: request.startDate,
      endDate: request.endDate,
      page: request.page.toString(),
      pageSize: request.pageSize.toString(),
    });

    const response = await apiClient.instance.get<HistoricalRatesResponse>(
      `/exchangerates/historical?${params.toString()}`
    );
    return response.data;
  },
};
