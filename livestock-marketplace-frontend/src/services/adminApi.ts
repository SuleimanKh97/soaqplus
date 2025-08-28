import { createApi, fetchBaseQuery } from '@reduxjs/toolkit/query/react';
import { RootState } from '../store/store';

export interface AdminDashboardStats {
  totalUsers: number;
  totalSellers: number;
  totalBuyers: number;
  totalAdmins: number;
  activeUsers: number;
  pendingProducts: number;
  approvedProducts: number;
  totalProducts: number;
  pendingAuctions: number;
  activeAuctions: number;
  completedAuctions: number;
  openSupportTickets: number;
  inProgressSupportTickets: number;
  resolvedSupportTickets: number;
  reportedPosts: number;
  totalRevenue: number;
  monthlyRevenue: number;
}

export interface UserRegistrationStats {
  date: string;
  registrationCount: number;
  sellerCount: number;
  buyerCount: number;
}

export interface ProductStats {
  date: string;
  productsAdded: number;
  productsApproved: number;
  productsRejected: number;
}

export interface AuctionStats {
  date: string;
  auctionsCreated: number;
  auctionsStarted: number;
  auctionsCompleted: number;
  totalBidAmount: number;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
}

export interface User {
  id: number;
  username: string;
  email: string;
  firstName: string;
  lastName: string;
  role: string;
  isActive: boolean;
  createdAt: string;
  updatedAt?: string;
}

export interface Product {
  id: number;
  title: string;
  description: string;
  price: number;
  status: string;
  adminNotes?: string;
  createdAt: string;
  seller: User;
  category: {
    id: number;
    name: string;
  };
  images: Array<{
    id: number;
    imageUrl: string;
    altText?: string;
    isPrimary: boolean;
  }>;
}

export interface Auction {
  id: number;
  title: string;
  description?: string;
  startingPrice: number;
  reservePrice?: number;
  currentHighestBid?: number;
  startTime: string;
  endTime: string;
  status: string;
  isApproved: boolean;
  adminNotes?: string;
  createdAt: string;
  product: Product;
  seller: User;
  bidCount: number;
}

export interface SupportTicket {
  id: number;
  title: string;
  description: string;
  status: string;
  priority: string;
  createdAt: string;
  updatedAt?: string;
  resolvedAt?: string;
  user: User;
  assignedAdmin?: User;
}

export interface CommunityPost {
  id: number;
  title: string;
  content: string;
  type: string;
  upVotes: number;
  downVotes: number;
  isSticky: boolean;
  isLocked: boolean;
  createdAt: string;
  author: User;
  commentCount: number;
}

export interface UserUpdate {
  isActive: boolean;
}

export interface UserRoleUpdate {
  role: string;
}

export interface ProductModeration {
  isApproved: boolean;
  adminNotes?: string;
  rejectionReason?: string;
}

export interface AuctionApproval {
  isApproved: boolean;
  adminNotes?: string;
}

export interface PostModeration {
  isApproved: boolean;
  moderationNotes?: string;
}

export interface PostStatusUpdate {
  isLocked?: boolean;
  isSticky?: boolean;
}

export interface SupportTicketAssignment {
  adminId: number;
}

export interface SupportTicketStatusUpdate {
  status: string;
}

