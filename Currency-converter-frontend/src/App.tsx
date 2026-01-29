import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { useAuth } from './hooks/useAuth';
import { ToastProvider, useToastContext } from './contexts/ToastContext';
import { HomePage } from './pages/HomePage';
import { LatestRatesPage } from './pages/LatestRatesPage';
import { HistoricalRatesPage } from './pages/HistoricalRatesPage';
import { LoginPage } from './pages/LoginPage';
import { Navigation } from './components/Navigation';
import { ToastContainer } from './components/common/ToastContainer';
import './App.css';

const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      retry: 3,
      refetchOnWindowFocus: false,
    },
  },
});

const ProtectedRoute = ({ children }: { children: React.ReactNode }) => {
  const { isAuthenticated, isLoading } = useAuth();

  if (isLoading) {
    return <div>Loading...</div>;
  }

  if (!isAuthenticated) {
    return <Navigate to="/login" replace />;
  }

  return <>{children}</>;
};

const AppContent = () => {
  const { toasts, removeToast } = useToastContext();

  return (
    <BrowserRouter>
      <div className="app">
        <Routes>
          <Route path="/login" element={<LoginPage />} />
          <Route
            path="/"
            element={
              <ProtectedRoute>
                <>
                  <Navigation />
                  <HomePage />
                </>
              </ProtectedRoute>
            }
          />
          <Route
            path="/rates"
            element={
              <ProtectedRoute>
                <>
                  <Navigation />
                  <LatestRatesPage />
                </>
              </ProtectedRoute>
            }
          />
          <Route
            path="/historical"
            element={
              <ProtectedRoute>
                <>
                  <Navigation />
                  <HistoricalRatesPage />
                </>
              </ProtectedRoute>
            }
          />
        </Routes>
        <ToastContainer toasts={toasts} onRemove={removeToast} />
      </div>
    </BrowserRouter>
  );
};

function App() {
  return (
    <QueryClientProvider client={queryClient}>
      <ToastProvider>
        <AppContent />
      </ToastProvider>
    </QueryClientProvider>
  );
}

export default App;
