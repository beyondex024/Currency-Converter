import { useHistoricalRates } from '../../hooks/useHistoricalRates';
import { useAuth } from '../../hooks/useAuth';
import { COMMON_CURRENCIES } from '../../utils/constants';
import { formatDate } from '../../utils/formatters';
import { LoadingSpinner } from '../common/LoadingSpinner';
import { ErrorMessage } from '../common/ErrorMessage';
import { Pagination } from '../common/Pagination';
import { AxiosError } from 'axios';
import './HistoricalRates.css';

export const HistoricalRates = () => {
  const { data, isLoading, error, request, updateRequest } = useHistoricalRates();
  const { user } = useAuth();
  
  // Check if error is 403 Forbidden (access denied)
  const isForbidden = error instanceof AxiosError && error.response?.status === 403;

  const handleDateChange = (field: 'startDate' | 'endDate', value: string) => {
    updateRequest({ [field]: value, page: 1 });
  };

  const handleBaseCurrencyChange = (currency: string) => {
    updateRequest({ baseCurrency: currency, page: 1 });
  };

  const handlePageChange = (page: number) => {
    updateRequest({ page });
  };

  return (
    <div className="historical-rates-container">
      <div className="historical-header">
        <h2>Historical Exchange Rates</h2>
        {data && data.rates.length > 0 && (
          <div className="header-badge">
            <span className="badge-label">Base:</span>
            <span className="badge-value">{request.baseCurrency}</span>
            <span className="badge-separator">|</span>
            <span className="badge-label">Currencies:</span>
            <span className="badge-value">{Object.keys(data.rates[0].rates).length}</span>
          </div>
        )}
      </div>

      <div className="historical-controls">
        <div className="control-group">
          <label htmlFor="baseCurrency">
            <span className="label-icon">💱</span>
            Base Currency
          </label>
          <select
            id="baseCurrency"
            value={request.baseCurrency}
            onChange={(e) => handleBaseCurrencyChange(e.target.value)}
            className="currency-select"
          >
            {COMMON_CURRENCIES.map((currency) => (
              <option key={currency} value={currency}>
                {currency}
              </option>
            ))}
          </select>
        </div>

        <div className="control-group">
          <label htmlFor="startDate">
            <span className="label-icon">📅</span>
            Start Date
          </label>
          <input
            id="startDate"
            type="date"
            value={request.startDate}
            onChange={(e) => handleDateChange('startDate', e.target.value)}
            max={request.endDate}
          />
        </div>

        <div className="control-group">
          <label htmlFor="endDate">
            <span className="label-icon">📅</span>
            End Date
          </label>
          <input
            id="endDate"
            type="date"
            value={request.endDate}
            onChange={(e) => handleDateChange('endDate', e.target.value)}
            max={new Date().toISOString().split('T')[0]}
            min={request.startDate}
          />
        </div>

        <div className="control-group">
          <label htmlFor="pageSize">
            <span className="label-icon">📄</span>
            Rows Per Page
          </label>
          <select
            id="pageSize"
            value={request.pageSize}
            onChange={(e) => updateRequest({ pageSize: parseInt(e.target.value), page: 1 })}
            className="page-size-select"
          >
            <option value="5">5</option>
            <option value="10">10</option>
            <option value="20">20</option>
            <option value="50">50</option>
          </select>
        </div>
      </div>

      {isLoading && <LoadingSpinner />}
      {isForbidden && (
        <ErrorMessage 
          message="Sorry, historical rates are only available to Admin users. If you need access to this feature, please contact your administrator or log in with an admin account. Thank you for your understanding!" 
        />
      )}
      {error && !isForbidden && (
        <ErrorMessage message="Failed to load historical rates. Please try again." />
      )}

      {data && data.rates.length > 0 && (
        <>
          <div className="table-info-bar">
            <div className="info-item">
              <span className="info-label">Date Range:</span>
              <span className="info-value">
                {formatDate(data.rates[0].date)} → {formatDate(data.rates[data.rates.length - 1].date)}
              </span>
            </div>
            <div className="info-item">
              <span className="info-label">Showing:</span>
              <span className="info-value">
                {data.rates.length} of {data.totalCount} dates
              </span>
            </div>
          </div>

          <div className="historical-table-wrapper">
            <div className="table-scroll-indicator">
              <span>← Scroll horizontally to see all currencies →</span>
            </div>
            <div className="historical-table-container">
              <table className="historical-table">
                <thead>
                  <tr>
                    <th className="date-header">
                      <div className="header-content">
                        <span>Date</span>
                      </div>
                    </th>
                    {Object.keys(data.rates[0].rates)
                      .sort((a, b) => a.localeCompare(b))
                      .map((currency) => (
                        <th key={currency} className="currency-header">
                          <div className="header-content">
                            <span>{currency}</span>
                          </div>
                        </th>
                      ))}
                  </tr>
                </thead>
                <tbody>
                  {data.rates.map((rate, index) => (
                    <tr key={index} className={index % 2 === 0 ? 'even-row' : 'odd-row'}>
                      <td className="date-cell">
                        <div className="date-content">
                          {formatDate(rate.date)}
                        </div>
                      </td>
                      {Object.keys(data.rates[0].rates)
                        .sort((a, b) => a.localeCompare(b))
                        .map((currency) => (
                          <td key={currency} className="rate-cell">
                            {rate.rates[currency] ? (
                              <span className="rate-value">{rate.rates[currency].toFixed(4)}</span>
                            ) : (
                              <span className="rate-missing">-</span>
                            )}
                          </td>
                        ))}
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>

          <div className="pagination-section">
            <div className="pagination-info">
              <span className="pagination-text">
                Page <strong>{data.page}</strong> of <strong>{data.totalPages}</strong>
              </span>
              <span className="pagination-separator">•</span>
              <span className="pagination-text">
                <strong>{data.totalCount}</strong> total dates
              </span>
            </div>

            <Pagination
              currentPage={data.page}
              totalPages={data.totalPages}
              onPageChange={handlePageChange}
            />
          </div>
        </>
      )}
    </div>
  );
};
