# Testing Cheat Sheet - Quick Reference

Quick reference for testing commands, patterns, and best practices.

---

## 🚀 QUICK START COMMANDS

### Backend Unit Tests (.NET)
```powershell
# Navigate to backend
cd backend

# Run all tests
dotnet test

# Run with detailed output
dotnet test --logger "console;verbosity=detailed"

# Run specific test class
dotnet test --filter "ProductServiceTests"

# Run specific test method
dotnet test --filter "GetProductByIdAsync_WithValidId_ReturnsProduct"

# Run with coverage
dotnet test /p:CollectCoverage=true

# Watch mode (re-run on file change)
dotnet watch test
```

### Frontend Unit Tests (Jest)
```powershell
# Navigate to frontend
cd frontend

# Run tests in watch mode
npm test

# Run all tests once
npm test -- --watchAll=false

# Run with coverage
npm test -- --coverage

# Run specific test file
npm test ProductCard

# Run tests matching pattern
npm test -- --testNamePattern="renders correctly"

# Update snapshots
npm test -- -u

# Clear cache
npm test -- --clearCache
```

### E2E Tests (Playwright)
```powershell
# Navigate to e2e-tests
cd e2e-tests

# Interactive UI mode (BEST for learning!)
npm run test:ui

# Run in headed mode (see browser)
npm run test:headed

# Run headless (CI mode)
npm test

# Run specific test file
npx playwright test auth.spec.ts

# Run in debug mode
npx playwright test --debug

# Run with specific browser
npx playwright test --project=chromium
npx playwright test --project=firefox
npx playwright test --project=webkit

# Generate HTML report
npm run test:report

# Record new test
npx playwright codegen http://localhost:3000
```

### Performance Tests (JMeter)
```powershell
# GUI mode (building tests)
jmeter -t performance-tests/load-test.jmx

# CLI mode (running tests)
jmeter -n -t performance-tests/load-test.jmx -l results.jtl

# Generate HTML report
jmeter -n -t performance-tests/load-test.jmx -l results.jtl -e -o report/

# Open GUI
jmeter

# Check version
jmeter --version
```

---

## 📝 TEST PATTERNS

### Unit Test Pattern (AAA)

```csharp
[Fact]
public async Task MethodName_Scenario_ExpectedBehavior()
{
    // Arrange - Set up test data
    var product = new Product { Id = 1, Name = "Test" };
    _mockRepository.Setup(x => x.GetAsync(1))
        .ReturnsAsync(product);
    
    // Act - Execute the method under test
    var result = await _service.GetProductAsync(1);
    
    // Assert - Verify the result
    result.Should().NotBeNull();
    result.Name.Should().Be("Test");
}
```

### Frontend Component Test

```typescript
describe('ComponentName', () => {
  it('should render correctly', () => {
    // Arrange
    const props = { title: 'Test' };
    
    // Act
    render(<Component {...props} />);
    
    // Assert
    expect(screen.getByText('Test')).toBeInTheDocument();
  });
});
```

### E2E Test Pattern

```typescript
test('should complete user flow', async ({ page }) => {
  // Navigate
  await page.goto('/path');
  
  // Interact
  await page.fill('input[name="email"]', 'test@test.com');
  await page.click('button[type="submit"]');
  
  // Assert
  await expect(page).toHaveURL('/success');
  await expect(page.locator('.message')).toBeVisible();
});
```

---

## 🎯 COMMON ASSERTIONS

### FluentAssertions (.NET)
```csharp
// Equality
result.Should().Be(expected);
result.Should().NotBe(unexpected);

// Null checks
result.Should().BeNull();
result.Should().NotBeNull();

// Collections
list.Should().HaveCount(3);
list.Should().Contain(item);
list.Should().BeEmpty();
list.Should().NotContain(item);

// Numbers
number.Should().BeGreaterThan(5);
number.Should().BeLessThan(10);
number.Should().BeInRange(1, 10);

// Strings
text.Should().StartWith("Hello");
text.Should().EndWith("World");
text.Should().Contain("test");
text.Should().BeNullOrEmpty();

// Exceptions
Action act = () => method();
act.Should().Throw<Exception>()
   .WithMessage("Error message");

// Async
await action.Should().ThrowAsync<Exception>();
```

