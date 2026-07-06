import axios from 'axios';

// Backend runs on port 5035 (see root README). Frontend links to it here.
const api = axios.create({
  baseURL: 'http://localhost:5035/api',
});

// Attach the demo token if we have one.
api.interceptors.request.use((config) => {
  const token = localStorage.getItem('token');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

export const authApi = {
  login: (username, password) =>
    api.post('/auth/login', { username, password }).then((r) => r.data),
};

export const recipesApi = {
  getAll: () => api.get('/recipes').then((r) => r.data),
  create: (recipe) => api.post('/recipes', recipe).then((r) => r.data),
  update: (id, recipe) => api.put(`/recipes/${id}`, recipe).then((r) => r.data),
  remove: (id) => api.delete(`/recipes/${id}`),
};

export default api;
