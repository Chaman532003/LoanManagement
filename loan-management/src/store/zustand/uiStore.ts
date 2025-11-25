import { create } from 'zustand'

export interface UIStore {
  sidebarOpen: boolean
  activeTab: 'overview' | 'explore' | 'apply' | 'applications' | 'payments' | 'support' | 'cibil'
  showCompleteProfile: boolean
  showPaymentPage: boolean
  setSidebarOpen: (open: boolean) => void
  setActiveTab: (tab: UIStore['activeTab']) => void
  setShowCompleteProfile: (show: boolean) => void
  setShowPaymentPage: (show: boolean) => void
}

export const useUIStore = create<UIStore>((set) => ({
  sidebarOpen: false,
  activeTab: 'overview',
  showCompleteProfile: false,
  showPaymentPage: false,
  setSidebarOpen: (open) => set({ sidebarOpen: open }),
  setActiveTab: (tab) => set({ activeTab: tab }),
  setShowCompleteProfile: (show) => set({ showCompleteProfile: show }),
  setShowPaymentPage: (show) => set({ showPaymentPage: show }),
}))