### Jest / React Testing Library
```typescript
// Basic matchers
expect(value).toBe(expected);
expect(value).toEqual(expected);  // Deep equality
expect(value).not.toBe(unexpected);

// Truthiness
expect(value).toBeTruthy();
expect(value).toBeFalsy();
expect(value).toBeNull();
expect(value).toBeUndefined();
expect(value).toBeDefined();

// Numbers
expect(value).toBeGreaterThan(3);
expect(value).toBeLessThan(5);
expect(value).toBeCloseTo(0.3);

// Strings
expect(text).toMatch(/pattern/);
expect(text).toContain('substring');

// Arrays
expect(array).toContain(item);
expect(array).toHaveLength(3);

// Objects
expect(obj).toHaveProperty('key');
expect(obj).toMatchObject({ key: 'value' });

// DOM (jest-dom)
expect(element).toBeInTheDocument();
expect(element).toBeVisible();
expect(element).toHaveTextContent('text');
expect(element).toHaveAttribute('href', '/path');
expect(input).toHaveValue('text');
expect(checkbox).toBeChecked();
```

### Playwright
```typescript
// URL assertions
await expect(page).toHaveURL('/path');
await expect(page).toHaveURL(/regex/);

// Element assertions
await expect(locator).toBeVisible();
await expect(locator).toBeHidden();
await expect(locator).toBeEnabled();
await expect(locator).toBeDisabled();
await expect(locator).toHaveText('text');
await expect(locator).toContainText('partial');
await expect(locator).toHaveAttribute('name', 'value');
await expect(locator).toHaveClass('class-name');
await expect(locator).toHaveCount(3);

// Value assertions
await expect(input).toHaveValue('text');
await expect(checkbox).toBeChecked();
```

---

## 🔧 MOCKING PATTERNS

### Moq (.NET)
```csharp
// Setup method return value
_mock.Setup(x => x.GetAsync(It.IsAny<int>()))
     .ReturnsAsync(product);

// Setup with specific argument
_mock.Setup(x => x.GetAsync(1))
     .ReturnsAsync(product);

// Setup to throw exception
_mock.Setup(x => x.DeleteAsync(It.IsAny<int>()))
     .ThrowsAsync(new Exception("Error"));

// Verify method was called
_mock.Verify(x => x.SaveChangesAsync(), Times.Once);

// Verify with specific argument
_mock.Verify(x => x.DeleteAsync(1), Times.Exactly(2));

// Verify never called
_mock.Verify(x => x.GetAsync(It.IsAny<int>()), Times.Never);
```

### Jest Mocks
```typescript
// Mock function
const mockFn = jest.fn();
mockFn.mockReturnValue('value');
mockFn.mockResolvedValue('async value');
mockFn.mockRejectedValue(new Error('error'));

// Verify calls
expect(mockFn).toHaveBeenCalled();
expect(mockFn).toHaveBeenCalledTimes(2);
expect(mockFn).toHaveBeenCalledWith('arg1', 'arg2');

// Mock module
jest.mock('../services/authService');
import { authService } from '../services/authService';
(authService.login as jest.Mock).mockResolvedValue(user);

// Mock localStorage
const localStorageMock = {
  getItem: jest.fn(),
  setItem: jest.fn(),
  clear: jest.fn()
};
global.localStorage = localStorageMock as any;

// Spy on method
const spy = jest.spyOn(object, 'method');
spy.mockReturnValue('value');
expect(spy).toHaveBeenCalled();
spy.mockRestore();
```

### Playwright API Mocking
```typescript
// Mock API route
await page.route('**/api/products', route => {
  route.fulfill({
    status: 200,
    contentType: 'application/json',
    body: JSON.stringify([{ id: 1, name: 'Product' }])
  });
});

// Mock with delay
await page.route('**/api/slow', route => {
  setTimeout(() => route.fulfill({ body: 'data' }), 3000);
});

// Abort request
await page.route('**/api/blocked', route => route.abort());

// Continue with modifications
await page.route('**/api/users', route => {
  route.continue({ headers: { ...route.request().headers(), 'Authorization': 'Bearer token' }});
});
```

---

## 🎨 SELECTORS CHEAT SHEET

