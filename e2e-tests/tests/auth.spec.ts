import { test, expect } from '@playwright/test';

test.describe('User Authentication', () => {
  test('should allow user to register', async ({ page }) => {
    await page.goto('/register');

    await page.fill('input[name="firstName"]', 'John');
    await page.fill('input[name="lastName"]', 'Doe');
    await page.fill('input[name="email"]', `test${Date.now()}@example.com`);
    await page.fill('input[name="password"]', 'Password123!');
    await page.fill('input[name="confirmPassword"]', 'Password123!');

    await page.click('button[type="submit"]');

    // Should redirect to home page after successful registration
    await expect(page).toHaveURL('/');
  });

  test('should show error for password mismatch', async ({ page }) => {
    await page.goto('/register');

    await page.fill('input[name="firstName"]', 'John');
    await page.fill('input[name="lastName"]', 'Doe');
    await page.fill('input[name="email"]', 'test@example.com');
    await page.fill('input[name="password"]', 'Password123!');
    await page.fill('input[name="confirmPassword"]', 'DifferentPassword');

    await page.click('button[type="submit"]');

    await expect(page.locator('.error-message')).toContainText('do not match');
  });

  test('should allow user to login', async ({ page }) => {
    // Assuming a test user exists
    await page.goto('/login');

    await page.fill('input[type="email"]', 'testuser@example.com');
    await page.fill('input[type="password"]', 'Password123!');

    await page.click('button[type="submit"]');

    // Should show user's name in header after login
    await expect(page.locator('text=Logout')).toBeVisible();
  });

  test('should show error for invalid credentials', async ({ page }) => {
    await page.goto('/login');

    await page.fill('input[type="email"]', 'invalid@example.com');
    await page.fill('input[type="password"]', 'wrongpassword');

    await page.click('button[type="submit"]');

    await expect(page.locator('.error-message')).toBeVisible();
  });

  test('should allow user to logout', async ({ page }) => {
    // Login first
    await page.goto('/login');
    await page.fill('input[type="email"]', 'testuser@example.com');
    await page.fill('input[type="password"]', 'Password123!');
    await page.click('button[type="submit"]');

    // Logout
    await page.click('text=Logout');

    // Should show login link again
    await expect(page.locator('text=Login')).toBeVisible();
  });
});
