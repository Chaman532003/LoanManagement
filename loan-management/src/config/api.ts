export const API_BASE_URL = 'https://localhost:7149'

export const API_ENDPOINTS = {
  USER_PROFILE: `${API_BASE_URL}/user/profile`,
  USER_PROFILE_COMPLETE: `${API_BASE_URL}/user/profile/complete`,
  USER_KYC_STATUS: `${API_BASE_URL}/user/kyc-status`,
  USER_UPLOAD_KYC: `${API_BASE_URL}/user/upload-kyc`,
  USER_CIBIL_SCORE: `${API_BASE_URL}/user/cibil-score`,
  LOAN_APPLICATION_MY: `${API_BASE_URL}/loanapplication/my-applications`,
  LOAN_APPLICATION_APPLY: `${API_BASE_URL}/loanapplication/apply`,
  PAYMENT_ALL_LOANS: `${API_BASE_URL}/payment/all-loans`,
  SUPPORT_MY_TICKETS: `${API_BASE_URL}/support/my-tickets`,
  SUPPORT_CREATE: `${API_BASE_URL}/support/create`,
  NOTIFICATION_HUB: `${API_BASE_URL}/notificationHub`,
  NOTIFICATIONS: `${API_BASE_URL}/api/notification`,
  NOTIFICATIONS_MARK_READ: (id: number) => `${API_BASE_URL}/api/notification/mark-read/${id}`,
  USER_PREFERENCES: `${API_BASE_URL}/api/userpreference`,
  USER_PREFERENCES_BULK: `${API_BASE_URL}/api/userpreference/bulk`,
  DASHBOARD_INIT: `${API_BASE_URL}/api/dashboard/init`,
}
