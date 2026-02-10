export interface Product {
  id: number;
  name: string;
  description: string;
  brand: string;
  price: number;
  salePrice?: number;
  sku: string;
  material: string;
  careInstructions: string;
  gender: string;
  averageRating: number;
  reviewCount: number;
  category?: Category;
  variants: ProductVariant[];
  images: ProductImage[];
}

export interface ProductVariant {
  id: number;
  size: string;
  color: string;
  stockQuantity: number;
  colorHex?: string;
}

export interface ProductImage {
  id: number;
  imageUrl: string;
  altText?: string;
  isPrimary: boolean;
}

export interface Category {
  id: number;
  name: string;
  slug: string;
  description?: string;
  parentCategoryId?: number;
  subCategories: Category[];
}

export interface Cart {
  id: number;
  userId: string;
  items: CartItem[];
  subtotal: number;
}

export interface CartItem {
  id: number;
  productVariantId: number;
  productName: string;
  size: string;
  color: string;
  price: number;
  quantity: number;
  totalPrice: number;
  imageUrl?: string;
}

export interface Order {
  id: number;
  orderNumber: string;
  userId: string;
  subTotal: number;
  shippingCost: number;
  tax: number;
  total: number;
  status: string;
  paymentStatus: string;
  paymentMethod: string;
  orderDate: string;
  shippingAddress?: Address;
  billingAddress?: Address;
  items: OrderItem[];
}

export interface OrderItem {
  id: number;
  productName: string;
  size: string;
  color: string;
  quantity: number;
  unitPrice: number;
  totalPrice: number;
  imageUrl?: string;
}

export interface Address {
  id: number;
  firstName: string;
  lastName: string;
  street: string;
  street2?: string;
  city: string;
  state: string;
  postalCode: string;
  country: string;
  phoneNumber?: string;
  isDefault: boolean;
  addressType: string;
}

export interface User {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
}

export interface AuthResponse {
  token: string;
  refreshToken: string;
  expiration: string;
  user: User;
}

export interface LoginCredentials {
  email: string;
  password: string;
}

export interface RegisterData {
  email: string;
  password: string;
  firstName: string;
  lastName: string;
}

export interface Review {
  id: number;
  productId: number;
  userId: string;
  userName: string;
  rating: number;
  title: string;
  comment: string;
  createdAt: string;
  isVerifiedPurchase: boolean;
}
