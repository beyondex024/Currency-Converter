import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { useCurrencyConversion } from '../../hooks/useCurrencyConversion';
import { useToastContext } from '../../contexts/ToastContext';
import { COMMON_CURRENCIES, EXCLUDED_CURRENCIES } from '../../utils/constants';
import { LoadingSpinner } from '../common/LoadingSpinner';
import './ConversionForm.css';

const conversionSchema = z.object({
  amount: z.number().positive('Amount must be positive'),
  sourceCurrency: z.string().min(1, 'Source currency is required'),
  targetCurrency: z.string().min(1, 'Target currency is required'),
}).refine(
  (data) => data.sourceCurrency !== data.targetCurrency,
  { message: 'Source and target currencies must be different', path: ['targetCurrency'] }
);

type ConversionFormData = z.infer<typeof conversionSchema>;

export const ConversionForm = () => {
  const { convertCurrency, result, isLoading } = useCurrencyConversion();
  const { showError, showSuccess } = useToastContext();

  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<ConversionFormData>({
    resolver: zodResolver(conversionSchema),
  });

  const onSubmit = async (data: ConversionFormData) => {
    try {
      await convertCurrency(data);
      showSuccess('Currency converted successfully!');
    } catch (err: any) {
      const errorMessage = err.response?.data?.error || err.response?.data?.message || 'Conversion failed. Please try again.';
      showError(errorMessage);
    }
  };

  return (
    <div className="conversion-form-container">
      <h2>Currency Converter</h2>
      <form onSubmit={handleSubmit(onSubmit)} className="conversion-form">
        <div className="form-group">
          <label htmlFor="amount">Amount</label>
          <input
            id="amount"
            type="number"
            step="0.01"
            min="0"
            {...register('amount', { valueAsNumber: true })}
            className={errors.amount ? 'error' : ''}
          />
          {errors.amount && <span className="error-text">{errors.amount.message}</span>}
        </div>

        <div className="form-group">
          <label htmlFor="sourceCurrency">From</label>
          <select
            id="sourceCurrency"
            {...register('sourceCurrency')}
            className={errors.sourceCurrency ? 'error' : ''}
          >
            <option value="">Select currency</option>
            {COMMON_CURRENCIES.map((currency) => (
              <option key={currency} value={currency}>
                {currency} {EXCLUDED_CURRENCIES.includes(currency) && '(Not Supported)'}
              </option>
            ))}
          </select>
          {errors.sourceCurrency && (
            <span className="error-text">{errors.sourceCurrency.message}</span>
          )}
        </div>

        <div className="form-group">
          <label htmlFor="targetCurrency">To</label>
          <select
            id="targetCurrency"
            {...register('targetCurrency')}
            className={errors.targetCurrency ? 'error' : ''}
          >
            <option value="">Select currency</option>
            {COMMON_CURRENCIES.map((currency) => (
              <option key={currency} value={currency}>
                {currency} {EXCLUDED_CURRENCIES.includes(currency) && '(Not Supported)'}
              </option>
            ))}
          </select>
          {errors.targetCurrency && (
            <span className="error-text">{errors.targetCurrency.message}</span>
          )}
        </div>

        <button type="submit" disabled={isLoading} className="submit-button">
          {isLoading ? 'Converting...' : 'Convert'}
        </button>
      </form>

      {isLoading && <LoadingSpinner />}

      {result && (
        <div className="conversion-result">
          <h3>Conversion Result</h3>
          <div className="result-details">
            <p className="main-result">
              {result.amount.toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 })} {result.sourceCurrency} = {result.convertedAmount.toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 })} {result.targetCurrency}
            </p>
            <p className="exchange-rate">
              💱 Exchange Rate: 1 {result.sourceCurrency} = {result.exchangeRate.toFixed(4)} {result.targetCurrency}
            </p>
            <p className="date">📅 Rate Date: {new Date(result.date).toLocaleDateString('en-US', { year: 'numeric', month: 'long', day: 'numeric' })}</p>
          </div>
        </div>
      )}
    </div>
  );
};
