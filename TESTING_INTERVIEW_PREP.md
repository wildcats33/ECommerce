# Testing Career Interview Preparation Guide

## 📋 Common Testing Interview Questions & Answers

This guide will help you prepare for QA Engineer, SDET (Software Developer Engineer in Test), and Test Automation Engineer interviews.

---

## PART 1: FUNDAMENTAL CONCEPTS

### Q1: What is the difference between Unit, Integration, and E2E testing?

**Answer:**
- **Unit Testing**: Tests individual components/functions in isolation. Fast, abundant, use mocks.
  - *Example*: Testing `calculateTotal()` function
  
- **Integration Testing**: Tests how multiple components work together.
  - *Example*: Testing `ProductService` with real database
  
- **E2E Testing**: Tests complete user workflows through the UI.
  - *Example*: User registration → login → checkout

**In this project:**
- Unit: [`backend/ApparelStore.Tests/Services/ProductServiceTests.cs`](backend/ApparelStore.Tests/Services/ProductServiceTests.cs)
- E2E: [`e2e-tests/tests/checkout.spec.ts`](e2e-tests/tests/checkout.spec.ts)

---

### Q2: Explain the Testing Pyramid

**Answer:**
The testing pyramid is a strategy for balancing test types:

```
     /\       E2E (UI) Tests
    /  \      - Fewest (10-20%)
   /____\     - Slowest, most expensive
  /      \    Integration Tests  
 /________\   - Medium (20-30%)
/          \  Unit Tests
/____________\ - Most (50-70%)
               - Fastest, cheapest
```

**Benefits:**
- Fast feedback (mostly unit tests)
- Lower maintenance cost
- Better test reliability

**Example from this project:**
- 20+ unit tests (backend + frontend)
- ~5 E2E test suites
- Balanced distribution

---

### Q3: What is Test-Driven Development (TDD)?

**Answer:**
TDD is a development approach: Write test → Make it pass → Refactor

**Red-Green-Refactor Cycle:**
1. **Red**: Write a failing test
2. **Green**: Write minimal code to pass
3. **Refactor**: Improve code while keeping tests green

**Example workflow:**
```csharp
// 1. RED - Write failing test
[Fact]
public async Task GetProductByIdAsync_WithValidId_ReturnsProduct()
{
    var result = await _productService.GetProductByIdAsync(1);
    result.Should().NotBeNull();
}

// 2. GREEN - Implement minimal code
public async Task<ProductDto?> GetProductByIdAsync(int id)
{
    return await _repository.GetAsync(id);
}

// 3. REFACTOR - Improve without breaking test
public async Task<ProductDto?> GetProductByIdAsync(int id)
{
    var product = await _repository.GetProductWithDetailsAsync(id);
    return _mapper.Map<ProductDto>(product);
}
```

**Benefits:**
- Better code design
- High code coverage
- Living documentation

---

### Q4: What is mocking and why is it important?

**Answer:**
**Mocking** creates fake objects to simulate dependencies during testing.

**Why?**
- Isolate unit under test
- Control test environment
- Avoid external dependencies (DB, APIs, file system)
- Fast execution

**Example from this project:**
```csharp
// Mock the repository
var _unitOfWorkMock = new Mock<IUnitOfWork>();

// Define behavior
_unitOfWorkMock
    .Setup(u => u.Products.GetProductWithDetailsAsync(1))
    .ReturnsAsync(expectedProduct);

// Test uses the mock, not real database
var result = await _productService.GetProductByIdAsync(1);
```

**Types of Test Doubles:**
- **Mock**: Verifies interactions (was method called?)
- **Stub**: Returns predefined values
- **Spy**: Records calls for later verification
- **Fake**: Simplified working implementation

---

### Q5: What is Code Coverage and what's a good target?

**Answer:**
**Code Coverage** measures the percentage of code executed by tests.

**Types:**
- **Line Coverage**: % of code lines executed
- **Branch Coverage**: % of decision paths (if/else)
- **Function Coverage**: % of functions called
- **Statement Coverage**: % of statements executed

