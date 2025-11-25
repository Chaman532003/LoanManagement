import { useState } from 'react'
import { useDispatch } from 'react-redux'
import { addLoan } from '../store/redux/slices/loanSlice'
import { Card, CardContent, CardHeader, CardTitle } from './ui/card'
import { Button } from './ui/button'
import { Input } from './ui/input'
import { Label } from './ui/label'
import { toast } from 'react-toastify'

export function LoanForm() {
  const dispatch = useDispatch()
  const [formData, setFormData] = useState({
    applicantName: '',
    amount: '',
    email: '',
    phone: ''
  })

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault()
    
    if (!formData.applicantName || !formData.amount || !formData.email) {
      toast.error('Please fill in all required fields')
      return
    }

    const newLoan = {
      id: Date.now().toString(),
      applicantName: formData.applicantName,
      amount: parseFloat(formData.amount),
      status: 'pending' as const,
      createdAt: new Date().toISOString()
    }

    dispatch(addLoan(newLoan))
    toast.success('Loan application submitted successfully!')
    
    setFormData({
      applicantName: '',
      amount: '',
      email: '',
      phone: ''
    })
  }

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setFormData(prev => ({
      ...prev,
      [e.target.name]: e.target.value
    }))
  }

  return (
    <Card>
      <CardHeader>
        <CardTitle>Apply for Loan</CardTitle>
      </CardHeader>
      <CardContent>
        <form onSubmit={handleSubmit} className="space-y-4">
          <div>
            <Label htmlFor="applicantName">Full Name *</Label>
            <Input
              id="applicantName"
              name="applicantName"
              value={formData.applicantName}
              onChange={handleChange}
              required
            />
          </div>
          
          <div>
            <Label htmlFor="email">Email *</Label>
            <Input
              id="email"
              name="email"
              type="email"
              value={formData.email}
              onChange={handleChange}
              required
            />
          </div>
          
          <div>
            <Label htmlFor="phone">Phone Number</Label>
            <Input
              id="phone"
              name="phone"
              type="tel"
              value={formData.phone}
              onChange={handleChange}
            />
          </div>
          
          <div>
            <Label htmlFor="amount">Loan Amount *</Label>
            <Input
              id="amount"
              name="amount"
              type="number"
              min="1000"
              step="100"
              value={formData.amount}
              onChange={handleChange}
              required
            />
          </div>
          
          <Button type="submit" className="w-full">
            Submit Application
          </Button>
        </form>
      </CardContent>
    </Card>
  )
}
