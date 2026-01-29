import { Link, useLocation, useNavigate } from 'react-router-dom';
import { useAuth } from '../hooks/useAuth';
import './Navigation.css';

export const Navigation = () => {
  const { logout, user } = useAuth();
  const location = useLocation();
  const navigate = useNavigate();

  const isActive = (path: string) => location.pathname === path;

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  return (
    <nav className="navigation">
      <div className="nav-container">
        <div className="nav-brand">
          <Link to="/">Currency Converter</Link>
        </div>
        <div className="nav-links">
          <Link to="/" className={isActive('/') ? 'active' : ''}>
            Convert
          </Link>
          <Link to="/rates" className={isActive('/rates') ? 'active' : ''}>
            Latest Rates
          </Link>
          <Link to="/historical" className={isActive('/historical') ? 'active' : ''}>
            Historical
          </Link>
        </div>
        <div className="nav-user">
          {user?.username && (
            <div className="user-info">
              <span className="user-label">Welcome,</span>
              <span className="username">{user.username}</span>
              {user.role && <span className="user-role">({user.role})</span>}
            </div>
          )}
          <button onClick={handleLogout} className="logout-button">
            Logout
          </button>
        </div>
      </div>
    </nav>
  );
};