**In this project:**
```powershell
# Backend
dotnet test /p:CollectCoverage=true

# Frontend
npm test -- --coverage
```

**Good Targets:**
- 70-80% overall coverage
- 90%+ for critical business logic
- **NOT 100%!** - Diminishing returns

**What NOT to do:**
- Chase 100% coverage
- Test getters/setters
- Test framework code
- Write tests just for metrics

---

## PART 2: TOOL-SPECIFIC QUESTIONS

### Q6: What are the key features of Playwright?

**Answer:**
- **Auto-waiting**: Waits for elements automatically
- **Cross-browser**: Chrome, Firefox, Safari, Edge
- **Mobile emulation**: Test mobile viewports
- **API testing**: Built-in request context
- **Parallel execution**: Fast test runs
- **Trace viewer**: Time-travel debugging
- **Codegen**: Record tests automatically

**Example from this project:**
```typescript
// Auto-waiting (no explicit waits needed)
await page.fill('input[type="email"]', 'test@example.com');
await page.click('button[type="submit"]');
await expect(page.locator('text=Welcome')).toBeVisible();

// Cross-browser testing
projects: [
  { name: 'chromium', use: { ...devices['Desktop Chrome'] } },
  { name: 'firefox', use: { ...devices['Desktop Firefox'] } },
]
```

**Playwright vs Selenium:**
| Feature | Playwright | Selenium |
|---------|-----------|----------|
| Auto-wait | ✅ Yes | ❌ No |
| API testing | ✅ Built-in | ❌ No |
| Speed | ⚡ Fast | 🐢 Slower |
| Setup | 🎯 Simple | 🔧 Complex |

---

### Q7: Explain Jest's testing lifecycle hooks

**Answer:**
Jest provides hooks to run code before/after tests:

```typescript
describe('ProductCard Tests', () => {
  
  beforeAll(() => {
    // Runs ONCE before all tests in this suite
    // Setup: Database connection, server start
  });

  beforeEach(() => {
    // Runs BEFORE each test
    // Setup: Reset state, clear mocks
  });

  afterEach(() => {
    // Runs AFTER each test
    // Cleanup: Clear localStorage, reset DOM
  });

  afterAll(() => {
    // Runs ONCE after all tests
    // Cleanup: Close connections, stop server
  });

  test('test 1', () => { /* ... */ });
  test('test 2', () => { /* ... */ });
});
```

**Execution Order:**
1. beforeAll
2. beforeEach → test1 → afterEach
3. beforeEach → test2 → afterEach
4. afterAll

**Example from this project:**
```typescript
describe('AuthService', () => {
  beforeEach(() => {
    localStorage.clear();  // Clean state for each test
  });

  it('stores token on login', () => { /* ... */ });
  it('removes token on logout', () => { /* ... */ });
});
```

---

### Q8: What is Page Object Model (POM)?

**Answer:**
**POM** is a design pattern that creates an object repository for web elements, separating test logic from page structure.

**Without POM (bad):**
```typescript
test('login', async ({ page }) => {
  await page.fill('#email', 'test@test.com');
  await page.fill('#password', 'pass123');
  await page.click('button.submit');
});

test('register', async ({ page }) => {
  await page.fill('#email', 'new@test.com');  // Duplicated selector
  await page.fill('#password', 'pass123');
  await page.click('button.submit');
});
```

**With POM (good):**
```typescript
// pages/LoginPage.ts
export class LoginPage {
  constructor(private page: Page) {}

  private emailInput = '#email';
  private passwordInput = '#password';
  private submitButton = 'button.submit';

  async login(email: string, password: string) {
    await this.page.fill(this.emailInput, email);
    await this.page.fill(this.passwordInput, password);
    await this.page.click(this.submitButton);
  }
}

// tests/auth.spec.ts
test('login', async ({ page }) => {
  const loginPage = new LoginPage(page);
  await loginPage.login('test@test.com', 'pass123');
});
```

