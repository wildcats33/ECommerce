import { useQuery, useMutation } from '@tanstack/react-query';
import { useEffect } from 'react';
import { cartService } from '../services/cartService';
import { useCartStore } from '../store/cartStore';
import { Link } from 'react-router-dom';
import './CartPage.css';

const CartPage = () => {
  const { cart, setCart } = useCartStore();

  const { data: cartData, refetch } = useQuery({
    queryKey: ['cart'],
    queryFn: cartService.getCart,
  });

  useEffect(() => {
    if (cartData) {
      setCart(cartData);
    }
  }, [cartData, setCart]);

  const updateMutation = useMutation({
    mutationFn: ({ itemId, quantity }: { itemId: number; quantity: number }) =>
      cartService.updateItem(itemId, quantity),
    onSuccess: () => {
      refetch();
    },
  });

  const removeMutation = useMutation({
    mutationFn: (itemId: number) => cartService.removeItem(itemId),
    onSuccess: () => refetch(),
  });

  if (!cart || cart.items.length === 0) {
    return (
      <div className="empty-cart">
        <h2>Your cart is empty</h2>
        <Link to="/products" className="btn btn-primary">
          Continue Shopping
        </Link>
      </div>
    );
  }

  return (
    <div className="cart-page">
      <div className="container">
        <h1>Shopping Cart</h1>

        <div className="cart-content">
          <div className="cart-items">
            {cart.items.map((item) => (
              <div key={item.id} className="cart-item">
                {item.imageUrl && (
                  <img src={item.imageUrl} alt={item.productName} className="item-image" />
                )}
                
                <div className="item-details">
                  <h3>{item.productName}</h3>
                  <p>Size: {item.size} | Color: {item.color}</p>
                  <p className="item-price">${item.price.toFixed(2)}</p>
                </div>

                <div className="item-actions">
                  <input
                    type="number"
                    min="1"
                    max="10"
                    value={item.quantity}
                    onChange={(e) =>
                      updateMutation.mutate({ itemId: item.id, quantity: Number(e.target.value) })
                    }
                    className="quantity-input"
                  />
                  <button
                    onClick={() => removeMutation.mutate(item.id)}
                    className="btn-remove"
                  >
                    Remove
                  </button>
                </div>

                <div className="item-total">
                  ${item.totalPrice.toFixed(2)}
                </div>
              </div>
            ))}
          </div>

          <div className="cart-summary">
            <h2>Order Summary</h2>
            <div className="summary-row">
              <span>Subtotal:</span>
              <span>${cart.subtotal.toFixed(2)}</span>
            </div>
            <div className="summary-row">
              <span>Shipping:</span>
              <span>Calculated at checkout</span>
            </div>
            <div className="summary-row total">
              <span>Total:</span>
              <span>${cart.subtotal.toFixed(2)}</span>
            </div>
            <Link to="/checkout" className="btn btn-checkout">
              Proceed to Checkout
            </Link>
          </div>
        </div>
      </div>
    </div>
  );
};

export default CartPage;
