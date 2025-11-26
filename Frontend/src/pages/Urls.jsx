import { useState, useEffect } from 'react';
import { urlService } from '../services/urlService';
import '../styles/Urls.css';

function Urls() {
  const [urls, setUrls] = useState([]);
  const [loading, setLoading] = useState(true);
  const [showModal, setShowModal] = useState(false);
  const [formData, setFormData] = useState({
    originalUrl: '',
    customAlias: '',
    title: ''
  });
  const [error, setError] = useState('');
  const [successMessage, setSuccessMessage] = useState('');

  useEffect(function() {
    loadUrls();
  }, []);

  async function loadUrls() {
    try {
      setLoading(true);
      const response = await urlService.getMyUrls(1, 50);
      setUrls(response.data || []);
    } catch (err) {
      console.error('Failed to load URLs:', err);
      setError('Failed to load URLs');
    } finally {
      setLoading(false);
    }
  }

  async function handleCreate(e) {
    e.preventDefault();
    setError('');
    setSuccessMessage('');

    // Validate URL format
    if (!formData.originalUrl.startsWith('http://') && !formData.originalUrl.startsWith('https://')) {
      setError('URL must start with http:// or https://');
      return;
    }

    try {
      // Prepare data (only send non-empty fields)
      const data = {
        originalUrl: formData.originalUrl.trim(),
      };

      if (formData.customAlias && formData.customAlias.trim()) {
        data.customAlias = formData.customAlias.trim();
      }

      if (formData.title && formData.title.trim()) {
        data.title = formData.title.trim();
      }

      console.log('📤 Creating URL:', data);
      
      await urlService.createShortUrl(data);
      
      setShowModal(false);
      setFormData({ originalUrl: '', customAlias: '', title: '' });
      setSuccessMessage('Short URL created successfully!');
      
      // Reload URLs
      loadUrls();
      
      // Clear success message after 3 seconds
      setTimeout(function() {
        setSuccessMessage('');
      }, 3000);
      
    } catch (err) {
      console.error('❌ Create URL error:', err);
      console.error('❌ Error response:', err.response?.data);
      
      // Extract error message
      const errorMsg = err.response?.data?.error || 
                       err.response?.data?.errors?.CustomAlias?.[0] ||
                       err.response?.data?.errors?.OriginalUrl?.[0] ||
                       err.response?.data?.title ||
                       'Failed to create URL';
      
      setError(errorMsg);
    }
  }

  async function handleDelete(id) {
    if (window.confirm('Are you sure you want to delete this URL?')) {
      try {
        await urlService.deleteUrl(id);
        setSuccessMessage('URL deleted successfully!');
        loadUrls();
        
        // Clear success message after 3 seconds
        setTimeout(function() {
          setSuccessMessage('');
        }, 3000);
      } catch (err) {
        console.error('Failed to delete:', err);
        setError('Failed to delete URL');
      }
    }
  }

  function copyUrl(shortCode) {
    const fullUrl = 'http://localhost:5000/' + shortCode;
    navigator.clipboard.writeText(fullUrl);
    setSuccessMessage('Short URL copied to clipboard!');
    
    // Clear success message after 2 seconds
    setTimeout(function() {
      setSuccessMessage('');
    }, 2000);
  }

  function openCreateModal() {
    setShowModal(true);
    setError('');
    setFormData({ originalUrl: '', customAlias: '', title: '' });
  }

  function closeModal() {
    setShowModal(false);
    setError('');
  }

  if (loading) {
    return (
      <div style={{ minHeight: '100vh', display: 'flex', alignItems: 'center', justifyContent: 'center' }}>
        <div className="spinner"></div>
      </div>
    );
  }

  return (
    <div className="urls-page">
      <div className="container">
        <div className="urls-header">
          <div>
            <h1 className="urls-title">My URLs</h1>
            <p className="urls-subtitle">Manage your shortened links</p>
          </div>
          <button 
            onClick={openCreateModal} 
            className="btn btn-primary"
          >
            ➕ Create New URL
          </button>
        </div>

        {successMessage && (
          <div className="alert-success">
            <p>{successMessage}</p>
          </div>
        )}

        {error && !showModal && (
          <div className="alert-error">
            <p>{error}</p>
          </div>
        )}

        {urls.length === 0 ? (
          <div className="empty-state">
            <p className="empty-text">No URLs yet. Create your first one!</p>
          </div>
        ) : (
          <div className="url-list">
            {urls.map(function(url) {
              const shortUrl = 'http://localhost:5000/' + url.shortCode;
              const isActive = url.isActive;
              
              return (
                <div key={url.id} className="url-item">
                  <div className="url-content">
                    <div className="url-info">
                      <h3 className="url-title">{url.title || 'Untitled'}</h3>
                      <p className="url-original">
                        <strong>Original:</strong> {url.originalUrl}
                      </p>
                      
                      <div className="url-meta">
                        <div className="url-short"><a
                          
                            href={shortUrl}
                            target="_blank"
                            rel="noopener noreferrer"
                            className="url-short-link"
                            title="Click to test redirect"
                          >
                            🔗 localhost:5000/{url.shortCode}
                          </a>
                          <button 
                            onClick={function() { copyUrl(url.shortCode); }} 
                            className="copy-btn"
                            title="Copy to clipboard"
                          >
                            📋
                          </button>
                        </div>
                        
                        <span className="url-stats" title="Total clicks">
                          👁️ {url.clickCount} clicks
                        </span>
                        
                        <span className={isActive ? 'url-status active' : 'url-status inactive'}>
                          {isActive ? '✅ Active' : '❌ Inactive'}
                        </span>
                      </div>
                      
                      <p className="url-date">
                        Created: {new Date(url.createdAt).toLocaleString()}
                      </p>
                      
                      {url.lastAccessedAt && (
                        <p className="url-date">
                          Last accessed: {new Date(url.lastAccessedAt).toLocaleString()}
                        </p>
                      )}
                    </div>
                    
                    <button 
                      onClick={function() { handleDelete(url.id); }} 
                      className="delete-btn"
                      title="Delete this URL"
                    >
                      🗑️
                    </button>
                  </div>
                </div>
              );
            })}
          </div>
        )}

        {showModal && (
          <div className="modal-overlay" onClick={closeModal}>
            <div className="modal-content" onClick={function(e) { e.stopPropagation(); }}>
              <h2 className="modal-title">Create Short URL</h2>

              {error && (
                <div className="alert-error">
                  <p>{error}</p>
                </div>
              )}

              <form onSubmit={handleCreate} className="auth-form">
                <div className="form-group">
                  <label className="form-label">
                    Original URL <span style={{ color: 'red' }}>*</span>
                  </label>
                  <input
                    type="url"
                    required
                    value={formData.originalUrl}
                    onChange={function(e) { 
                      setFormData({ ...formData, originalUrl: e.target.value }); 
                    }}
                    className="input"
                    placeholder="https://example.com/very/long/url"
                  />
                  <small style={{ color: '#6b7280', fontSize: '12px' }}>
                    Must start with http:// or https://
                  </small>
                </div>

                <div className="form-group">
                  <label className="form-label">Custom Alias (optional)</label>
                  <input
                    type="text"
                    value={formData.customAlias}
                    onChange={function(e) { 
                      // Only allow letters, numbers, hyphens, underscores
                      const value = e.target.value.replace(/[^a-zA-Z0-9-_]/g, '');
                      setFormData({ ...formData, customAlias: value }); 
                    }}
                    className="input"
                    placeholder="my-custom-link"
                    minLength="3"
                    maxLength="50"
                    pattern="[a-zA-Z0-9-_]{3,50}"
                  />
                  <small style={{ color: '#6b7280', fontSize: '12px' }}>
                    3-50 characters: letters, numbers, hyphens, and underscores only
                  </small>
                </div>

                <div className="form-group">
                  <label className="form-label">Title (optional)</label>
                  <input
                    type="text"
                    value={formData.title}
                    onChange={function(e) { 
                      setFormData({ ...formData, title: e.target.value }); 
                    }}
                    className="input"
                    placeholder="My Link"
                    maxLength="200"
                  />
                  <small style={{ color: '#6b7280', fontSize: '12px' }}>
                    A friendly name for this link (max 200 characters)
                  </small>
                </div>

                <div className="modal-buttons">
                  <button type="submit" className="btn btn-primary">
                    ✅ Create
                  </button>
                  <button
                    type="button"
                    onClick={closeModal}
                    className="btn btn-secondary"
                  >
                    ❌ Cancel
                  </button>
                </div>
              </form>
            </div>
          </div>
        )}
      </div>
    </div>
  );
}

export default Urls;