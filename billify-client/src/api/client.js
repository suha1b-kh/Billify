import axios from 'axios';

const api = axios.create({ baseURL: import.meta.env.VITE_API_URL || '/api' });

api.interceptors.request.use((config) => {
    const token = localStorage.getItem('billify-token');
    if (token) config.headers.Authorization = `Bearer ${token}`;
    const lang = localStorage.getItem('billify-lang') || 'en';
    config.headers['Accept-Language'] = lang;
    return config;
});

api.interceptors.response.use(
    (res) => res.data,
    (err) => {
        const data = err.response?.data;
        if (err.response?.status === 401) {
            localStorage.removeItem('billify-token');
            window.location.href = '/login';
        }
        return Promise.reject(data || { description: 'Network error', errorCode: 'NETWORK_ERROR' });
    }
);

// Auth
export const authApi = {
    login: (data) => api.post('/auth/login', data),
    register: (data) => api.post('/auth/register', data),
};

// Customers
export const customerApi = {
    getAll: () => api.get('/customeraccounts'),
    getById: (id) => api.get(`/customeraccounts/${id}`),
    create: (data) => api.post('/customeraccounts', data),
};

// Services
export const serviceApi = {
    getAll: () => api.get('/services'),
    getById: (id) => api.get(`/services/${id}`),
    create: (data) => api.post('/services', data),
};

// Invoices
export const invoiceApi = {
    getAll: (customerAccountId) => api.get('/invoices', { params: { customerAccountId } }),
    getById: (id) => api.get(`/invoices/${id}`),
    create: (data) => api.post('/invoices', data),
};

// Payments
export const paymentApi = {
    getAll: () => api.get('/payments'),
    getById: (id) => api.get(`/payments/${id}`),
    create: (data) => api.post('/payments', data),
    refund: (id, data) => api.post(`/payments/${id}/refund`, data),
};

// Plans
export const planApi = {
    getAll: () => api.get('/plans'),
    getById: (id) => api.get(`/plans/${id}`),
    create: (data) => api.post('/plans', data),
};

// Subscriptions
export const subscriptionApi = {
    getAll: () => api.get('/subscriptions'),
    getById: (id) => api.get(`/subscriptions/${id}`),
    create: (data) => api.post('/subscriptions', data),
};

// Dashboard
export const dashboardApi = {
    getStats: () => api.get('/dashboard'),
};

export default api;
