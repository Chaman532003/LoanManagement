import { create } from 'zustand'
import { axiosInstance } from '../../config/axios'
import { dashboardApi } from '../../api/dashboardApi'
import { LoanApplication, Loan, CibilScore, SupportTicket } from '../../types'

interface DashboardStore {
  applications: LoanApplication[]
  loans: Loan[]
  cibilScore: CibilScore | null
  tickets: SupportTicket[]
  loanTypes: any[]
  loaded: boolean
  loading: boolean
  
  loadDashboardData: () => Promise<void>
  setApplications: (applications: LoanApplication[]) => void
  setLoans: (loans: Loan[]) => void
  setCibilScore: (score: CibilScore | null) => void
  setTickets: (tickets: SupportTicket[]) => void
  refreshApplications: () => Promise<void>
  refreshLoans: () => Promise<void>
  refreshTickets: () => Promise<void>
  refreshCibilScore: () => Promise<void>
  clearData: () => void
}

export const useDashboardStore = create<DashboardStore>((set, get) => ({
  applications: [],
  loans: [],
  cibilScore: null,
  tickets: [],
  loanTypes: [],
  loaded: false,
  loading: false,

  loadDashboardData: async () => {
    if (get().loaded || get().loading) return
    
    set({ loading: true })
    try {
      const data = await dashboardApi.getDashboardData()
      
      set({
        applications: data.loanApplications || [],
        loans: Array.isArray(data.loans) ? data.loans : [],
        cibilScore: data.cibilScore,
        tickets: data.supportTickets || [],
        loanTypes: Array.isArray(data.loanTypes) ? data.loanTypes : [],
        loaded: true,
        loading: false
      })
    } catch (error) {
      set({ loading: false })
    }
  },

  setApplications: (applications) => set({ applications }),
  setLoans: (loans) => set({ loans }),
  setCibilScore: (cibilScore) => set({ cibilScore }),
  setTickets: (tickets) => set({ tickets }),

  refreshApplications: async () => {
    try {
      const res = await axiosInstance.get('/loanapplication/my-applications')
      set({ applications: res.data })
    } catch (error) {}
  },

  refreshLoans: async () => {
    try {
      const res = await axiosInstance.get('/payment/all-loans')
      set({ loans: Array.isArray(res.data) ? res.data : [] })
    } catch (error) {}
  },

  refreshTickets: async () => {
    try {
      const res = await axiosInstance.get('/support/my-tickets')
      set({ tickets: res.data })
    } catch (error) {}
  },

  refreshCibilScore: async () => {
    try {
      const res = await axiosInstance.get('/user/cibil-score')
      set({ cibilScore: res.data })
    } catch (error) {}
  },

  clearData: () => {
    set({
      applications: [],
      loans: [],
      cibilScore: null,
      tickets: [],
      loanTypes: [],
      loaded: false,
      loading: false
    })
  }
}))
