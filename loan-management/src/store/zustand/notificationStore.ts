import { create } from 'zustand'
import { Notification } from '../../types'
import { axiosInstance } from '../../config/axios'
import { API_ENDPOINTS } from '../../config/api'
import { signalRService } from '../../services/signalrService'

interface NotificationStore {
  notifications: Notification[]
  unreadCount: number
  loading: boolean
  fetchNotifications: () => Promise<void>
  markAsRead: (id: number) => Promise<void>
  markAllAsRead: () => Promise<void>
  initializeSignalR: () => Promise<void>
  addNotification: (notification: Notification) => void
}

export const useNotificationStore = create<NotificationStore>((set, get) => ({
  notifications: [],
  unreadCount: 0,
  loading: false,

  fetchNotifications: async () => {
    set({ loading: true })
    try {
      const res = await axiosInstance.get(API_ENDPOINTS.NOTIFICATIONS)
      const notifications = res.data
      const unreadCount = notifications.filter((n: Notification) => !n.isRead).length
      set({ notifications, unreadCount, loading: false })
    } catch (error) {
      console.error('Failed to fetch notifications:', error)
      set({ loading: false })
    }
  },

  markAsRead: async (id: number) => {
    try {
      await axiosInstance.put(API_ENDPOINTS.NOTIFICATIONS_MARK_READ(id))
      set((state) => ({
        notifications: state.notifications.map((n) =>
          n.notificationId === id ? { ...n, isRead: true } : n
        ),
        unreadCount: Math.max(0, state.unreadCount - 1),
      }))
    } catch (error) {
      console.error('Failed to mark notification as read:', error)
    }
  },

  markAllAsRead: async () => {
    const { notifications } = get()
    const unreadIds = notifications.filter((n) => !n.isRead).map((n) => n.notificationId)
    
    try {
      await Promise.all(unreadIds.map((id) => axiosInstance.put(API_ENDPOINTS.NOTIFICATIONS_MARK_READ(id))))
      set((state) => ({
        notifications: state.notifications.map((n) => ({ ...n, isRead: true })),
        unreadCount: 0,
      }))
    } catch (error) {
      console.error('Failed to mark all notifications as read:', error)
    }
  },

  initializeSignalR: async () => {
    const connection = await signalRService.initialize()
    
    connection?.on('NewNotification', (notification: Notification) => {
      get().addNotification(notification)
    })
  },

  addNotification: (notification: Notification) => {
    set((state) => ({
      notifications: [notification, ...state.notifications],
      unreadCount: state.unreadCount + 1
    }))
  },
}))
