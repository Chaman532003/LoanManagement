import { LoginRequest, RegisterRequest, LoginResponse } from '../types/auth'
import { axiosInstance } from '../config/axios'

export const authApi = {
  async login(credentials: LoginRequest): Promise<LoginResponse> {
    const response = await axiosInstance.post('/auth/login', {
      email: credentials.email,
      password: credentials.password
    })

    const data = response.data

    const userResponse = {
      token: 'cookie-based',
      user: {
        id: data.user.userId.toString(),
        name: data.user.fullName,
        email: data.user.email,
        role: data.user.role || 'Customer'
      }
    }
    return userResponse
  },

  async register(userData: RegisterRequest): Promise<void> {
    await axiosInstance.post('/auth/register', {
      fullName: userData.name,
      email: userData.email,
      phoneNumber: userData.phone || '',
      password: userData.password
    })
  },

  async logout(): Promise<void> {
    await axiosInstance.post('/auth/logout')
  },

  async verifyToken(): Promise<LoginResponse | null> {
    if (typeof document === 'undefined') return null
    
    try {
      console.log('Attempting to verify token via profile request')
      const response = await axiosInstance.get('/user/profile')
      const data = response.data
      
      console.log('Profile request successful:', data)
      return {
        token: 'cookie-based',
        user: {
          id: data.userId.toString(),
          name: `${data.firstName} ${data.lastName}`.trim(),
          email: data.email,
          role: data.roleName || 'Customer'
        }
      }
    } catch (error: any) {
      console.log('Profile request failed:', error.response?.status)
      if (error.response?.status === 401) {
        try {
          console.log('Attempting token refresh')
          await axiosInstance.post('/auth/refresh')
          const response = await axiosInstance.get('/user/profile')
          const data = response.data
          
          console.log('Token refresh successful')
          return {
            token: 'cookie-based',
            user: {
              id: data.userId.toString(),
              name: `${data.firstName} ${data.lastName}`.trim(),
              email: data.email,
              role: data.roleName || 'Customer'
            }
          }
        } catch (refreshError) {
          console.log('Token refresh failed:', refreshError)
          return null
        }
      }
      return null
    }
  },
}
