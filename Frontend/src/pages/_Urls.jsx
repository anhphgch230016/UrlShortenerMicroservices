import { useState, useEffect } from "react";
import { urlService } from "../services/urlService";
import "../styles/Urls.css";

function Urls() {
  const [urls, setUrls] = useState([]);
  const [loading, setLoading] = useState(true);
  const [showModal, setShowModal] = useState(false);
  const [formData, setFormData] = useState({
    originalUrl: "",
    customAlias: "",
    title: "",
  });
  const [error, setError] = useState("");

  useEffect(function () {
    loadUrls();
  }, []);

  async function loadUrls() {
    try {
      const response = await urlService.getMyUrls(1, 50);
      setUrls(response.data);
      setLoading(false);
    } catch (err) {
      console.error("Failed to load URLs:", err);
      setLoading(false);
    }
  }

  async function handleCreate(e) {
    e.preventDefault();
    setError("");
    try {
      await urlService.createShortUrl(formData);
      setShowModal(false);
      setFormData({ originalUrl: "", customAlias: "", title: "" });
      loadUrls();
    } catch (err) {
      setError(err.response?.data?.error || "Failed to create URL");
    }
  }

  async function handleDelete(id) {
    if (window.confirm("Delete this URL?")) {
      try {
        await urlService.deleteUrl(id);
        loadUrls();
      } catch (err) {
        alert("Failed to delete");
      }
    }
  }

  function copyUrl(code) {
    const fullUrl = window.location.origin + "/" + code;
    navigator.clipboard.writeText(fullUrl);
    alert("Copied to clipboard!");
  }

  if (loading) {
    return (
      <div
        style={{
          minHeight: "100vh",
          display: "flex",
          alignItems: "center",
          justifyContent: "center",
        }}
      >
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
            onClick={function () {
              setShowModal(true);
            }}
            className="btn btn-primary"
          >
            Create New URL
          </button>
        </div>

        {urls.length === 0 ? (
          <div className="empty-state">
            <p className="empty-text">No URLs yet. Create your first one!</p>
          </div>
        ) : (
          <div className="url-list">
            {urls.map(function (url) {
              const shortLink = window.location.host + "/" + url.shortCode;
              const isActive = url.isActive;

              return (
                <div key={url.id} className="url-item">
                  <div className="url-content">
                    <div className="url-info">
                      <h3 className="url-title">{url.title || "Untitled"}</h3>
                      <p className="url-original">{url.originalUrl}</p>
                      <div className="url-meta">
                        <div className="url-short">
                          <a
                            href={"/" + url.shortCode}
                            target="_blank"
                            rel="noopener noreferrer"
                            className="url-short-link"
                          >
                            {shortLink}
                          </a>
                          <button
                            onClick={function () {
                              copyUrl(url.shortCode);
                            }}
                            className="copy-btn"
                          >
                            📋
                          </button>
                        </div>
                        <span className="url-stats">
                          👁️ {url.clickCount} clicks
                        </span>
                        <span
                          className={
                            isActive
                              ? "url-status active"
                              : "url-status inactive"
                          }
                        >
                          {isActive ? "✅ Active" : "❌ Inactive"}
                        </span>
                      </div>
                      <p className="url-date">
                        Created: {new Date(url.createdAt).toLocaleString()}
                      </p>
                    </div>
                    <button
                      onClick={function () {
                        handleDelete(url.id);
                      }}
                      className="delete-btn"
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
          <div className="modal-overlay">
            <div className="modal-content">
              <h2 className="modal-title">Create Short URL</h2>

              {error && (
                <div className="alert-error">
                  <p>{error}</p>
                </div>
              )}

              <form onSubmit={handleCreate} className="auth-form">
                <div className="form-group">
                  <label className="form-label">Original URL</label>
                  <input
                    type="url"
                    required
                    value={formData.originalUrl}
                    onChange={function (e) {
                      setFormData({ ...formData, originalUrl: e.target.value });
                    }}
                    className="input"
                    placeholder="https://example.com"
                  />
                </div>

                <div className="form-group">
                  <label className="form-label">Custom Alias (optional)</label>
                  <input
                    type="text"
                    value={formData.customAlias}
                    onChange={function (e) {
                      setFormData({ ...formData, customAlias: e.target.value });
                    }}
                    className="input"
                    placeholder="my-link"
                  />
                </div>

                <div className="form-group">
                  <label className="form-label">Title (optional)</label>
                  <input
                    type="text"
                    value={formData.title}
                    onChange={function (e) {
                      setFormData({ ...formData, title: e.target.value });
                    }}
                    className="input"
                    placeholder="My Link"
                  />
                </div>

                <div className="modal-buttons">
                  <button type="submit" className="btn btn-primary">
                    Create
                  </button>
                  <button
                    type="button"
                    onClick={function () {
                      setShowModal(false);
                      setError("");
                    }}
                    className="btn btn-secondary"
                  >
                    Cancel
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
