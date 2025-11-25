import { configureStore } from '@reduxjs/toolkit'
import loanSlice from './slices/loanSlice'
import authSlice from './slices/authSlice'

export const store = configureStore({
  reducer: {
    loans: loanSlice,
    auth: authSlice,
  },
})

export type RootState = ReturnType<typeof store.getState>
export type AppDispatch = typeof store.dispatch
