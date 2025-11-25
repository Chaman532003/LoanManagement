import { createContext, useContext, ReactNode, useEffect, useRef } from 'react'
import { useSelector, useDispatch } from 'react-redux'
import { RootState } from '../store/redux/store'
import { loginSuccess, logout, setLoading, setError } from '../store/redux/slices/authSlice'
import { authApi } from '../api/authApi'
import { LoginRequest, RegisterRequest, User } from '../types/auth'

interface AuthContextType {
  user: User | null
  isAuthenticated: boolean
  loading: boolean
  error: string | null
  login: (credentials: LoginRequest) => Promise<void>
  register: (userData: RegisterRequest) => Promise<void>
  logout: () => void
}

const AuthContext = createContext<AuthContextType | undefined>(undefined)

export function AuthProvider({ children }: { children: ReactNode }) {
  const { user, isAuthenticated, loading, error } = useSelector((state: RootState) => state.auth)
  const dispatch = useDispatch()
  const hasCheckedAuth = useRef(false)

  useEffect(() => {
    if (hasCheckedAuth.current) return
    hasCheckedAuth.current = true
    
    const initializeAuth = async () => {
      // Check if auth cookies exist before making API call
      const hasCookies = document.cookie.includes('jwt=') || document.cookie.includes('refreshToken=')
      
      if (!hasCookies) {
        dispatch(setLoading(false))
        return
      }
      
      dispatch(setLoading(true))
      try {
        const response = await authApi.verifyToken()
        if (response) {
          dispatch(loginSuccess(response))
        }
      } catch (error) {
        // Silently fail - user is not authenticated
      } finally {
        dispatch(setLoading(false))
      }
    }
    
    initializeAuth()
  }, [dispatch])

  const login = async (credentials: LoginRequest) => {
    dispatch(setLoading(true))
    try {
      const response = await authApi.login(credentials)
      dispatch(loginSuccess(response))
    } catch (error) {
      dispatch(setError('Invalid email or password'))
      throw error
    } finally {
      dispatch(setLoading(false))
    }
  }

  const register = async (userData: RegisterRequest) => {
    dispatch(setLoading(true))
    try {
      await authApi.register(userData)
    } catch (error) {
      dispatch(setError('Registration failed'))
      throw error
    } finally {
      dispatch(setLoading(false))
    }
  }

  const handleLogout = async () => {
    await authApi.logout()
    dispatch(logout())
  }

  return (
    <AuthContext.Provider value={{
      user,
      isAuthenticated,
      loading,
      error,
      login,
      register,
      logout: handleLogout
    }}>
      {children}
    </AuthContext.Provider>
  )
}

export const useAuth = () => {
  const context = useContext(AuthContext)
  if (context === undefined) {
    throw new Error('useAuth must be used within an AuthProvider')
  }
  return context
}
