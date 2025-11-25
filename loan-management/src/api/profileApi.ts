import { axiosInstance } from '../config/axios'

export const profileApi = {
  async getCompletion(): Promise<{ percentage: number; filled: number; total: number; isComplete: boolean }> {
    const response = await axiosInstance.get('/user/profile/completion')
    return response.data
  },

  async updateProfile(data: any): Promise<void> {
    await axiosInstance.put('/user/profile/complete', data)
  },
}
