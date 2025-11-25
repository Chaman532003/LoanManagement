import { useState, useEffect } from 'react'
import { useAuth } from '../../context/AuthContext'
import { Card, CardContent, CardHeader, CardTitle } from '../../components/ui/card'
import { Button } from '../../components/ui/button'
import { Badge } from '../../components/ui/badge'
import { loanApi } from '../../api/loanApi'
import { toast } from 'react-toastify'
import { profileApi } from '../../api/profileApi'
import { CompleteProfile } from '../Customer/CompleteProfile'
import * as signalR from '@microsoft/signalr'
import axiosInstance from '../../config/axios'
import { documentApi } from '../../api/documentApi'

interface Application {
  loanApplicationId: number
  userId: number
  userName: string
  loanTypeName: string
  requestedAmount: number
  tenureMonths: number
  status: string
  appliedDate: string
  remarks: string
}

export function LoanOfficerDashboard() {
  const { user, logout } = useAuth()
  const [activeTab, setActiveTab] = useState<'pending' | 'all' | 'active' | 'documents' | 'stats' | 'support'>('pending')
  const [profilePhoto, setProfilePhoto] = useState<string>('')
  const [completion, setCompletion] = useState({ percentage: 0 })
  const [showProfile, setShowProfile] = useState(false)
  const [sidebarOpen, setSidebarOpen] = useState(false)

  useEffect(() => {
    profileApi.getCompletion().then(setCompletion).catch(() => {})
    axiosInstance.get('/user/profile')
      .then(res => {
        if (res.data.profilePhoto) setProfilePhoto(`data:image/jpeg;base64,${res.data.profilePhoto}`)
      })
      .catch(() => {})
  }, [])

  return (
    <div className="flex h-screen bg-gradient-to-br from-gray-50 via-gray-100 to-gray-50">
      {sidebarOpen && <div className="fixed inset-0 bg-black/50 backdrop-blur-sm z-40 lg:hidden" onClick={() => setSidebarOpen(false)} />}
      <aside className={`fixed lg:static inset-y-0 left-0 z-50 w-64 bg-white/90 backdrop-blur-xl border-r border-gray-200/50 flex flex-col transition-all duration-300 shadow-xl ${sidebarOpen ? 'translate-x-0' : '-translate-x-full lg:translate-x-0'}`}>
        <div className="p-6 border-b border-gray-100">
          <div className="flex items-center gap-3">
            <div className="w-10 h-10 rounded-xl bg-gradient-to-br from-[#3B82F6] to-[#1E3A8A] flex items-center justify-center shadow-lg shadow-blue-500/30">
              <span className="text-white font-bold text-xl">L</span>
            </div>
            <span className="text-xl font-bold bg-gradient-to-r from-[#3B82F6] to-[#1E3A8A] bg-clip-text text-transparent">LoanApp</span>
          </div>
        </div>

        <nav className="flex-1 p-4 space-y-2">
          <div className="text-xs font-semibold text-gray-400 uppercase tracking-wider px-3 mb-3">Dashboard</div>
          {[
            { id: 'pending', label: 'Pending', icon: '⏳' },
            { id: 'all', label: 'All Applications', icon: '📄' },
            { id: 'active', label: 'Active Loans', icon: '💵' },
            { id: 'documents', label: 'Documents', icon: '📁' },
            { id: 'support', label: 'Support Tickets', icon: '💬' },
            { id: 'stats', label: 'Statistics', icon: '📊' }
          ].map(tab => (
            <button
              key={tab.id}
              onClick={() => setActiveTab(tab.id as any)}
              className={`w-full flex items-center gap-3 px-4 py-3 rounded-xl font-semibold text-sm transition-all duration-300 ${
                activeTab === tab.id
                  ? 'bg-gradient-to-r from-[#3B82F6]/10 to-[#1E3A8A]/10 text-[#3B82F6] shadow-md ring-1 ring-[#3B82F6]/30 scale-105'
                  : 'text-gray-600 hover:bg-gradient-to-r hover:from-blue-50 hover:to-blue-100 hover:text-[#3B82F6] hover:shadow-sm hover:scale-102'
              }`}
            >
              <span className="text-lg">{tab.icon}</span>
              {tab.label}
            </button>
          ))}
        </nav>

        <div className="p-4 border-t border-gray-200">
          <button onClick={() => setShowProfile(true)} className="w-full flex items-center gap-3 p-3 rounded-xl hover:bg-gray-50 transition-all">
            <div className="relative">
              <div className="w-10 h-10 rounded-full bg-gradient-to-br from-blue-500 to-purple-600 flex items-center justify-center text-white font-bold overflow-hidden">
                {profilePhoto ? <img src={profilePhoto} alt="Profile" className="w-full h-full object-cover" /> : user?.name?.charAt(0).toUpperCase()}
              </div>
              <div className="absolute -bottom-1 -right-1 w-5 h-5 rounded-full bg-white border-2 border-white flex items-center justify-center">
                <span className="text-[10px] font-bold text-blue-600">{completion.percentage}%</span>
              </div>
            </div>
            <div className="flex-1 text-left">
              <div className="text-sm font-semibold text-gray-900">{user?.name}</div>
              <div className="text-xs text-gray-500">View Profile</div>
            </div>
          </button>
          <Button variant="outline" onClick={logout} className="w-full mt-2">Logout</Button>
        </div>
      </aside>

      <main className="flex-1 overflow-y-auto w-full">
        <header className="bg-white/80 backdrop-blur-xl border-b border-gray-200/50 px-4 lg:px-8 py-6 shadow-sm rounded-b-2xl mx-4 mt-4">
          <div className="flex items-center gap-4">
            <button onClick={() => setSidebarOpen(!sidebarOpen)} className="lg:hidden p-2 rounded-lg hover:bg-gray-100">
              <svg className="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M4 6h16M4 12h16M4 18h16" />
              </svg>
            </button>
            <div>
            <h1 className="text-2xl font-bold text-gray-900">
              {activeTab === 'pending' && 'Pending Applications'}
              {activeTab === 'all' && 'All Applications'}
              {activeTab === 'active' && 'Active Loans'}
              {activeTab === 'documents' && 'Documents'}
              {activeTab === 'support' && 'Support Tickets'}
              {activeTab === 'stats' && 'Statistics'}
            </h1>
            <p className="text-sm text-gray-600 mt-1">Welcome, {user?.name}</p>
          </div>
          </div>
        </header>

        <div className="p-4 lg:p-8 space-y-8">
          {activeTab === 'pending' && <PendingTab />}
          {activeTab === 'all' && <AllApplicationsTab />}
          {activeTab === 'active' && <ActiveLoansTab />}
          {activeTab === 'documents' && <DocumentsTab />}
          {activeTab === 'support' && <SupportTab />}
          {activeTab === 'stats' && <StatsTab />}
        </div>
      </main>

      {showProfile && <CompleteProfile onClose={() => setShowProfile(false)} onUpdate={() => profileApi.getCompletion().then(setCompletion).catch(() => {})} />}
    </div>
  )
}

