import axiosInstance from '../config/axios'

export const dashboardApi = {
  async getDashboardData() {
    const response = await axiosInstance.get('/dashboard')
    return response.data
  }
}