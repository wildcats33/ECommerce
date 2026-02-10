import { renderHook, act } from '@testing-library/react';
import { useCartStore } from '../store/cartStore';
import { Cart } from '../types';

describe('CartStore', () => {
  beforeEach(() => {
    const { result } = renderHook(() => useCartStore());
    act(() => {
      result.current.clearCart();
    });
  });

  it('initializes with no cart', () => {
    const { result } = renderHook(() => useCartStore());
    
    expect(result.current.cart).toBeNull();
    expect(result.current.getItemCount()).toBe(0);
  });

  it('sets cart correctly', () => {
    const { result } = renderHook(() => useCartStore());
    
    const mockCart: Cart = {
      id: 1,
      userId: 'user1',
      subtotal: 59.98,
      items: [
        {
          id: 1,
          productVariantId: 1,
          productName: 'Test Product',
          size: 'M',
          color: 'Blue',
          price: 29.99,
          quantity: 2,
          totalPrice: 59.98,
        },
      ],
    };

    act(() => {
      result.current.setCart(mockCart);
    });

    expect(result.current.cart).toEqual(mockCart);
  });

  it('calculates total item count correctly', () => {
    const { result } = renderHook(() => useCartStore());
    
    const mockCart: Cart = {
      id: 1,
      userId: 'user1',
      subtotal: 119.96,
      items: [
        {
          id: 1,
          productVariantId: 1,
          productName: 'Product 1',
          size: 'M',
          color: 'Blue',
          price: 29.99,
          quantity: 2,
          totalPrice: 59.98,
        },
        {
          id: 2,
          productVariantId: 2,
          productName: 'Product 2',
          size: 'L',
          color: 'Red',
          price: 39.99,
          quantity: 3,
          totalPrice: 119.97,
        },
      ],
    };

    act(() => {
      result.current.setCart(mockCart);
    });

    expect(result.current.getItemCount()).toBe(5); // 2 + 3
  });

  it('clears cart correctly', () => {
    const { result } = renderHook(() => useCartStore());
    
    const mockCart: Cart = {
      id: 1,
      userId: 'user1',
      subtotal: 59.98,
      items: [],
    };

    act(() => {
      result.current.setCart(mockCart);
    });

    expect(result.current.cart).not.toBeNull();

    act(() => {
      result.current.clearCart();
    });

    expect(result.current.cart).toBeNull();
  });
});
