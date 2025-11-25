import * as signalR from '@microsoft/signalr'
import { API_ENDPOINTS } from '../config/api'

let connection: signalR.HubConnection | null = null

export const getSignalRConnection = () => {
  if (!connection) {
    connection = new signalR.HubConnectionBuilder()
      .withUrl(API_ENDPOINTS.NOTIFICATION_HUB)
      .withAutomaticReconnect()
      .build()

    connection.start().catch(err => console.error('SignalR error:', err))
  }
  return connection
}

export const closeSignalRConnection = () => {
  if (connection) {
    connection.stop()
    connection = null
  }
}