**Benefits:**
- Reusability
- Maintainability (change selector once)
- Readability
- Separation of concerns

---

### Q9: How would you handle flaky tests?

**Answer:**
**Flaky tests** are tests that sometimes pass, sometimes fail.

**Common Causes:**
1. **Timing issues**: Race conditions, not waiting for elements
2. **Test dependencies**: Tests affect each other
3. **External dependencies**: Network, third-party APIs
4. **Test data**: Shared state, hardcoded IDs

**Solutions:**

**1. Proper Waiting:**
```typescript
// ❌ Bad - Fixed wait
await page.waitForTimeout(5000);  // Unreliable

// ✅ Good - Wait for condition
await page.waitForSelector('.product-loaded');
await expect(page.locator('.product')).toBeVisible();
```

**2. Test Isolation:**
```typescript
// ❌ Bad - Shared state
let userId = 1;
test('test 1', () => { userId++; });
test('test 2', () => { expect(userId).toBe(2); });  // Flaky!

// ✅ Good - Independent
test('test 1', () => { 
  const userId = generateUniqueId(); 
});
test('test 2', () => { 
  const userId = generateUniqueId(); 
});
```

**3. Retry Strategy (Playwright):**
```typescript
// playwright.config.ts
export default defineConfig({
  retries: process.env.CI ? 2 : 0,  // Retry in CI only
});
```

**4. Mock External Dependencies:**
```typescript
// ❌ Bad - Real API call (flaky network)
await fetch('https://external-api.com/data');

// ✅ Good - Mocked
await page.route('**/api/external', route => {
  route.fulfill({ body: JSON.stringify(mockData) });
});
```

---

### Q10: Explain performance testing metrics

**Answer:**
Key metrics when load testing with JMeter:

**1. Response Time**
- **Average**: Mean response time
- **Median (50th percentile)**: Middle value
- **90th percentile**: 90% of requests faster than this
- **95th/99th percentile**: Outlier detection
- **Target**: <200ms web, <1s mobile

**2. Throughput**
- Requests per second (RPS)
- Higher = better
- Example: 1000 RPS = 86.4M requests/day

**3. Error Rate**
- % of failed requests
- Target: <1%
- Causes: Timeouts, 500 errors, connection issues

**4. Concurrent Users**
- Number of simultaneous users
- Ramp-up: Gradual increase

**5. Resource Utilization**
- CPU usage %
- Memory usage
- Disk I/O
- Network bandwidth

**Example JMeter Configuration:**
```
Thread Group:
  - Number of Threads: 100 (users)
  - Ramp-Up Period: 60 seconds (gradual)
  - Loop Count: 10 (each user makes 10 requests)
  - Total Requests: 100 × 10 = 1,000
```

**Interpreting Results:**
- Response time increases → Server overload
- Error rate increases → System breaking
- Flat throughput plateau → Max capacity reached

---

## PART 3: SCENARIO-BASED QUESTIONS

### Q11: How would you test a login feature?

**Answer:**

**1. Unit Tests (Business Logic)**
```csharp
[Fact]
public async Task Login_WithValidCredentials_ReturnsToken()
{
    // Test authentication service logic
}

[Fact]
public async Task Login_WithInvalidPassword_ReturnsError()
{
    // Test validation logic
}
```

**2. Integration Tests (API)**
```typescript
test('POST /api/auth/login returns 200 with token', async ({ request }) => {
  const response = await request.post('/api/auth/login', {
    data: { email: 'test@test.com', password: 'pass123' }
  });
  expect(response.status()).toBe(200);
  const body = await response.json();
  expect(body.token).toBeTruthy();
});
```

**3. E2E Tests (User Flow)**
```typescript
test('User can login successfully', async ({ page }) => {
  await page.goto('/login');
  await page.fill('input[type="email"]', 'test@test.com');
  await page.fill('input[type="password"]', 'pass123');
  await page.click('button[type="submit"]');
  await expect(page).toHaveURL('/dashboard');
  await expect(page.locator('text=Welcome')).toBeVisible();
});
```

