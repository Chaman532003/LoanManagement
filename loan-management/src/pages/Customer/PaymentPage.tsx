import { useState, useEffect } from 'react'
import { Card, CardContent, CardHeader, CardTitle } from '../../components/ui/card'
import { Button } from '../../components/ui/button'
import { toast } from 'sonner'
import { axiosInstance } from '../../config/axios'

interface PaymentPageProps {
  paymentDetails: {
    loanId: number
    emiScheduleId: number
    amount: number
    dueDate: string
  }
  onBack: () => void
}

export function PaymentPage({ paymentDetails, onBack }: PaymentPageProps) {
  const { loanId, emiScheduleId, amount, dueDate } = paymentDetails || {}
  
  const [bankAccount, setBankAccount] = useState<any>(null)
  const [loading, setLoading] = useState(true)
  const [processing, setProcessing] = useState(false)

  useEffect(() => {
    if (!loanId || !emiScheduleId || !amount) {
      toast.error('Invalid payment details')
      onBack()
      return
    }

    axiosInstance.get('/user/bank-account')
      .then(res => {
        setBankAccount(res.data)
        setLoading(false)
      })
      .catch(() => {
        toast.error('Failed to load bank account')
        setLoading(false)
      })
  }, [loanId, emiScheduleId, amount, onBack])

  const handlePayment = async () => {
    setProcessing(true)
    
    // Simulate payment processing delay
    await new Promise(resolve => setTimeout(resolve, 5000))

    try {
      const payload = {
        loanId,
        emiScheduleId,
        amount,
        paymentMode: 'NetBanking'
      }
      
      await axiosInstance.post('/payment/pay-emi', payload)
      toast.success('Payment successful! Transaction completed.')
      setTimeout(() => onBack(), 2000)
    } catch (error) {
      toast.error('Payment failed')
      setProcessing(false)
    }
  }

  if (loading) {
    return (
      <div className="flex items-center justify-center py-12">
        <div className="text-center">Loading...</div>
      </div>
    )
  }

  if (!bankAccount) {
    return (
      <div className="flex items-center justify-center py-12">
        <Card className="w-full max-w-md dark:bg-[#1a1a2e] dark:border-[#2a2a4e]">
          <CardContent className="py-12 text-center">
            <p className="text-gray-600 dark:text-gray-300 mb-4">No bank account found</p>
            <Button onClick={onBack}>Go Back</Button>
          </CardContent>
        </Card>
      </div>
    )
  }

  return (
    <div className="flex items-center justify-center p-4">
      <Card className="w-full max-w-md dark:bg-[#1a1a2e] dark:border-[#2a2a4e]">
        <CardHeader>
          <CardTitle className="text-2xl text-center dark:text-white">EMI Payment</CardTitle>
        </CardHeader>
        <CardContent className="space-y-6">
          {/* Payment Details */}
          <div className="bg-purple-50 dark:bg-purple-900/30 rounded-xl p-4 space-y-2">
            <h3 className="font-semibold text-purple-900 dark:text-purple-300">Payment Details</h3>
            <div className="flex justify-between text-sm">
              <span className="text-gray-600 dark:text-gray-400">Amount:</span>
              <span className="font-semibold dark:text-white">₹{amount?.toLocaleString()}</span>
            </div>
            <div className="flex justify-between text-sm">
              <span className="text-gray-600 dark:text-gray-400">Due Date:</span>
              <span className="font-semibold dark:text-white">{new Date(dueDate).toLocaleDateString()}</span>
            </div>
          </div>

          {/* Bank Account Details */}
          <div className="bg-blue-50 dark:bg-blue-900/30 rounded-xl p-4 space-y-2">
            <h3 className="font-semibold text-blue-900 dark:text-blue-300">Bank Account</h3>
            <div className="space-y-1 text-sm">
              <div className="flex justify-between">
                <span className="text-gray-600 dark:text-gray-400">Account Holder:</span>
                <span className="font-semibold dark:text-white">{bankAccount.accountHolderName}</span>
              </div>
              <div className="flex justify-between">
                <span className="text-gray-600 dark:text-gray-400">Bank:</span>
                <span className="font-semibold dark:text-white">{bankAccount.bankName}</span>
              </div>
              <div className="flex justify-between">
                <span className="text-gray-600 dark:text-gray-400">Account Number:</span>
                <span className="font-semibold dark:text-white">****{bankAccount.accountNumber?.slice(-4)}</span>
              </div>
              <div className="flex justify-between">
                <span className="text-gray-600 dark:text-gray-400">IFSC Code:</span>
                <span className="font-semibold dark:text-white">{bankAccount.ifscCode}</span>
              </div>
              <div className="flex justify-between">
                <span className="text-gray-600 dark:text-gray-400">Account Type:</span>
                <span className="font-semibold dark:text-white">{bankAccount.accountType}</span>
              </div>
            </div>
          </div>

          {/* Processing Message */}
          {processing && (
            <div className="bg-yellow-50 dark:bg-yellow-900/30 border border-yellow-200 dark:border-yellow-800 rounded-xl p-4 text-center">
              <div className="animate-spin rounded-full h-8 w-8 border-b-2 border-yellow-600 dark:border-yellow-400 mx-auto mb-2"></div>
              <p className="text-sm text-yellow-800 dark:text-yellow-300 font-semibold">Processing payment...</p>
              <p className="text-xs text-yellow-600 dark:text-yellow-400 mt-1">Please wait, do not close this window</p>
            </div>
          )}

          {/* Action Buttons */}
          <div className="flex gap-3">
            <Button
              variant="outline"
              onClick={onBack}
              disabled={processing}
              className="flex-1"
            >
              Cancel
            </Button>
            <Button
              onClick={handlePayment}
              disabled={processing}
              className="flex-1 bg-gradient-to-r from-[#7F00FF] to-[#E100FF]"
            >
              {processing ? 'Processing...' : 'Pay Now'}
            </Button>
          </div>

          <p className="text-xs text-gray-400 dark:text-gray-500 text-center">
            🔒 Secure payment gateway. Your transaction is encrypted and safe.
          </p>
        </CardContent>
      </Card>
    </div>
  )
}
