import { useState, useEffect } from 'react'
import { Card, CardContent, CardHeader, CardTitle } from '../../components/ui/card'
import { Button } from '../../components/ui/button'
import { Badge } from '../../components/ui/badge'
import { adminApi } from '../../api/adminApi'
import { useAdminStore } from '../../store/zustand/adminStore'
import { toast } from 'react-toastify'

interface LoanType {
  loanTypeId: number
  name: string
  description: string
  interestRate: number
  minTenure: number
  maxTenure: number
  minAmount: number
  maxAmount: number
  processingFee: number
  isActive: boolean
}

export function LoanTypesTab() {
  const { loanTypes, loadAdminData } = useAdminStore()
  const [showModal, setShowModal] = useState(false)
  const [editingLoanType, setEditingLoanType] = useState<LoanType | null>(null)
  const [deleteConfirm, setDeleteConfirm] = useState<{ show: boolean; loanTypeId: number; name: string }>({ show: false, loanTypeId: 0, name: '' })

  const handleEdit = (loanType: LoanType) => {
    setEditingLoanType(loanType)
    setShowModal(true)
  }

  const handleDelete = async () => {
    try {
      await adminApi.deleteLoanType(deleteConfirm.loanTypeId)
      toast.success('Loan type deleted')
      setDeleteConfirm({ show: false, loanTypeId: 0, name: '' })
      loadAdminData()
    } catch (error) {
      toast.error('Failed to delete loan type')
    }
  }

  return (
    <div className="space-y-6">
      <div className="flex justify-between items-center">
        <h2 className="text-2xl font-bold">Loan Types</h2>
        <Button onClick={() => { setEditingLoanType(null); setShowModal(true) }}>Add Loan Type</Button>
      </div>

      <div className="grid gap-4">
        {loanTypes.map(lt => (
          <Card key={lt.loanTypeId}>
            <CardContent className="py-4">
              <div className="flex justify-between items-start">
                <div className="flex-1">
                  <div className="flex items-center gap-3 mb-2">
                    <h3 className="font-semibold text-lg">{lt.name}</h3>
                    <Badge variant={lt.isActive ? 'default' : 'secondary'}>{lt.isActive ? 'Active' : 'Inactive'}</Badge>
                  </div>
                  <p className="text-sm text-gray-600 mb-3">{lt.description}</p>
                  <div className="grid grid-cols-2 md:grid-cols-4 gap-4 text-sm">
                    <div>
                      <span className="text-gray-500">Interest Rate:</span>
                      <div className="font-semibold">{lt.interestRate}%</div>
                    </div>
                    <div>
                      <span className="text-gray-500">Tenure:</span>
                      <div className="font-semibold">{lt.minTenure}-{lt.maxTenure} months</div>
                    </div>
                    <div>
                      <span className="text-gray-500">Amount:</span>
                      <div className="font-semibold">₹{lt.minAmount.toLocaleString()}-₹{lt.maxAmount.toLocaleString()}</div>
                    </div>
                    <div>
                      <span className="text-gray-500">Processing Fee:</span>
                      <div className="font-semibold">{lt.processingFee}%</div>
                    </div>
                  </div>
                </div>
                <div className="flex gap-2 ml-4">
                  <Button size="sm" variant="outline" onClick={() => handleEdit(lt)}>Edit</Button>
                  <Button size="sm" variant="destructive" onClick={() => setDeleteConfirm({ show: true, loanTypeId: lt.loanTypeId, name: lt.name })}>Delete</Button>
                </div>
              </div>
            </CardContent>
          </Card>
        ))}
      </div>

      {showModal && <LoanTypeModal loanType={editingLoanType} onClose={() => setShowModal(false)} onSuccess={() => { loadAdminData(); setShowModal(false) }} />}
      {deleteConfirm.show && (
        <div className="fixed inset-0 bg-black/60 backdrop-blur-sm flex items-center justify-center z-50 p-4 animate-fadeIn">
          <div className="bg-white rounded-2xl shadow-2xl max-w-md w-full p-6 animate-slideUp">
            <div className="flex items-center gap-4 mb-4">
              <div className="w-12 h-12 rounded-full bg-red-100 flex items-center justify-center">
                <span className="text-2xl">⚠️</span>
              </div>
              <div>
                <h3 className="text-lg font-bold text-gray-900">Delete Loan Type</h3>
                <p className="text-sm text-gray-500">This action cannot be undone</p>
              </div>
            </div>
            <p className="text-gray-700 mb-6">
              Are you sure you want to delete <span className="font-semibold">{deleteConfirm.name}</span>? This will permanently remove the loan type from the system.
            </p>
            <div className="flex gap-3">
              <Button variant="outline" onClick={() => setDeleteConfirm({ show: false, loanTypeId: 0, name: '' })} className="flex-1">
                Cancel
              </Button>
              <Button variant="destructive" onClick={handleDelete} className="flex-1">
                Delete
              </Button>
            </div>
          </div>
        </div>
      )}
    </div>
  )
}

