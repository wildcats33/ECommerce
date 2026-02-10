import { test, expect } from '@playwright/test';

test.describe('Product Browsing', () => {
  test('should display featured products on homepage', async ({ page }) => {
    await page.goto('/');

    await expect(page.locator('h2:has-text("Featured Products")')).toBeVisible();
    
    const productCards = page.locator('.product-card');
    await expect(productCards.first()).toBeVisible();
  });

  test('should navigate to product list page', async ({ page }) => {
    await page.goto('/');

    await page.click('text=Shop');

    await expect(page).toHaveURL('/products');
    await expect(page.locator('h1:has-text("All Products")')).toBeVisible();
  });

  test('should search for products', async ({ page }) => {
    await page.goto('/products');

    const searchInput = page.locator('.search-input');
    await searchInput.fill('shirt');

    // Wait for search results to update
    await page.waitForTimeout(500);

    const results = page.locator('.product-card');
    await expect(results.first()).toBeVisible();
  });

  test('should view product details', async ({ page }) => {
    await page.goto('/products');

    // Click on first product
    await page.locator('.product-card').first().click();

    // Should show product detail page
    await expect(page.locator('.product-detail')).toBeVisible();
    await expect(page.locator('button:has-text("Add to Cart")')).toBeVisible();
  });

  test('should display product information correctly', async ({ page }) => {
    await page.goto('/products');
    await page.locator('.product-card').first().click();

    await expect(page.locator('.product-details h1')).toBeVisible();
    await expect(page.locator('.price')).toBeVisible();
    await expect(page.locator('.description')).toBeVisible();
    await expect(page.locator('.variant-selection')).toBeVisible();
  });
});