### Playwright Selectors
```typescript
// By text
page.locator('text=Login');
page.getByText('Login');

// By role
page.getByRole('button', { name: 'Submit' });
page.getByRole('textbox', { name: 'Email' });
page.getByRole('link', { name: 'Home' });

// By label
page.getByLabel('Email address');

// By placeholder
page.getByPlaceholder('Enter email');

// By test ID
page.getByTestId('submit-button');

// CSS selector
page.locator('#id');
page.locator('.class');
page.locator('button.primary');

// XPath
page.locator('xpath=//button[@type="submit"]');

// Chaining
page.locator('.container').locator('button').first();
page.locator('button').nth(2);
page.locator('button').last();
```

### React Testing Library Queries
```typescript
// By role (PREFERRED)
screen.getByRole('button', { name: /submit/i });
screen.getByRole('textbox', { name: /email/i });

// By label text
screen.getByLabelText(/email address/i);

// By placeholder
screen.getByPlaceholderText(/enter email/i);

// By text
screen.getByText(/login/i);

// By display value
screen.getByDisplayValue('current value');

// By test ID (last resort)
screen.getByTestId('custom-element');

// Query variants
getBy...     // Throws if not found
queryBy...   // Returns null if not found
findBy...    // Async, waits for element

// Multiple elements
getAllBy...
queryAllBy...
findAllBy...
```

---

## 📊 CODE COVERAGE

### Generate Coverage Reports

**Backend (.NET)**
```powershell
# Basic coverage
dotnet test /p:CollectCoverage=true

# Detailed report
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover

# HTML report (requires ReportGenerator)
dotnet tool install -g dotnet-reportgenerator-globaltool
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura
reportgenerator -reports:**/coverage.cobertura.xml -targetdir:coverage-report
```

**Frontend (Jest)**
```powershell
# Generate coverage
npm test -- --coverage

# Coverage with specific threshold
npm test -- --coverage --coverageThreshold='{"global":{"branches":80,"functions":80,"lines":80}}'

# Open HTML report
start coverage/lcov-report/index.html
```

### Reading Coverage Reports
```
File         | % Stmts | % Branch | % Funcs | % Lines |
-------------|---------|----------|---------|---------|
ProductCard  |   95.00 |    80.00 |  100.00 |   94.44 |
AuthService  |   70.00 |    60.00 |   75.00 |   70.00 |
```

- **Stmts**: Statement coverage
- **Branch**: Branch/decision coverage (if/else)
- **Funcs**: Function coverage
- **Lines**: Line coverage

---

## 🐛 DEBUGGING TESTS

### Debug Backend Tests
```powershell
# Visual Studio
# Set breakpoint → Right-click test → Debug Test

# VS Code
# Add to launch.json:
{
  "name": ".NET Core Attach",
  "type": "coreclr",
  "request": "attach"
}
```

### Debug Frontend Tests
```powershell
# Add debugger statement
test('my test', () => {
  debugger;
  expect(true).toBe(true);
});

# Run in debug mode
node --inspect-brk node_modules/.bin/jest --runInBand
```

### Debug Playwright Tests
```powershell
# Debug mode with Playwright Inspector
npx playwright test --debug

# Debug specific test
npx playwright test auth.spec.ts --debug

# Headed + slow motion
npx playwright test --headed --slow-mo=1000

# Pause test
await page.pause();  // Add in test code
```

---

## 📋 TEST DATA PATTERNS

### Factory Pattern
```typescript
// factories/userFactory.ts
export const createUser = (overrides = {}) => ({
  id: Math.random().toString(),
  email: `test${Date.now()}@test.com`,
  firstName: 'John',
  lastName: 'Doe',
  ...overrides
});

// Usage
const user = createUser({ email: 'specific@test.com' });
```

### Builder Pattern
```csharp
public class ProductBuilder
{
    private Product _product = new();
    
    public ProductBuilder WithName(string name)
    {
        _product.Name = name;
        return this;
    }
    
    public ProductBuilder WithPrice(decimal price)
    {
        _product.Price = price;
        return this;
    }
    
    public Product Build() => _product;
}

// Usage
var product = new ProductBuilder()
    .WithName("Test Product")
    .WithPrice(29.99m)
    .Build();
```

