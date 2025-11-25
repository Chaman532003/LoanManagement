import { useState } from 'react'
import { useDispatch, useSelector } from 'react-redux'
import { RootState } from '../store/redux/store'
import { setLoading, setError } from '../store/redux/slices/authSlice'
import { authService } from '../services/authService'
import { toast } from 'react-toastify'

interface RegisterPageProps {
  onSwitchToLogin: () => void
}

export function RegisterPage({ onSwitchToLogin }: RegisterPageProps) {
  const dispatch = useDispatch()
  const { loading, error } = useSelector((state: RootState) => state.auth)
  const [formData, setFormData] = useState({
    name: '',
    email: '',
    password: '',
    confirmPassword: '',
    phone: ''
  })
  
  const [fieldErrors, setFieldErrors] = useState({
    name: '',
    email: '',
    password: '',
    confirmPassword: '',
    phone: ''
  })

  const validateField = (name: string, value: string) => {
    switch (name) {
      case 'name':
        if (!value.trim()) return 'Name is required'
        if (!/^[a-zA-Z\s]+$/.test(value)) return 'Name can only contain letters and spaces'
        if (value.length < 2) return 'Name must be at least 2 characters'
        return ''
      
      case 'email':
        if (!value.trim()) return 'Email is required'
        if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(value)) return 'Please enter a valid email address'
        return ''
      
      case 'phone':
        if (value && !/^[0-9]{10}$/.test(value)) return 'Phone number must be exactly 10 digits'
        return ''
      
      case 'password':
        if (!value) return 'Password is required'
        if (value.length < 8) return 'Password must be at least 8 characters'
        if (!/(?=.*[a-z])(?=.*[A-Z])(?=.*\d)/.test(value)) return 'Password must contain uppercase, lowercase, and number'
        return ''
      
      case 'confirmPassword':
        if (!value) return 'Please confirm your password'
        if (value !== formData.password) return 'Passwords do not match'
        return ''
      
      default:
        return ''
    }
  }

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault()
    
    // Validate all fields
    const errors = {
      name: validateField('name', formData.name),
      email: validateField('email', formData.email),
      phone: validateField('phone', formData.phone),
      password: validateField('password', formData.password),
      confirmPassword: validateField('confirmPassword', formData.confirmPassword)
    }
    
    setFieldErrors(errors)
    
    // Check if any errors exist
    if (Object.values(errors).some(error => error !== '')) {
      toast.error('Please fix the errors below')
      return
    }

    dispatch(setLoading(true))
    
    try {
      await authService.register(formData)
      toast.success('Registration successful! Please login.')
      onSwitchToLogin()
    } catch (error) {
      dispatch(setError('Registration failed'))
      toast.error('Registration failed')
    } finally {
      dispatch(setLoading(false))
    }
  }

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const { name, value } = e.target
    setFormData(prev => ({ ...prev, [name]: value }))
    
    // Real-time validation
    const error = validateField(name, value)
    setFieldErrors(prev => ({ ...prev, [name]: error }))
  }

  return (
    <div className="min-h-screen flex items-center justify-center bg-gradient-to-br from-[#1E3A8A] via-[#1E40AF] to-[#0F172A] p-4 relative overflow-hidden">
      {/* Floating gradient blobs */}
      <div className="absolute top-20 left-20 w-72 h-72 bg-white/10 rounded-full blur-3xl animate-pulse"></div>
      <div className="absolute bottom-20 right-20 w-96 h-96 bg-white/10 rounded-full blur-3xl animate-pulse delay-1000"></div>
      
      <div className="w-full max-w-md backdrop-blur-lg bg-white/20 border border-white/30 rounded-3xl shadow-2xl p-8 animate-slideUp">
        {/* Logo/Branding */}
        <div className="text-center mb-8">
          <div className="inline-flex items-center justify-center w-16 h-16 bg-white rounded-2xl shadow-lg mb-4">
            <span className="text-3xl font-bold bg-gradient-to-r from-[#1E3A8A] to-[#0F172A] bg-clip-text text-transparent">L</span>
          </div>
          <h1 className="text-3xl font-bold text-white tracking-tight mb-2">Create Account</h1>
          <p className="text-white/80 text-sm">Join LoanApp today</p>
        </div>

        <form onSubmit={handleSubmit} className="space-y-4">
          {/* Name Field */}
          <div>
            <label className="block text-sm font-semibold text-white/90 mb-2">Full Name <span className="text-red-300">*</span></label>
            <div className="relative">
              <span className="absolute left-4 top-1/2 -translate-y-1/2 text-white/60">👤</span>
              <input
                name="name"
                type="text"
                value={formData.name}
                onChange={handleChange}
                required
                placeholder="Enter your full name"
                className={`w-full pl-12 pr-4 py-3.5 bg-white/10 border rounded-xl text-white placeholder-white/50 focus:bg-white/20 focus:ring-2 focus:ring-[#1E40AF] outline-none transition-all ${
                  fieldErrors.name ? 'border-red-400 focus:border-red-400' : 'border-white/30 focus:border-white/50'
                }`}
              />
            </div>
            {fieldErrors.name && <p className="text-red-300 text-xs mt-1">{fieldErrors.name}</p>}
          </div>

          {/* Email Field */}
          <div>
            <label className="block text-sm font-semibold text-white/90 mb-2">Email <span className="text-red-300">*</span></label>
            <div className="relative">
              <span className="absolute left-4 top-1/2 -translate-y-1/2 text-white/60">📧</span>
              <input
                name="email"
                type="email"
                value={formData.email}
                onChange={handleChange}
                required
                placeholder="Enter your email"
                className={`w-full pl-12 pr-4 py-3.5 bg-white/10 border rounded-xl text-white placeholder-white/50 focus:bg-white/20 focus:ring-2 focus:ring-[#1E40AF] outline-none transition-all ${
                  fieldErrors.email ? 'border-red-400 focus:border-red-400' : 'border-white/30 focus:border-white/50'
                }`}
              />
            </div>
            {fieldErrors.email && <p className="text-red-300 text-xs mt-1">{fieldErrors.email}</p>}
          </div>

          {/* Phone Field */}
          <div>
            <label className="block text-sm font-semibold text-white/90 mb-2">Phone Number</label>
            <div className="relative">
              <span className="absolute left-4 top-1/2 -translate-y-1/2 text-white/60">📱</span>
              <input
                name="phone"
                type="tel"
                value={formData.phone}
                onChange={handleChange}
                placeholder="Enter your phone number"
                className={`w-full pl-12 pr-4 py-3.5 bg-white/10 border rounded-xl text-white placeholder-white/50 focus:bg-white/20 focus:ring-2 focus:ring-[#1E40AF] outline-none transition-all ${
                  fieldErrors.phone ? 'border-red-400 focus:border-red-400' : 'border-white/30 focus:border-white/50'
                }`}
              />
            </div>
            {fieldErrors.phone && <p className="text-red-300 text-xs mt-1">{fieldErrors.phone}</p>}
          </div>

          {/* Password Field */}
          <div>
            <label className="block text-sm font-semibold text-white/90 mb-2">Password <span className="text-red-300">*</span></label>
            <div className="relative">
              <span className="absolute left-4 top-1/2 -translate-y-1/2 text-white/60">🔒</span>
              <input
                name="password"
                type="password"
                value={formData.password}
                onChange={handleChange}
                required
                placeholder="Create a password"
                className={`w-full pl-12 pr-4 py-3.5 bg-white/10 border rounded-xl text-white placeholder-white/50 focus:bg-white/20 focus:ring-2 focus:ring-[#1E40AF] outline-none transition-all ${
                  fieldErrors.password ? 'border-red-400 focus:border-red-400' : 'border-white/30 focus:border-white/50'
                }`}
              />
            </div>
            {fieldErrors.password && <p className="text-red-300 text-xs mt-1">{fieldErrors.password}</p>}
          </div>

          {/* Confirm Password Field */}
          <div>
            <label className="block text-sm font-semibold text-white/90 mb-2">Confirm Password <span className="text-red-300">*</span></label>
            <div className="relative">
              <span className="absolute left-4 top-1/2 -translate-y-1/2 text-white/60">🔒</span>
              <input
                name="confirmPassword"
                type="password"
                value={formData.confirmPassword}
                onChange={handleChange}
                required
                placeholder="Confirm your password"
                className={`w-full pl-12 pr-4 py-3.5 bg-white/10 border rounded-xl text-white placeholder-white/50 focus:bg-white/20 focus:ring-2 focus:ring-[#1E40AF] outline-none transition-all ${
                  fieldErrors.confirmPassword ? 'border-red-400 focus:border-red-400' : 'border-white/30 focus:border-white/50'
                }`}
              />
            </div>
            {fieldErrors.confirmPassword && <p className="text-red-300 text-xs mt-1">{fieldErrors.confirmPassword}</p>}
          </div>

          {error && (
            <p className="text-red-200 text-sm bg-red-500/20 border border-red-300/30 rounded-lg px-4 py-2">{error}</p>
          )}

          {/* Register Button */}
          <button
            type="submit"
            disabled={loading}
            className="w-full py-4 bg-white text-[#1E3A8A] rounded-xl font-semibold shadow-lg hover:shadow-xl hover:scale-[1.02] transition-all duration-300 disabled:opacity-50 disabled:hover:scale-100"
          >
            {loading ? 'Creating Account...' : 'Create Account'}
          </button>

          {/* Login Link */}
          <div className="text-center pt-4">
            <span className="text-white/70 text-sm">Already have an account? </span>
            <button
              type="button"
              onClick={onSwitchToLogin}
              className="text-sm font-semibold text-white hover:text-white/90 underline underline-offset-2 transition-all"
            >
              Sign In
            </button>
          </div>
        </form>
      </div>
    </div>
  )
}
