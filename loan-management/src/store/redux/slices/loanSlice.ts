import { createSlice, PayloadAction } from '@reduxjs/toolkit'

interface Loan {
  id: string
  amount: number
  status: 'pending' | 'approved' | 'rejected'
  applicantName: string
  createdAt: string
}

interface LoanState {
  loans: Loan[]
  loading: boolean
  error: string | null
}

const initialState: LoanState = {
  loans: [],
  loading: false,
  error: null,
}

const loanSlice = createSlice({
  name: 'loans',
  initialState,
  reducers: {
    setLoading: (state, action: PayloadAction<boolean>) => {
      state.loading = action.payload
    },
    setLoans: (state, action: PayloadAction<Loan[]>) => {
      state.loans = action.payload
    },
    addLoan: (state, action: PayloadAction<Loan>) => {
      state.loans.push(action.payload)
    },
    updateLoanStatus: (state, action: PayloadAction<{ id: string; status: Loan['status'] }>) => {
      const loan = state.loans.find(l => l.id === action.payload.id)
      if (loan) {
        loan.status = action.payload.status
      }
    },
    setError: (state, action: PayloadAction<string | null>) => {
      state.error = action.payload
    },
  },
})

export const { setLoading, setLoans, addLoan, updateLoanStatus, setError } = loanSlice.actions
export default loanSlice.reducer
