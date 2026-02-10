import { Link } from 'react-router-dom';
import { Product } from '../types';
import './ProductCard.css';

interface ProductCardProps {
  product: Product;
}

const ProductCard = ({ product }: ProductCardProps) => {
  const displayPrice = product.salePrice || product.price;
  const hasDiscount = !!product.salePrice;
  const primaryImage = product.images.find(img => img.isPrimary) || product.images[0];

  return (
    <Link to={`/products/${product.id}`} className="product-card">
      <div className="product-image">
        {primaryImage && (
          <img src={primaryImage.imageUrl} alt={primaryImage.altText || product.name} />
        )}
        {hasDiscount && (
          <span className="discount-badge">
            SALE
          </span>
        )}
      </div>
      
      <div className="product-info">
        <h3 className="product-name">{product.name}</h3>
        <p className="product-brand">{product.brand}</p>
        
        <div className="product-price">
          <span className="current-price">${displayPrice.toFixed(2)}</span>
          {hasDiscount && (
            <span className="original-price">${product.price.toFixed(2)}</span>
          )}
        </div>

        {product.reviewCount > 0 && (
          <div className="product-rating">
            <span className="rating-stars">★</span>
            <span>{product.averageRating.toFixed(1)}</span>
            <span className="review-count">({product.reviewCount})</span>
          </div>
        )}
      </div>
    </Link>
  );
};

export default ProductCard;
