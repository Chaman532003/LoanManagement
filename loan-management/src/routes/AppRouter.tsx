import { ProtectedRoute } from './ProtectedRoute'
import { CustomerDashboard } from '../pages/Customer/CustomerDashboard'
import { AdminDashboard } from '../pages/Admin/AdminDashboard'
import { LoanOfficerDashboard } from '../pages/LoanOfficer/LoanOfficerDashboard'
import { useAuth } from '../context/AuthContext'

const roleRoutes = {
  Admin: {
    component: AdminDashboard,
    allowedRoles: ['Admin']
  },
  LoanOfficer: {
    component: LoanOfficerDashboard,
    allowedRoles: ['LoanOfficer', 'Admin']
  },
  Customer: {
    component: CustomerDashboard,
    allowedRoles: ['Customer', 'Admin', 'LoanOfficer']
  }
}

export function AppRouter() {
  const { user } = useAuth()
  
  const route = roleRoutes[user?.role as keyof typeof roleRoutes] || roleRoutes.Customer
  const Component = route.component

  return (
    <ProtectedRoute allowedRoles={route.allowedRoles}>
      <Component />
    </ProtectedRoute>
  )
}
