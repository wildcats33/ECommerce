import { useQuery, useMutation } from '@tanstack/react-query';
import { useParams } from 'react-router-dom';
import { useState } from 'react';
import { productService } from '../services/productService';
import { cartService } from '../services/cartService';
import { useCartStore } from '../store/cartStore';
import { ProductVariant } from '../types';
import './ProductDetailPage.css';

const ProductDetailPage = () => {
  const { id } = useParams<{ id: string }>();
  const [selectedVariant, setSelectedVariant] = useState<ProductVariant | null>(null);
  const [quantity, setQuantity] = useState(1);
  const setCart = useCartStore((state) => state.setCart);

  const { data: product, isLoading } = useQuery({
    queryKey: ['product', id],
    queryFn: () => productService.getById(Number(id)),
    enabled: !!id,
  });

  const addToCartMutation = useMutation({
    mutationFn: ({ variantId, qty }: { variantId: number; qty: number }) =>
      cartService.addItem(variantId, qty),
    onSuccess: (cart) => {
      setCart(cart);
      alert('Added to cart!');
    },
  });

  const handleAddToCart = () => {
    if (selectedVariant) {
      addToCartMutation.mutate({ variantId: selectedVariant.id, qty: quantity });
    }
  };

  if (isLoading) return <div className="loading">Loading...</div>;
  if (!product) return <div className="error">Product not found</div>;

  const displayPrice = product.salePrice || product.price;
  const primaryImage = product.images.find(img => img.isPrimary) || product.images[0];

  return (
    <div className="product-detail-page">
      <div className="container">
        <div className="product-detail">
          <div className="product-images">
            {primaryImage && (
              <img src={primaryImage.imageUrl} alt={product.name} className="main-image" />
            )}
            <div className="thumbnail-gallery">
              {product.images.map((image) => (
                <img
                  key={image.id}
                  src={image.imageUrl}
                  alt={image.altText || product.name}
                  className="thumbnail"
                />
              ))}
            </div>
          </div>

          <div className="product-details">
            <h1>{product.name}</h1>
            <p className="brand">{product.brand}</p>

            <div className="price">
              <span className="current-price">${displayPrice.toFixed(2)}</span>
              {product.salePrice && (
                <span className="original-price">${product.price.toFixed(2)}</span>
              )}
            </div>

            <p className="description">{product.description}</p>

            <div className="variant-selection">
              <label>Select Size & Color:</label>
              <div className="variants">
                {product.variants.map((variant) => (
                  <button
                    key={variant.id}
                    className={`variant-btn ${selectedVariant?.id === variant.id ? 'selected' : ''}`}
                    onClick={() => setSelectedVariant(variant)}
                    disabled={variant.stockQuantity === 0}
                  >
                    {variant.size} - {variant.color}
                    {variant.stockQuantity === 0 && ' (Out of Stock)'}
                  </button>
                ))}
              </div>
            </div>

            <div className="quantity-selector">
              <label>Quantity:</label>
              <input
                type="number"
                min="1"
                max="10"
                value={quantity}
                onChange={(e) => setQuantity(Number(e.target.value))}
              />
            </div>

            <button
              className="btn btn-add-to-cart"
              onClick={handleAddToCart}
              disabled={!selectedVariant || addToCartMutation.isPending}
            >
              {addToCartMutation.isPending ? 'Adding...' : 'Add to Cart'}
            </button>

            <div className="product-info">
              <p><strong>Material:</strong> {product.material}</p>
              <p><strong>Care Instructions:</strong> {product.careInstructions}</p>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default ProductDetailPage;