export const adminApi = createApi({
  reducerPath: 'adminApi',
  baseQuery: fetchBaseQuery({
    baseUrl: '/api/admin',
    prepareHeaders: (headers, { getState }) => {
      const token = (getState() as RootState).auth.token;
      if (token) {
        headers.set('authorization', `Bearer ${token}`);
      }
      return headers;
    },
  }),
  tagTypes: ['AdminStats', 'Users', 'Products', 'Auctions', 'SupportTickets', 'CommunityPosts'],
  endpoints: (builder) => ({
    // Dashboard Statistics
    getDashboardStats: builder.query<AdminDashboardStats, void>({
      query: () => 'dashboard/stats',
      providesTags: ['AdminStats'],
    }),
    getUserRegistrationStats: builder.query<UserRegistrationStats[], number>({
      query: (days = 30) => `dashboard/user-stats?days=${days}`,
      providesTags: ['AdminStats'],
    }),
    getProductStats: builder.query<ProductStats[], number>({
      query: (days = 30) => `dashboard/product-stats?days=${days}`,
      providesTags: ['AdminStats'],
    }),
    getAuctionStats: builder.query<AuctionStats[], number>({
      query: (days = 30) => `dashboard/auction-stats?days=${days}`,
      providesTags: ['AdminStats'],
    }),

    // User Management
    getAllUsers: builder.query<PagedResult<User>, { page?: number; pageSize?: number; searchTerm?: string; role?: string }>({
      query: ({ page = 1, pageSize = 10, searchTerm, role }) => {
        const params = new URLSearchParams({
          page: page.toString(),
          pageSize: pageSize.toString(),
        });
        if (searchTerm) params.append('searchTerm', searchTerm);
        if (role) params.append('role', role);
        return `users?${params}`;
      },
      providesTags: ['Users'],
    }),
    getUserById: builder.query<User, number>({
      query: (id) => `users/${id}`,
      providesTags: ['Users'],
    }),
    updateUserStatus: builder.mutation<{ message: string }, { userId: number; isActive: boolean }>({
      query: ({ userId, isActive }) => ({
        url: `users/${userId}/status`,
        method: 'PUT',
        body: { isActive },
      }),
      invalidatesTags: ['Users', 'AdminStats'],
    }),
    updateUserRole: builder.mutation<{ message: string }, { userId: number; role: string }>({
      query: ({ userId, role }) => ({
        url: `users/${userId}/role`,
        method: 'PUT',
        body: { role },
      }),
      invalidatesTags: ['Users', 'AdminStats'],
    }),
    deleteUser: builder.mutation<{ message: string }, number>({
      query: (userId) => ({
        url: `users/${userId}`,
        method: 'DELETE',
      }),
      invalidatesTags: ['Users', 'AdminStats'],
    }),

    // Product Management
    getPendingProducts: builder.query<PagedResult<Product>, { page?: number; pageSize?: number }>({
      query: ({ page = 1, pageSize = 10 }) => `products/pending?page=${page}&pageSize=${pageSize}`,
      providesTags: ['Products'],
    }),
    getProductById: builder.query<Product, number>({
      query: (id) => `products/${id}`,
      providesTags: ['Products'],
    }),
    moderateProduct: builder.mutation<{ message: string }, { productId: number; moderation: ProductModeration }>({
      query: ({ productId, moderation }) => ({
        url: `products/${productId}/approve`,
        method: 'POST',
        body: moderation,
      }),
      invalidatesTags: ['Products', 'AdminStats'],
    }),
    deleteProduct: builder.mutation<{ message: string }, number>({
      query: (productId) => ({
        url: `products/${productId}`,
        method: 'DELETE',
      }),
      invalidatesTags: ['Products', 'AdminStats'],
    }),

    // Auction Management
    getPendingAuctions: builder.query<PagedResult<Auction>, { page?: number; pageSize?: number }>({
      query: ({ page = 1, pageSize = 10 }) => `auctions/pending?page=${page}&pageSize=${pageSize}`,
      providesTags: ['Auctions'],
    }),
    getAllAuctions: builder.query<PagedResult<Auction>, { page?: number; pageSize?: number; status?: string }>({
      query: ({ page = 1, pageSize = 10, status }) => {
        const params = new URLSearchParams({
          page: page.toString(),
          pageSize: pageSize.toString(),
        });
        if (status) params.append('status', status);
        return `auctions?${params}`;
      },
      providesTags: ['Auctions'],
    }),
    getAuctionById: builder.query<Auction, number>({
      query: (id) => `auctions/${id}`,
      providesTags: ['Auctions'],
    }),
    approveAuction: builder.mutation<{ message: string }, { auctionId: number; approval: AuctionApproval }>({
      query: ({ auctionId, approval }) => ({
        url: `auctions/${auctionId}/approve`,
        method: 'POST',
        body: approval,
      }),
      invalidatesTags: ['Auctions', 'AdminStats'],
    }),

    // Support Management
    getAllSupportTickets: builder.query<PagedResult<SupportTicket>, { page?: number; pageSize?: number; status?: string; priority?: string }>({
      query: ({ page = 1, pageSize = 10, status, priority }) => {
        const params = new URLSearchParams({
          page: page.toString(),
          pageSize: pageSize.toString(),
        });
        if (status) params.append('status', status);
        if (priority) params.append('priority', priority);
        return `support-tickets?${params}`;
      },
      providesTags: ['SupportTickets'],
    }),
    getSupportTicketById: builder.query<SupportTicket, number>({
      query: (id) => `support-tickets/${id}`,
      providesTags: ['SupportTickets'],
    }),
    assignSupportTicket: builder.mutation<{ message: string }, { ticketId: number; adminId: number }>({
      query: ({ ticketId, adminId }) => ({
        url: `support-tickets/${ticketId}/assign`,
        method: 'POST',
        body: { adminId },
      }),
      invalidatesTags: ['SupportTickets', 'AdminStats'],
    }),
    updateSupportTicketStatus: builder.mutation<{ message: string }, { ticketId: number; status: string }>({
      query: ({ ticketId, status }) => ({
        url: `support-tickets/${ticketId}/status`,
        method: 'PUT',
        body: { status },
      }),
      invalidatesTags: ['SupportTickets', 'AdminStats'],
    }),

    // Community Management
    getReportedPosts: builder.query<PagedResult<CommunityPost>, { page?: number; pageSize?: number }>({
      query: ({ page = 1, pageSize = 10 }) => `community/reported-posts?page=${page}&pageSize=${pageSize}`,
      providesTags: ['CommunityPosts'],
    }),
    moderatePost: builder.mutation<{ message: string }, { postId: number; moderation: PostModeration }>({
      query: ({ postId, moderation }) => ({
        url: `community/posts/${postId}/moderate`,
        method: 'POST',
        body: moderation,
      }),
      invalidatesTags: ['CommunityPosts', 'AdminStats'],
    }),
    updatePostStatus: builder.mutation<{ message: string }, { postId: number; status: PostStatusUpdate }>({
      query: ({ postId, status }) => ({
        url: `community/posts/${postId}/status`,
        method: 'PUT',
        body: status,
      }),
      invalidatesTags: ['CommunityPosts'],
    }),
  }),
});

export const {
  useGetDashboardStatsQuery,
  useGetUserRegistrationStatsQuery,
  useGetProductStatsQuery,
  useGetAuctionStatsQuery,
  useGetAllUsersQuery,
  useGetUserByIdQuery,
  useUpdateUserStatusMutation,
  useUpdateUserRoleMutation,
  useDeleteUserMutation,
  useGetPendingProductsQuery,
  useGetProductByIdQuery,
  useModerateProductMutation,
  useDeleteProductMutation,
  useGetPendingAuctionsQuery,
  useGetAllAuctionsQuery,
  useGetAuctionByIdQuery,
  useApproveAuctionMutation,
  useGetAllSupportTicketsQuery,
  useGetSupportTicketByIdQuery,
  useAssignSupportTicketMutation,
  useUpdateSupportTicketStatusMutation,
  useGetReportedPostsQuery,
  useModeratePostMutation,
  useUpdatePostStatusMutation,
} = adminApi;