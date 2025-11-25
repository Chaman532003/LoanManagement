import { create } from 'zustand'
import { adminApi } from '../../api/adminApi'

interface User {
  userId: number
  firstName: string
  lastName: string
  email: string
  phoneNumber: string
  roleName: string
  isActive: boolean
  createdAt: string
}

interface AdminState {
  users: User[]
  loanTypes: any[]
  auditLogs: any[]
  isLoading: boolean
  loadAdminData: () => Promise<void>
  refreshUsers: () => Promise<void>
}

export const useAdminStore = create<AdminState>((set) => ({
  users: [],
  loanTypes: [],
  auditLogs: [],
  isLoading: false,

  loadAdminData: async () => {
    set({ isLoading: true })
    try {
      const [users, loanTypes, auditLogs] = await Promise.all([
        adminApi.getAllUsers(),
        adminApi.getAllLoanTypes(),
        adminApi.getAuditLogs()
      ])

      set({ users, loanTypes, auditLogs, isLoading: false })
    } catch (error) {
      console.error('Failed to load admin data:', error)
      set({ isLoading: false })
    }
  },

  refreshUsers: async () => {
    try {
      const users = await adminApi.getAllUsers()

      set({ users })
    } catch (error) {
      console.error('Failed to refresh users:', error)
    }
  }
}))
