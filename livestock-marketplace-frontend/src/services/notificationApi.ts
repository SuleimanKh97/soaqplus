import { createApi, fetchBaseQuery } from '@reduxjs/toolkit/query/react';

export interface Notification {
  id: number;
  title: string;
  message: string;
  type: NotificationType;
  isRead: boolean;
  createdAt: string;
  readAt?: string;
  referenceId?: number;
  referenceType?: string;
  actionUrl?: string;
  userId: number;
}

export enum NotificationType {
  General = 0,
  ProductApproved = 1,
  ProductRejected = 2,
  AuctionStarted = 3,
  AuctionEnding = 4,
  AuctionWon = 5,
  AuctionLost = 6,
  BidPlaced = 7,
  BidOutbid = 8,
  NewMessage = 9,
  SupportTicketUpdate = 10,
  CommunityPostReply = 11,
  CommunityPostVoted = 12,
  SystemMaintenance = 13,
  PriceAlert = 14,
  WeeklyAuctionSchedule = 15
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
}

export interface CreateNotificationRequest {
  title: string;
  message: string;
  type: NotificationType;
  referenceId?: number;
  referenceType?: string;
  actionUrl?: string;
}

export interface BulkNotificationRequest {
  userIds: number[];
  title: string;
  message: string;
  type: NotificationType;
  referenceId?: number;
  referenceType?: string;
  actionUrl?: string;
}

export interface MarkNotificationsReadRequest {
  notificationIds: number[];
}

export interface NotificationPreferences {
  userId: number;
  emailNotifications: boolean;
  pushNotifications: boolean;
  auctionNotifications: boolean;
  messageNotifications: boolean;
  productNotifications: boolean;
  communityNotifications: boolean;
  systemNotifications: boolean;
}

export interface SystemNotificationRequest {
  title: string;
  message: string;
  type?: NotificationType;
}

export interface RoleBasedNotificationRequest {
  role: string;
  title: string;
  message: string;
  type?: NotificationType;
}

export const notificationApi = createApi({
  reducerPath: 'notificationApi',
  baseQuery: fetchBaseQuery({
    baseUrl: '/api/notification',
    prepareHeaders: (headers, { getState }) => {
      const token = (getState() as any).auth.token;
      if (token) {
        headers.set('authorization', `Bearer ${token}`);
      }
      return headers;
    },
  }),
  tagTypes: ['Notification', 'NotificationPreferences'],
  endpoints: (builder) => ({
    // Get user notifications
    getNotifications: builder.query<PagedResult<Notification>, {
      page?: number;
      pageSize?: number;
      isRead?: boolean;
      type?: NotificationType;
      fromDate?: string;
      toDate?: string;
    }>({
      query: (params) => ({
        url: '',
        params,
      }),
      providesTags: ['Notification'],
    }),

    // Get recent notifications
    getRecentNotifications: builder.query<Notification[], number>({
      query: (limit = 10) => ({
        url: 'recent',
        params: { limit },
      }),
      providesTags: ['Notification'],
    }),

    // Get unread count
    getUnreadCount: builder.query<number, void>({
      query: () => 'unread-count',
      providesTags: ['Notification'],
    }),

    // Get specific notification
    getNotification: builder.query<Notification, number>({
      query: (notificationId) => `${notificationId}`,
      providesTags: ['Notification'],
    }),

    // Mark notification as read
    markAsRead: builder.mutation<void, number>({
      query: (notificationId) => ({
        url: `${notificationId}/read`,
        method: 'PUT',
      }),
      invalidatesTags: ['Notification'],
    }),

    // Mark all notifications as read
    markAllAsRead: builder.mutation<void, void>({
      query: () => ({
        url: 'mark-all-read',
        method: 'PUT',
      }),
      invalidatesTags: ['Notification'],
    }),

    // Mark multiple notifications as read
    markMultipleAsRead: builder.mutation<void, MarkNotificationsReadRequest>({
      query: (body) => ({
        url: 'mark-read',
        method: 'PUT',
        body,
      }),
      invalidatesTags: ['Notification'],
    }),

    // Delete notification
    deleteNotification: builder.mutation<void, number>({
      query: (notificationId) => ({
        url: `${notificationId}`,
        method: 'DELETE',
      }),
      invalidatesTags: ['Notification'],
    }),

    // Delete all read notifications
    deleteAllRead: builder.mutation<void, void>({
      query: () => ({
        url: 'read',
        method: 'DELETE',
      }),
      invalidatesTags: ['Notification'],
    }),

    // Delete old notifications
    deleteOldNotifications: builder.mutation<void, number>({
      query: (olderThanDays = 30) => ({
        url: 'old',
        method: 'DELETE',
        params: { olderThanDays },
      }),
      invalidatesTags: ['Notification'],
    }),

    // Get notification preferences
    getPreferences: builder.query<NotificationPreferences, void>({
      query: () => 'preferences',
      providesTags: ['NotificationPreferences'],
    }),

    // Update notification preferences
    updatePreferences: builder.mutation<void, NotificationPreferences>({
      query: (preferences) => ({
        url: 'preferences',
        method: 'PUT',
        body: preferences,
      }),
      invalidatesTags: ['NotificationPreferences'],
    }),

    // Admin only: Create system notification
    createSystemNotification: builder.mutation<void, SystemNotificationRequest>({
      query: (body) => ({
        url: 'system',
        method: 'POST',
        body,
      }),
    }),

    // Admin only: Create role-based notification
    createRoleBasedNotification: builder.mutation<void, RoleBasedNotificationRequest>({
      query: (body) => ({
        url: 'role-based',
        method: 'POST',
        body,
      }),
    }),

    // Admin only: Send broadcast notification
    sendBroadcast: builder.mutation<void, SystemNotificationRequest>({
      query: (body) => ({
        url: 'broadcast',
        method: 'POST',
        body,
      }),
    }),

    // Admin only: Create notification for specific user
    createUserNotification: builder.mutation<Notification, {
      targetUserId: number;
      notification: CreateNotificationRequest;
    }>({
      query: ({ targetUserId, notification }) => ({
        url: `user/${targetUserId}`,
        method: 'POST',
        body: notification,
      }),
    }),

    // Admin only: Create bulk notification
    createBulkNotification: builder.mutation<void, BulkNotificationRequest>({
      query: (body) => ({
        url: 'bulk',
        method: 'POST',
        body,
      }),
    }),
  }),
});

export const {
  useGetNotificationsQuery,
  useGetRecentNotificationsQuery,
  useGetUnreadCountQuery,
  useGetNotificationQuery,
  useMarkAsReadMutation,
  useMarkAllAsReadMutation,
  useMarkMultipleAsReadMutation,
  useDeleteNotificationMutation,
  useDeleteAllReadMutation,
  useDeleteOldNotificationsMutation,
  useGetPreferencesQuery,
  useUpdatePreferencesMutation,
  useCreateSystemNotificationMutation,
  useCreateRoleBasedNotificationMutation,
  useSendBroadcastMutation,
  useCreateUserNotificationMutation,
  useCreateBulkNotificationMutation,
} = notificationApi;