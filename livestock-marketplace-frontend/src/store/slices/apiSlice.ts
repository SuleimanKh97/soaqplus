import { createApi, fetchBaseQuery } from '@reduxjs/toolkit/query/react';
import type { RootState } from '../store';
import {
  User,
  LoginRequest,
  RegisterRequest,
  AuthResponse,
  Product,
  ProductCreateRequest,
  Category,
  CommunityPost,
  CreatePostRequest,
  Auction,
  SupportTicket,
  CreateSupportTicketRequest,
} from '../../types';

export const apiSlice = createApi({
  reducerPath: 'api',
  baseQuery: fetchBaseQuery({
    baseUrl: process.env.REACT_APP_API_URL || 'https://localhost:7001/api',
    prepareHeaders: (headers, { getState }) => {
      const token = (getState() as RootState).auth.token;
      if (token) {
        headers.set('authorization', `Bearer ${token}`);
      }
      return headers;
    },
  }),
  tagTypes: ['User', 'Product', 'Category', 'CommunityPost', 'Auction', 'SupportTicket'],
  endpoints: (builder) => ({
    // Auth endpoints
    login: builder.mutation<AuthResponse, LoginRequest>({
      query: (credentials) => ({
        url: 'auth/login',
        method: 'POST',
        body: credentials,
      }),
    }),
    register: builder.mutation<AuthResponse, RegisterRequest>({
      query: (userData) => ({
        url: 'auth/register',
        method: 'POST',
        body: userData,
      }),
    }),
    checkEmail: builder.query<{ exists: boolean }, string>({
      query: (email) => `auth/check-email/${encodeURIComponent(email)}`,
    }),

    // Product endpoints
    getProducts: builder.query<Product[], { categoryId?: number; search?: string; page?: number; pageSize?: number }>({
      query: ({ categoryId, search, page = 1, pageSize = 20 }) => {
        const params = new URLSearchParams();
        if (categoryId) params.append('categoryId', categoryId.toString());
        if (search) params.append('search', search);
        params.append('page', page.toString());
        params.append('pageSize', pageSize.toString());
        return `products?${params.toString()}`;
      },
      providesTags: ['Product'],
    }),
    getProduct: builder.query<Product, number>({
      query: (id) => `products/${id}`,
      providesTags: (result, error, id) => [{ type: 'Product', id }],
    }),
    createProduct: builder.mutation<Product, ProductCreateRequest>({
      query: (product) => ({
        url: 'products',
        method: 'POST',
        body: product,
      }),
      invalidatesTags: ['Product'],
    }),
    getMyProducts: builder.query<Product[], void>({
      query: () => 'products/my-products',
      providesTags: ['Product'],
    }),
    getPendingProducts: builder.query<Product[], void>({
      query: () => 'products/pending',
      providesTags: ['Product'],
    }),
    approveProduct: builder.mutation<void, { id: number; isApproved: boolean }>({
      query: ({ id, isApproved }) => ({
        url: `products/${id}/approve`,
        method: 'POST',
        body: isApproved,
      }),
      invalidatesTags: ['Product'],
    }),

    // Category endpoints
    getCategories: builder.query<Category[], void>({
      query: () => 'products/categories',
      providesTags: ['Category'],
    }),

    // Community endpoints
    getCommunityPosts: builder.query<CommunityPost[], { page?: number; pageSize?: number }>({
      query: ({ page = 1, pageSize = 20 }) => {
        const params = new URLSearchParams();
        params.append('page', page.toString());
        params.append('pageSize', pageSize.toString());
        return `community/posts?${params.toString()}`;
      },
      providesTags: ['CommunityPost'],
    }),
    createCommunityPost: builder.mutation<CommunityPost, CreatePostRequest>({
      query: (post) => ({
        url: 'community/posts',
        method: 'POST',
        body: post,
      }),
      invalidatesTags: ['CommunityPost'],
    }),

    // Auction endpoints
    getAuctions: builder.query<Auction[], { status?: string; page?: number; pageSize?: number }>({
      query: ({ status, page = 1, pageSize = 20 }) => {
        const params = new URLSearchParams();
        if (status) params.append('status', status);
        params.append('page', page.toString());
        params.append('pageSize', pageSize.toString());
        return `auctions?${params.toString()}`;
      },
      providesTags: ['Auction'],
    }),

    // Support endpoints
    getSupportTickets: builder.query<SupportTicket[], void>({
      query: () => 'support/tickets',
      providesTags: ['SupportTicket'],
    }),
    createSupportTicket: builder.mutation<SupportTicket, CreateSupportTicketRequest>({
      query: (ticket) => ({
        url: 'support/tickets',
        method: 'POST',
        body: ticket,
      }),
      invalidatesTags: ['SupportTicket'],
    }),
  }),
});

export const {
  useLoginMutation,
  useRegisterMutation,
  useLazyCheckEmailQuery,
  useGetProductsQuery,
  useGetProductQuery,
  useCreateProductMutation,
  useGetMyProductsQuery,
  useGetPendingProductsQuery,
  useApproveProductMutation,
  useGetCategoriesQuery,
  useGetCommunityPostsQuery,
  useCreateCommunityPostMutation,
  useGetAuctionsQuery,
  useGetSupportTicketsQuery,
  useCreateSupportTicketMutation,
} = apiSlice;