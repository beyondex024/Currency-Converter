import { useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import { historicalRatesApi } from '../services/api/historicalRatesApi';
import { HistoricalRatesRequest } from '../types/api.types';

export const useHistoricalRates = () => {
  const [request, setRequest] = useState<HistoricalRatesRequest>({
    baseCurrency: 'EUR',
    startDate: new Date(Date.now() - 30 * 24 * 60 * 60 * 1000).toISOString().split('T')[0],
    endDate: new Date().toISOString().split('T')[0],
    page: 1,
    pageSize: 5,
  });

  const { data, isLoading, error, refetch } = useQuery({
    queryKey: ['historicalRates', request],
    queryFn: () => historicalRatesApi.getHistoricalRates(request),
    staleTime: 10 * 60 * 1000, // 10 minutes
    refetchOnWindowFocus: false,
  });

  const updateRequest = (updates: Partial<HistoricalRatesRequest>) => {
    setRequest((prev) => ({ ...prev, ...updates }));
  };

  return {
    data,
    isLoading,
    error,
    request,
    updateRequest,
    refetch,
  };
};
