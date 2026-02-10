import { render, screen } from '@testing-library/react';
import { BrowserRouter } from 'react-router-dom';
import { Product } from '../types';
import ProductCard from '../components/ProductCard';

const mockProduct: Product = {
  id: 1,
  name: 'Test Product',
  description: 'Test description',
  brand: 'Test Brand',
  price: 29.99,
  salePrice: 24.99,
  sku: 'TEST123',
  material: 'Cotton',
  careInstructions: 'Machine wash',
  gender: 'Unisex',
  averageRating: 4.5,
  reviewCount: 10,
  variants: [],
  images: [
    {
      id: 1,
      imageUrl: 'https://example.com/image.jpg',
      altText: 'Test Product',
      isPrimary: true,
    },
  ],
};

describe('ProductCard', () => {
  it('renders product information correctly', () => {
    render(
      <BrowserRouter>
        <ProductCard product={mockProduct} />
      </BrowserRouter>
    );

    expect(screen.getByText('Test Product')).toBeInTheDocument();
    expect(screen.getByText('Test Brand')).toBeInTheDocument();
    expect(screen.getByText('$24.99')).toBeInTheDocument();
  });

  it('displays sale badge when product has sale price', () => {
    render(
      <BrowserRouter>
        <ProductCard product={mockProduct} />
      </BrowserRouter>
    );

    expect(screen.getByText('SALE')).toBeInTheDocument();
  });

  it('displays rating when product has reviews', () => {
    render(
      <BrowserRouter>
        <ProductCard product={mockProduct} />
      </BrowserRouter>
    );

    expect(screen.getByText('4.5')).toBeInTheDocument();
    expect(screen.getByText('(10)')).toBeInTheDocument();
  });

  it('does not display sale badge when no sale price', () => {
    const productWithoutSale = { ...mockProduct, salePrice: undefined };
    
    render(
      <BrowserRouter>
        <ProductCard product={productWithoutSale} />
      </BrowserRouter>
    );

    expect(screen.queryByText('SALE')).not.toBeInTheDocument();
  });
});
