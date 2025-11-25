export interface Loan {
  id: string
  amount: number
  status: 'pending' | 'approved' | 'rejected'
  applicantName: string
  email: string
  phone: string
  createdAt: string
  updatedAt: string
}

export interface LoanApplication {
  applicantName: string
  email: string
  phone: string
  amount: number
  purpose: string
  income: number
  employmentType: 'employed' | 'self-employed' | 'unemployed'
}