### Fixture Files
```typescript
// fixtures/products.json
[
  { "id": 1, "name": "Product 1", "price": 29.99 },
  { "id": 2, "name": "Product 2", "price": 39.99 }
]

// tests/products.test.ts
import products from '../fixtures/products.json';

test('renders products', () => {
  render(<ProductList products={products} />);
});
```

---

## ⚡ PERFORMANCE OPTIMIZATION

### Parallel Test Execution

**Playwright**
```typescript
// playwright.config.ts
export default defineConfig({
  fullyParallel: true,
  workers: process.env.CI ? 1 : undefined,
});

// Force sequential
test.describe.serial('Sequential tests', () => {
  test('test 1', async () => {});
  test('test 2', async () => {});
});
```

**Jest**
```json
{
  "jest": {
    "maxWorkers": "50%"
  }
}
```

**dotnet test**
```powershell
dotnet test --parallel
```

### Skip/Only Tests
```typescript
// Jest/Playwright
test.skip('skip this test', () => {});
test.only('run only this test', () => {});

// xUnit
[Fact(Skip = "Not implemented yet")]
```

---

## 🔄 CI/CD INTEGRATION

### GitHub Actions
```yaml
# .github/workflows/test.yml
name: Tests

on: [push, pull_request]

jobs:
  backend-tests:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v3
      - uses: actions/setup-dotnet@v3
        with:
          dotnet-version: '8.0.x'
      - run: dotnet test
  
  frontend-tests:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v3
      - uses: actions/setup-node@v3
      - run: npm ci
      - run: npm test -- --coverage
  
  e2e-tests:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v3
      - uses: actions/setup-node@v3
      - run: npm ci
      - run: npx playwright install --with-deps
      - run: npm run test:e2e
```

---

## 🎓 BEST PRACTICES CHECKLIST

### ✅ DO
- [ ] Use descriptive test names
- [ ] Follow AAA pattern (Arrange, Act, Assert)
- [ ] Keep tests independent
- [ ] Test behavior, not implementation
- [ ] Use meaningful assertions
- [ ] Mock external dependencies
- [ ] Clean up after tests
- [ ] Run tests in CI/CD
- [ ] Review test code like production code
- [ ] Keep tests fast

### ❌ DON'T
- [ ] Don't test private methods
- [ ] Don't use fixed waits (sleep/timeout)
- [ ] Don't share state between tests
- [ ] Don't test framework code
- [ ] Don't ignore failing tests
- [ ] Don't over-mock
- [ ] Don't aim for 100% coverage
- [ ] Don't commit commented-out tests
- [ ] Don't write flaky tests
- [ ] Don't skip test reviews

---

## 📖 QUICK REFERENCE LINKS

### Official Documentation
- [Playwright Docs](https://playwright.dev/)
- [Jest Docs](https://jestjs.io/)
- [React Testing Library](https://testing-library.com/react)
- [xUnit Docs](https://xunit.net/)
- [Moq Quickstart](https://github.com/moq/moq4/wiki/Quickstart)
- [FluentAssertions](https://fluentassertions.com/)
- [JMeter Docs](https://jmeter.apache.org/usermanual/)

### Tools & Extensions
- [Playwright VS Code Extension](https://marketplace.visualstudio.com/items?itemName=ms-playwright.playwright)
- [Jest Runner](https://marketplace.visualstudio.com/items?itemName=firsttris.vscode-jest-runner)
- [.NET Core Test Explorer](https://marketplace.visualstudio.com/items?itemName=formulahendry.dotnet-test-explorer)

---

## 🆘 TROUBLESHOOTING

### Common Issues

**"Test timed out"**
```typescript
// Increase timeout
test('slow test', async () => {}, { timeout: 60000 });

// Playwright config
export default defineConfig({
  timeout: 30000,
  expect: { timeout: 10000 }
});
```

**"Element not found"**
```typescript
// Add explicit wait
await expect(page.locator('.element')).toBeVisible();

// Use better selector
await page.getByRole('button', { name: 'Submit' });
```

**"Tests pass locally but fail in CI"**
- Check for hardcoded URLs/ports
- Ensure test isolation
- Check timezone/locale differences
- Verify dependencies are installed

**"Flaky tests"**
- Remove fixed waits
- Ensure proper cleanup
- Check for race conditions
- Use retry logic strategically

---

**🎯 Bookmark this page for quick reference while coding tests!**
