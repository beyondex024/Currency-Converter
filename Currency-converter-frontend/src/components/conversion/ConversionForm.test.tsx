import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen, waitFor } from '../../test/testUtils';
import userEvent from '@testing-library/user-event';
import { ConversionForm } from './ConversionForm';
import * as conversionApi from '../../services/api/conversionApi';

// Mock the conversion API
vi.mock('../../services/api/conversionApi', () => ({
  conversionApi: {
    convertCurrency: vi.fn(),
  },
}));

// Mock the toast context
const mockShowError = vi.fn();
const mockShowSuccess = vi.fn();

vi.mock('../../contexts/ToastContext', async (importOriginal) => {
  const actual = await importOriginal<typeof import('../../contexts/ToastContext')>();
  return {
    ...actual,
    useToastContext: () => ({
      showError: mockShowError,
      showSuccess: mockShowSuccess,
      showToast: vi.fn(),
      showWarning: vi.fn(),
      showInfo: vi.fn(),
      toasts: [],
      removeToast: vi.fn(),
    }),
  };
});

describe('ConversionForm', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  it('renders the conversion form', () => {
    render(<ConversionForm />);
    expect(screen.getByText('Currency Converter')).toBeInTheDocument();
    expect(screen.getByLabelText('Amount')).toBeInTheDocument();
    expect(screen.getByLabelText('From')).toBeInTheDocument();
    expect(screen.getByLabelText('To')).toBeInTheDocument();
    expect(screen.getByRole('button', { name: /convert/i })).toBeInTheDocument();
  });

  it('validates that amount must be positive', async () => {
    const user = userEvent.setup();
    render(<ConversionForm />);

    const amountInput = screen.getByLabelText('Amount') as HTMLInputElement;
    // Set value directly since number input with min="0" might prevent typing negative
    await user.clear(amountInput);
    await user.type(amountInput, '0');
    await user.selectOptions(screen.getByLabelText('From'), 'EUR');
    await user.selectOptions(screen.getByLabelText('To'), 'USD');
    await user.click(screen.getByRole('button', { name: /convert/i }));

    await waitFor(() => {
      expect(screen.getByText(/amount must be positive/i)).toBeInTheDocument();
    }, { timeout: 3000 });
  });

  it('validates that source and target currencies must be different', async () => {
    const user = userEvent.setup();
    render(<ConversionForm />);

    await user.type(screen.getByLabelText('Amount'), '100');
    await user.selectOptions(screen.getByLabelText('From'), 'EUR');
    await user.selectOptions(screen.getByLabelText('To'), 'EUR');
    await user.click(screen.getByRole('button', { name: /convert/i }));

    await waitFor(() => {
      expect(screen.getByText(/source and target currencies must be different/i)).toBeInTheDocument();
    });
  });

  it('submits form with valid data', async () => {
    const user = userEvent.setup();
    const mockResponse = {
      amount: 100,
      sourceCurrency: 'EUR',
      targetCurrency: 'USD',
      convertedAmount: 110,
      exchangeRate: 1.1,
      date: new Date().toISOString(),
    };

    vi.mocked(conversionApi.conversionApi.convertCurrency).mockResolvedValue(mockResponse);

    render(<ConversionForm />);

    await user.type(screen.getByLabelText('Amount'), '100');
    await user.selectOptions(screen.getByLabelText('From'), 'EUR');
    await user.selectOptions(screen.getByLabelText('To'), 'USD');
    await user.click(screen.getByRole('button', { name: /convert/i }));

    await waitFor(() => {
      expect(conversionApi.conversionApi.convertCurrency).toHaveBeenCalledWith({
        amount: 100,
        sourceCurrency: 'EUR',
        targetCurrency: 'USD',
      });
    });

    await waitFor(() => {
      expect(mockShowSuccess).toHaveBeenCalledWith('Currency converted successfully!');
    });
  });

  it('shows error toast on conversion failure', async () => {
    const user = userEvent.setup();
    vi.mocked(conversionApi.conversionApi.convertCurrency).mockRejectedValue({
      response: { data: { error: 'Currency not supported' } },
    });

    render(<ConversionForm />);

    await user.type(screen.getByLabelText('Amount'), '100');
    await user.selectOptions(screen.getByLabelText('From'), 'EUR');
    await user.selectOptions(screen.getByLabelText('To'), 'USD');
    await user.click(screen.getByRole('button', { name: /convert/i }));

    await waitFor(() => {
      expect(mockShowError).toHaveBeenCalledWith('Currency not supported');
    });
  });

  it('displays conversion result after successful conversion', async () => {
    const user = userEvent.setup();
    const mockResponse = {
      amount: 100,
      sourceCurrency: 'EUR',
      targetCurrency: 'USD',
      convertedAmount: 110,
      exchangeRate: 1.1,
      date: new Date().toISOString(),
    };

    vi.mocked(conversionApi.conversionApi.convertCurrency).mockResolvedValue(mockResponse);

    render(<ConversionForm />);

    await user.type(screen.getByLabelText('Amount'), '100');
    await user.selectOptions(screen.getByLabelText('From'), 'EUR');
    await user.selectOptions(screen.getByLabelText('To'), 'USD');
    await user.click(screen.getByRole('button', { name: /convert/i }));

    await waitFor(() => {
      expect(screen.getByText(/conversion result/i)).toBeInTheDocument();
      expect(screen.getByText(/100.00 EUR = 110.00 USD/i)).toBeInTheDocument();
    });
  });

  it('disables submit button while loading', async () => {
    const user = userEvent.setup();
    let resolveConversion: (value: any) => void;
    const conversionPromise = new Promise((resolve) => {
      resolveConversion = resolve;
    });
    vi.mocked(conversionApi.conversionApi.convertCurrency).mockReturnValue(conversionPromise as any);

    render(<ConversionForm />);

    await user.type(screen.getByLabelText('Amount'), '100');
    await user.selectOptions(screen.getByLabelText('From'), 'EUR');
    await user.selectOptions(screen.getByLabelText('To'), 'USD');
    await user.click(screen.getByRole('button', { name: /convert/i }));

    await waitFor(() => {
      expect(screen.getByRole('button', { name: /converting/i })).toBeDisabled();
    });

    resolveConversion!({
      amount: 100,
      sourceCurrency: 'EUR',
      targetCurrency: 'USD',
      convertedAmount: 110,
      exchangeRate: 1.1,
      date: new Date().toISOString(),
    });
  });

  it('shows excluded currencies with "(Not Supported)" label', () => {
    render(<ConversionForm />);
    
    // Check that TRY, PLN, THB, MXN are in the options with "(Not Supported)"
    // They appear in both dropdowns, so use getAllByText
    const tryOptions = screen.getAllByText('TRY (Not Supported)');
    const plnOptions = screen.getAllByText('PLN (Not Supported)');
    const thbOptions = screen.getAllByText('THB (Not Supported)');
    const mxnOptions = screen.getAllByText('MXN (Not Supported)');
    
    expect(tryOptions.length).toBeGreaterThan(0);
    expect(plnOptions.length).toBeGreaterThan(0);
    expect(thbOptions.length).toBeGreaterThan(0);
    expect(mxnOptions.length).toBeGreaterThan(0);
  });
});
