import { useState, useEffect } from 'react';
import { useAuth } from '../context/AuthContext';
import { urlService } from '../services/urlService';
import { userService } from '../services/userService';
import '../styles/Dashboard.css';

function Dashboard() {
  const { user } = useAuth();
  const [urlStats, setUrlStats] = useState(null);
  const [userStats, setUserStats] = useState(null);
  const [loading, setLoading] = useState(true);

  useEffect(function() {
    loadStats();
  }, []);

  async function loadStats() {
    try {
      const urlData = await urlService.getUrlStats();
      const userData = await userService.getUserStats();
      setUrlStats(urlData);
      setUserStats(userData);
    } catch (error) {
      console.error('Failed to load stats:', error);
    } finally {
      setLoading(false);
    }
  }

  if (loading) {
    return (
      <div style={{ minHeight: '100vh', display: 'flex', alignItems: 'center', justifyContent: 'center' }}>
        <div className="spinner"></div>
      </div>
    );
  }

  return (
    <div className="dashboard">
      <div className="container">
        <div className="dashboard-welcome">
          <h1 className="dashboard-title">Welcome back, {user?.fullName}! 👋</h1>
          <p className="dashboard-subtitle">Here's what's happening with your URLs and users</p>
        </div>

        <div className="stats-grid">
          <div className="stat-card">
            <div className="stat-info">
              <p className="stat-label">Total URLs</p>
              <p className="stat-value" style={{ color: '#3b82f6' }}>
                {urlStats?.totalUrls || 0}
              </p>
            </div>
            <div className="stat-icon blue">
              <span>🔗</span>
            </div>
          </div>

          <div className="stat-card">
            <div className="stat-info">
              <p className="stat-label">Total Clicks</p>
              <p className="stat-value" style={{ color: '#10b981' }}>
                {urlStats?.totalClicks || 0}
              </p>
            </div>
            <div className="stat-icon green">
              <span>📈</span>
            </div>
          </div>

          <div className="stat-card">
            <div className="stat-info">
              <p className="stat-label">Active URLs</p>
              <p className="stat-value" style={{ color: '#8b5cf6' }}>
                {urlStats?.activeUrls || 0}
              </p>
            </div>
            <div className="stat-icon purple">
              <span>✅</span>
            </div>
          </div>

          <div className="stat-card">
            <div className="stat-info">
              <p className="stat-label">Total Users</p>
              <p className="stat-value" style={{ color: '#f59e0b' }}>
                {userStats?.totalUsers || 0}
              </p>
            </div>
            <div className="stat-icon orange">
              <span>👥</span>
            </div>
          </div>
        </div>

        <div className="actions-card">
          <h2 className="actions-title">Quick Actions</h2>
          <div className="actions-grid">
            <a href="/urls" className="action-item blue">
              <span className="action-icon">➕</span>
              <div className="action-info">
                <p className="action-title">Create New URL</p>
                <p className="action-description">Shorten a new link</p>
              </div>
            </a>

            <a href="/urls" className="action-item green">
              <span className="action-icon">📋</span>
              <div className="action-info">
                <p className="action-title">View All URLs</p>
                <p className="action-description">Manage your links</p>
              </div>
            </a>

            <a href="/users" className="action-item purple">
              <span className="action-icon">👥</span>
              <div className="action-info">
                <p className="action-title">Manage Users</p>
                <p className="action-description">View all users</p>
              </div>
            </a>
          </div>
        </div>
      </div>
    </div>
  );
}

export default Dashboard;