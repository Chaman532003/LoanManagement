import { useState, useEffect } from 'react'
import { Card, CardContent, CardHeader, CardTitle } from '../../components/ui/card'
import { Button } from '../../components/ui/button'
import { Badge } from '../../components/ui/badge'
import { adminApi } from '../../api/adminApi'
import { useAdminStore } from '../../store/zustand/adminStore'
import { toast } from 'react-toastify'

interface User {
  userId: number
  firstName: string
  lastName: string
  email: string
  phoneNumber: string
  roleName: string
  isActive: boolean
  createdAt: string
}

export function UsersTab() {
  const { users, refreshUsers } = useAdminStore()
  const [showAddOfficer, setShowAddOfficer] = useState(false)
  const [searchQuery, setSearchQuery] = useState('')
  const [lastUpdated, setLastUpdated] = useState(new Date())

  useEffect(() => {
    setLastUpdated(new Date())
  }, [users])

  const filteredUsers = users.filter(user => 
    user.firstName.toLowerCase().includes(searchQuery.toLowerCase()) ||
    user.lastName.toLowerCase().includes(searchQuery.toLowerCase()) ||
    user.email.toLowerCase().includes(searchQuery.toLowerCase())
  )

  const totalUsers = users.length
  const activeOfficers = users.filter(u => u.roleName === 'LoanOfficer' && u.isActive).length
  const activeUsers = users.filter(u => u.isActive).length

  return (
    <div className="space-y-6">
      <div className="flex justify-between items-start mb-6">
        <div>
          <div className="flex items-center gap-3 mb-2">
            <span className="text-2xl">👋</span>
            <h2 className="text-2xl font-semibold text-gray-900 tracking-tight">User Management</h2>
          </div>
          <p className="text-sm text-gray-600">{new Date().toLocaleDateString('en-US', { weekday: 'long', year: 'numeric', month: 'long', day: 'numeric' })}</p>
          <p className="text-xs text-gray-500 mt-1">📅 Last updated at {lastUpdated.toLocaleTimeString('en-US', { hour: '2-digit', minute: '2-digit' })}</p>
        </div>
        <div className="flex items-center gap-3">
          <div className="relative">
            <span className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400">🔍</span>
            <input
              type="text"
              placeholder="Search users..."
              value={searchQuery}
              onChange={(e) => setSearchQuery(e.target.value)}
              className="pl-10 pr-4 py-2.5 border border-[#E5E7EB] rounded-xl text-sm text-[#1E1E2F] focus:border-[#6C63FF] focus:ring-2 focus:ring-purple-100 outline-none transition-all"
            />
          </div>
          <button onClick={() => setShowAddOfficer(true)} className="px-6 py-3 bg-gradient-to-r from-[#7F00FF] to-[#E100FF] text-white rounded-xl font-semibold hover:shadow-lg transition-all">
            + Add Loan Officer
          </button>
        </div>
      </div>

      {/* Summary Badges */}
      <div className="grid grid-cols-4 gap-4 mb-6">
        <div className="bg-gradient-to-br from-blue-50 to-blue-100 rounded-2xl p-4 border border-[#E5E7EB]">
          <div className="text-sm font-semibold text-[#6C63FF] mb-1">Total Users</div>
          <div className="text-2xl font-bold text-[#1E1E2F]">{totalUsers}</div>
        </div>
        <div className="bg-gradient-to-br from-purple-50 to-purple-100 rounded-2xl p-4 border border-[#E5E7EB]">
          <div className="text-sm font-semibold text-[#7F00FF] mb-1">Loan Officers</div>
          <div className="text-2xl font-bold text-[#1E1E2F]">{users.filter(u => u.roleName === 'LoanOfficer').length}</div>
        </div>
        <div className="bg-gradient-to-br from-orange-50 to-orange-100 rounded-2xl p-4 border border-[#E5E7EB]">
          <div className="text-sm font-semibold text-[#F97316] mb-1">Customers</div>
          <div className="text-2xl font-bold text-[#1E1E2F]">{users.filter(u => u.roleName === 'Customer').length}</div>
        </div>
        <div className="bg-gradient-to-br from-green-50 to-green-100 rounded-2xl p-4 border border-[#E5E7EB]">
          <div className="text-sm font-semibold text-[#4ADE80] mb-1">Active Users</div>
          <div className="text-2xl font-bold text-[#1E1E2F]">{activeUsers}</div>
        </div>
      </div>



      <div className="border-b border-gray-100 mb-6"></div>

      <div className="space-y-4">
        {filteredUsers.map(user => (
          <Card key={user.userId} className="shadow-sm hover:shadow-lg hover:scale-[1.01] transition-all rounded-2xl border border-[#E5E7EB]">
            <CardContent className="py-4 px-6">
              <div className="flex justify-between items-center">
                <div className="flex items-center gap-4">
                  <div className="w-12 h-12 rounded-full bg-gradient-to-br from-[#6C63FF] to-[#7F00FF] flex items-center justify-center text-white font-semibold text-lg">
                    {user.firstName.charAt(0)}{user.lastName.charAt(0)}
                  </div>
                  <div>
                    <div className="font-semibold text-lg text-[#1E1E2F] tracking-tight">{user.firstName} {user.lastName}</div>
                    <div className="text-sm text-gray-600">{user.email}</div>
                    <div className="text-sm text-gray-600">{user.phoneNumber}</div>
                  </div>
                </div>
                <div className="flex items-center gap-3">
                  <span className={`px-4 py-1.5 rounded-full text-sm font-semibold tracking-tight ${
                    user.roleName === 'Admin' ? 'bg-purple-50 text-[#7F00FF]' :
                    user.roleName === 'LoanOfficer' ? 'bg-blue-50 text-[#6C63FF]' :
                    'bg-gray-50 text-gray-700'
                  }`}>
                    {user.roleName}
                  </span>
                  <span className={`px-4 py-1.5 rounded-full text-sm font-semibold tracking-tight ${
                    user.isActive ? 'bg-green-50 text-[#4ADE80]' : 'bg-red-50 text-red-700'
                  }`}>
                    {user.isActive ? 'Active' : 'Inactive'}
                  </span>
                </div>
              </div>
            </CardContent>
          </Card>
        ))}
      </div>

      {showAddOfficer && <AddOfficerModal onClose={() => setShowAddOfficer(false)} onSuccess={() => { refreshUsers(); setShowAddOfficer(false) }} />}
    </div>
  )
}

