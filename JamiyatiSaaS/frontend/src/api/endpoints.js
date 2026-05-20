import api from '../api/client'

export const associationApi = {
  getAll: (params) => api.get('/associations', { params }),
  getById: (id) => api.get(`/associations/${id}`),
  create: (data) => api.post('/associations', data),
  update: (id, data) => api.put(`/associations/${id}`, data),
  delete: (id) => api.delete(`/associations/${id}`),
}

export const supervisorApi = {
  getAll: (associationId, params) => api.get(`/associations/${associationId}/supervisors`, { params }),
  create: (associationId, data) => api.post(`/associations/${associationId}/supervisors`, data),
  delete: (associationId, id) => api.delete(`/associations/${associationId}/supervisors/${id}`),
}

export const driverApi = {
  getAll: (associationId, params) => api.get(`/associations/${associationId}/drivers`, { params }),
  create: (associationId, data) => api.post(`/associations/${associationId}/drivers`, data),
  delete: (associationId, id) => api.delete(`/associations/${associationId}/drivers/${id}`),
  toggleAvailability: (associationId, id) => api.patch(`/associations/${associationId}/drivers/${id}/toggle-availability`),
}

export const donorApi = {
  getAll: (params) => api.get('/donors', { params }),
  getById: (id) => api.get(`/donors/${id}`),
  create: (data) => api.post('/donors', data),
  update: (id, data) => api.put(`/donors/${id}`, data),
  delete: (id) => api.delete(`/donors/${id}`),
}

export const donationApi = {
  getAll: (params) => api.get('/donations', { params }),
  getById: (id) => api.get(`/donations/${id}`),
  create: (data) => api.post('/donations', data),
  updateStatus: (id, status) => api.patch(`/donations/${id}/status`, status),
  assignDriver: (id, driverId) => api.patch(`/donations/${id}/assign-driver`, driverId),
  delete: (id) => api.delete(`/donations/${id}`),
}

export const dashboardApi = {
  getStats: (params) => api.get('/dashboard/stats', { params }),
}

export const notificationApi = {
  getAll: (params) => api.get('/notifications', { params }),
  getUnreadCount: () => api.get('/notifications/unread-count'),
  markAsRead: (id) => api.patch(`/notifications/${id}/read`),
  markAllAsRead: () => api.patch('/notifications/read-all'),
}

export const reportApi = {
  getAll: (params) => api.get('/reports', { params }),
  generate: (data) => api.post('/reports/generate', data),
  export: (id, format) => api.get(`/reports/${id}/export`, { params: { format } }),
}