function LoanTypeModal({ loanType, onClose, onSuccess }: { loanType: LoanType | null; onClose: () => void; onSuccess: () => void }) {
  const [formData, setFormData] = useState({
    name: loanType?.name || '',
    description: loanType?.description || '',
    interestRate: loanType?.interestRate || 10,
    minTenure: loanType?.minTenure || 6,
    maxTenure: loanType?.maxTenure || 60,
    minAmount: loanType?.minAmount || 10000,
    maxAmount: loanType?.maxAmount || 500000,
    processingFee: loanType?.processingFee || 1,
    isActive: loanType?.isActive ?? true
  })

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault()
    try {
      if (loanType) {
        await adminApi.updateLoanType(loanType.loanTypeId, formData)
        toast.success('Loan type updated')
      } else {
        await adminApi.createLoanType(formData)
        toast.success('Loan type created')
      }
      onSuccess()
    } catch (error) {
      toast.error('Failed to save loan type')
    }
  }

  return (
    <div className="fixed inset-0 bg-black/60 flex items-center justify-center z-50 p-4">
      <Card className="w-full max-w-2xl max-h-[90vh] overflow-y-auto">
        <CardHeader>
          <CardTitle>{loanType ? 'Edit' : 'Add'} Loan Type</CardTitle>
        </CardHeader>
        <CardContent>
          <form onSubmit={handleSubmit} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <div className="col-span-2">
                <label className="block text-sm font-medium mb-2">Name</label>
                <input type="text" required className="w-full px-3 py-2 border rounded-md" value={formData.name} onChange={e => setFormData({...formData, name: e.target.value})} />
              </div>
              <div className="col-span-2">
                <label className="block text-sm font-medium mb-2">Description</label>
                <textarea required className="w-full px-3 py-2 border rounded-md" rows={3} value={formData.description} onChange={e => setFormData({...formData, description: e.target.value})} />
              </div>
              <div>
                <label className="block text-sm font-medium mb-2">Interest Rate (%)</label>
                <input type="number" step="0.1" required className="w-full px-3 py-2 border rounded-md" value={formData.interestRate} onChange={e => setFormData({...formData, interestRate: Number(e.target.value)})} />
              </div>
              <div>
                <label className="block text-sm font-medium mb-2">Processing Fee (%)</label>
                <input type="number" step="0.1" required className="w-full px-3 py-2 border rounded-md" value={formData.processingFee} onChange={e => setFormData({...formData, processingFee: Number(e.target.value)})} />
              </div>
              <div>
                <label className="block text-sm font-medium mb-2">Min Tenure (months)</label>
                <input type="number" required className="w-full px-3 py-2 border rounded-md" value={formData.minTenure} onChange={e => setFormData({...formData, minTenure: Number(e.target.value)})} />
              </div>
              <div>
                <label className="block text-sm font-medium mb-2">Max Tenure (months)</label>
                <input type="number" required className="w-full px-3 py-2 border rounded-md" value={formData.maxTenure} onChange={e => setFormData({...formData, maxTenure: Number(e.target.value)})} />
              </div>
              <div>
                <label className="block text-sm font-medium mb-2">Min Amount (₹)</label>
                <input type="number" required className="w-full px-3 py-2 border rounded-md" value={formData.minAmount} onChange={e => setFormData({...formData, minAmount: Number(e.target.value)})} />
              </div>
              <div>
                <label className="block text-sm font-medium mb-2">Max Amount (₹)</label>
                <input type="number" required className="w-full px-3 py-2 border rounded-md" value={formData.maxAmount} onChange={e => setFormData({...formData, maxAmount: Number(e.target.value)})} />
              </div>
              <div className="col-span-2">
                <label className="flex items-center gap-2">
                  <input type="checkbox" checked={formData.isActive} onChange={e => setFormData({...formData, isActive: e.target.checked})} />
                  <span className="text-sm font-medium">Active</span>
                </label>
              </div>
            </div>
            <div className="flex gap-2">
              <Button type="submit" className="flex-1">Save</Button>
              <Button type="button" variant="outline" onClick={onClose} className="flex-1">Cancel</Button>
            </div>
          </form>
        </CardContent>
      </Card>
    </div>
  )
}
