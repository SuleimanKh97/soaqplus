// User related interfaces
export interface User {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber?: string;
  address?: string;
  role: string;
  isActive: boolean;
  isEmailVerified: boolean;
  createdAt: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  firstName: string;
  lastName: string;
  email: string;
  password: string;
  phoneNumber?: string;
  address?: string;
  role: number; // 0 = Buyer, 1 = Seller
}

export interface AuthResponse {
  token: string;
  expires: string;
  user: User;
}

// Product related interfaces
export interface Product {
  id: number;
  title: string;
  description: string;
  price: number;
  breed?: string;
  age?: number;
  gender?: string;
  weight?: number;
  healthStatus?: string;
  vaccinationRecord?: string;
  location?: string;
  isAvailable: boolean;
  isApproved: boolean;
  status: string;
  createdAt: string;
  category: Category;
  seller: User;
  images: ProductImage[];
  videos: ProductVideo[];
}

export interface ProductImage {
  id: number;
  imageUrl: string;
  altText?: string;
  displayOrder: number;
  isPrimary: boolean;
}

export interface ProductVideo {
  id: number;
  videoUrl: string;
  title?: string;
  thumbnailUrl?: string;
  duration: number;
  displayOrder: number;
}

export interface Category {
  id: number;
  name: string;
  description?: string;
  imageUrl?: string;
  isActive: boolean;
}

export interface ProductCreateRequest {
  title: string;
  description: string;
  categoryId: number;
  price: number;
  breed?: string;
  age?: number;
  gender?: string;
  weight?: number;
  healthStatus?: string;
  vaccinationRecord?: string;
  location?: string;
}