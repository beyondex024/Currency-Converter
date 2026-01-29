import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen, waitFor } from '../testUtils';
import userEvent from '@testing-library/user-event';
import { ConversionForm } from '../../components/conversion/ConversionForm';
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

describe('Currency Conversion Flow Integration', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  it('completes full conversion flow successfully', async () => {
    const user = userEvent.setup();
    const mockResponse = {
      amount: 100,
      sourceCurrency: 'EUR',
      targetCurrency: 'USD',
      convertedAmount: 110.5,
      exchangeRate: 1.105,
      date: new Date().toISOString(),
    };

    vi.mocked(conversionApi.conversionApi.convertCurrency).mockResolvedValue(mockResponse);

    render(<ConversionForm />);

    // Fill in conversion form
    await user.type(screen.getByLabelText('Amount'), '100');
    await user.selectOptions(screen.getByLabelText('From'), 'EUR');
    await user.selectOptions(screen.getByLabelText('To'), 'USD');
    
    // Submit form
    await user.click(screen.getByRole('button', { name: /convert/i }));

    // Wait for API call
    await waitFor(() => {
      expect(conversionApi.conversionApi.convertCurrency).toHaveBeenCalledWith({
        amount: 100,
        sourceCurrency: 'EUR',
        targetCurrency: 'USD',
      });
    });

    // Verify success toast
    await waitFor(() => {
      expect(mockShowSuccess).toHaveBeenCalledWith('Currency converted successfully!');
    });

    // Verify result is displayed
    await waitFor(() => {
      expect(screen.getByText(/conversion result/i)).toBeInTheDocument();
      expect(screen.getByText(/100.00 EUR = 110.50 USD/i)).toBeInTheDocument();
    });
  });

  it('handles conversion error for excluded currency', async () => {
    const user = userEvent.setup();
    vi.mocked(conversionApi.conversionApi.convertCurrency).mockRejectedValue({
      response: {
        data: {
          error: "Currency 'TRY' (TRY, PLN, THB, or MXN) is not supported for conversion. Please use a different currency.",
        },
      },
    });

    render(<ConversionForm />);

    await user.type(screen.getByLabelText('Amount'), '100');
    await user.selectOptions(screen.getByLabelText('From'), 'TRY');
    await user.selectOptions(screen.getByLabelText('To'), 'USD');
    await user.click(screen.getByRole('button', { name: /convert/i }));

    await waitFor(() => {
      expect(mockShowError).toHaveBeenCalledWith(
        expect.stringContaining("Currency 'TRY'")
      );
    });
  });

  it('validates form before submission', async () => {
    const user = userEvent.setup();
    render(<ConversionForm />);

    // Try to submit without filling form
    await user.click(screen.getByRole('button', { name: /convert/i }));

    // Should not call API
    expect(conversionApi.conversionApi.convertCurrency).not.toHaveBeenCalled();
  });

  it('shows loading state during conversion', async () => {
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

    // Verify loading state
    await waitFor(() => {
      expect(screen.getByRole('button', { name: /converting/i })).toBeDisabled();
    });

    // Resolve the promise
    resolveConversion!({
      amount: 100,
      sourceCurrency: 'EUR',
      targetCurrency: 'USD',
      convertedAmount: 110,
      exchangeRate: 1.1,
      date: new Date().toISOString(),
    });
  });
});