**4. Negative Tests**
- Invalid email format
- Wrong password
- Empty fields
- SQL injection attempts
- XSS attempts

**5. Security Tests**
- Password hashing
- Token expiration
- HTTPS enforcement
- CSRF protection

**6. Performance Tests**
- 1000 concurrent logins
- Response time <500ms
- Rate limiting

**7. Accessibility Tests**
- Keyboard navigation
- Screen reader support
- ARIA labels

---

### Q12: How do you handle test data?

**Answer:**

**Strategies:**

**1. Mock Data (Best for Unit Tests)**
```typescript
const mockProduct: Product = {
  id: 1,
  name: 'Test Product',
  price: 29.99
};
```

**2. Test Fixtures (JSON files)**
```typescript
// tests/fixtures/products.json
import products from './fixtures/products.json';

test('displays products', () => {
  render(<ProductList products={products} />);
});
```

**3. Factory Functions**
```typescript
function createTestUser(overrides = {}) {
  return {
    id: generateId(),
    email: `test${Date.now()}@test.com`,
    name: 'Test User',
    ...overrides
  };
}

const user = createTestUser({ email: 'specific@test.com' });
```

**4. Database Seeds (Integration Tests)**
```csharp
public async Task InitializeAsync()
{
    await _dbContext.Products.AddRangeAsync(TestData.Products);
    await _dbContext.SaveChangesAsync();
}
```

**5. API Mocking (E2E Tests)**
```typescript
await page.route('**/api/products', route => {
  route.fulfill({
    status: 200,
    body: JSON.stringify(mockProducts)
  });
});
```

**Best Practices:**
- ✅ Use unique data per test (timestamps, UUIDs)
- ✅ Clean up after tests
- ✅ Version control test data
- ✅ Separate test and production data
- ❌ Don't use production data in tests
- ❌ Don't hardcode IDs that might change

**In this project:**
See: `backend/mock-data/` folder with JSON test data

---

### Q13: How would you test an e-commerce checkout flow?

**Answer:**

**Complete Test Suite:**

**1. Happy Path (E2E)**
```typescript
test('Complete checkout flow', async ({ page }) => {
  // Login
  await loginPage.login('test@test.com', 'pass123');
  
  // Browse products
  await page.goto('/products');
  await page.click('.product-card:first-child');
  
  // Add to cart
  await page.selectOption('select[name="size"]', 'M');
  await page.click('button:text("Add to Cart")');
  
  // View cart
  await page.click('a:text("Cart")');
  await expect(page.locator('.cart-item')).toHaveCount(1);
  
  // Proceed to checkout
  await page.click('button:text("Checkout")');
  
  // Fill shipping info
  await page.fill('input[name="address"]', '123 Main St');
  await page.fill('input[name="city"]', 'New York');
  
  // Fill payment
  await page.fill('input[name="cardNumber"]', '4111111111111111');
  await page.fill('input[name="cvv"]', '123');
  
  // Submit order
  await page.click('button:text("Place Order")');
  
  // Verify confirmation
  await expect(page.locator('.order-confirmation')).toBeVisible();
  await expect(page.locator('.order-number')).toContainText(/ORDER-\d+/);
});
```

**2. Edge Cases**
- Empty cart checkout (should prevent)
- Out of stock items
- Invalid payment info
- Session timeout during checkout
- Back button during checkout
- Maximum quantity limits

**3. Integration Tests (API)**
```typescript
test('POST /api/orders creates order', async ({ request }) => {
  const response = await request.post('/api/orders', {
    data: {
      items: [{ productId: 1, quantity: 2 }],
      shippingAddress: { /* ... */ },
      paymentMethod: 'card'
    }
  });
  expect(response.status()).toBe(201);
});
```

**4. Performance Tests**
- 100 simultaneous checkouts
- Black Friday scenario (spike test)
- Payment gateway response time

