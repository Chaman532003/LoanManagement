import { axiosInstance } from '../config/axios'

export const loanTypeApi = {
  async getAll() {
    const response = await axiosInstance.get('/loantype')
    return response.data
  }
}
