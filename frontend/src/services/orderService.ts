import api from './api';
import { Order } from '../types';

export const orderService = {
  createOrder: async (shippingAddressId: number, paymentMethod: string): Promise<Order> => {
    const response = await api.post('/orders', {
      shippingAddressId,
      paymentMethod,
    });
    return response.data;
  },

  getOrders: async (): Promise<Order[]> => {
    const response = await api.get('/orders');
    return response.data;
  },

  getOrderById: async (id: number): Promise<Order> => {
    const response = await api.get(`/orders/${id}`);
    return response.data;
  },

  cancelOrder: async (id: number): Promise<void> => {
    await api.put(`/orders/${id}/cancel`);
  },
};
