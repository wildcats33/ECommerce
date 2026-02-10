import api from './api';
import { Product } from '../types';

export const productService = {
  getAll: async (): Promise<Product[]> => {
    const response = await api.get('/products');
    return response.data;
  },

  getById: async (id: number): Promise<Product> => {
    const response = await api.get(`/products/${id}`);
    return response.data;
  },

  search: async (query: string): Promise<Product[]> => {
    const response = await api.get('/products/search', { params: { q: query } });
    return response.data;
  },

  getByCategory: async (categoryId: number): Promise<Product[]> => {
    const response = await api.get(`/products/category/${categoryId}`);
    return response.data;
  },

  getFeatured: async (count: number = 10): Promise<Product[]> => {
    const response = await api.get('/products/featured', { params: { count } });
    return response.data;
  },
};
