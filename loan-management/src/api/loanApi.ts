import { axiosInstance } from '../config/axios'

export const loanApi = {
  async getPendingApplications() {
    const response = await axiosInstance.get('/loanapplication/pending')
    return response.data
  },

  async approveApplication(applicationId: number, approvedAmount: number, interestRate: number, tenureMonths: number) {
    await axiosInstance.post('/loanapplication/approve', { 
      loanApplicationId: applicationId, 
      sanctionedAmount: approvedAmount, 
      interestRate, 
      totalEMIs: tenureMonths 
    })
  },

  async rejectApplication(applicationId: number, remarks: string) {
    await axiosInstance.post('/loanapplication/reject', { 
      loanApplicationId: applicationId, 
      remarks 
    })
  },

  async getAllApplications() {
    const response = await axiosInstance.get('/loanapplication/all')
    return response.data
  },

  async getActiveLoans() {
    const response = await axiosInstance.get('/loandetails/active')
    return response.data
  }
}
