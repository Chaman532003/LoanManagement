import { useLoanStore } from '../store/zustand/loanStore'
import { Card, CardContent, CardHeader, CardTitle } from './ui/card'
import { Button } from './ui/button'

export function ZustandExample() {
  const { loans, addLoan } = useLoanStore()

  const handleAddSampleLoan = () => {
    const sampleLoan = {
      id: Date.now().toString(),
      applicantName: 'John Doe (Zustand)',
      amount: 25000,
      status: 'pending' as const,
      createdAt: new Date().toISOString()
    }
    addLoan(sampleLoan)
  }

  return (
    <Card>
      <CardHeader>
        <CardTitle>Zustand Store Example</CardTitle>
      </CardHeader>
      <CardContent>
        <p className="mb-4">Loans in Zustand store: {loans.length}</p>
        <Button onClick={handleAddSampleLoan}>
          Add Sample Loan (Zustand)
        </Button>
        {loans.length > 0 && (
          <div className="mt-4 space-y-2">
            {loans.map((loan) => (
              <div key={loan.id} className="p-2 border rounded">
                <p className="font-semibold">{loan.applicantName}</p>
                <p>${loan.amount.toLocaleString()}</p>
              </div>
            ))}
          </div>
        )}
      </CardContent>
    </Card>
  )
}
