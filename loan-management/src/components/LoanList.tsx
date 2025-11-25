import { useSelector } from 'react-redux'
import { RootState } from '../store/redux/store'
import { Card, CardContent, CardHeader, CardTitle } from './ui/card'
import { Badge } from './ui/badge'

export function LoanList() {
  const { loans, loading } = useSelector((state: RootState) => state.loans)

  if (loading) {
    return <div className="flex justify-center p-4">Loading...</div>
  }

  return (
    <div className="space-y-4">
      <h2 className="text-2xl font-bold">Loan Applications</h2>
      {loans.length === 0 ? (
        <p className="text-muted-foreground">No loan applications found.</p>
      ) : (
        <div className="grid gap-4">
          {loans.map((loan) => (
            <Card key={loan.id}>
              <CardHeader>
                <CardTitle className="flex justify-between items-center">
                  <span>{loan.applicantName}</span>
                  <Badge variant={loan.status === 'approved' ? 'default' : loan.status === 'rejected' ? 'destructive' : 'secondary'}>
                    {loan.status}
                  </Badge>
                </CardTitle>
              </CardHeader>
              <CardContent>
                <p className="text-lg font-semibold">${loan.amount.toLocaleString()}</p>
                <p className="text-sm text-muted-foreground">Applied on {new Date(loan.createdAt).toLocaleDateString()}</p>
              </CardContent>
            </Card>
          ))}
        </div>
      )}
    </div>
  )
}