function PendingTab() {
  const [applications, setApplications] = useState<Application[]>([])
  const [selectedApp, setSelectedApp] = useState<Application | null>(null)
  const [showApprove, setShowApprove] = useState(false)
  const [showReject, setShowReject] = useState(false)

  useEffect(() => {
    loadApplications()

    const connection = new signalR.HubConnectionBuilder()
      .withUrl('https://localhost:7149/notificationHub')
      .withAutomaticReconnect()
      .build()

    connection.start().catch(err => console.error('SignalR error:', err))

    connection.on('NewApplication', () => {
      loadApplications()
    })

    connection.on('ApplicationStatusUpdated', () => {
      loadApplications()
    })

    return () => {
      connection.stop()
    }
  }, [])

  const loadApplications = async () => {
    try {
      const data = await loanApi.getPendingApplications()
      setApplications(data)
    } catch (error) {
      toast.error('Failed to load applications')
    }
  }

  const handleApprove = async (amount: number, rate: number, tenure: number) => {
    if (!selectedApp) return
    try {
      await loanApi.approveApplication(selectedApp.loanApplicationId, amount, rate, tenure)
      toast.success('Application approved')
      setShowApprove(false)
      loadApplications()
    } catch (error) {
      toast.error('Failed to approve')
    }
  }

  const handleReject = async (remarks: string) => {
    if (!selectedApp) return
    try {
      await loanApi.rejectApplication(selectedApp.loanApplicationId, remarks)
      toast.success('Application rejected')
      setShowReject(false)
      loadApplications()
    } catch (error) {
      toast.error('Failed to reject')
    }
  }

  return (
    <div className="space-y-6">
      <h2 className="text-2xl font-bold">Pending Applications ({applications.length})</h2>
      <div className="grid gap-4">
        {applications.map(app => (
          <Card key={app.loanApplicationId}>
            <CardContent className="py-4">
              <div className="flex justify-between items-center">
                <div>
                  <div className="font-semibold text-lg">{app.userName}</div>
                  <div className="text-sm text-gray-600">{app.loanTypeName} - ₹{app.requestedAmount.toLocaleString()}</div>
                  <div className="text-xs text-gray-500 mt-1">{new Date(app.appliedDate).toLocaleDateString()}</div>
                </div>
                <div className="flex gap-2">
                  <Button size="sm" onClick={() => { setSelectedApp(app); setShowApprove(true) }}>Approve</Button>
                  <Button size="sm" variant="destructive" onClick={() => { setSelectedApp(app); setShowReject(true) }}>Reject</Button>
                </div>
              </div>
            </CardContent>
          </Card>
        ))}
      </div>

      {showApprove && selectedApp && <ApproveModal app={selectedApp} onApprove={handleApprove} onClose={() => setShowApprove(false)} />}
      {showReject && selectedApp && <RejectModal app={selectedApp} onReject={handleReject} onClose={() => setShowReject(false)} />}
    </div>
  )
}

