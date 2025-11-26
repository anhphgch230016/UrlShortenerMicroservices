import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../../context/AuthContext';
import '../../styles/Navbar.css';

function Navbar() {
  const { isAuthenticated, user, logout } = useAuth();
  const navigate = useNavigate();

  async function handleLogout() {
    await logout();
    navigate('/login');
  }

  return (
    <nav className="navbar">
      <div className="navbar-content">
        <Link to="/" className="navbar-logo">
          <span>🔗</span>
          <span>URL Shortener</span>
        </Link>

        <div className="navbar-links">
          {isAuthenticated && (
            <>
              <Link to="/dashboard" className="navbar-link">Dashboard</Link>
              <Link to="/urls" className="navbar-link">My URLs</Link>
              <Link to="/users" className="navbar-link">Users</Link>
            </>
          )}
        </div>

        <div className="navbar-user">
          {isAuthenticated ? (
            <>
              <span className="navbar-username">👤 {user?.fullName}</span>
              <button onClick={handleLogout} className="navbar-btn navbar-btn-logout">
                Logout
              </button>
            </>
          ) : (
            <>
              <Link to="/login">
                <button className="navbar-btn navbar-btn-login">Login</button>
              </Link>
              <Link to="/register">
                <button className="navbar-btn navbar-btn-register">Register</button>
              </Link>
            </>
          )}
        </div>
      </div>
    </nav>
  );
}

export default Navbar;