import axios from 'axios';

const api = axios.create({
  baseURL: '/api/weather',
  timeout: 15000,
});

api.interceptors.response.use(
  (response) => response,
  (error) => {
    const message =
      error.response?.data?.message ??
      error.message ??
      'An unexpected error occurred.';
    return Promise.reject(new Error(message));
  }
);

export const getCurrentWeather = (city) =>
  api.get('/current', { params: { city } }).then((r) => r.data);

export const getForecast = (city, days = 5) =>
  api.get('/forecast', { params: { city, days } }).then((r) => r.data);

export const getAirQuality = (city) =>
  api.get('/air-quality', { params: { city } }).then((r) => r.data);

export default api;
