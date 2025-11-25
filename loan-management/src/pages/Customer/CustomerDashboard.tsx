import { useState, useEffect, useCallback } from 'react'
import { useAuth } from '../../context/AuthContext'
import { Card, CardContent, CardHeader, CardTitle } from '../../components/ui/card'
import { Button } from '../../components/ui/button'
import { Badge } from '../../components/ui/badge'
import { profileApi } from '../../api/profileApi'
import { loanTypeApi } from '../../api/loanTypeApi'
import { dashboardApi } from '../../api/dashboardApi'
import { CompleteProfile } from './CompleteProfile'
import { LoanExplorer } from './LoanExplorer'
import { PaymentPage } from './PaymentPage'
import { ThemeToggle } from '../../components/ThemeToggle'
import LanguageSwitcher from '../../components/LanguageSwitcher'
import { useTranslation } from 'react-i18next'
import { toast } from 'sonner'
import * as signalR from '@microsoft/signalr'
import { API_ENDPOINTS } from '../../config/api'
import { axiosInstance } from '../../config/axios'
import { LoanApplication, Loan, CibilScore, Alert, SupportTicket, KYCStatus, ProfileCompletion } from '../../types'
import { ErrorBoundary } from '../../components/ErrorBoundary'

import { useUIStore, UIStore } from '../../store/zustand/uiStore'
import { useProfileStore } from '../../store/zustand/profileStore'
import { useDashboardStore } from '../../store/zustand/dashboardStore'
import { signalRService } from '../../services/signalrService'

