import api from './api';

export const userService = {
  getAllUsers: async (page = 1, pageSize = 10) => {
    const response = await api.get(`/users?page=${page}&pageSize=${pageSize}`);
    return response.data;
  },

  getUserById: async (id) => {
    const response = await api.get(`/users/${id}`);
    return response.data;
  },

  createUser: async (userData) => {
    const response = await api.post('/users', userData);
    return response.data;
  },

  updateUser: async (id, userData) => {
    const response = await api.put(`/users/${id}`, userData);
    return response.data;
  },

  deleteUser: async (id) => {
    await api.delete(`/users/${id}`);
  },

  getUserStats: async () => {
    const response = await api.get('/users/stats');
    return response.data;
  },
};