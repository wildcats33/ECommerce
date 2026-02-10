# Testing Career Learning Roadmap

A structured 8-week learning path to master testing using this e-commerce project.

---

## 🎯 Overview

This roadmap will take you from **beginner to job-ready** in 8 weeks of focused study and practice. Each week builds on the previous one, with hands-on exercises using this project.

**Time Commitment**: 10-15 hours/week
**Goal**: Land your first QA/SDET role

---

## 📅 WEEK 1: Testing Fundamentals & Backend Unit Tests

### Learning Objectives
- Understand the testing pyramid
- Learn AAA pattern  
- Master basic assertions
- Understand mocking concepts

### Day 1-2: Setup & Theory (4 hours)
- [ ] Read [`TESTING_GUIDE.md`](TESTING_GUIDE.md) (all of Part 1)
- [ ] Watch: [Testing Pyramid Explained](https://martinfowler.com/bliki/TestPyramid.html)
- [ ] Set up the project:
  ```powershell
  cd backend
  dotnet build
  dotnet test  # Should see all tests pass
  ```

### Day 3-4: Study Existing Tests (4 hours)
- [ ] Read [`backend/ApparelStore.Tests/Services/ProductServiceTests.cs`](backend/ApparelStore.Tests/Services/ProductServiceTests.cs)
- [ ] Identify Arrange-Act-Assert sections
- [ ] Run individual tests:
  ```powershell
  dotnet test --filter "ProductServiceTests"
  ```
- [ ] Read [`backend/ApparelStore.Tests/Services/CartServiceTests.cs`](backend/ApparelStore.Tests/Services/CartServiceTests.cs)
- [ ] Understand Moq setup and verify

### Day 5-6: Write Your First Tests (5 hours)
- [ ] **Exercise 1**: Add test to `ProductServiceTests`
  ```csharp
  [Fact]
  public async Task GetAllProductsAsync_WhenNoProducts_ReturnsEmptyList()
  {
      // Your code here
  }
  ```

- [ ] **Exercise 2**: Add test for edge case
  ```csharp
  [Fact]
  public async Task GetProductByIdAsync_WithNegativeId_ReturnsNull()
  {
      // Your code here
  }
  ```

- [ ] **Exercise 3**: Write 3 tests for `OrderService`
  - Valid order creation
  - Invalid user ID
  - Empty cart

### Day 7: Review & Practice (2-3 hours)
- [ ] Generate code coverage report
  ```powershell
  dotnet test /p:CollectCoverage=true
  ```
- [ ] Review what you learned
- [ ] Document questions
- [ ] Run all tests and ensure they pass

### 📝 Week 1 Deliverables
- ✅ 5+ new backend unit tests written
- ✅ Understanding of AAA pattern
- ✅ Familiarity with xUnit and Moq
- ✅ Coverage report generated

---

## 📅 WEEK 2: Frontend Unit Testing

### Learning Objectives
- Test React components
- Learn React Testing Library
- Understand DOM queries
- Mock API calls and localStorage

### Day 1-2: Setup & Study (4 hours)
- [ ] Read Jest and RTL documentation sections in [`TESTING_GUIDE.md`](TESTING_GUIDE.md)
- [ ] Setup frontend:
  ```powershell
  cd frontend
  npm install
  npm test  # Watch mode starts
  ```
- [ ] Read [`frontend/src/__tests__/ProductCard.test.tsx`](frontend/src/__tests__/ProductCard.test.tsx)
- [ ] Read [`frontend/src/__tests__/authService.test.ts`](frontend/src/__tests__/authService.test.ts)

### Day 3-4: Component Testing (4 hours)
- [ ] Run tests in watch mode
- [ ] Study React Testing Library queries:
  - `getByRole`
  - `getByText`
  - `getByLabelText`
  - `getByTestId`
- [ ] Experiment with queries in existing tests

### Day 5-6: Write Component Tests (5 hours)
- [ ] **Exercise 1**: Test a simple component
  ```typescript
  // Test Button component or similar
  describe('Button', () => {
    it('renders with correct text', () => {
      // Your code
    });
    
    it('calls onClick when clicked', () => {
      // Your code
    });
  });
  ```

- [ ] **Exercise 2**: Test form validation
  - Test Login form component
  - Empty email shows error
  - Invalid email format shows error
  - Valid submission calls API

- [ ] **Exercise 3**: Test state management
  - Test cart store
  - Add item increases count
  - Remove item decreases count
  - Clear cart empties items

### Day 7: Advanced Patterns (2-3 hours)
- [ ] Learn to mock API calls
  ```typescript
  jest.mock('../services/api');
  ```
- [ ] Learn to mock localStorage
- [ ] Generate coverage report:
  ```powershell
  npm test -- --coverage
  ```

### 📝 Week 2 Deliverables
- ✅ 5+ frontend component tests
- ✅ 3+ service/logic tests
- ✅ Understanding of RTL queries
- ✅ 70%+ code coverage on new tests

---

## 📅 WEEK 3: End-to-End Testing with Playwright

### Learning Objectives
- Understand E2E testing purpose
- Master Playwright basics
- Write complete user flow tests
- Debug failing tests

### Day 1: Playwright Fundamentals (3 hours)
- [ ] Read Playwright section in [`TESTING_GUIDE.md`](TESTING_GUIDE.md)
- [ ] Install and setup:
  ```powershell
  cd e2e-tests
  npm install
  npx playwright install
  ```
- [ ] Run in UI mode (MUST DO!):
  ```powershell
  npm run test:ui
  ```
- [ ] Watch all test suites execute

### Day 2-3: Study Existing Tests (4 hours)
- [ ] Read [`e2e-tests/tests/auth.spec.ts`](e2e-tests/tests/auth.spec.ts)
- [ ] Read [`e2e-tests/tests/cart.spec.ts`](e2e-tests/tests/cart.spec.ts)
- [ ] Read [`e2e-tests/tests/checkout.spec.ts`](e2e-tests/tests/checkout.spec.ts)
- [ ] Understand:
  - Selectors (CSS, text, role-based)
  - Assertions
  - Page navigation
  - Form interactions

### Day 4-5: Write E2E Tests (6 hours)
- [ ] **Exercise 1**: Product browsing flow
  ```typescript
  test('User can browse and filter products', async ({ page }) => {
    await page.goto('/products');
    // Select category
    // Apply price filter
    // Search for product
    // Verify results
  });
  ```

- [ ] **Exercise 2**: Complete shopping flow
  ```typescript
  test('User can complete purchase', async ({ page }) => {
    // Login
    // Add product to cart
    // Update quantity
    // Checkout
    // Fill payment
    // Verify order confirmation
  });
  ```

- [ ] **Exercise 3**: Error handling
  ```typescript
  test('Shows error for invalid login', async ({ page }) => {
    // Navigate to login
    // Enter invalid credentials
    // Verify error message
  });
  ```

### Day 6: Cross-Browser Testing (2 hours)
- [ ] Run tests on all browsers:
  ```powershell
  npm test -- --project=chromium
  npm test -- --project=firefox
  npm test -- --project=webkit
  ```
- [ ] Test mobile viewports:
  ```powershell
  npm test -- --project="Mobile Chrome"
  ```

### Day 7: Debugging & Reporting (2 hours)
- [ ] Debug a failing test:
  ```powershell
  npx playwright test --debug
  ```
- [ ] Use Playwright Inspector
- [ ] Generate HTML report:
  ```powershell
  npm run test:report
  ```
- [ ] Review trace viewer

### 📝 Week 3 Deliverables
- ✅ 5+ new E2E test scenarios
- ✅ Tests passing on multiple browsers
- ✅ Understanding of selectors and assertions
- ✅ Ability to debug failing tests

---

## 📅 WEEK 4: API Testing & Integration Tests

### Learning Objectives
- Test APIs without UI
- Validate request/response
- Understand integration testing
- Test database interactions

### Day 1-2: API Testing Theory (4 hours)
- [ ] Read API testing section in guides
- [ ] Learn HTTP methods (GET, POST, PUT, DELETE)
- [ ] Learn status codes (200, 201, 400, 404, 500)
- [ ] Understand JSON validation

### Day 3-4: Playwright API Testing (4 hours)
- [ ] Create API test file:
  ```typescript
  // e2e-tests/tests/api-products.spec.ts
  test('GET /api/products returns products', async ({ request }) => {
    const response = await request.get('http://localhost:5000/api/products');
    expect(response.ok()).toBeTruthy();
    const products = await response.json();
    expect(Array.isArray(products)).toBeTruthy();
  });
  ```

- [ ] **Exercise 1**: Test all product endpoints
  - GET /api/products
  - GET /api/products/{id}
  - GET /api/products/search

- [ ] **Exercise 2**: Test cart endpoints
  - POST /api/cart/items
  - PUT /api/cart/items/{id}
  - DELETE /api/cart/items/{id}

- [ ] **Exercise 3**: Test authentication
  - POST /api/auth/register
  - POST /api/auth/login
  - Verify JWT token returned

### Day 5-6: Backend Integration Tests (5 hours)
- [ ] Create integration test with real database
  ```csharp
  public class ProductRepositoryIntegrationTests : IDisposable
  {
      private readonly DbContext _context;
      
      [Fact]
      public async Task GetAllProducts_ReturnsProductsFromDatabase()
      {
          // Test with real database
      }
  }
  ```

- [ ] Test repository layer
- [ ] Test database queries
- [ ] Verify data persistence

### Day 7: Advanced Scenarios (2-3 hours)
- [ ] Test error responses
- [ ] Test validation errors
- [ ] Test authentication/authorization
- [ ] Test rate limiting

### 📝 Week 4 Deliverables
- ✅ 10+ API test cases
- ✅ 3+ integration tests
- ✅ Understanding of HTTP testing
- ✅ Ability to validate JSON responses

---

## 📅 WEEK 5: Performance Testing with JMeter

### Learning Objectives
- Understand performance testing concepts
- Learn JMeter basics
- Create load test scenarios
- Analyze performance metrics

### Day 1-2: JMeter Setup (4 hours)
- [ ] Install JMeter
- [ ] Read [`performance-tests/README.md`](performance-tests/README.md)
- [ ] Open load-test.jmx in GUI
- [ ] Understand components:
  - Thread Groups
  - HTTP Samplers
  - Listeners
  - Assertions

### Day 3-4: Run Existing Tests (4 hours)
- [ ] Start the API:
  ```powershell
  cd backend/ApparelStore.API
  dotnet run
  ```
- [ ] Run load test in GUI
- [ ] View results in:
  - View Results Tree
  - Summary Report
  - Graph Results
- [ ] Understand metrics:
  - Response time
  - Throughput
  - Error rate

### Day 5-6: Create Custom Tests (5 hours)
- [ ] **Exercise 1**: Simple load test
  - 50 users
  - Hit /api/products
  - Ramp-up: 30 seconds
  - Duration: 5 minutes

- [ ] **Exercise 2**: Multi-endpoint test
  - Get products
  - Get product details
  - Search products
  - Measure response times

- [ ] **Exercise 3**: Stress test
  - Start: 100 users
  - End: 500 users
  - Find breaking point
  - Identify bottlenecks

### Day 7: Analysis & Reporting (2-3 hours)
- [ ] Run CLI test with report:
  ```powershell
  jmeter -n -t load-test.jmx -l results.jtl -e -o report/
  ```
- [ ] Analyze HTML report
- [ ] Identify performance issues
- [ ] Calculate capacity (max users)
- [ ] Document findings

### 📝 Week 5 Deliverables
- ✅ 3 JMeter test plans created
- ✅ Performance baseline established
- ✅ HTML reports generated
- ✅ Performance bottlenecks identified

---

## 📅 WEEK 6: Test Automation Framework & Best Practices

### Learning Objectives
- Implement Page Object Model
- Create reusable test utilities
- Organize test code effectively
- Apply testing best practices

### Day 1-2: Page Object Model (4 hours)
- [ ] Create page objects for E2E tests:
  ```typescript
  // e2e-tests/pages/LoginPage.ts
  export class LoginPage {
    constructor(private page: Page) {}
    
    async login(email: string, password: string) {
      await this.page.fill('#email', email);
      await this.page.fill('#password', password);
      await this.page.click('button[type="submit"]');
    }
    
    async expectError(message: string) {
      await expect(this.page.locator('.error')).toContainText(message);
    }
  }
  ```

- [ ] Create page objects for:
  - LoginPage
  - ProductPage
  - CartPage
  - CheckoutPage

- [ ] Refactor existing tests to use POM

### Day 3-4: Test Utilities (4 hours)
- [ ] Create test data factories:
  ```typescript
  // utils/testDataFactory.ts
  export const createTestUser = () => ({
    email: `test${Date.now()}@test.com`,
    password: 'Test123!',
    firstName: 'Test',
    lastName: 'User'
  });
  ```

- [ ] Create helper functions:
  - Login helper
  - Add to cart helper
  - Create order helper

- [ ] Mock data generators

### Day 5-6: Test Organization (5 hours)
- [ ] Organize tests by feature
- [ ] Create test suites
- [ ] Setup/teardown optimization
- [ ] Shared fixtures
- [ ] Configuration management

### Day 7: Code Review & Refactoring (2-3 hours)
- [ ] Review all test code
- [ ] Refactor duplicated code
- [ ] Apply DRY principle
- [ ] Document test strategy
- [ ] Code review checklist

### 📝 Week 6 Deliverables
- ✅ Page Object Model implemented
- ✅ Test utilities library created
- ✅ Tests well-organized
- ✅ Reduced code duplication

---

## 📅 WEEK 7: CI/CD & Advanced Topics

### Learning Objectives
- Automate test execution
- Set up CI/CD pipeline
- Measure code coverage
- Generate test reports

### Day 1-2: GitHub Actions (4 hours)
- [ ] Create workflow file:
  ```yaml
  # .github/workflows/tests.yml
  name: Run Tests
  
  on: [push, pull_request]
  
  jobs:
    backend-tests:
      runs-on: ubuntu-latest
      steps:
        - uses: actions/checkout@v3
        - uses: actions/setup-dotnet@v3
        - run: dotnet test
  ```

- [ ] Add frontend tests
- [ ] Add E2E tests
- [ ] Configure parallel execution

### Day 3-4: Code Coverage (4 hours)
- [ ] Set up coverage tools:
  ```powershell
  # Backend
  dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=lcov
  
  # Frontend
  npm test -- --coverage
  ```

- [ ] Integrate with Codecov or Coveralls
- [ ] Set coverage thresholds
- [ ] Badge for README

### Day 5-6: Advanced Testing (5 hours)
- [ ] Visual regression testing (Playwright)
- [ ] Accessibility testing (axe-core)
- [ ] Contract testing basics
- [ ] Snapshot testing

### Day 7: Documentation (2-3 hours)
- [ ] Create test strategy document
- [ ] Document test execution process
- [ ] Write contributing guide
- [ ] Create troubleshooting guide

### 📝 Week 7 Deliverables
- ✅ CI/CD pipeline configured
- ✅ Automated test execution
- ✅ Code coverage tracked
- ✅ Comprehensive documentation

---

## 📅 WEEK 8: Portfolio & Job Preparation

### Learning Objectives
- Build testing portfolio
- Prepare for interviews
- Practice test design
- Demonstrate expertise

### Day 1-2: Portfolio Project (5 hours)
- [ ] Create README showcasing testing work
- [ ] Document test coverage metrics
- [ ] Create diagrams (test pyramid, architecture)
- [ ] Add screenshots/videos of tests running
- [ ] Highlight key achievements

### Day 3-4: Interview Preparation (4 hours)
- [ ] Study [`TESTING_INTERVIEW_PREP.md`](TESTING_INTERVIEW_PREP.md)
- [ ] Practice answering questions
- [ ] Prepare STAR stories
- [ ] Mock interviews with friends
- [ ] Record yourself answering questions

### Day 5: Test Design Exercise (3 hours)
- [ ] Choose a website (e.g., Amazon, Netflix)
- [ ] Design a test strategy document
- [ ] Identify critical flows
- [ ] Write sample test cases
- [ ] Present to someone for feedback

### Day 6: Resume & LinkedIn (3 hours)
- [ ] Update resume with testing skills
- [ ] Add projects section
- [ ] Update LinkedIn
- [ ] Write summary highlighting testing
- [ ] Connect with QA professionals

### Day 7: Apply & Practice (2 hours)
- [ ] Apply to 5 entry-level QA positions
- [ ] Practice whiteboard test design
- [ ] Review all documentation
- [ ] Celebrate your progress! 🎉

### 📝 Week 8 Deliverables
- ✅ Portfolio project completed
- ✅ Resume updated
- ✅ Interview questions practiced
- ✅ Job applications submitted

---

## 📊 Skills Checklist

### After completing this roadmap, you will be able to:

**Unit Testing**
- [x] Write unit tests using xUnit and Jest
- [x] Mock dependencies with Moq and Jest
- [x] Use AAA pattern effectively
- [x] Achieve good code coverage

**E2E Testing**
- [x] Write E2E tests with Playwright
- [x] Test across multiple browsers
- [x] Debug failing tests
- [x] Implement Page Object Model

**API Testing**
- [x] Test REST APIs
- [x] Validate JSON responses
- [x] Test authentication/authorization
- [x] Handle error scenarios

**Performance Testing**
- [x] Create JMeter test plans
- [x] Run load and stress tests
- [x] Analyze performance metrics
- [x] Generate HTML reports

**Best Practices**
- [x] Organize test code effectively
- [x] Write maintainable tests
- [x] Use test utilities and helpers
- [x] Document test strategies

**DevOps**
- [x] Set up CI/CD pipelines
- [x] Automate test execution
- [x] Track code coverage
- [x] Generate test reports

---

## 🎯 Career Milestones

### After Week 4
✅ **Junior QA Tester** ready
- Can write basic tests
- Understands testing fundamentals
- Can use testing tools

### After Week 6
✅ **QA Engineer** ready
- Can design test strategies
- Writes comprehensive test suites
- Follows best practices

### After Week 8
✅ **SDET** ready
- Test automation expertise
- CI/CD knowledge
- Portfolio of work to show

---

## 💼 Job Titles You'll Be Ready For

- QA Tester / QA Analyst
- QA Engineer
- Test Engineer
- Automation Test Engineer
- SDET (Software Development Engineer in Test)
- Quality Assurance Analyst

**Salary Range** (US, Entry-Level, 2025):
- QA Tester: $50k - $70k
- QA Engineer: $60k - $85k
- SDET: $75k - $110k

---

## 📚 Daily Study Routine

### Working Professional (10 hours/week)
- **Weekdays**: 1 hour/day theory + 30 min practice
- **Weekends**: 3-4 hours hands-on coding

### Full-Time Student (15 hours/week)
- **Monday-Friday**: 2 hours/day (theory + practice)
- **Weekends**: 2-3 hours project work

### Bootcamp Style (20+ hours/week)
- **Daily**: 3-4 hours focused study
- **Projects**: 4-6 hours on weekends

---

## 🎓 Additional Resources

### Free Courses
- [Test Automation University](https://testautomationu.applitools.com/)
- [Playwright Tutorial](https://playwright.dev/docs/intro)
- [Jest Crash Course](https://jestjs.io/docs/getting-started)

### YouTube Channels
- Automation Step by Step
- The Testing Academy
- Naveen AutomationLabs

### Communities
- Ministry of Testing (Slack)
- Reddit: r/QualityAssurance
- LinkedIn Testing Groups

### Books
- "The Art of Software Testing" - Glenford Myers
- "Agile Testing" - Lisa Crispin
- "Lessons Learned in Software Testing" - Cem Kaner

---

## ✅ Track Your Progress

Use this weekly checklist:

**Week 1**: [ ] Backend Unit Testing
**Week 2**: [ ] Frontend Unit Testing  
**Week 3**: [ ] E2E Testing
**Week 4**: [ ] API Testing
**Week 5**: [ ] Performance Testing
**Week 6**: [ ] Test Automation Framework
**Week 7**: [ ] CI/CD & Advanced Topics
**Week 8**: [ ] Portfolio & Job Prep

---

## 🚨 Important Tips

### Stay Motivated
- Set small daily goals
- Celebrate small wins
- Join testing communities
- Share your progress

### When Stuck
- Google the error message
- Check Stack Overflow
- Ask in Discord/Slack
- Review documentation

### Time Management
- Use Pomodoro technique (25 min focus)
- Block dedicated study time
- Minimize distractions
- Track your time

### Learning Tips
- Learn by doing (80% practice, 20% theory)
- Build something every day
- Teach what you learn
- Don't aim for perfection

---

## 🎉 Completion Certificate

After finishing this roadmap, you'll have:
- ✅ 60+ hours of hands-on testing experience
- ✅ A portfolio project demonstrating all testing types
- ✅ Job-ready skills in 4 different testing areas
- ✅ Confidence to ace testing interviews

**You've got this! Start with Week 1 today.** 🚀

---

**Last Updated**: February 2026
**Difficulty**: Beginner to Intermediate
**Prerequisites**: Basic programming knowledge
**Outcome**: Job-ready QA/SDET skills
