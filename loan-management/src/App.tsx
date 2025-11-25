import { Provider } from 'react-redux'
import { store } from './store/redux/store'
import { AuthProvider } from './context/AuthContext'
import { ThemeProvider } from './context/ThemeContext'
import { AuthPage } from './pages/AuthPage'
import { CustomerDashboard } from './pages/Customer/CustomerDashboard'
import { AdminDashboard } from './pages/Admin/AdminDashboard'
import { LoanOfficerDashboard } from './pages/LoanOfficer/LoanOfficerDashboard'
import { ToastContainer } from 'react-toastify'
import { Toaster } from 'sonner'
import { useAuth } from './context/AuthContext'
import { signalRService } from './services/signalrService'
import { useEffect } from 'react'
import 'react-toastify/dist/ReactToastify.css'
import './i18n/config'

function AppContent() {
  const { user, isAuthenticated, loading } = useAuth()

  useEffect(() => {
    if (user && isAuthenticated && !loading) {
      // Initialize SignalR for all users
      signalRService.initialize()
      
      // Load role-specific data
      if (user.role === 'Customer') {
        // Load all dashboard data at app level
        import('./store/zustand/dashboardStore').then(({ useDashboardStore }) => {
          useDashboardStore.getState().loadDashboardData()
        })
        

        // Load profile data
        import('./api/profileApi').then(({ profileApi }) => {
          import('./store/zustand/profileStore').then(({ useProfileStore }) => {
            const { setProfileCompletion } = useProfileStore.getState()
            profileApi.getCompletion().then(setProfileCompletion).catch(() => {})
          })
        })
      } else if (user.role === 'Admin') {
        // Load admin data
        import('./store/zustand/adminStore').then(({ useAdminStore }) => {
          useAdminStore.getState().loadAdminData()
        })
      }
    }
  }, [user, isAuthenticated, loading])

  if (loading) {
    return <div className="min-h-screen flex items-center justify-center">
      <div className="text-center">
        <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-600 mx-auto mb-4"></div>
        <p className="text-gray-600">Loading...</p>
      </div>
    </div>
  }

  if (!user || !isAuthenticated) {
    return <AuthPage />
  }

  if (user.role === 'Admin') return <AdminDashboard />
  if (user.role === 'LoanOfficer') return <LoanOfficerDashboard />
  return <CustomerDashboard />
}

function App() {
  return (
    <Provider store={store}>
      <ThemeProvider>
        <AuthProvider>
          <AppContent />
          <ToastContainer position="top-right" theme="dark" />
          <Toaster position="top-right" />
        </AuthProvider>
      </ThemeProvider>
    </Provider>
  )
}

export default App
