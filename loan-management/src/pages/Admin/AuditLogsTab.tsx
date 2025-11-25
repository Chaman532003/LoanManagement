import { useState, useEffect } from 'react'
import { Card, CardContent } from '../../components/ui/card'
import { useAdminStore } from '../../store/zustand/adminStore'
import { toast } from 'react-toastify'

interface AuditLog {
  logId: number
  actionType: string
  description: string
  performedBy: number
  performedByName: string
  actionDate: string
}

export function AuditLogsTab() {
  const { auditLogs: logs } = useAdminStore()

  return (
    <div className="space-y-6">
      <h2 className="text-2xl font-bold">Audit Logs</h2>

      <div className="space-y-3">
        {logs.map(log => (
          <Card key={log.logId}>
            <CardContent className="py-3">
              <div className="flex justify-between items-start">
                <div className="flex-1">
                  <div className="flex items-center gap-3 mb-1">
                    <span className="font-semibold text-blue-600">{log.actionType}</span>
                    <span className="text-sm text-gray-500">by {log.performedByName}</span>
                  </div>
                  <p className="text-sm text-gray-700">{log.description}</p>
                </div>
                <span className="text-xs text-gray-500">{new Date(log.actionDate).toLocaleString()}</span>
              </div>
            </CardContent>
          </Card>
        ))}
      </div>
    </div>
  )
}
