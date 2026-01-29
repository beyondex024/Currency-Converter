import { useState } from 'react';
import { useMutation } from '@tanstack/react-query';
import { conversionApi } from '../services/api/conversionApi';
import { ConversionRequest, ConversionResponse } from '../types/api.types';

export const useCurrencyConversion = () => {
  const [result, setResult] = useState<ConversionResponse | null>(null);

  const mutation = useMutation({
    mutationFn: (request: ConversionRequest) => conversionApi.convertCurrency(request),
    onSuccess: (data) => {
      setResult(data);
    },
    onError: () => {
      setResult(null);
    },
  });

  const convertCurrency = async (request: ConversionRequest) => {
    return mutation.mutateAsync(request);
  };

  return {
    convertCurrency,
    result,
    isLoading: mutation.isPending,
    error: mutation.error,
  };
};