export function CustomerDashboard() {
  const { user, logout } = useAuth()
  const { t } = useTranslation()
  
  // Zustand stores for UI state
  const { sidebarOpen, setSidebarOpen, activeTab, setActiveTab, showCompleteProfile, setShowCompleteProfile, showPaymentPage, setShowPaymentPage } = useUIStore()
  const { profileCompletion, setProfileCompletion, profilePhoto, setProfilePhoto } = useProfileStore()
  
  const [paymentDetails, setPaymentDetails] = useState<any>(null)
  const [selectedLoanTypeId, setSelectedLoanTypeId] = useState<number | null>(null)

  const refreshProfile = useCallback(async () => {
    try {
      const data = await dashboardApi.getDashboardData()
      const { setProfileCompletion, setProfilePhoto } = useProfileStore.getState()
      const { setApplications, setLoans, setCibilScore, setTickets } = useDashboardStore.getState()
      
      setProfileCompletion(data.profileCompletion)
      if (data.user?.profilePhoto) {
        setProfilePhoto(`data:image/jpeg;base64,${data.user.profilePhoto}`)
      }
      setApplications(data.loanApplications || [])
      setLoans(data.loans || [])
      setCibilScore(data.cibilScore)
      setTickets(data.supportTickets || [])
    } catch (error) {
      console.error('Failed to refresh dashboard data:', error)
    }
  }, [])

  return (
    <div className="flex h-screen bg-gradient-to-br from-[#F3F4F7] to-[#E8EBF1] dark:from-[#1a1a2e] dark:via-[#16213e] dark:to-[#0f3460] transition-colors duration-500">
      {/* Mobile Overlay */}
      {sidebarOpen && (
        <div 
          className="fixed inset-0 bg-black/50 backdrop-blur-sm z-40 lg:hidden" 
          onClick={() => setSidebarOpen(false)}
        />
      )}
      
      {/* Sidebar */}
      <aside className={`fixed lg:static inset-y-0 left-0 z-50 w-64 backdrop-blur-md bg-white/80 dark:bg-[#1a1a2e]/95 border-r border-gray-300 dark:border-[#2a2a4e] flex flex-col transition-all duration-300 shadow-lg ${sidebarOpen ? 'translate-x-0' : '-translate-x-full lg:translate-x-0'}`}>
        {/* Logo */}
        <div className="p-6 border-b border-gray-100 dark:border-[#2a2a4e] transition-colors duration-500">
          <div className="flex items-center gap-3 mb-4">
            <div className="w-10 h-10 rounded-xl bg-gradient-to-br from-[#3B82F6] to-[#1E3A8A] flex items-center justify-center shadow-lg shadow-blue-500/30">
              <span className="text-white font-bold text-xl">L</span>
            </div>
            <span className="text-xl font-bold bg-gradient-to-r from-[#3B82F6] to-[#1E3A8A] bg-clip-text text-transparent dark:text-white">LoanApp</span>
          </div>
          <div className="flex items-center justify-between gap-2">
            <LanguageSwitcher />
            <ThemeToggle />
          </div>
        </div>

        {/* Navigation */}
        <nav className="flex-1 p-4 space-y-2">
          <div className="text-xs font-semibold text-gray-400 dark:text-gray-400 uppercase tracking-wider px-3 mb-3">{t('dashboard')}</div>
          {[
            { id: 'overview', label: t('overview'), icon: <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M3 12l2-2m0 0l7-7 7 7M5 10v10a1 1 0 001 1h3m10-11l2 2m-2-2v10a1 1 0 01-1 1h-3m-6 0a1 1 0 001-1v-4a1 1 0 011-1h2a1 1 0 011 1v4a1 1 0 001 1m-6 0h6" /></svg> },
            { id: 'explore', label: t('explore'), icon: <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z" /></svg> },
            { id: 'apply', label: t('apply'), icon: <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M11 5H6a2 2 0 00-2 2v11a2 2 0 002 2h11a2 2 0 002-2v-5m-1.414-9.414a2 2 0 112.828 2.828L11.828 15H9v-2.828l8.586-8.586z" /></svg> },
            { id: 'applications', label: t('applications'), icon: <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" /></svg> },
            { id: 'payments', label: t('payments'), icon: <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M3 10h18M7 15h1m4 0h1m-7 4h12a3 3 0 003-3V8a3 3 0 00-3-3H6a3 3 0 00-3 3v8a3 3 0 003 3z" /></svg> },
            { id: 'cibil', label: t('cibilScore'), icon: <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M9 19v-6a2 2 0 00-2-2H5a2 2 0 00-2 2v6a2 2 0 002 2h2a2 2 0 002-2zm0 0V9a2 2 0 012-2h2a2 2 0 012 2v10m-6 0a2 2 0 002 2h2a2 2 0 002-2m0 0V5a2 2 0 012-2h2a2 2 0 012 2v14a2 2 0 01-2 2h-2a2 2 0 01-2-2z" /></svg> },
            { id: 'support', label: t('support'), icon: <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M8 10h.01M12 10h.01M16 10h.01M9 16H5a2 2 0 01-2-2V6a2 2 0 012-2h14a2 2 0 012 2v8a2 2 0 01-2 2h-5l-5 5v-5z" /></svg> }
          ].map(tab => (
            <button
              key={tab.id}
              onClick={() => setActiveTab(tab.id as UIStore['activeTab'])}
              className={`w-full flex items-center gap-3 px-4 py-3 rounded-xl font-semibold text-sm transition-all duration-300 ${
                activeTab === tab.id
                  ? 'bg-gradient-to-r from-[#3B82F6]/10 to-[#1E3A8A]/10 text-[#3B82F6] dark:from-[#3B82F6]/30 dark:to-[#1E3A8A]/30 dark:text-blue-300 shadow-md ring-1 ring-[#3B82F6]/30 scale-105'
                  : 'text-gray-600 dark:text-gray-300 hover:bg-gradient-to-r hover:from-[#EFF6FF] hover:to-blue-50 dark:hover:from-[#2a2a4e] dark:hover:to-[#2a2a4e] hover:text-[#3B82F6] dark:hover:text-blue-300 hover:shadow-sm hover:scale-102'
              }`}
            >
              {tab.icon}
              {tab.label}
            </button>
          ))}
        </nav>

        {/* Profile Section */}
        <div className="p-4 border-t border-gray-200 dark:border-[#2a2a4e] transition-colors duration-500">
          <button onClick={() => setShowCompleteProfile(true)} className="w-full flex items-center gap-3 p-3 rounded-xl hover:bg-gray-50 dark:hover:bg-[#2a2a4e] transition-all duration-300">
            <div className="relative">
              <div className="w-10 h-10 rounded-full bg-gradient-to-br from-blue-500 to-purple-600 flex items-center justify-center text-white font-bold overflow-hidden">
                {profilePhoto ? (
                  <img src={profilePhoto} alt="Profile" className="w-full h-full object-cover" />
                ) : (
                  user?.name?.charAt(0).toUpperCase()
                )}
              </div>
              <div className="absolute -bottom-1 -right-1 w-5 h-5 rounded-full bg-white dark:bg-[#1a1a2e] border-2 border-white dark:border-[#2a2a4e] flex items-center justify-center">
                <span className={`text-[10px] font-bold ${profileCompletion.percentage === 100 ? 'text-green-600 dark:text-green-400' : 'text-orange-600 dark:text-orange-400'}`}>
                  {profileCompletion.percentage}%
                </span>
              </div>
            </div>
            <div className="flex-1 text-left">
              <div className="text-sm font-semibold text-gray-900 dark:text-white">{user?.name}</div>
              <div className="text-xs text-gray-500 dark:text-gray-400">{t('profile')}</div>
            </div>
          </button>
          <Button variant="outline" onClick={logout} className="w-full mt-2 dark:border-[#2a2a4e] dark:text-white dark:hover:bg-[#2a2a4e]">{t('logout')}</Button>
        </div>
      </aside>

      {/* Main Content */}
      <main className="flex-1 overflow-y-auto w-full">
        {/* Header */}
        <header className="bg-white/80 dark:bg-[#1a1a2e]/95 backdrop-blur-xl border-b border-gray-200/50 dark:border-[#2a2a4e] px-4 lg:px-8 py-6 transition-colors duration-500 shadow-[0_4px_20px_rgba(0,0,0,0.05)] rounded-b-2xl mx-4 mt-4">
          <div className="flex justify-between items-center">
            {/* Mobile Menu Button */}
            <button 
              onClick={() => setSidebarOpen(!sidebarOpen)}
              className="lg:hidden p-2 rounded-lg hover:bg-gray-100 dark:hover:bg-white/10"
            >
              <svg className="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M4 6h16M4 12h16M4 18h16" />
              </svg>
            </button>
            <div>
              <h1 className="text-2xl font-bold text-gray-900 dark:text-white">
                {activeTab === 'overview' && t('overview')}
                {activeTab === 'explore' && t('explore')}
                {activeTab === 'apply' && t('apply')}
                {activeTab === 'applications' && t('applications')}
                {activeTab === 'payments' && t('payments')}
                {activeTab === 'cibil' && t('cibilScore')}
                {activeTab === 'support' && t('support')}
              </h1>
              <p className="text-sm text-gray-600 dark:text-gray-300 mt-1">{t('welcome')}, {user?.name}</p>
            </div>
          </div>
        </header>

        {/* Content */}
        <div className="p-4 lg:p-8 space-y-8">
          {showPaymentPage ? (
            <PaymentPage 
              paymentDetails={paymentDetails} 
              onBack={() => setShowPaymentPage(false)} 
            />
          ) : (
            <>
              {activeTab === 'overview' && <OverviewTab onCompleteProfile={() => setShowCompleteProfile(true)} onNavigateToPayments={() => setActiveTab('payments')} />}
              {activeTab === 'explore' && <LoanExplorer onApply={(loanTypeId) => { setSelectedLoanTypeId(loanTypeId); setActiveTab('apply'); }} />}
              {activeTab === 'apply' && <ApplyTab selectedLoanTypeId={selectedLoanTypeId} onClearSelection={() => setSelectedLoanTypeId(null)} />}
              {activeTab === 'applications' && <ApplicationsTab />}
              {activeTab === 'payments' && <PaymentsTab onPay={(details) => { setPaymentDetails(details); setShowPaymentPage(true); }} />}
              {activeTab === 'cibil' && <CibilScoreTab />}
              {activeTab === 'support' && <SupportTab />}
            </>
          )}
        </div>
      </main>

      {showCompleteProfile && <CompleteProfile onClose={() => setShowCompleteProfile(false)} onUpdate={refreshProfile} />}
    </div>
  )
}

export function CustomerDashboardWithErrorBoundary() {
  return (
    <ErrorBoundary>
      <CustomerDashboard />
    </ErrorBoundary>
  )
}

function OverviewTab({ onCompleteProfile, onNavigateToPayments }: { onCompleteProfile: () => void; onNavigateToPayments: () => void }) {
  const { t } = useTranslation()
  const { applications, loans, cibilScore, loadDashboardData } = useDashboardStore()
  const [stats, setStats] = useState({ activeLoans: 0, pendingApplications: 0, totalPaid: 0 })
  const [upcomingEMI, setUpcomingEMI] = useState<any>(null)
  const [alerts, setAlerts] = useState<Alert[]>([])

  // Data is loaded at app level, no need to load here

  useEffect(() => {
    if (applications.length > 0 || loans.length > 0) {
      const activeLoans = loans.length
      const pendingApplications = applications.filter((a: any) => a.status === 'Pending').length
      const totalPaid = loans.reduce((sum: number, loan: any) => {
        const paidEMIs = (loan.emIs || []).filter((emi: any) => emi.isPaid || emi.status === 'Paid')
        return sum + paidEMIs.reduce((emiSum: number, emi: any) => emiSum + (emi.amount || 0), 0)
      }, 0)
      setStats({ activeLoans, pendingApplications, totalPaid })
      
      // Find upcoming EMI
      let nextEMI = null
      for (const loan of loans) {
        const pendingEMIs = (loan.emIs || []).filter((emi: any) => !emi.isPaid && emi.status !== 'Paid')
        if (pendingEMIs.length > 0) {
          const emi = pendingEMIs[0]
          if (!nextEMI || new Date(emi.dueDate) < new Date(nextEMI.dueDate)) {
            nextEMI = { ...emi, loanId: loan.loanId }
          }
        }
      }
      setUpcomingEMI(nextEMI)
      
      // Generate alerts
      const newAlerts = []
      if (pendingApplications > 0) {
        newAlerts.push({ type: 'info', message: `You have ${pendingApplications} pending application(s) under review` })
      }
      if (nextEMI) {
        const daysUntilDue = Math.ceil((new Date(nextEMI.dueDate).getTime() - new Date().getTime()) / (1000 * 60 * 60 * 24))
        if (daysUntilDue <= 7) {
          newAlerts.push({ type: 'warning', message: `EMI payment of ₹${nextEMI.amount?.toLocaleString()} due in ${daysUntilDue} days` })
        }
      }
      if (cibilScore && cibilScore.score < 650) {
        newAlerts.push({ type: 'error', message: 'Your credit score is below 650. Consider improving it for better loan terms' })
      }
      setAlerts(newAlerts)
    }
  }, [applications, loans, cibilScore])

  const getScoreColor = (score: number) => {
    if (score >= 750) return 'text-green-600'
    if (score >= 600) return 'text-yellow-600'
    return 'text-red-600'
  }

  return (
    <div className="space-y-6">
      <ProfileCompletionCard onCompleteProfile={onCompleteProfile} />
      
      {/* Alerts */}
      {alerts.length > 0 && (
        <div className="space-y-3">
          {alerts.map((alert) => (
            <Card key={`${alert.type}-${alert.message}`} className={`border-l-4 ${
              alert.type === 'error' ? 'border-red-500 bg-red-50' :
              alert.type === 'warning' ? 'border-yellow-500 bg-yellow-50' :
              'border-blue-500 bg-blue-50'
            }`}>
              <CardContent className="py-3">
                <div className="flex items-center gap-3">
                  <span className="text-2xl">
                    {alert.type === 'error' ? '⚠️' : alert.type === 'warning' ? '⏰' : 'ℹ️'}
                  </span>
                  <p className="text-sm font-medium text-gray-900">{alert.message}</p>
                </div>
              </CardContent>
            </Card>
          ))}
        </div>
      )}

      {/* Widgets Row */}
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        {/* Credit Score Widget */}
        {cibilScore && (
          <Card className="bg-[#F9FAFF] dark:bg-[#1a1a2e] shadow-[0_4px_20px_rgba(0,0,0,0.05)] border-0 dark:border dark:border-[#2a2a4e]">
            <CardHeader>
              <CardTitle className="text-lg font-semibold">Credit Score</CardTitle>
            </CardHeader>
            <CardContent>
              <div className="flex items-center justify-between">
                <div>
                  <div className={`text-5xl font-bold ${getScoreColor(cibilScore.score)}`}>
                    {cibilScore.score}
                  </div>
                  <p className="text-sm text-gray-600 dark:text-gray-300 mt-2">{cibilScore.category}</p>
                </div>
                <div className="text-right">
                  <div className="text-sm text-gray-500 dark:text-gray-400">Range</div>
                  <div className="text-lg font-semibold dark:text-white">300-900</div>
                </div>
              </div>
            </CardContent>
          </Card>
        )}

        {/* Upcoming EMI Widget */}
        {upcomingEMI ? (
          <Card className="bg-[#F6FFF8] dark:bg-[#1a1a2e] shadow-[0_4px_20px_rgba(0,0,0,0.05)] border-0 dark:border dark:border-[#2a2a4e]">
            <CardHeader>
              <CardTitle className="text-lg font-semibold">Next EMI Payment</CardTitle>
            </CardHeader>
            <CardContent>
              <div className="space-y-3">
                <div className="flex justify-between items-center">
                  <span className="text-sm text-gray-600 dark:text-gray-400">Amount</span>
                  <span className="text-2xl font-bold text-gray-900 dark:text-white">₹{upcomingEMI.amount?.toLocaleString()}</span>
                </div>
                <div className="flex justify-between items-center">
                  <span className="text-sm text-gray-600 dark:text-gray-400">Due Date</span>
                  <span className="text-sm font-semibold dark:text-white">{new Date(upcomingEMI.dueDate).toLocaleDateString()}</span>
                </div>
                <Button onClick={onNavigateToPayments} className="w-full bg-gradient-to-r from-[#3B82F6] to-[#1E3A8A]" size="sm">
                  Pay Now
                </Button>
              </div>
            </CardContent>
          </Card>
        ) : (
          <Card className="bg-[#FAFAFB] dark:bg-[#1a1a2e] shadow-[0_4px_20px_rgba(0,0,0,0.05)] border-0 dark:border dark:border-[#2a2a4e]">
            <CardHeader>
              <CardTitle className="text-lg font-semibold">Next EMI Payment</CardTitle>
            </CardHeader>
            <CardContent>
              <p className="text-center text-gray-500 dark:text-gray-400 py-4">No upcoming payments</p>
            </CardContent>
          </Card>
        )}
      </div>

      {/* Stats Cards */}
      <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
        <Card className="bg-[#FAFAFB] dark:bg-[#1a1a2e] shadow-[0_4px_20px_rgba(0,0,0,0.05)] hover:shadow-[0_8px_30px_rgba(0,0,0,0.08)] transition-shadow border-0 dark:border dark:border-[#2a2a4e]">
          <CardHeader>
            <CardTitle className="text-sm font-medium text-gray-600 dark:text-gray-400">{t('activeLoansCount')}</CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold dark:text-white">{stats.activeLoans}</div>
            <p className="text-sm text-gray-500 dark:text-gray-400 mt-1">{stats.activeLoans === 0 ? t('noActiveLoans') : 'Active'}</p>
          </CardContent>
        </Card>

        <Card className="bg-[#FAFAFB] dark:bg-[#1a1a2e] shadow-[0_4px_20px_rgba(0,0,0,0.05)] hover:shadow-[0_8px_30px_rgba(0,0,0,0.08)] transition-shadow border-0 dark:border dark:border-[#2a2a4e]">
          <CardHeader>
            <CardTitle className="text-sm font-medium text-gray-600 dark:text-gray-400">{t('pendingApplicationsCount')}</CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold dark:text-white">{stats.pendingApplications}</div>
            <p className="text-sm text-gray-500 dark:text-gray-400 mt-1">{t('underReview')}</p>
          </CardContent>
        </Card>

        <Card className="bg-[#FAFAFB] dark:bg-[#1a1a2e] shadow-[0_4px_20px_rgba(0,0,0,0.05)] hover:shadow-[0_8px_30px_rgba(0,0,0,0.08)] transition-shadow border-0 dark:border dark:border-[#2a2a4e]">
          <CardHeader>
            <CardTitle className="text-sm font-medium text-gray-600 dark:text-gray-400">{t('totalPaid')}</CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold dark:text-white">₹{stats.totalPaid.toLocaleString()}</div>
            <p className="text-sm text-gray-500 dark:text-gray-400 mt-1">{t('allTime')}</p>
          </CardContent>
        </Card>
      </div>
    </div>
  )
}

function ProfileCompletionCard({ onCompleteProfile }: { onCompleteProfile: () => void }) {
  const { t } = useTranslation()
  const { profileCompletion: completion } = useProfileStore()

  if (completion.isComplete) return null

  return (
    <Card className="border-orange-200 bg-orange-50">
      <CardContent className="py-4">
        <div className="flex items-center justify-between">
          <div className="flex-1">
            <h3 className="font-semibold text-orange-900">{t('completeYourProfile')}</h3>
            <p className="text-sm text-orange-700 mt-1">{t('profileCompleteMessage')}</p>
            <div className="mt-3 flex items-center gap-3">
              <div className="flex-1 h-2 bg-orange-200 rounded-full overflow-hidden">
                <div className="h-full bg-orange-600 transition-all" style={{ width: `${completion.percentage}%` }} />
              </div>
              <span className="text-sm font-semibold text-orange-900">{completion.percentage}%</span>
            </div>
          </div>
          <Button className="ml-4" onClick={onCompleteProfile}>{t('completeProfile')}</Button>
        </div>
      </CardContent>
    </Card>
  )
}

function ApplyTab({ selectedLoanTypeId, onClearSelection }: { selectedLoanTypeId: number | null; onClearSelection: () => void }) {
  const { t } = useTranslation()
  const [loanTypes, setLoanTypes] = useState<any[]>([])
  const [selectedLoanType, setSelectedLoanType] = useState(selectedLoanTypeId?.toString() || '')
  const [requestedAmount, setRequestedAmount] = useState('')
  const [tenureMonths, setTenureMonths] = useState('')
  const [remarks, setRemarks] = useState('')
  const [kycStatus, setKycStatus] = useState<KYCStatus | null>(null)
  const [showKycUpload, setShowKycUpload] = useState(false)
  const [aadhaarFile, setAadhaarFile] = useState<File | null>(null)
  const [panFile, setPanFile] = useState<File | null>(null)
  const [uploading, setUploading] = useState(false)

  const checkKycStatus = useCallback(async () => {
    try {
      const res = await axiosInstance.get('/user/kyc-status')
      setKycStatus(res.data)
    } catch (error) {
      console.error('Failed to check KYC status:', error)
    }
  }, [])

  useEffect(() => {
    loanTypeApi.getAll()
      .then(data => setLoanTypes(Array.isArray(data) ? data : []))
      .catch(() => setLoanTypes([]))
    
    checkKycStatus()
  }, [checkKycStatus])

  useEffect(() => {
    if (selectedLoanTypeId) {
      setSelectedLoanType(selectedLoanTypeId.toString())
    }
  }, [selectedLoanTypeId])

  const handleKycUpload = async (e: React.FormEvent) => {
    e.preventDefault()
    if (!aadhaarFile || !panFile) {
      toast.error('Please upload both Aadhaar and PAN documents')
      return
    }

    setUploading(true)
    try {
      const formData = new FormData()
      formData.append('aadhaarDocument', aadhaarFile)
      formData.append('panDocument', panFile)

      await axiosInstance.post('/user/upload-kyc', formData, {
        headers: { 'Content-Type': 'multipart/form-data' }
      })

      toast.success('KYC documents uploaded successfully! Awaiting verification.')
      setShowKycUpload(false)
      checkKycStatus()
    } catch (error) {
      toast.error('Failed to upload documents')
    } finally {
      setUploading(false)
    }
  }

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault()
    
    if (!selectedLoanType) {
      toast.error('Please select a loan type')
      return
    }
    
    const amount = parseFloat(requestedAmount)
    if (!requestedAmount || amount < 1000 || amount > 10000000) {
      toast.error('Amount must be between ₹1,000 and ₹1,00,00,000')
      return
    }
    
    const tenure = parseInt(tenureMonths)
    if (!tenureMonths || tenure < 6 || tenure > 360) {
      toast.error('Tenure must be between 6 and 360 months')
      return
    }
    
    if (!remarks || remarks.trim().length === 0) {
      toast.error('Please enter loan purpose')
      return
    }

    const payload = {
      loanTypeId: parseInt(selectedLoanType),
      requestedAmount: amount,
      tenureMonths: tenure,
      purpose: remarks.trim()
    }

    try {
      await axiosInstance.post('/loanapplication/apply', payload)
      toast.success('Loan application submitted successfully!')
      setSelectedLoanType('')
      setRequestedAmount('')
      setTenureMonths('')
      setRemarks('')
    } catch (error) {
      toast.error('Failed to submit application')
    }
  }

  if (!kycStatus) return <div className="text-center py-12 dark:text-gray-300">Loading...</div>

  if (!kycStatus.hasDocuments || kycStatus.status === 'Rejected') {
    return (
      <div className="max-w-md mx-auto">
        <div className="bg-gradient-to-br from-white via-[#FAF8FF] to-[#F4EEFF] dark:from-[#1a1a2e] dark:via-[#1a1a2e] dark:to-[#1a1a2e] rounded-3xl shadow-lg p-8 dark:border dark:border-[#2a2a4e]">
          <div className="text-center mb-6">
            <div className="w-20 h-20 bg-orange-100 dark:bg-orange-900/30 rounded-full flex items-center justify-center mx-auto mb-4">
              <span className="text-4xl">📝</span>
            </div>
            <h2 className="text-2xl font-bold text-gray-900 dark:text-white mb-2">{t('kycRequired')}</h2>
            <p className="text-sm text-gray-600 dark:text-gray-300">{t('kycRequiredMessage')}</p>
          </div>

          {!showKycUpload ? (
            <button
              onClick={() => setShowKycUpload(true)}
              className="w-full py-4 bg-gradient-to-r from-[#3B82F6] to-[#1E3A8A] text-white font-semibold rounded-xl hover:scale-105 transition-transform duration-200 shadow-lg shadow-blue-500/30"
            >
              {t('uploadKycDocuments')}
            </button>
          ) : (
            <form onSubmit={handleKycUpload} className="space-y-4">
              <div>
                <label className="block text-sm text-gray-500 dark:text-gray-400 mb-2">{t('aadhaarCard')}</label>
                <input
                  type="file"
                  accept="image/*,application/pdf"
                  onChange={e => setAadhaarFile(e.target.files?.[0] || null)}
                  className="w-full px-4 py-3 bg-white dark:bg-[#2a2a4e] dark:text-white border border-gray-200 dark:border-[#3a3a5e] rounded-xl focus:outline-none focus:ring-2 focus:ring-[#3B82F6] transition-all text-sm"
                  required
                />
              </div>
              <div>
                <label className="block text-sm text-gray-500 dark:text-gray-400 mb-2">{t('panCard')}</label>
                <input
                  type="file"
                  accept="image/*,application/pdf"
                  onChange={e => setPanFile(e.target.files?.[0] || null)}
                  className="w-full px-4 py-3 bg-white dark:bg-[#2a2a4e] dark:text-white border border-gray-200 dark:border-[#3a3a5e] rounded-xl focus:outline-none focus:ring-2 focus:ring-[#3B82F6] transition-all text-sm"
                  required
                />
              </div>
              <div className="flex gap-3">
                <button
                  type="button"
                  onClick={() => setShowKycUpload(false)}
                  className="flex-1 py-3 border-2 border-gray-200 dark:border-[#2a2a4e] text-gray-700 dark:text-white rounded-xl font-semibold hover:bg-gray-50 dark:hover:bg-[#2a2a4e] transition-all"
                >
                  {t('cancel')}
                </button>
                <button
                  type="submit"
                  disabled={uploading}
                  className="flex-1 py-3 bg-gradient-to-r from-[#3B82F6] to-[#1E3A8A] text-white font-semibold rounded-xl hover:scale-105 transition-transform duration-200 shadow-lg shadow-blue-500/30 disabled:opacity-50"
                >
                  {uploading ? t('uploading') : t('upload')}
                </button>
              </div>
            </form>
          )}
        </div>
      </div>
    )
  }

  if (kycStatus.status === 'Pending') {
    return (
      <div className="max-w-md mx-auto">
        <div className="bg-gradient-to-br from-white via-[#FAF8FF] to-[#F4EEFF] dark:from-[#1a1a2e] dark:via-[#1a1a2e] dark:to-[#1a1a2e] rounded-3xl shadow-lg p-8 text-center dark:border dark:border-[#2a2a4e]">
          <div className="w-20 h-20 bg-yellow-100 dark:bg-yellow-900/30 rounded-full flex items-center justify-center mx-auto mb-4">
            <span className="text-4xl">⏳</span>
          </div>
          <h2 className="text-2xl font-bold text-gray-900 dark:text-white mb-2">{t('kycPending')}</h2>
          <p className="text-sm text-gray-600 dark:text-gray-300">{t('kycPendingMessage')}</p>
        </div>
      </div>
    )
  }

  if (kycStatus.status !== 'Verified') {
    return <div className="text-center py-12 text-gray-500 dark:text-gray-400">{t('kycStatusUnknown')}</div>
  }

  return (
    <div className="max-w-md mx-auto animate-fadeIn">
      <div className="bg-gradient-to-br from-white via-[#FAF8FF] to-[#F4EEFF] dark:from-[#1a1a2e] dark:via-[#1a1a2e] dark:to-[#1a1a2e] rounded-3xl shadow-lg p-8 transition-all duration-500 ease-out dark:border dark:border-[#2a2a4e]">
        <div className="flex items-center justify-between mb-6">
          <div>
            <h2 className="text-2xl font-bold text-gray-900 dark:text-white mb-2">{t('apply')}</h2>
            <p className="text-sm text-gray-500 dark:text-gray-400">{t('applyDescription')}</p>
          </div>
          <div className="flex items-center gap-2 px-3 py-1 bg-green-100 dark:bg-green-900/30 rounded-full">
            <span className="text-green-600 dark:text-green-400 text-xs font-semibold">✓ {t('kycVerified')}</span>
          </div>
        </div>
        
        <form onSubmit={handleSubmit} className="space-y-5">
          <div>
            <label className="block text-sm text-gray-500 dark:text-gray-400 mb-2">{t('loanType')} <span className="text-red-500">*</span></label>
            <select value={selectedLoanType} onChange={e => setSelectedLoanType(e.target.value)} className="w-full px-4 py-3 bg-white dark:bg-[#2a2a4e] dark:text-white border border-gray-200 dark:border-[#3a3a5e] rounded-xl focus:outline-none focus:ring-2 focus:ring-[#3B82F6] focus:border-transparent transition-all" required>
              <option value="">{t('selectLoanType')}</option>
              {loanTypes.map(lt => <option key={lt.loanTypeId} value={lt.loanTypeId}>{lt.name}</option>)}
            </select>
          </div>

          <div>
            <label className="block text-sm text-gray-500 dark:text-gray-400 mb-2">{t('requestedAmount')} <span className="text-red-500">*</span></label>
            <input 
              type="number" 
              value={requestedAmount} 
              onChange={e => setRequestedAmount(e.target.value)} 
              min="1000" 
              max="10000000" 
              className="w-full px-4 py-3 bg-white dark:bg-[#2a2a4e] dark:text-white border border-gray-200 dark:border-[#3a3a5e] rounded-xl focus:outline-none focus:ring-2 focus:ring-[#3B82F6] focus:border-transparent transition-all" 
              placeholder="₹1,000 - ₹1,00,00,000" 
              required 
            />
            <p className="text-xs text-gray-400 dark:text-gray-500 mt-1">Min: ₹1,000 | Max: ₹1,00,00,000</p>
          </div>

          <div>
            <label className="block text-sm text-gray-500 dark:text-gray-400 mb-2">{t('tenureMonths')} <span className="text-red-500">*</span></label>
            <input 
              type="number" 
              value={tenureMonths} 
              onChange={e => setTenureMonths(e.target.value)} 
              min="6" 
              max="360" 
              className="w-full px-4 py-3 bg-white dark:bg-[#2a2a4e] dark:text-white border border-gray-200 dark:border-[#3a3a5e] rounded-xl focus:outline-none focus:ring-2 focus:ring-[#3B82F6] focus:border-transparent transition-all" 
              placeholder="6 - 360 months" 
              required 
            />
            <p className="text-xs text-gray-400 dark:text-gray-500 mt-1">Min: 6 months | Max: 360 months</p>
          </div>

          <div>
            <label className="block text-sm text-gray-500 dark:text-gray-400 mb-2">{t('remarks')} / Purpose <span className="text-red-500">*</span></label>
            <textarea 
              value={remarks} 
              onChange={e => setRemarks(e.target.value)} 
              maxLength={1000}
              className="w-full px-4 py-3 bg-white dark:bg-[#2a2a4e] dark:text-white border border-gray-200 dark:border-[#3a3a5e] rounded-xl focus:outline-none focus:ring-2 focus:ring-[#3B82F6] focus:border-transparent transition-all resize-none" 
              rows={3} 
              placeholder="Enter loan purpose (required, max 1000 characters)" 
              required 
            />
            <p className="text-xs text-gray-400 dark:text-gray-500 mt-1">{remarks.length}/1000 characters</p>
          </div>

          <button type="submit" className="w-full py-4 bg-gradient-to-r from-[#3B82F6] to-[#1E3A8A] text-white font-semibold rounded-xl hover:scale-105 transition-transform duration-200 shadow-lg shadow-blue-500/30">
            {t('submitApplication')}
          </button>
        </form>

        <p className="text-xs text-gray-400 dark:text-gray-500 text-center mt-4">🔒 {t('securityNote')}</p>
      </div>
    </div>
  )
}

function ApplicationsTab() {
  const { t } = useTranslation()
  const { applications, loading } = useDashboardStore()



  // Applications are loaded at app level via dashboard store

  const getStatusBadge = (status: string) => {
    switch (status) {
      case 'Approved': return 'default'
      case 'Rejected': return 'destructive'
      default: return 'secondary'
    }
  }

  if (loading) return <div className="text-center py-12">Loading...</div>

  return (
    <div className="space-y-4">
      <div className="flex justify-between items-center">
        <h2 className="text-2xl font-bold">{t('myApplications')}</h2>
        <Button onClick={() => useDashboardStore.getState().refreshApplications()}>{t('refresh')}</Button>
      </div>

      {applications.length === 0 ? (
        <Card>
          <CardContent className="py-12 text-center text-gray-500">
            {t('noApplications')}
          </CardContent>
        </Card>
      ) : (
        applications.map(app => (
          <Card key={app.loanApplicationId}>
            <CardContent className="flex justify-between items-center py-4">
              <div>
                <div className="font-semibold text-lg">₹{app.requestedAmount?.toLocaleString()}</div>
                <div className="text-sm text-gray-600">{app.purpose}</div>
                <div className="text-xs text-gray-500 mt-1">{t('appliedOn')} {new Date(app.appliedDate).toLocaleDateString()}</div>
                {app.remarks && <div className="text-xs text-gray-500 mt-1">{app.remarks}</div>}
              </div>
              <Badge variant={getStatusBadge(app.status)}>
                {app.status}
              </Badge>
            </CardContent>
          </Card>
        ))
      )}
    </div>
  )
}

function PaymentsTab({ onPay }: { onPay: (details: any) => void }) {
  const { t } = useTranslation()
  const [loans, setLoans] = useState<Loan[]>([])
  const [loading, setLoading] = useState(true)
  const [showPaid, setShowPaid] = useState(false)

  const loadLoans = useCallback(async () => {
    try {
      const res = await axiosInstance.get('/payment/all-loans')
      setLoans(Array.isArray(res.data) ? res.data : [])
    } catch (error) {
      console.error('Failed to load loans:', error)
    } finally {
      setLoading(false)
    }
  }, [])

  useEffect(() => {
    loadLoans()
  }, [loadLoans])

  if (loading) return <div className="text-center py-12 dark:text-gray-300">Loading...</div>

  return (
    <div className="space-y-6">
      <div className="flex justify-between items-center">
        <h2 className="text-2xl font-bold dark:text-white">{t('paymentHistory')}</h2>
        <label className="flex items-center gap-2 cursor-pointer">
          <input 
            type="checkbox" 
            checked={showPaid} 
            onChange={e => setShowPaid(e.target.checked)}
            className="w-4 h-4 text-[#3B82F6] rounded focus:ring-[#3B82F6]"
          />
          <span className="text-sm text-gray-700 dark:text-gray-300">Show All EMIs</span>
        </label>
      </div>
      {loans.length === 0 ? (
        <Card className="dark:bg-[#1a1a2e] dark:border-[#2a2a4e]">
          <CardContent className="py-12 text-center text-gray-500 dark:text-gray-400">
            {t('noPaymentHistory')}
          </CardContent>
        </Card>
      ) : (
        loans.map(loan => {
          const emis = loan.emIs || []
          let filteredEMIs
          
          if (showPaid) {
            // Show all EMIs when checkbox is checked
            filteredEMIs = emis
          } else {
            // Show only next pending EMI
            const pendingEMIs = emis.filter((emi: any) => !emi.isPaid && emi.status !== 'Paid')
            filteredEMIs = pendingEMIs.length > 0 ? [pendingEMIs[0]] : []
          }
          
          if (filteredEMIs.length === 0) return null
          
          return (
            <Card key={loan.loanId} className="dark:bg-[#1a1a2e] dark:border-[#2a2a4e]">
              <CardContent className="py-4">
                <div className="space-y-4">
                  <div className="flex justify-between items-start">
                    <div>
                      <div className="font-semibold text-lg dark:text-white">Loan #{loan.loanId}</div>
                      <div className="text-sm text-gray-600 dark:text-gray-300 mt-1">
                        {loan.pendingEMIs || 0} pending | {loan.paidEMIs || 0} paid | {loan.totalEMIs || 0} total
                      </div>
                    </div>
                  </div>
                  
                  <div className="space-y-2">
                    {filteredEMIs.map((emi: any) => (
                      <div 
                        key={emi.emiId || emi.EMIId} 
                        className={`rounded-xl p-4 ${
                          emi.isPaid || emi.status === 'Paid'
                            ? 'bg-green-50 dark:bg-green-900/30 border border-green-200 dark:border-green-800' 
                            : 'bg-gradient-to-br from-blue-50 to-blue-50 dark:from-blue-900/30 dark:to-blue-900/30 dark:border dark:border-[#2a2a4e]'
                        }`}
                      >
                        <div className="flex justify-between items-center">
                          <div>
                            <div className="text-sm text-gray-600 dark:text-gray-300 mb-1">
                              EMI #{emi.emiNumber || emi.EMINumber} {emi.isPaid || emi.status === 'Paid' ? '✓ Paid' : '- Due'}
                            </div>
                            <div className="font-bold text-xl dark:text-white">
                              ₹{emi.amount?.toLocaleString()}
                            </div>
                            <div className="text-sm text-gray-600 dark:text-gray-300 mt-1">
                              {new Date(emi.dueDate).toLocaleDateString()}
                            </div>
                          </div>
                          {!emi.isPaid && emi.status !== 'Paid' && (
                            <Button 
                              onClick={() => onPay({
                                loanId: loan.loanId,
                                emiScheduleId: emi.emiId || emi.EMIId,
                                amount: emi.amount,
                                dueDate: emi.dueDate
                              })}
                              className="bg-gradient-to-r from-[#3B82F6] to-[#1E3A8A]"
                            >
                              Pay Now
                            </Button>
                          )}
                        </div>
                      </div>
                    ))}
                  </div>
                </div>
              </CardContent>
            </Card>
          )
        })
      )}
    </div>
  )
}

function CibilScoreTab() {
  const { t } = useTranslation()
  const { cibilScore: scoreData, loading, loadDashboardData } = useDashboardStore()

  useEffect(() => {
    if (!scoreData && !loading) {
      loadDashboardData()
    }
  }, [scoreData, loading, loadDashboardData])

  if (loading) return <div className="text-center py-12">Loading...</div>

  if (!scoreData) return <div className="text-center py-12 text-gray-500">Unable to calculate score</div>

  const getScoreColor = (score: number) => {
    if (score >= 750) return { bg: 'from-green-500 to-green-600', ring: 'ring-green-500', text: 'text-green-600' }
    if (score >= 600) return { bg: 'from-yellow-500 to-yellow-600', ring: 'ring-yellow-500', text: 'text-yellow-600' }
    return { bg: 'from-red-500 to-red-600', ring: 'ring-red-500', text: 'text-red-600' }
  }

  const colors = getScoreColor(scoreData.score)
  const percentage = ((scoreData.score - 300) / 600) * 100

  return (
    <div className="max-w-2xl mx-auto space-y-6">
      <div className="bg-gradient-to-br from-white via-[#FAF8FF] to-[#F4EEFF] dark:from-[#1a1a2e] dark:via-[#1a1a2e] dark:to-[#1a1a2e] rounded-3xl shadow-[0_4px_20px_rgba(0,0,0,0.05)] p-8 dark:border dark:border-[#2a2a4e]">
        <div className="text-center mb-8">
          <h2 className="text-2xl font-bold text-gray-900 dark:text-white mb-2">{t('yourCreditScore')}</h2>
          <p className="text-sm text-gray-500 dark:text-gray-400">{t('creditScoreSubtitle')}</p>
        </div>

        <div className="flex flex-col items-center mb-8">
          <div className="relative w-48 h-48 mb-6">
            <svg className="w-full h-full transform -rotate-90">
              <circle cx="96" cy="96" r="88" stroke="#E5E7EB" strokeWidth="12" fill="none" />
              <circle
                cx="96"
                cy="96"
                r="88"
                stroke="url(#gradient)"
                strokeWidth="12"
                fill="none"
                strokeDasharray={`${percentage * 5.53} 553`}
                strokeLinecap="round"
                className="transition-all duration-1000"
              />
              <defs>
                <linearGradient id="gradient" x1="0%" y1="0%" x2="100%" y2="100%">
                  <stop offset="0%" className={colors.bg.includes('green') ? 'text-green-500' : colors.bg.includes('yellow') ? 'text-yellow-500' : 'text-red-500'} stopColor="currentColor" />
                  <stop offset="100%" className={colors.bg.includes('green') ? 'text-green-600' : colors.bg.includes('yellow') ? 'text-yellow-600' : 'text-red-600'} stopColor="currentColor" />
                </linearGradient>
              </defs>
            </svg>
            <div className="absolute inset-0 flex flex-col items-center justify-center">
              <div className="text-5xl font-bold text-gray-900 dark:text-white">{scoreData.score}</div>
              <div className={`text-sm font-semibold mt-1 ${colors.text} dark:text-yellow-400`}>{scoreData.category}</div>
            </div>
          </div>

          <div className="w-full bg-gray-200 dark:bg-[#2a2a4e] h-3 rounded-full overflow-hidden">
            <div className={`h-full bg-gradient-to-r ${colors.bg} transition-all duration-1000`} style={{ width: `${percentage}%` }} />
          </div>
          <div className="flex justify-between w-full text-xs text-gray-500 dark:text-gray-400 mt-2">
            <span>300</span>
            <span>900</span>
          </div>
        </div>

        <div className="grid grid-cols-2 gap-4 mb-6">
          <div className="bg-white dark:bg-[#2a2a4e] rounded-xl p-4 border border-gray-100 dark:border-[#3a3a5e]">
            <div className="text-xs text-gray-500 dark:text-gray-400 mb-1">{t('monthlyIncome')}</div>
            <div className="text-lg font-bold text-gray-900 dark:text-white">₹{scoreData.monthlyIncome?.toLocaleString() || 0}</div>
          </div>
          <div className="bg-white dark:bg-[#2a2a4e] rounded-xl p-4 border border-gray-100 dark:border-[#3a3a5e]">
            <div className="text-xs text-gray-500 dark:text-gray-400 mb-1">{t('employmentType')}</div>
            <div className="text-lg font-bold text-gray-900 dark:text-white">{scoreData.employmentType}</div>
          </div>
        </div>

        <div className="bg-gradient-to-r from-[#3B82F6] to-[#1E3A8A] rounded-2xl p-6 text-white">
          <h3 className="font-semibold mb-2">💡 {t('improveTip')}</h3>
          <p className="text-sm opacity-90">{t('improveScoreTip')}</p>
        </div>
      </div>
    </div>
  )
}

function SupportTab() {
  const { t } = useTranslation()
  const { tickets } = useDashboardStore()
  const [showCreateTicket, setShowCreateTicket] = useState(false)
  const [subject, setSubject] = useState('')
  const [message, setMessage] = useState('')
  const [loading, setLoading] = useState(false)
  const [filter, setFilter] = useState<'all' | 'open' | 'closed'>('all')

  useEffect(() => {
    const connection = signalRService.getConnection()
    if (!connection) return

    const handleTicketUpdate = () => {
      useDashboardStore.getState().refreshTickets()
      toast.success('Ticket updated by support team')
    }
    
    connection.on('TicketUpdated', handleTicketUpdate)
    return () => connection.off('TicketUpdated', handleTicketUpdate)
  }, [])

  // Tickets are loaded at app level via dashboard store

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault()
    if (!subject.trim() || !message.trim()) {
      toast.error('Please fill all fields')
      return
    }

    setLoading(true)
    try {
      await axiosInstance.post('/support/create', { subject, message })
      toast.success('Ticket created successfully')
      setSubject('')
      setMessage('')
      setShowCreateTicket(false)
      useDashboardStore.getState().refreshTickets()
    } catch (error) {
      toast.error('Failed to create ticket')
    } finally {
      setLoading(false)
    }
  }

  const getStatusColor = (status: string) => {
    switch (status) {
      case 'Open': return 'bg-blue-100 text-blue-700'
      case 'InProgress': return 'bg-yellow-100 text-yellow-700'
      case 'Closed': return 'bg-green-100 text-green-700'
      default: return 'bg-gray-100 text-gray-700'
    }
  }

  const filteredTickets = tickets.filter(ticket => {
    if (filter === 'open') return ticket.status === 'Open' || ticket.status === 'InProgress'
    if (filter === 'closed') return ticket.status === 'Closed'
    return true
  })

  return (
    <div className="space-y-6">
      <div className="flex justify-between items-center">
        <h2 className="text-2xl font-bold dark:text-white">{t('supportTickets')}</h2>
        <div className="flex gap-3">
          <select 
            value={filter} 
            onChange={e => setFilter(e.target.value as any)} 
            className="px-4 py-2 bg-white dark:bg-[#2a2a4e] dark:text-white border border-gray-200 dark:border-[#3a3a5e] rounded-xl focus:outline-none focus:ring-2 focus:ring-[#3B82F6] text-sm"
          >
            <option value="all">All Tickets</option>
            <option value="open">Open/In Progress</option>
            <option value="closed">Closed</option>
          </select>
          <Button onClick={() => setShowCreateTicket(!showCreateTicket)}>
            {showCreateTicket ? t('cancel') : t('createTicket')}
          </Button>
        </div>
      </div>

      {showCreateTicket && (
        <Card className="bg-gradient-to-br from-white via-[#FAF8FF] to-[#F4EEFF] dark:from-[#1a1a2e] dark:via-[#1a1a2e] dark:to-[#1a1a2e] dark:border dark:border-[#2a2a4e]">
          <CardContent className="pt-6">
            <form onSubmit={handleSubmit} className="space-y-4">
              <div>
                <label className="block text-sm text-gray-500 dark:text-gray-400 mb-2">{t('subject')}</label>
                <input
                  type="text"
                  value={subject}
                  onChange={e => setSubject(e.target.value)}
                  maxLength={150}
                  className="w-full px-4 py-3 bg-white dark:bg-[#2a2a4e] dark:text-white border border-gray-200 dark:border-[#3a3a5e] rounded-xl focus:outline-none focus:ring-2 focus:ring-[#3B82F6] focus:border-transparent transition-all"
                  placeholder={t('ticketSubjectPlaceholder')}
                />
              </div>
              <div>
                <label className="block text-sm text-gray-500 dark:text-gray-400 mb-2">{t('message')}</label>
                <textarea
                  value={message}
                  onChange={e => setMessage(e.target.value)}
                  rows={5}
                  className="w-full px-4 py-3 bg-white dark:bg-[#2a2a4e] dark:text-white border border-gray-200 dark:border-[#3a3a5e] rounded-xl focus:outline-none focus:ring-2 focus:ring-[#3B82F6] focus:border-transparent transition-all resize-none"
                  placeholder={t('ticketMessagePlaceholder')}
                />
              </div>
              <button
                type="submit"
                disabled={loading}
                className="w-full py-3 bg-gradient-to-r from-[#3B82F6] to-[#1E3A8A] text-white font-semibold rounded-xl hover:scale-105 transition-transform duration-200 shadow-lg shadow-blue-500/30 disabled:opacity-50"
              >
                {loading ? t('submitting') : t('submitTicket')}
              </button>
            </form>
          </CardContent>
        </Card>
      )}

      <div className="space-y-4">
        {filteredTickets.length === 0 ? (
          <Card className="dark:bg-[#1a1a2e] dark:border-[#2a2a4e]">
            <CardContent className="py-12 text-center text-gray-500 dark:text-gray-400">
              {filter === 'all' ? t('noTickets') : filter === 'open' ? 'No open tickets' : 'No closed tickets'}
            </CardContent>
          </Card>
        ) : (
          filteredTickets.map(ticket => (
            <Card key={ticket.ticketId} className="dark:bg-[#1a1a2e] dark:border-[#2a2a4e]">
              <CardContent className="py-4">
                <div className="flex justify-between items-start">
                  <div className="flex-1">
                    <h3 className="font-semibold text-lg dark:text-white">{ticket.subject}</h3>
                    <p className="text-sm text-gray-600 dark:text-gray-300 mt-2">{ticket.message}</p>
                    {ticket.response && (
                      <div className="mt-3 p-3 bg-green-50 dark:bg-green-900/30 rounded-lg border border-green-200 dark:border-green-800">
                        <div className="text-xs font-semibold text-green-700 dark:text-green-400 mb-1">Response from Support:</div>
                        <div className="text-sm text-gray-700 dark:text-gray-300">{ticket.response}</div>
                      </div>
                    )}
                    <p className="text-xs text-gray-400 dark:text-gray-500 mt-2">
                      {t('createdOn')}: {new Date(ticket.createdAt).toLocaleDateString()}
                    </p>
                  </div>
                  <Badge className={getStatusColor(ticket.status)}>
                    {ticket.status}
                  </Badge>
                </div>
              </CardContent>
            </Card>
          ))
        )}
      </div>
    </div>
  )
}
