import api from './api';
import { Cart } from '../types';

export const cartService = {
  getCart: async (): Promise<Cart> => {
    const response = await api.get('/cart');
    return response.data;
  },

  addItem: async (productVariantId: number, quantity: number): Promise<Cart> => {
    const response = await api.post('/cart/items', { productVariantId, quantity });
    return response.data;
  },

  updateItem: async (itemId: number, quantity: number): Promise<Cart> => {
    const response = await api.put(`/cart/items/${itemId}`, { quantity });
    return response.data;
  },

  removeItem: async (itemId: number): Promise<void> => {
    await api.delete(`/cart/items/${itemId}`);
  },

  clear: async (): Promise<void> => {
    await api.delete('/cart');
  },
};
