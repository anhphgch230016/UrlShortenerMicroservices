import { useState } from 'react';
import { Link } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import '../styles/Home.css';

function Home() {
  const { isAuthenticated } = useAuth();
  const [url, setUrl] = useState('');
  const [customCode, setCustomCode] = useState('');

  function handleShorten(e) {
    e.preventDefault();
    if (!isAuthenticated) {
      window.location.href = '/login';
    } else {
      window.location.href = '/urls';
    }
  }

  return (
    <div className="home-page">
      <div className="home-header">
        <div className="home-nav">
          <Link to="/" className="home-logo">
            <span className="logo-icon">🔗</span>
            <span className="logo-text">URL Shortener</span>
          </Link>
          <div className="home-nav-right">
            <span className="nav-item">📊 Redis</span>
            <span className="nav-item">✉️ RabbitMQ</span>
            {isAuthenticated ? (
              <Link to="/dashboard" className="nav-btn">Dashboard</Link>
            ) : (
              <Link to="/login" className="nav-btn">Login</Link>
            )}
          </div>
        </div>
      </div>

      <div className="home-main">
        <div className="home-container">
          <h1 className="home-main-title">URL Shortener</h1>
          <p className="home-main-subtitle">Create short, shareable links instantly</p>

          <div className="shortener-card">
            <form onSubmit={handleShorten}>
              <div className="form-field">
                <label className="field-label">Enter URL to shorten</label>
                <div className="input-wrapper">
                  <span className="input-icon">🔗</span>
                  <input
                    type="url"
                    className="url-input"
                    placeholder="https://example.com"
                    value={url}
                    onChange={function(e) { setUrl(e.target.value); }}
                    required
                  />
                </div>
              </div>

              <div className="form-field">
                <label className="field-label">Custom Code (optional)</label>
                <input
                  type="text"
                  className="custom-input"
                  placeholder="mycustomcode"
                  value={customCode}
                  onChange={function(e) { setCustomCode(e.target.value); }}
                  minLength="3"
                  pattern="[a-zA-Z0-9-_]+"
                />
                <p className="field-hint">Minimum 3 alphabetic characters (letters only)</p>
              </div>

              <button type="submit" className="shorten-btn">
                Shorten URL
              </button>
            </form>
          </div>
        </div>
      </div>
    </div>
  );
}

export default Home;