**5. Security Tests**
- Price manipulation prevention
- Coupon code validation
- Payment data encryption

**See in this project:**
- [`e2e-tests/tests/checkout.spec.ts`](e2e-tests/tests/checkout.spec.ts)
- [`e2e-tests/tests/cart.spec.ts`](e2e-tests/tests/cart.spec.ts)

---

## PART 4: ADVANCED TOPICS

### Q14: What is CI/CD and how do tests fit in?

**Answer:**

**CI/CD** = Continuous Integration / Continuous Deployment

**Typical Pipeline:**
```
1. Developer commits code
    ↓
2. CI/CD triggers (GitHub Actions, Jenkins)
    ↓
3. Run Linters (code quality)
    ↓
4. Run Unit Tests ⚡ (fast)
    ↓
5. Run Integration Tests 🔧
    ↓
6. Build Application 📦
    ↓
7. Run E2E Tests 🎭 (slower)
    ↓
8. Run Performance Tests 📊 (optional)
    ↓
9. Deploy to Staging 🚀
    ↓
10. Run Smoke Tests 🔍
    ↓
11. Deploy to Production ✅
```

**Example GitHub Actions:**
```yaml
name: CI/CD Pipeline

on: [push, pull_request]

jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v3
      
      - name: Run Unit Tests
        run: |
          dotnet test
          npm test -- --coverage
      
      - name: Run E2E Tests
        run: |
          npm run test:e2e
      
      - name: Upload Coverage
        uses: codecov/codecov-action@v3
```

**Benefits:**
- Early bug detection
- Automated testing
- Faster releases
- Confidence in deployments

---

### Q15: How do you prioritize what to test?

**Answer:**

**Risk-Based Testing Approach:**

**1. High Priority (Must Test)**
- Critical user flows (login, checkout, payment)
- Security features (authentication, authorization)
- Data integrity (orders, transactions)
- Legal/compliance requirements

**2. Medium Priority (Should Test)**
- Common user actions (browsing, search, filters)
- Data validation
- Error handling
- Integration points

**3. Low Priority (Nice to Test)**
- UI cosmetics
- Rarely used features
- Static content

**Factors to Consider:**
- **Business Impact**: Revenue-generating features
- **Usage Frequency**: Most-used features
- **Complexity**: Complex logic = more tests
- **Change Frequency**: Frequently changed code
- **Failure Impact**: What breaks if this fails?

**Example for E-Commerce:**
```
High Priority:
✅ Add to cart → checkout → payment → order confirmation
✅ User authentication
✅ Inventory management
✅ Price calculation

Medium Priority:
⚠️ Search and filters
⚠️ Product recommendations
⚠️ Wishlist

Low Priority:
ℹ️ About page
ℹ️ FAQ
ℹ️ Footer links
```

**Test Coverage Strategy:**
- High priority: Unit + Integration + E2E + Performance
- Medium priority: Unit + Integration + E2E
- Low priority: Smoke tests only

---

## PART 5: SOFT SKILLS & CAREER

### Q16: How do you communicate bugs to developers?

**Answer:**

**Good Bug Report Template:**

```markdown
**Title**: Login button not working on mobile Safari

**Severity**: High
**Priority**: P1
**Environment**: iOS 16.5, Safari 16.5, iPhone 14

**Steps to Reproduce:**
1. Open app on iPhone Safari
2. Navigate to /login
3. Enter valid credentials
4. Tap "Login" button

**Expected Result:**
User is redirected to dashboard

**Actual Result:**
Nothing happens. No error message shown.

**Screenshots/Videos:**
[Attached: login-bug.mp4]

**Console Errors:**
TypeError: Cannot read property 'submit' of null

**Additional Info:**
- Works fine on Chrome mobile
- Desktop Safari works fine
- Regression: Started after commit abc123
```

**Key Elements:**
- Clear, concise title
- Severity and priority
- Environment details
- Steps to reproduce (numbered)
- Expected vs actual behavior
- Evidence (screenshots, videos, logs)
- Console errors
- Workarounds (if any)

