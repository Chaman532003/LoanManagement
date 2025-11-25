import { useState, useEffect } from 'react'
import { PieChart, Pie, Cell, LineChart, Line, XAxis, YAxis, Tooltip, ResponsiveContainer } from 'recharts'
import { loanTypeApi } from '../../api/loanTypeApi'
import { profileApi } from '../../api/profileApi'
import { useTranslation } from 'react-i18next'

interface LoanType {
  loanTypeId: number
  name: string
  interestRate: number
  minTenure: number
  maxTenure: number
  minAmount: number
  maxAmount: number
}

export function LoanExplorer({ onApply }: { onApply: (loanTypeId: number) => void }) {
  const { t } = useTranslation()
  const [loanTypes, setLoanTypes] = useState<LoanType[]>([])
  const [selectedLoan, setSelectedLoan] = useState<LoanType | null>(null)
  const [showCalculator, setShowCalculator] = useState(false)
  useEffect(() => {
    loadData()
  }, [])

  const loadData = async () => {
    try {
      const types = await loanTypeApi.getAll()
      setLoanTypes(types)
    } catch (error) {
      console.error('Failed to load data:', error)
    }
  }

  return (
    <div className="space-y-6">

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
        {loanTypes.map(loan => (
          <div key={loan.loanTypeId} className="bg-white dark:bg-[#1a1a2e] rounded-2xl shadow-md hover:shadow-xl transition-all p-6 border border-gray-100 dark:border-[#2a2a4e]">
            <h3 className="text-xl font-bold text-slate-800 dark:text-white mb-4">{loan.name}</h3>
            <div className="space-y-2 mb-6">
              <div className="flex justify-between text-sm">
                <span className="text-slate-600 dark:text-gray-400">{t('interestRate')}</span>
                <span className="font-semibold text-blue-600 dark:text-blue-400">{loan.interestRate}% p.a.</span>
              </div>
              <div className="flex justify-between text-sm">
                <span className="text-slate-600 dark:text-gray-400">{t('tenure')}</span>
                <span className="font-semibold dark:text-white">{loan.minTenure}-{loan.maxTenure} {t('months')}</span>
              </div>
              <div className="flex justify-between text-sm">
                <span className="text-slate-600 dark:text-gray-400">{t('amount')}</span>
                <span className="font-semibold dark:text-white">₹{loan.minAmount.toLocaleString()} - ₹{loan.maxAmount.toLocaleString()}</span>
              </div>
            </div>
            <button onClick={() => { setSelectedLoan(loan); setShowCalculator(true) }} className="w-full py-3 bg-gradient-to-r from-blue-600 to-purple-600 text-white rounded-xl font-semibold hover:shadow-lg transition-all">
              {t('calculateEMI')}
            </button>
          </div>
        ))}
      </div>

      {showCalculator && selectedLoan && (
        <EMICalculator loan={selectedLoan} onClose={() => setShowCalculator(false)} onApply={onApply} />
      )}
    </div>
  )
}