function AllApplicationsTab() {
  const [applications, setApplications] = useState<Application[]>([])
  const [filter, setFilter] = useState('All')

  useEffect(() => {
    loanApi.getAllApplications().then(setApplications).catch(() => toast.error('Failed to load'))
  }, [])

  const filtered = filter === 'All' ? applications : applications.filter(a => a.status === filter)

  return (
    <div className="space-y-6">
      <div className="flex justify-between items-center">
        <h2 className="text-2xl font-bold">All Applications</h2>
        <select value={filter} onChange={e => setFilter(e.target.value)} className="px-3 py-2 border rounded-md">
          <option>All</option>
          <option>Pending</option>
          <option>Approved</option>
          <option>Rejected</option>
        </select>
      </div>
      <div className="grid gap-4">
        {filtered.map(app => (
          <Card key={app.loanApplicationId}>
            <CardContent className="py-4">
              <div className="flex justify-between items-center">
                <div>
                  <div className="font-semibold text-lg">{app.userName}</div>
                  <div className="text-sm text-gray-600">{app.loanTypeName} - ₹{app.requestedAmount.toLocaleString()}</div>
                  <div className="text-xs text-gray-500 mt-1">{new Date(app.appliedDate).toLocaleDateString()}</div>
                </div>
                <Badge variant={app.status === 'Approved' ? 'default' : app.status === 'Rejected' ? 'destructive' : 'secondary'}>
                  {app.status}
                </Badge>
              </div>
            </CardContent>
          </Card>
        ))}
      </div>
    </div>
  )
}

function ActiveLoansTab() {
  const [loans, setLoans] = useState<any[]>([])

  useEffect(() => {
    loanApi.getActiveLoans().then(setLoans).catch(() => toast.error('Failed to load'))
  }, [])

  return (
    <div className="space-y-6">
      <h2 className="text-2xl font-bold">Active Loans</h2>
      <div className="grid gap-4">
        {loans.map(loan => (
          <Card key={loan.loanId}>
            <CardContent className="py-4">
              <div className="flex justify-between items-start">
                <div className="flex-1">
                  <div className="font-semibold text-lg">{loan.userName}</div>
                  <div className="text-sm text-gray-600 mt-1">{loan.loanTypeName}</div>
                  <div className="grid grid-cols-3 gap-4 mt-3 text-sm">
                    <div>
                      <span className="text-gray-500">Amount:</span>
                      <div className="font-semibold">₹{loan.sanctionedAmount?.toLocaleString()}</div>
                    </div>
                    <div>
                      <span className="text-gray-500">Rate:</span>
                      <div className="font-semibold">{loan.interestRate}%</div>
                    </div>
                    <div>
                      <span className="text-gray-500">Tenure:</span>
                      <div className="font-semibold">{loan.tenureMonths} months</div>
                    </div>
                  </div>
                </div>
              </div>
            </CardContent>
          </Card>
        ))}
      </div>
    </div>
  )
}