function AddOfficerModal({ onClose, onSuccess }: { onClose: () => void; onSuccess: () => void }) {
  const [formData, setFormData] = useState({
    firstName: '',
    lastName: '',
    email: '',
    phoneNumber: '',
    password: ''
  })

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault()
    try {
      await adminApi.createLoanOfficer(formData)
      toast.success('Loan officer created successfully')
      onSuccess()
    } catch (error) {
      toast.error('Failed to create loan officer')
    }
  }

  return (
    <div className="fixed inset-0 bg-black/60 flex items-center justify-center z-50">
      <Card className="w-full max-w-md">
        <CardHeader>
          <CardTitle>Add Loan Officer</CardTitle>
        </CardHeader>
        <CardContent>
          <form onSubmit={handleSubmit} className="space-y-4">
            <div>
              <label className="block text-sm font-medium mb-2">First Name</label>
              <input type="text" required className="w-full px-3 py-2 border rounded-md" value={formData.firstName} onChange={e => setFormData({...formData, firstName: e.target.value})} />
            </div>
            <div>
              <label className="block text-sm font-medium mb-2">Last Name</label>
              <input type="text" required className="w-full px-3 py-2 border rounded-md" value={formData.lastName} onChange={e => setFormData({...formData, lastName: e.target.value})} />
            </div>
            <div>
              <label className="block text-sm font-medium mb-2">Email</label>
              <input type="email" required className="w-full px-3 py-2 border rounded-md" value={formData.email} onChange={e => setFormData({...formData, email: e.target.value})} />
            </div>
            <div>
              <label className="block text-sm font-medium mb-2">Phone Number</label>
              <input type="tel" required className="w-full px-3 py-2 border rounded-md" value={formData.phoneNumber} onChange={e => setFormData({...formData, phoneNumber: e.target.value})} />
            </div>
            <div>
              <label className="block text-sm font-medium mb-2">Password</label>
              <input type="password" required className="w-full px-3 py-2 border rounded-md" value={formData.password} onChange={e => setFormData({...formData, password: e.target.value})} />
            </div>
            <div className="flex gap-2">
              <button type="submit" className="flex-1 px-6 py-3 bg-gradient-to-r from-[#7F00FF] to-[#E100FF] text-white rounded-xl font-semibold hover:shadow-lg transition-all">
                Create
              </button>
              <Button type="button" variant="outline" onClick={onClose} className="flex-1">Cancel</Button>
            </div>
          </form>
        </CardContent>
      </Card>
    </div>
  )
}