function EMICalculator({ loan, onClose, onApply }: { loan: LoanType; onClose: () => void; onApply: (loanTypeId: number) => void }) {
  const { t } = useTranslation()
  const [amount, setAmount] = useState(loan.minAmount)
  const [tenure, setTenure] = useState(loan.minTenure)

  const monthlyRate = loan.interestRate / 12 / 100
  const emi = (amount * monthlyRate * Math.pow(1 + monthlyRate, tenure)) / (Math.pow(1 + monthlyRate, tenure) - 1)
  const totalPayment = emi * tenure
  const totalInterest = totalPayment - amount

  const pieData = [
    { name: t('principal'), value: amount, color: '#3b82f6' },
    { name: t('interest'), value: totalInterest, color: '#a855f7' }
  ]

  const lineData = Array.from({ length: tenure }, (_, i) => {
    const month = i + 1
    const interestPaid = amount * monthlyRate * month
    const principalPaid = emi * month - interestPaid
    return { month, principal: principalPaid, interest: interestPaid }
  })

  return (
    <div className="fixed inset-0 bg-black/60 backdrop-blur-sm flex items-center justify-center z-50 p-4 overflow-y-auto">
      <div className="w-full max-w-4xl my-8 bg-gray-50 dark:bg-[#16213e] rounded-3xl shadow-2xl">
        <div className="bg-white dark:bg-[#1a1a2e] rounded-t-3xl p-6 border-b border-gray-100 dark:border-[#2a2a4e]">
          <div className="flex justify-between items-center">
            <div>
              <h2 className="text-2xl font-bold text-slate-800 dark:text-white">{loan.name} {t('emiCalculator')}</h2>
              <p className="text-sm text-slate-500 dark:text-gray-400 mt-1">{t('interestRate')}: {loan.interestRate}% p.a.</p>
            </div>
            <button onClick={onClose} className="text-slate-400 dark:text-gray-400 hover:text-slate-600 dark:hover:text-white text-2xl w-10 h-10 flex items-center justify-center rounded-full hover:bg-gray-100 dark:hover:bg-[#2a2a4e]">×</button>
          </div>
        </div>

        <div className="p-6 space-y-6 max-h-[calc(95vh-100px)] overflow-y-auto">
          {/* Sliders */}
          <div className="bg-white dark:bg-[#1a1a2e] rounded-2xl shadow-md p-6 border-0 dark:border dark:border-[#2a2a4e]">
            <div className="space-y-6">
              <div>
                <div className="flex justify-between mb-2">
                  <label className="text-sm font-medium text-slate-700 dark:text-gray-300">{t('loanAmount')}</label>
                  <span className="text-lg font-bold text-blue-600 dark:text-blue-400">₹{amount.toLocaleString()}</span>
                </div>
                <input type="range" min={loan.minAmount} max={loan.maxAmount} step={10000} value={amount} onChange={e => setAmount(Number(e.target.value))} className="w-full h-2 bg-gray-200 dark:bg-[#2a2a4e] rounded-lg appearance-none cursor-pointer accent-blue-600" />
              </div>

              <div>
                <div className="flex justify-between mb-2">
                  <label className="text-sm font-medium text-slate-700 dark:text-gray-300">{t('tenure')} ({t('months')})</label>
                  <span className="text-lg font-bold text-purple-600 dark:text-purple-400">{tenure}</span>
                </div>
                <input type="range" min={loan.minTenure} max={loan.maxTenure} value={tenure} onChange={e => setTenure(Number(e.target.value))} className="w-full h-2 bg-gray-200 rounded-lg appearance-none cursor-pointer accent-purple-600" />
              </div>
            </div>
          </div>

          {/* Results */}
          <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
            <div className="bg-gradient-to-br from-blue-500 to-blue-600 rounded-2xl p-6 text-white">
              <p className="text-sm opacity-90">{t('monthlyEMI')}</p>
              <p className="text-3xl font-bold mt-2">₹{Math.round(emi).toLocaleString()}</p>
            </div>
            <div className="bg-gradient-to-br from-purple-500 to-purple-600 rounded-2xl p-6 text-white">
              <p className="text-sm opacity-90">{t('totalInterest')}</p>
              <p className="text-3xl font-bold mt-2">₹{Math.round(totalInterest).toLocaleString()}</p>
            </div>
            <div className="bg-gradient-to-br from-pink-500 to-pink-600 rounded-2xl p-6 text-white">
              <p className="text-sm opacity-90">{t('totalPayment')}</p>
              <p className="text-3xl font-bold mt-2">₹{Math.round(totalPayment).toLocaleString()}</p>
            </div>
          </div>

          {/* Charts */}
          <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
            <div className="bg-white dark:bg-[#1a1a2e] rounded-2xl shadow-md p-6 border-0 dark:border dark:border-[#2a2a4e]">
              <h3 className="text-lg font-semibold text-slate-700 dark:text-white mb-4">{t('paymentBreakdown')}</h3>
              <ResponsiveContainer width="100%" height={250}>
                <PieChart>
                  <Pie data={pieData} dataKey="value" cx="50%" cy="50%" outerRadius={80} label>
                    {pieData.map((entry, index) => (
                      <Cell key={index} fill={entry.color} />
                    ))}
                  </Pie>
                  <Tooltip formatter={(value: number) => `₹${value.toLocaleString()}`} />
                </PieChart>
              </ResponsiveContainer>
            </div>

            <div className="bg-white dark:bg-[#1a1a2e] rounded-2xl shadow-md p-6 border-0 dark:border dark:border-[#2a2a4e]">
              <h3 className="text-lg font-semibold text-slate-700 dark:text-white mb-4">{t('paymentOverTime')}</h3>
              <ResponsiveContainer width="100%" height={250}>
                <LineChart data={lineData}>
                  <XAxis dataKey="month" />
                  <YAxis />
                  <Tooltip formatter={(value: number) => `₹${Math.round(value).toLocaleString()}`} />
                  <Line type="monotone" dataKey="principal" stroke="#3b82f6" strokeWidth={2} />
                  <Line type="monotone" dataKey="interest" stroke="#a855f7" strokeWidth={2} />
                </LineChart>
              </ResponsiveContainer>
            </div>
          </div>

          {/* Apply Button */}
          <button 
            onClick={() => { onApply(loan.loanTypeId); onClose(); }}
            className="w-full py-4 rounded-2xl font-bold text-lg transition-all bg-gradient-to-r from-indigo-500 via-purple-500 to-pink-500 text-white hover:shadow-xl"
          >
            {t('applyForThisLoan')}
          </button>
        </div>
      </div>
    </div>
  )
}
