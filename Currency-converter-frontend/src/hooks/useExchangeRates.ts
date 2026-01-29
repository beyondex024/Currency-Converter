import { useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import { exchangeRatesApi } from '../services/api/exchangeRatesApi';

export const useExchangeRates = (baseCurrency: string = 'EUR') => {
  const [selectedBase, setSelectedBase] = useState(baseCurrency);

  const { data, isLoading, error, refetch } = useQuery({
    queryKey: ['exchangeRates', selectedBase],
    queryFn: () => exchangeRatesApi.getLatestRates(selectedBase),
    staleTime: 5 * 60 * 1000, // 5 minutes
    refetchOnWindowFocus: false,
  });

  return {
    rates: data,
    isLoading,
    error,
    baseCurrency: selectedBase,
    setBaseCurrency: setSelectedBase,
    refetch,
  };
};
