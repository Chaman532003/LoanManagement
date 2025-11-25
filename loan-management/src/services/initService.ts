import { axiosInstance } from '../config/axios'
import { useProfileStore } from '../store/zustand/profileStore'
import { useNotificationStore } from '../store/zustand/notificationStore'
import { useDashboardStore } from '../store/zustand/dashboardStore'

export const initService = {
  async initializeApp() {
    try {
      // Single API call to get all initialization data
      const res = await axiosInstance.get('/init/all')
      const data = res.data

      // Update all stores with the received data
      const { setProfileCompletion, setProfilePhoto } = useProfileStore.getState()
      const { notifications, unreadCount } = useNotificationStore.getState()
      const dashboardStore = useDashboardStore.getState()

      // Set profile data
      if (data.profileCompletion) {
        setProfileCompletion(data.profileCompletion)
      }
      if (data.profilePhoto) {
        setProfilePhoto(`data:image/jpeg;base64,${data.profilePhoto}`)
      }

      // Set notifications
      if (data.notifications) {
        useNotificationStore.setState({
          notifications: data.notifications,
          unreadCount: data.notifications.filter((n: any) => !n.isRead).length
        })
      }

      // Set dashboard data
      dashboardStore.loadDashboardData = () => Promise.resolve() // Skip loading since we have data
      useDashboardStore.setState({
        applications: data.applications || [],
        loans: Array.isArray(data.loans) ? data.loans : [],
        cibilScore: data.cibilScore,
        tickets: data.tickets || [],
        loanTypes: Array.isArray(data.loanTypes) ? data.loanTypes : [],
        loaded: true,
        loading: false
      })

      return data
    } catch (error) {
      console.error('Failed to initialize app:', error)
      throw error
    }
  }
}
