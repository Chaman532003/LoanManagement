import { useState } from 'react'
import { LandingPage } from './LandingPage'
import { LoginPage } from './LoginPage'
import { RegisterPage } from './RegisterPage'

export function AuthPage() {
  const [view, setView] = useState<'landing' | 'login' | 'register'>('landing')

  if (view === 'landing') return <LandingPage onLogin={() => setView('login')} onRegister={() => setView('register')} />
  if (view === 'login') return <LoginPage onSwitchToRegister={() => setView('register')} />
  return <RegisterPage onSwitchToLogin={() => setView('login')} />
}