**Communication Tips:**
- Be respectful and collaborative
- Focus on facts, not blame
- Provide context
- Suggest possible causes (if known)
- Mark duplicates
- Follow up appropriately

---

### Q17: Describe your ideal testing process

**Answer:**

**Phase 1: Planning**
- Understand requirements
- Risk analysis
- Define test strategy
- Identify test types needed
- Estimate effort

**Phase 2: Design**
- Write test cases
- Create test data
- Set up test environments
- Peer review test plans

**Phase 3: Implementation**
- Write automated tests
- Set up CI/CD integration
- Code review

**Phase 4: Execution**
- Run tests locally
- Run in CI/CD pipeline
- Monitor results
- Log defects

**Phase 5: Reporting**
- Test metrics (pass rate, coverage)
- Defect reports
- Risk assessment
- Stakeholder updates

**Phase 6: Maintenance**
- Update tests for new features
- Fix flaky tests
- Refactor test code
- Keep documentation updated

**Continuous Activities:**
- Automation
- Test reviews
- Knowledge sharing
- Tool evaluation

---

## 🎯 INTERVIEW PREPARATION TIPS

### Technical Preparation
- [ ] Review this project thoroughly
- [ ] Run all test types
- [ ] Write 2-3 tests yourself
- [ ] Understand tools used (Jest, Playwright, xUnit, JMeter)
- [ ] Practice explaining testing pyramid
- [ ] Prepare code samples

### Behavioral Preparation
- [ ] Prepare STAR stories (Situation, Task, Action, Result)
- [ ] Examples of bugs you found
- [ ] Times you improved test processes
- [ ] Collaboration examples
- [ ] Challenging situations

### Questions to Ask Interviewer
- What's your current test coverage?
- What testing tools do you use?
- How is testing integrated in your CI/CD?
- What's the ratio of manual to automated testing?
- How does QA collaborate with dev teams?
- What's a typical sprint/release cycle?

### During Interview
- ✅ Think aloud (show your reasoning)
- ✅ Ask clarifying questions
- ✅ Start with simple solution, then optimize
- ✅ Explain trade-offs
- ✅ Be honest about what you don't know
- ❌ Don't memorize answers verbatim
- ❌ Don't fake knowledge

---

## 📚 STUDY RESOURCES

### Books
- "The Art of Software Testing" - Glenford Myers
- "Agile Testing" - Lisa Crispin
- "Continuous Delivery" - Jez Humble

### Online Courses
- [Test Automation University](https://testautomationu.applitools.com/) (FREE!)
- [Udemy: Selenium WebDriver with Java](https://www.udemy.com/topic/selenium/)
- [Pluralsight: Automated Testing Path](https://www.pluralsight.com/)

### Certifications (Optional)
- ISTQB Foundation Level
- ISTQB Test Automation Engineer
- Microsoft Testing with .NET

### Communities
- Ministry of Testing
- Reddit: r/softwaretesting, r/QualityAssurance
- LinkedIn Testing Groups

---

## ✅ PRE-INTERVIEW CHECKLIST

**1 Week Before:**
- [ ] Review job description
- [ ] Research company testing practices
- [ ] Review this guide
- [ ] Practice whiteboarding test scenarios
- [ ] Prepare questions for interviewer

**1 Day Before:**
- [ ] Run all tests in this project
- [ ] Review recent test you wrote
- [ ] Prepare STAR stories
- [ ] Test your internet/camera (if remote)
- [ ] Get good sleep!

**Interview Day:**
- [ ] Be 10 minutes early
- [ ] Have project open for reference
- [ ] Notebook for notes
- [ ] Water nearby
- [ ] Relax and be yourself!

---

**Good luck with your testing career! 🚀**

**Remember**: Every expert was once a beginner. Show enthusiasm, willingness to learn, and practical knowledge from THIS project. You've got this! 💪
