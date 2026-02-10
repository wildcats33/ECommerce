import { create } from 'zustand';
import { Cart } from '../types';

interface CartState {
  cart: Cart | null;
  setCart: (cart: Cart) => void;
  clearCart: () => void;
  getItemCount: () => number;
}

export const useCartStore = create<CartState>((set, get) => ({
  cart: null,
  
  setCart: (cart: Cart) => {
    set({ cart });
  },
  
  clearCart: () => {
    set({ cart: null });
  },
  
  getItemCount: () => {
    const cart = get().cart;
    return cart?.items.reduce((sum, item) => sum + item.quantity, 0) ?? 0;
  },
}));
