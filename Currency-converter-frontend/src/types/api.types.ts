export interface ExchangeRateResponse {
  base: string;
  date: string;
  rates: Record<string, number>;
}

export interface ConversionRequest {
  amount: number;
  sourceCurrency: string;
  targetCurrency: string;
}

export interface ConversionResponse {
  amount: number;
  sourceCurrency: string;
  targetCurrency: string;
  convertedAmount: number;
  exchangeRate: number;
  date: string;
}

export interface HistoricalRatesRequest {
  baseCurrency: string;
  startDate: string;
  endDate: string;
  page: number;
  pageSize: number;
}

export interface HistoricalRatesResponse {
  rates: ExchangeRateResponse[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}

export interface LoginRequest {
  username: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  username: string;
  role: string;
  expiresIn: number;
}

export interface ApiError {
  error: string;
  currency?: string;
}
