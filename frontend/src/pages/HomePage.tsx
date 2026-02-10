import { useQuery } from '@tanstack/react-query';
import { productService } from '../services/productService';
import ProductCard from '../components/ProductCard';
import './HomePage.css';

const HomePage = () => {
  const { data: featuredProducts, isLoading } = useQuery({
    queryKey: ['featuredProducts'],
    queryFn: () => productService.getFeatured(8),
  });

  return (
    <div className="homepage">
      <section className="hero">
        <div className="container">
          <h1>Welcome to ApparelStore</h1>
          <p>Discover the latest trends in fashion</p>
          <button className="btn btn-primary">Shop Now</button>
        </div>
      </section>

      <section className="featured-products">
        <div className="container">
          <h2>Featured Products</h2>
          
          {isLoading ? (
            <div className="loading">Loading...</div>
          ) : (
            <div className="product-grid">
              {featuredProducts?.map((product) => (
                <ProductCard key={product.id} product={product} />
              ))}
            </div>
          )}
        </div>
      </section>

      <section className="categories">
        <div className="container">
          <h2>Shop by Category</h2>
          <div className="category-grid">
            <div className="category-card">
              <h3>Men's Clothing</h3>
            </div>
            <div className="category-card">
              <h3>Women's Clothing</h3>
            </div>
            <div className="category-card">
              <h3>Kids' Clothing</h3>
            </div>
            <div className="category-card">
              <h3>Accessories</h3>
            </div>
          </div>
        </div>
      </section>
    </div>
  );
};

export default HomePage;
