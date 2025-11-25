import { LoginRequest, RegisterRequest, LoginResponse } from '../types/auth'
import { axiosInstance } from '../config/axios'

export const authService = {
  async login(credentials: LoginRequest): Promise<LoginResponse> {
    const response = await axiosInstance.post('/auth/login', {
      email: credentials.email,
      password: credentials.password
    })

    const data = response.data
    
    return {
      token: 'cookie-based',
      user: {
        id: data.user.userId.toString(),
        name: data.user.fullName,
        email: data.user.email,
        role: data.user.role || 'Customer'
      }
    }
  },

  async register(userData: RegisterRequest): Promise<void> {
    await axiosInstance.post('/auth/register', {
      fullName: userData.name,
      email: userData.email,
      phoneNumber: userData.phone || '',
      password: userData.password
    })
  },
}
