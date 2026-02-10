import { test, expect } from '@playwright/test';

test.describe('Navigation and UI', () => {
  test('should navigate through main menu', async ({ page }) => {
    await page.goto('/');

    // Test main navigation
    await page.click('text=Men');
    await expect(page).toHaveURL(/category=men/);

    await page.click('text=Women');
    await expect(page).toHaveURL(/category=women/);

    await page.click('text=Kids');
    await expect(page).toHaveURL(/category=kids/);
  });

  test('should have responsive header', async ({ page }) => {
    await page.goto('/');

    const header = page.locator('.header');
    await expect(header).toBeVisible();

    await expect(page.locator('.logo h1')).toHaveText('ApparelStore');
  });

  test('should display footer with links', async ({ page }) => {
    await page.goto('/');

    const footer = page.locator('.footer');
    await expect(footer).toBeVisible();

    await expect(footer.locator('text=About Us')).toBeVisible();
    await expect(footer.locator('text=Customer Service')).toBeVisible();
  });

  test('should be accessible with keyboard navigation', async ({ page }) => {
    await page.goto('/products');

    // Tab through first few elements
    await page.keyboard.press('Tab');
    await page.keyboard.press('Tab');
    await page.keyboard.press('Tab');

    // Should be able to focus elements
    const focusedElement = await page.evaluate(() => document.activeElement?.tagName);
    expect(focusedElement).toBeTruthy();
  });
});
