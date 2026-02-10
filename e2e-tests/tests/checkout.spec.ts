import { test, expect } from '@playwright/test';

test.describe('Order Flow', () => {
  test.beforeEach(async ({ page }) => {
    // Login before each test
    await page.goto('/login');
    await page.fill('input[type="email"]', 'testuser@example.com');
    await page.fill('input[type="password"]', 'Password123!');
    await page.click('button[type="submit"]');
    await page.waitForURL('/');
  });

  test('should complete full checkout flow', async ({ page }) => {
    // Add product to cart
    await page.goto('/products');
    await page.locator('.product-card').first().click();
    await page.locator('.variant-btn').first().click();
    await page.click('button:has-text("Add to Cart")');

    // Proceed to checkout
    await page.goto('/cart');
    await page.click('text=Proceed to Checkout');

    await expect(page).toHaveURL('/checkout');
    await expect(page.locator('h1:has-text("Checkout")')).toBeVisible();

    // In a real scenario, this would include address selection and payment
  });

  test('should view order history', async ({ page }) => {
    await page.goto('/orders');

    await expect(page.locator('h1:has-text("My Orders")')).toBeVisible();
    // Orders page should be accessible
  });

  test('should display user profile', async ({ page }) => {
    await page.goto('/profile');

    await expect(page.locator('h1:has-text("My Profile")')).toBeVisible();
  });
});
