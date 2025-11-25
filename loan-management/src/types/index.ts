export interface LoanApplication {
  loanApplicationId: number
  requestedAmount: number
  status: 'Pending' | 'Approved' | 'Rejected'
  purpose: string
  appliedDate: string
  remarks?: string
}

export interface EMI {
  emiId?: number
  EMIId?: number
  emiNumber?: number
  EMINumber?: number
  amount: number
  dueDate: string
  isPaid: boolean
  status: 'Pending' | 'Paid'
}

export interface Loan {
  loanId: number
  emIs: EMI[]
  pendingEMIs: number
  paidEMIs: number
  totalEMIs: number
}

export interface CibilScore {
  score: number
  category: string
  monthlyIncome: number
  employmentType: string
}

export interface Alert {
  type: 'info' | 'warning' | 'error'
  message: string
}

export interface SupportTicket {
  ticketId: number
  subject: string
  message: string
  response?: string
  status: 'Open' | 'InProgress' | 'Closed'
  createdAt: string
}

export interface KYCStatus {
  hasDocuments: boolean
  status: 'Pending' | 'Verified' | 'Rejected'
}

export interface ProfileCompletion {
  percentage: number
  filled: number
  total: number
  isComplete: boolean
}

export interface Notification {
  notificationId: number
  userId: number
  message: string
  isRead: boolean
  createdAt: string
  type?: string
}
