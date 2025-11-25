import { axiosInstance } from '../config/axios'

export const adminApi = {
  async getAllUsers() {
    const response = await axiosInstance.get('/admin/users')
    return response.data
  },

  async createLoanOfficer(data: any) {
    const response = await axiosInstance.post('/admin/loan-officer', data)
    return response.data
  },

  async getAllLoanTypes() {
    const response = await axiosInstance.get('/loantype')
    return response.data
  },

  async createLoanType(data: any) {
    const response = await axiosInstance.post('/admin/loantype', data)
    return response.data
  },

  async updateLoanType(id: number, data: any) {
    const response = await axiosInstance.put(`/admin/loantype/${id}`, data)
    return response.data
  },

  async deleteLoanType(id: number) {
    await axiosInstance.delete(`/admin/loantype/${id}`)
  },

  async getAuditLogs() {
    const response = await axiosInstance.get('/admin/audit-logs')
    return response.data
  }
}
