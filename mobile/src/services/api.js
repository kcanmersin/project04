import axios from 'axios';
import * as SecureStore from 'expo-secure-store';

const API_BASE_URL = 'http://10.0.2.2:5017/api';

const api = axios.create({
  baseURL: API_BASE_URL,
  timeout: 15000,
  headers: {
    'Content-Type': 'application/json',
  },
});

// ---------- Token Helpers ----------
export const getStoredTokens = async () => {
  const accessToken = await SecureStore.getItemAsync('accessToken');
  const refreshToken = await SecureStore.getItemAsync('refreshToken');
  return { accessToken, refreshToken };
};

export const storeTokens = async (accessToken, refreshToken) => {
  await SecureStore.setItemAsync('accessToken', accessToken);
  await SecureStore.setItemAsync('refreshToken', refreshToken);
};

export const clearTokens = async () => {
  await SecureStore.deleteItemAsync('accessToken');
  await SecureStore.deleteItemAsync('refreshToken');
  await SecureStore.deleteItemAsync('user');
};

// ---------- Interceptors ----------
api.interceptors.request.use(
  async (config) => {
    const { accessToken } = await getStoredTokens();
    if (accessToken) {
      config.headers.Authorization = `Bearer ${accessToken}`;
    }
    return config;
  },
  (error) => Promise.reject(error)
);

let isRefreshing = false;
let failedQueue = [];

const processQueue = (error, token = null) => {
  failedQueue.forEach((prom) => {
    if (error) {
      prom.reject(error);
    } else {
      prom.resolve(token);
    }
  });
  failedQueue = [];
};

api.interceptors.response.use(
  (response) => response,
  async (error) => {
    const originalRequest = error.config;

    if (error.response?.status === 401 && !originalRequest._retry) {
      if (isRefreshing) {
        return new Promise((resolve, reject) => {
          failedQueue.push({ resolve, reject });
        })
          .then((token) => {
            originalRequest.headers.Authorization = `Bearer ${token}`;
            return api(originalRequest);
          })
          .catch((err) => Promise.reject(err));
      }

      originalRequest._retry = true;
      isRefreshing = true;

      try {
        const { refreshToken } = await getStoredTokens();
        if (!refreshToken) throw new Error('No refresh token');

        const res = await axios.post(`${API_BASE_URL}/auth/refresh-token`, {
          refreshToken,
        });

        const { accessToken: newAccess, refreshToken: newRefresh } = res.data.data;
        await storeTokens(newAccess, newRefresh);
        processQueue(null, newAccess);

        originalRequest.headers.Authorization = `Bearer ${newAccess}`;
        return api(originalRequest);
      } catch (refreshError) {
        processQueue(refreshError, null);
        await clearTokens();
        return Promise.reject(refreshError);
      } finally {
        isRefreshing = false;
      }
    }

    return Promise.reject(error);
  }
);

// ---------- Auth API ----------
export const authAPI = {
  login: (email, password) =>
    api.post('/auth/login', { email, password }),

  register: (email, fullName, password, confirmPassword) =>
    api.post('/auth/register', { email, fullName, password, confirmPassword }),

  refreshToken: (refreshToken) =>
    api.post('/auth/refresh-token', { refreshToken }),

  logout: () =>
    api.post('/auth/logout'),
};

// ---------- User API ----------
export const userAPI = {
  getMe: () =>
    api.get('/users/me'),

  updateProfile: (fullName) =>
    api.put('/users/profile', { fullName }),

  changePassword: (currentPassword, newPassword, confirmPassword) =>
    api.put('/users/change-password', { currentPassword, newPassword, confirmPassword }),

  deleteAccount: () =>
    api.delete('/users'),
};

// ---------- Couple API ----------
export const coupleAPI = {
  createCouple: () =>
    api.post('/couples'),

  joinCouple: (inviteCode) =>
    api.post('/couples/join', { inviteCode }),

  getMyCouple: () =>
    api.get('/couples/mine'),

  dissolveCouple: () =>
    api.delete('/couples/mine'),
};

// ---------- Pet API ----------
export const petAPI = {
  getCategories: () =>
    api.get('/pets/categories'),

  createPet: (templateId, name) =>
    api.post('/pets', { templateId, name }),

  getMyPet: () =>
    api.get('/pets/mine'),

  deleteMyPet: () =>
    api.delete('/pets/mine'),

  feedPet: () =>
    api.post('/pets/feed'),

  playWithPet: () =>
    api.post('/pets/play'),

  cleanPet: () =>
    api.post('/pets/clean'),

  getActions: () =>
    api.get('/pets/actions'),
};

export default api;