function DocumentsTab() {
  const [documents, setDocuments] = useState<any[]>([])
  const [downloading, setDownloading] = useState<number | null>(null)

  useEffect(() => {
    loadDocuments()
  }, [])

  const loadDocuments = async () => {
    try {
      const data = await documentApi.getPendingDocuments()
      setDocuments(data)
    } catch (error) {
      toast.error('Failed to load documents')
    }
  }

  const handleDownload = async (doc: any) => {
    setDownloading(doc.documentId)
    try {
      await documentApi.downloadDocument(doc.documentId, getDocumentTypeName(doc.documentType))
      toast.success('Document downloaded successfully')
    } catch (error) {
      toast.error('Failed to download document. Please check if the backend endpoint exists.')
    } finally {
      setDownloading(null)
    }
  }

  const handleVerify = async (docId: number, status: string) => {
    try {
      await documentApi.verifyDocument(docId, status)
      toast.success(`Document ${status.toLowerCase()}`)
      setDocuments(documents.filter(d => d.documentId !== docId))
    } catch (error) {
      toast.error('Failed to verify document')
    }
  }

  const getDocumentTypeName = (type: string | number) => {
    const typeMap: { [key: string]: string } = {
      '0': 'Aadhaar Card',
      '1': 'PAN Card',
      '2': 'Income Certificate',
      '3': 'Bank Statement',
      '4': 'Salary Slip',
      '5': 'Property Documents',
      'AadhaarCard': 'Aadhaar Card',
      'PanCard': 'PAN Card',
      'IncomeProof': 'Income Certificate',
      'BankStatement': 'Bank Statement',
      'SalarySlip': 'Salary Slip',
      'PropertyDocuments': 'Property Documents'
    }
    return typeMap[type.toString()] || type.toString()
  }

  return (
    <div className="space-y-6">
      <h2 className="text-2xl font-bold">Pending Documents ({documents.length})</h2>
      <div className="grid gap-4">
        {documents.map(doc => (
          <Card key={doc.documentId}>
            <CardContent className="py-4">
              <div className="flex justify-between items-center">
                <div>
                  <div className="font-semibold text-lg">{getDocumentTypeName(doc.documentType)}</div>
                  <div className="text-sm text-gray-600">Application #{doc.loanApplicationId}</div>
                  <div className="text-xs text-gray-500 mt-1">Uploaded: {new Date(doc.uploadedAt).toLocaleDateString()}</div>
                </div>
                <div className="flex gap-2">
                  <Button 
                    size="sm" 
                    variant="outline" 
                    onClick={() => handleDownload(doc)}
                    disabled={downloading === doc.documentId}
                    className="bg-blue-50 hover:bg-blue-100 text-blue-700 border-blue-200"
                  >
                    {downloading === doc.documentId ? (
                      <>
                        <span className="animate-spin mr-2">⏳</span>
                        Downloading...
                      </>
                    ) : (
                      <>
                        <span className="mr-2">📥</span>
                        Download
                      </>
                    )}
                  </Button>
                  <Button size="sm" onClick={() => handleVerify(doc.documentId, 'Verified')}>Approve</Button>
                  <Button size="sm" variant="destructive" onClick={() => handleVerify(doc.documentId, 'Rejected')}>Reject</Button>
                </div>
              </div>
            </CardContent>
          </Card>
        ))}
      </div>
    </div>
  )
}

