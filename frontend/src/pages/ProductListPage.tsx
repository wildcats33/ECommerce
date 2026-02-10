import { useQuery } from '@tanstack/react-query';
import { useState } from 'react';
import { productService } from '../services/productService';
import ProductCard from '../components/ProductCard';
import './ProductListPage.css';

const ProductListPage = () => {
  const [searchQuery, setSearchQuery] = useState('');

  const { data: products, isLoading } = useQuery({
    queryKey: ['products'],
    queryFn: () => productService.getAll(),
  });

  const filteredProducts = products?.filter((product) =>
    searchQuery === ''
      ? true
      : product.name.toLowerCase().includes(searchQuery.toLowerCase()) ||
        product.brand.toLowerCase().includes(searchQuery.toLowerCase())
  );

  return (
    <div className="product-list-page">
      <div className="container">
        <h1>All Products</h1>

        <div className="search-bar">
          <input
            type="text"
            placeholder="Search products..."
            value={searchQuery}
            onChange={(e) => setSearchQuery(e.target.value)}
            className="search-input"
          />
        </div>

        {isLoading ? (
          <div className="loading">Loading products...</div>
        ) : (
          <>
            <div className="results-count">
              {filteredProducts?.length} products found
            </div>
            <div className="product-grid">
              {filteredProducts?.map((product) => (
                <ProductCard key={product.id} product={product} />
              ))}
            </div>
          </>
        )}
      </div>
    </div>
  );
};

export default ProductListPage;
