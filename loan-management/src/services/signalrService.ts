import * as signalR from '@microsoft/signalr'
import { API_ENDPOINTS } from '../config/api'

class SignalRService {
  private connection: signalR.HubConnection | null = null
  private isConnected = false

  async initialize() {
    if (this.connection) return this.connection

    this.connection = new signalR.HubConnectionBuilder()
      .withUrl(API_ENDPOINTS.NOTIFICATION_HUB)
      .withAutomaticReconnect()
      .build()

    try {
      await this.connection.start()
      this.isConnected = true
      this.setupEventHandlers()
    } catch (err) {
      console.error('SignalR connection error:', err)
    }

    return this.connection
  }

  private setupEventHandlers() {
    if (!this.connection) return

    // Handle all SignalR events centrally
    this.connection.on('NewNotification', (notification) => {
      // Notification store will handle this
    })

    this.connection.on('ApplicationStatusUpdated', (message: string) => {
      // Components can listen to this via the connection
    })

    this.connection.on('TicketUpdated', (message: string) => {
      // Components can listen to this via the connection  
    })
  }

  getConnection() {
    return this.connection
  }

  isConnectionActive() {
    return this.isConnected && this.connection?.state === signalR.HubConnectionState.Connected
  }

  async disconnect() {
    if (this.connection) {
      await this.connection.stop()
      this.connection = null
      this.isConnected = false
    }
  }
}

export const signalRService = new SignalRService()