function SupportTab() {
  const [tickets, setTickets] = useState<any[]>([])
  const [selectedTicket, setSelectedTicket] = useState<any>(null)
  const [response, setResponse] = useState('')
  const [filter, setFilter] = useState<'all' | 'open' | 'closed'>('all')

  useEffect(() => {
    loadTickets()

    const connection = new signalR.HubConnectionBuilder()
      .withUrl('https://localhost:7149/notificationHub')
      .withAutomaticReconnect()
      .build()

    connection.start().catch(err => console.error('SignalR error:', err))

    connection.on('TicketUpdated', () => {
      loadTickets()
    })

    return () => {
      connection.stop()
    }
  }, [])

  const loadTickets = async () => {
    try {
      const res = await axiosInstance.get('/support/all')
      setTickets(res.data)
    } catch (error) {
      toast.error('Failed to load tickets')
    }
  }

  const handleRespond = async () => {
    if (!selectedTicket || !response.trim()) {
      toast.error('Please enter a response')
      return
    }

    try {
      await axiosInstance.post('/support/respond', { ticketId: selectedTicket.ticketId, response: response.trim() })
      toast.success('Response sent')
      setResponse('')
      setSelectedTicket(null)
      loadTickets()
    } catch (error) {
      toast.error('Failed to send response')
    }
  }

  const handleResolve = async (ticketId: number) => {
    try {
      await axiosInstance.post('/support/resolve', { ticketId })
      toast.success('Ticket resolved')
      loadTickets()
    } catch (error) {
      toast.error('Failed to resolve ticket')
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
        <h2 className="text-2xl font-bold">Support Tickets ({filteredTickets.length})</h2>
        <select 
          value={filter} 
          onChange={e => setFilter(e.target.value as any)} 
          className="px-4 py-2 border border-gray-200 rounded-md focus:outline-none focus:ring-2 focus:ring-[#3B82F6]"
        >
          <option value="all">All Tickets</option>
          <option value="open">Open/In Progress</option>
          <option value="closed">Closed</option>
        </select>
      </div>
      <div className="grid gap-4">
        {filteredTickets.map(ticket => (
          <Card key={ticket.ticketId}>
            <CardContent className="py-4">
              <div className="space-y-3">
                <div className="flex justify-between items-start">
                  <h3 className="font-semibold text-lg">{ticket.subject}</h3>
                  <Badge className={getStatusColor(ticket.status)}>{ticket.status}</Badge>
                </div>
                <p className="text-sm text-gray-600">{ticket.message}</p>
                <div className="text-xs text-gray-500">
                  By: {ticket.userName} | Created: {new Date(ticket.createdAt).toLocaleDateString()}
                </div>
                {ticket.response && (
                  <div className="p-3 bg-blue-50 rounded-lg">
                    <div className="text-xs text-gray-500 mb-1">Response:</div>
                    <div className="text-sm">{ticket.response}</div>
                  </div>
                )}
                {ticket.status !== 'Closed' && (
                  <div className="flex gap-2 pt-2">
                    <Button size="sm" onClick={() => setSelectedTicket(ticket)}>Respond</Button>
                    <Button size="sm" variant="outline" onClick={() => handleResolve(ticket.ticketId)}>Close</Button>
                  </div>
                )}
              </div>
            </CardContent>
          </Card>
        ))}
      </div>

      {selectedTicket && (
        <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50">
          <Card className="w-full max-w-md">
            <CardHeader>
              <CardTitle>Respond to Ticket</CardTitle>
            </CardHeader>
            <CardContent className="space-y-4">
              <div>
                <div className="text-sm font-medium mb-2">Subject: {selectedTicket.subject}</div>
                <div className="text-sm text-gray-600 mb-4">{selectedTicket.message}</div>
              </div>
              <div>
                <label className="block text-sm font-medium mb-2">Your Response</label>
                <textarea
                  value={response}
                  onChange={e => setResponse(e.target.value)}
                  className="w-full px-3 py-2 border rounded-md"
                  rows={5}
                  placeholder="Enter your response..."
                />
              </div>
              <div className="flex gap-2">
                <Button onClick={handleRespond} className="flex-1" disabled={!response.trim()}>Send</Button>
                <Button variant="outline" onClick={() => { setSelectedTicket(null); setResponse('') }} className="flex-1">Cancel</Button>
              </div>
            </CardContent>
          </Card>
        </div>
      )}
    </div>
  )
}

function StatsTab() {
  const [stats, setStats] = useState({ pending: 0, approved: 0, rejected: 0, active: 0 })

  useEffect(() => {
    Promise.all([
      loanApi.getPendingApplications(),
      loanApi.getAllApplications(),
      loanApi.getActiveLoans()
    ]).then(([pending, all, active]) => {
      setStats({
        pending: pending.length,
        approved: all.filter((a: any) => a.status === 'Approved').length,
        rejected: all.filter((a: any) => a.status === 'Rejected').length,
        active: active.length
      })
    })
  }, [])

  return (
    <div className="space-y-6">
      <h2 className="text-2xl font-bold">Statistics</h2>
      <div className="grid grid-cols-1 md:grid-cols-4 gap-6">
        <Card>
          <CardHeader>
            <CardTitle className="text-sm font-medium text-gray-600">Pending</CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-orange-600">{stats.pending}</div>
          </CardContent>
        </Card>
        <Card>
          <CardHeader>
            <CardTitle className="text-sm font-medium text-gray-600">Approved</CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-green-600">{stats.approved}</div>
          </CardContent>
        </Card>
        <Card>
          <CardHeader>
            <CardTitle className="text-sm font-medium text-gray-600">Rejected</CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-red-600">{stats.rejected}</div>
          </CardContent>
        </Card>
        <Card>
          <CardHeader>
            <CardTitle className="text-sm font-medium text-gray-600">Active Loans</CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-blue-600">{stats.active}</div>
          </CardContent>
        </Card>
      </div>
    </div>
  )
}

function ApproveModal({ app, onApprove, onClose }: { app: Application; onApprove: (amount: number, rate: number, tenure: number) => void; onClose: () => void }) {
  const [amount, setAmount] = useState(app.requestedAmount)
  const [rate, setRate] = useState(10)
  const [tenure, setTenure] = useState(app.tenureMonths)

  return (
    <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50">
      <Card className="w-full max-w-md">
        <CardHeader>
          <CardTitle>Approve Application</CardTitle>
        </CardHeader>
        <CardContent className="space-y-4">
          <div>
            <label className="block text-sm font-medium mb-2">Approved Amount (₹)</label>
            <input type="number" value={amount} onChange={e => setAmount(Number(e.target.value))} className="w-full px-3 py-2 border rounded-md" />
          </div>
          <div>
            <label className="block text-sm font-medium mb-2">Interest Rate (%)</label>
            <input type="number" step="0.1" value={rate} onChange={e => setRate(Number(e.target.value))} className="w-full px-3 py-2 border rounded-md" />
          </div>
          <div>
            <label className="block text-sm font-medium mb-2">Tenure (Months)</label>
            <input type="number" value={tenure} onChange={e => setTenure(Number(e.target.value))} className="w-full px-3 py-2 border rounded-md" />
          </div>
          <div className="flex gap-2">
            <Button onClick={() => onApprove(amount, rate, tenure)} className="flex-1">Approve</Button>
            <Button variant="outline" onClick={onClose} className="flex-1">Cancel</Button>
          </div>
        </CardContent>
      </Card>
    </div>
  )
}

function RejectModal({ app, onReject, onClose }: { app: Application; onReject: (remarks: string) => void; onClose: () => void }) {
  const [remarks, setRemarks] = useState('')

  return (
    <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50">
      <Card className="w-full max-w-md">
        <CardHeader>
          <CardTitle>Reject Application</CardTitle>
        </CardHeader>
        <CardContent className="space-y-4">
          <div>
            <label className="block text-sm font-medium mb-2">Rejection Reason</label>
            <textarea value={remarks} onChange={e => setRemarks(e.target.value)} className="w-full px-3 py-2 border rounded-md" rows={4} placeholder="Enter reason..." />
          </div>
          <div className="flex gap-2">
            <Button onClick={() => onReject(remarks)} className="flex-1" disabled={!remarks}>Reject</Button>
            <Button variant="outline" onClick={onClose} className="flex-1">Cancel</Button>
          </div>
        </CardContent>
      </Card>
    </div>
  )
}


