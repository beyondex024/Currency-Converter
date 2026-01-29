import { useExchangeRates } from '../../hooks/useExchangeRates';
import { COMMON_CURRENCIES } from '../../utils/constants';
import { formatCurrency } from '../../utils/formatters';
import { LoadingSpinner } from '../common/LoadingSpinner';
import { ErrorMessage } from '../common/ErrorMessage';
import './LatestRates.css';

export const LatestRates = () => {
  const { rates, isLoading, error, baseCurrency, setBaseCurrency, refetch } = useExchangeRates();

  return (
    <div className="latest-rates-container">
      <div className="rates-header">
        <h2>Latest Exchange Rates</h2>
        <div className="controls">
          <label htmlFor="baseCurrency">Base Currency:</label>
          <select
            id="baseCurrency"
            value={baseCurrency}
            onChange={(e) => setBaseCurrency(e.target.value)}
            className="currency-select"
          >
            {COMMON_CURRENCIES.map((currency) => (
              <option key={currency} value={currency}>
                {currency}
              </option>
            ))}
          </select>
          <button onClick={() => refetch()} className="refresh-button">
            Refresh
          </button>
        </div>
      </div>

      {isLoading && <LoadingSpinner />}
      {error && <ErrorMessage message="Failed to load exchange rates. Please try again." />}

      {rates && (
        <div className="rates-grid">
          {Object.entries(rates.rates)
            .sort(([a], [b]) => a.localeCompare(b))
            .map(([currency, rate]) => (
              <div key={currency} className="rate-card">
                <div className="currency-code">{currency}</div>
                <div className="rate-value">{rate.toFixed(4)}</div>
                <div className="rate-description">
                  1 {baseCurrency} = {rate.toFixed(4)} {currency}
                </div>
              </div>
            ))}
        </div>
      )}

      {rates && (
        <p className="rates-date">
          Last updated: {new Date(rates.date).toLocaleString()}
        </p>
      )}
    </div>
  );
};
