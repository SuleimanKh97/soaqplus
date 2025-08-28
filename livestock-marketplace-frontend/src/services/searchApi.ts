import { createApi, fetchBaseQuery } from '@reduxjs/toolkit/query/react';
import { RootState } from '../store/store';

export interface ProductSearchCriteria {
  query?: string;
  categoryId?: number;
  minPrice?: number;
  maxPrice?: number;
  minAge?: number;
  maxAge?: number;
  gender?: string;
  breed?: string;
  location?: string;
  healthStatus?: string;
  sortBy?: string;
  sortOrder?: string;
  page?: number;
  pageSize?: number;
  hasImages?: boolean;
  hasVideos?: boolean;
  createdAfter?: string;
  createdBefore?: string;
}

export interface AuctionSearchCriteria {
  query?: string;
  categoryId?: number;
  minStartingPrice?: number;
  maxStartingPrice?: number;
  minCurrentBid?: number;
  maxCurrentBid?: number;
  status?: string;
  startTimeAfter?: string;
  startTimeBefore?: string;
  endTimeAfter?: string;
  endTimeBefore?: string;
  sortBy?: string;
  sortOrder?: string;
  page?: number;
  pageSize?: number;
  hasReservePrice?: boolean;
  isApproved?: boolean;
}

export interface UserSearchCriteria {
  query?: string;
  role?: string;
  location?: string;
  isActive?: boolean;
  joinedAfter?: string;
  joinedBefore?: string;
  sortBy?: string;
  sortOrder?: string;
  page?: number;
  pageSize?: number;
}

export interface AdvancedSearchCriteria {
  globalQuery?: string;
  products?: ProductSearchCriteria;
  auctions?: AuctionSearchCriteria;
  users?: UserSearchCriteria;
  searchProducts?: boolean;
  searchAuctions?: boolean;
  searchUsers?: boolean;
}

export interface SearchResults {
  products: PagedResult<Product>;
  auctions: PagedResult<Auction>;
  users: PagedResult<User>;
  totalResults: number;
  searchDurationMs: number;
}

export interface ProductSearchFilters {
  categories: CategoryFilter[];
  breeds: string[];
  locations: string[];
  healthStatuses: string[];
  priceRange: PriceRange;
  ageRange: AgeRange;
}

export interface CategoryFilter {
  id: number;
  name: string;
  productCount: number;
}

export interface PriceRange {
  minPrice: number;
  maxPrice: number;
}

export interface AgeRange {
  minAge: number;
  maxAge: number;
}

export interface SearchAnalytics {
  query: string;
  searchCount: number;
  date: string;
  resultCount: number;
  averageResponseTime: number;
}

// Re-use interfaces from other services
export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
}

export interface Product {
  id: number;
  title: string;
  description: string;
  price: number;
  age: number;
  gender: string;
  breed: string;
  location: string;
  healthStatus: string;
  status: string;
  createdAt: string;
  seller: {
    id: number;
    username: string;
    firstName: string;
    lastName: string;
  };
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
  videos?: Array<{
    id: number;
    videoUrl: string;
    title?: string;
    thumbnailUrl?: string;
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
  seller: {
    id: number;
    username: string;
  };
  bidCount: number;
}

export interface User {
  id: number;
  username: string;
  email: string;
  firstName: string;
  lastName: string;
  role: string;
  isActive: boolean;
  location?: string;
  createdAt: string;
}

export const searchApi = createApi({
  reducerPath: 'searchApi',
  baseQuery: fetchBaseQuery({
    baseUrl: '/api/search',
    prepareHeaders: (headers, { getState }) => {
      const token = (getState() as RootState).auth.token;
      if (token) {
        headers.set('authorization', `Bearer ${token}`);
      }
      return headers;
    },
  }),
  tagTypes: ['SearchResults', 'SearchFilters', 'Suggestions'],
  endpoints: (builder) => ({
    // Product Search
    searchProducts: builder.query<PagedResult<Product>, ProductSearchCriteria>({
      query: (criteria) => {
        const params = new URLSearchParams();
        Object.entries(criteria).forEach(([key, value]) => {
          if (value !== undefined && value !== null && value !== '') {
            params.append(key, value.toString());
          }
        });
        return `products?${params}`;
      },
      providesTags: ['SearchResults'],
    }),
    searchProductsAdvanced: builder.mutation<PagedResult<Product>, ProductSearchCriteria>({
      query: (criteria) => ({
        url: 'products',
        method: 'POST',
        body: criteria,
      }),
      invalidatesTags: ['SearchResults'],
    }),

    // Auction Search
    searchAuctions: builder.query<PagedResult<Auction>, AuctionSearchCriteria>({
      query: (criteria) => {
        const params = new URLSearchParams();
        Object.entries(criteria).forEach(([key, value]) => {
          if (value !== undefined && value !== null && value !== '') {
            params.append(key, value.toString());
          }
        });
        return `auctions?${params}`;
      },
      providesTags: ['SearchResults'],
    }),
    searchAuctionsAdvanced: builder.mutation<PagedResult<Auction>, AuctionSearchCriteria>({
      query: (criteria) => ({
        url: 'auctions',
        method: 'POST',
        body: criteria,
      }),
      invalidatesTags: ['SearchResults'],
    }),

    // User Search
    searchUsers: builder.query<PagedResult<User>, UserSearchCriteria>({
      query: (criteria) => {
        const params = new URLSearchParams();
        Object.entries(criteria).forEach(([key, value]) => {
          if (value !== undefined && value !== null && value !== '') {
            params.append(key, value.toString());
          }
        });
        return `users?${params}`;
      },
      providesTags: ['SearchResults'],
    }),

    // Advanced Search
    advancedSearch: builder.mutation<SearchResults, AdvancedSearchCriteria>({
      query: (criteria) => ({
        url: 'advanced',
        method: 'POST',
        body: criteria,
      }),
      invalidatesTags: ['SearchResults'],
    }),

    // Suggestions and Filters
    getSearchSuggestions: builder.query<string[], { query: string; limit?: number }>({
      query: ({ query, limit = 10 }) => `suggestions?query=${encodeURIComponent(query)}&limit=${limit}`,
      providesTags: ['Suggestions'],
    }),
    getAvailableFilters: builder.query<ProductSearchFilters, void>({
      query: () => 'filters',
      providesTags: ['SearchFilters'],
    }),

    // Trending and Recent
    getTrendingProducts: builder.query<Product[], number>({
      query: (limit = 10) => `trending?limit=${limit}`,
    }),
    getRecentProducts: builder.query<Product[], number>({
      query: (limit = 10) => `recent?limit=${limit}`,
    }),
    getPopularSearchTerms: builder.query<string[], number>({
      query: (limit = 10) => `popular-terms?limit=${limit}`,
    }),

    // Analytics (Admin only)
    getSearchAnalytics: builder.query<SearchAnalytics[], number>({
      query: (days = 30) => `analytics?days=${days}`,
    }),
  }),
});

export const {
  useSearchProductsQuery,
  useSearchProductsAdvancedMutation,
  useSearchAuctionsQuery,
  useSearchAuctionsAdvancedMutation,
  useSearchUsersQuery,
  useAdvancedSearchMutation,
  useGetSearchSuggestionsQuery,
  useGetAvailableFiltersQuery,
  useGetTrendingProductsQuery,
  useGetRecentProductsQuery,
  useGetPopularSearchTermsQuery,
  useGetSearchAnalyticsQuery,
  useLazySearchProductsQuery,
  useLazySearchAuctionsQuery,
  useLazySearchUsersQuery,
  useLazyGetSearchSuggestionsQuery,
} = searchApi;