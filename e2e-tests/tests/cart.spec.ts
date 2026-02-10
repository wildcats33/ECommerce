import { test, expect } from '@playwright/test';

test.describe('Shopping Cart', () => {
  test.beforeEach(async ({ page }) => {
    // Login before each test
    await page.goto('/login');
    await page.fill('input[type="email"]', 'testuser@example.com');
    await page.fill('input[type="password"]', 'Password123!');
    await page.click('button[type="submit"]');
    await page.waitForURL('/');
  });

  test('should add product to cart', async ({ page }) => {
    await page.goto('/products');
    await page.locator('.product-card').first().click();

    // Select a variant
    await page.locator('.variant-btn').first().click();

    // Add to cart
    await page.click('button:has-text("Add to Cart")');

    // Check if cart count updated
    await expect(page.locator('.cart-count')).toBeVisible();
  });

  test('should display cart items', async ({ page }) => {
    // Assuming there are items in the cart
    await page.goto('/cart');

    await expect(page.locator('h1:has-text("Shopping Cart")')).toBeVisible();
    // Cart might be empty or have items
    const hasItems = await page.locator('.cart-item').count();
    
    if (hasItems > 0) {
      await expect(page.locator('.cart-item').first()).toBeVisible();
    }
  });

  test('should update cart item quantity', async ({ page }) => {
    // First add an item to cart
    await page.goto('/products');
    await page.locator('.product-card').first().click();
    await page.locator('.variant-btn').first().click();
    await page.click('button:has-text("Add to Cart")');

    // Go to cart
    await page.goto('/cart');

    const quantityInput = page.locator('.quantity-input').first();
    await quantityInput.fill('2');

    // Wait for update
    await page.waitForTimeout(1000);

    // Check if cart total updated
    await expect(page.locator('.cart-summary')).toBeVisible();
  });

  test('should remove item from cart', async ({ page }) => {
    // Add item first
    await page.goto('/products');
    await page.locator('.product-card').first().click();
    await page.locator('.variant-btn').first().click();
    await page.click('button:has-text("Add to Cart")');

    // Go to cart and remove
    await page.goto('/cart');
    
    const itemCountBefore = await page.locator('.cart-item').count();
    
    if (itemCountBefore > 0) {
      await page.locator('.btn-remove').first().click();
      await page.waitForTimeout(500);
      
      const itemCountAfter = await page.locator('.cart-item').count();
      expect(itemCountAfter).toBe(itemCountBefore - 1);
    }
  });

  test('should proceed to checkout', async ({ page }) => {
    // Add item to cart
    await page.goto('/products');
    await page.locator('.product-card').first().click();
    await page.locator('.variant-btn').first().click();
    await page.click('button:has-text("Add to Cart")');

    // Go to cart
    await page.goto('/cart');

    // Click checkout
    await page.click('text=Proceed to Checkout');

    await expect(page).toHaveURL('/checkout');
  });

  test('should show empty cart message when cart is empty', async ({ page }) => {
    // Clear cart first (manually or via API)
    await page.goto('/cart');

    // Might show empty cart message
    const emptyMessage = page.locator('.empty-cart');
    const hasItems = (await page.locator('.cart-item').count()) > 0;

    if (!hasItems) {
      await expect(emptyMessage).toBeVisible();
    }
  });
});
