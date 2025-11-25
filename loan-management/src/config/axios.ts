import axios from 'axios'
import { API_BASE_URL } from './api'

const axiosInstance = axios.create({
  baseURL: `${API_BASE_URL}/api`,
  withCredentials: true,
  headers: {
    'Content-Type': 'application/json',
  },
})

axiosInstance.interceptors.response.use(
  (response) => response,
  async (error) => {
    const originalRequest = error.config
    
    // Only try to refresh for authenticated endpoints, not auth endpoints
    if (error.response?.status === 401 && 
        !originalRequest._retry && 
        !originalRequest.url?.includes('/auth/') &&
        document.cookie.includes('refreshToken=')) {
      
      originalRequest._retry = true
      
      try {
        await axiosInstance.post('/auth/refresh')
        return axiosInstance(originalRequest)
      } catch {
        // Refresh failed, clear cookies and redirect
        document.cookie = 'jwt=; expires=Thu, 01 Jan 1970 00:00:00 UTC; path=/;'
        document.cookie = 'refreshToken=; expires=Thu, 01 Jan 1970 00:00:00 UTC; path=/;'
        window.location.href = '/'
        return Promise.reject(error)
      }
    }
    
    return Promise.reject(error)
  }
)

export { axiosInstance }
export default axiosInstance
