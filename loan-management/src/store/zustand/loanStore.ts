import { create } from 'zustand'

interface Loan {
  id: string
  amount: number
  status: 'pending' | 'approved' | 'rejected'
  applicantName: string
  createdAt: string
}

interface LoanStore {
  loans: Loan[]
  loading: boolean
  error: string | null
  setLoans: (loans: Loan[]) => void
  addLoan: (loan: Loan) => void
  updateLoanStatus: (id: string, status: Loan['status']) => void
  setLoading: (loading: boolean) => void
  setError: (error: string | null) => void
}

export const useLoanStore = create<LoanStore>((set) => ({
  loans: [],
  loading: false,
  error: null,
  setLoans: (loans) => set({ loans }),
  addLoan: (loan) => set((state) => ({ loans: [...state.loans, loan] })),
  updateLoanStatus: (id, status) =>
    set((state) => ({
      loans: state.loans.map((loan) =>
        loan.id === id ? { ...loan, status } : loan
      ),
    })),
  setLoading: (loading) => set({ loading }),
  setError: (error) => set({ error }),
}))
