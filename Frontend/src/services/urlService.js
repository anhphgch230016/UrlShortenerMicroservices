import api from './api';

export const urlService = {
  createShortUrl: async (urlData) => {
    try {
      console.log('📤 Creating URL:', urlData);
      const response = await api.post('/urls', urlData);
      console.log('✅ URL created:', response.data);
      return response.data;
    } catch (error) {
      console.error('❌ Error details:', error.response?.data);
      throw error;
    }
  },

  getMyUrls: async (page = 1, pageSize = 10) => {
    const response = await api.get(`/urls/my-urls?page=${page}&pageSize=${pageSize}`);
    return response.data;
  },

  getUrlById: async (id) => {
    const response = await api.get(`/urls/details/${id}`);
    return response.data;
  },

  updateUrl: async (id, urlData) => {
    const response = await api.put(`/urls/${id}`, urlData);
    return response.data;
  },

  deleteUrl: async (id) => {
    await api.delete(`/urls/${id}`);
  },

  getUrlStats: async () => {
    const response = await api.get('/urls/stats');
    return response.data;
  },

  getUrlInfo: async (shortCode) => {
    const response = await api.get(`/urls/info/${shortCode}`);
    return response.data;
  },
};