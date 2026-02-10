# Complete Testing Guide for Career Development

## 🎯 Overview
This project demonstrates **all major testing types** used in modern software development:
- **Unit Testing** (Backend & Frontend)
- **Integration Testing** 
- **End-to-End (E2E) Testing**
- **Performance/Load Testing**

## 📊 The Testing Pyramid

```
        /\
       /  \     E2E Tests (Fewer, Slower, More Expensive)
      /____\    Playwright - Browser automation
     /      \
    / Integ. \  Integration Tests (Medium coverage)
   /__________\ API Testing, Component Integration
  /            \
 /  Unit Tests  \ Unit Tests (Most, Fast, Cheap)
/________________\ Jest, xUnit - Business Logic
```

**Key Principle**: More unit tests at the base, fewer E2E tests at the top.

---

## 1️⃣ UNIT TESTING

### What Are Unit Tests?
- Test **individual functions/methods** in isolation
- Fast execution (milliseconds)
- No external dependencies (databases, APIs, file systems)
- Use **mocks** to simulate dependencies

### 🔧 Backend Unit Testing (.NET/C#)

**Location**: `backend/ApparelStore.Tests/`

**Tools Used**:
- **xUnit**: Testing framework
- **Moq**: Mocking library (creates fake dependencies)
- **FluentAssertions**: Readable assertion syntax

**Example Test**: [`backend/ApparelStore.Tests/Services/ProductServiceTests.cs`](backend/ApparelStore.Tests/Services/ProductServiceTests.cs)

```csharp
[Fact]
public async Task GetProductByIdAsync_WithValidId_ReturnsProduct()
{
    // Arrange - Set up test data
    var product = new Product { Id = 1, Name = "Test Product", Price = 29.99m };
    _unitOfWorkMock.Setup(u => u.Products.GetProductWithDetailsAsync(1))
        .ReturnsAsync(product);

    // Act - Execute the method
    var result = await _productService.GetProductByIdAsync(1);

    // Assert - Verify the result
    result.Should().NotBeNull();
    result!.Name.Should().Be("Test Product");
}
```

**Key Concepts to Learn**:
- **AAA Pattern**: Arrange, Act, Assert
- **Mocking**: Using `Mock<T>` to fake dependencies
- **Test Attributes**: `[Fact]`, `[Theory]`, `[InlineData]`
- **Assertions**: FluentAssertions syntax (`.Should().Be()`)

**How to Run**:
```powershell
cd backend
dotnet test
dotnet test --filter "FullyQualifiedName~ProductServiceTests"
dotnet test --logger "console;verbosity=detailed"
```

---

### 🎨 Frontend Unit Testing (React/TypeScript)

**Location**: `frontend/src/__tests__/`

**Tools Used**:
- **Jest**: Testing framework
- **React Testing Library**: Tests components from user perspective
- **@testing-library/user-event**: Simulates user interactions
- **@testing-library/jest-dom**: Custom matchers for DOM

**Example Test**: [`frontend/src/__tests__/ProductCard.test.tsx`](frontend/src/__tests__/ProductCard.test.tsx)

```typescript
it('renders product information correctly', () => {
    render(
      <BrowserRouter>
        <ProductCard product={mockProduct} />
      </BrowserRouter>
    );

    expect(screen.getByText('Test Product')).toBeInTheDocument();
    expect(screen.getByText('$24.99')).toBeInTheDocument();
});
```

**Key Concepts to Learn**:
- **Component Testing**: Testing React components
- **DOM Queries**: `getByText`, `getByRole`, `getByTestId`
- **User Events**: Simulating clicks, typing, form submission
- **Mocking**: Mocking API calls, localStorage, modules
- **Test Organization**: `describe` blocks, `beforeEach` hooks

**How to Run**:
```powershell
cd frontend
npm test                    # Interactive watch mode
npm test -- --coverage      # With code coverage
npm test -- ProductCard     # Single test file
```

**Service Testing Example**: [`frontend/src/__tests__/authService.test.ts`](frontend/src/__tests__/authService.test.ts)
- Tests business logic (localStorage, token management)
- No UI components involved

---

## 2️⃣ END-TO-END (E2E) TESTING

### What Are E2E Tests?
- Test the **entire application flow** from user perspective
- Tests complete user journeys (register → login → add to cart → checkout)
- Run in real browsers
- Slowest but most comprehensive

### 🎭 E2E Testing with Playwright

**Location**: `e2e-tests/tests/`

**Tool Used**: **Playwright** - Modern browser automation framework

**Example Test**: [`e2e-tests/tests/auth.spec.ts`](e2e-tests/tests/auth.spec.ts)

```typescript
test('should allow user to register', async ({ page }) => {
    await page.goto('/register');
    
    await page.fill('input[name="firstName"]', 'John');
    await page.fill('input[name="email"]', `test${Date.now()}@example.com`);
    await page.fill('input[name="password"]', 'Password123!');
    
    await page.click('button[type="submit"]');
    
    await expect(page).toHaveURL('/');
});
```

**Available Test Suites**:
- [`auth.spec.ts`](e2e-tests/tests/auth.spec.ts) - Registration, login, logout
- [`cart.spec.ts`](e2e-tests/tests/cart.spec.ts) - Add/remove items, update quantities
- [`checkout.spec.ts`](e2e-tests/tests/checkout.spec.ts) - Complete order flow
- [`products.spec.ts`](e2e-tests/tests/products.spec.ts) - Product browsing, filtering, search
- [`navigation.spec.ts`](e2e-tests/tests/navigation.spec.ts) - Menu navigation

**Key Concepts to Learn**:
- **Page Object Model**: Organizing test code
- **Selectors**: CSS selectors, text selectors, role-based selectors
- **Waiting**: Auto-waiting, explicit waits, assertions
- **Test Isolation**: Each test runs independently
- **Cross-browser Testing**: Chrome, Firefox, Safari, mobile

**How to Run**:
```powershell
cd e2e-tests
npm test                    # Headless mode (fast)
npm run test:headed         # See browser (debugging)
npm run test:ui             # Interactive UI mode (best for learning!)
npm run test:report         # View HTML report
```

**Playwright Configuration**: [`e2e-tests/playwright.config.ts`](e2e-tests/playwright.config.ts)
- Runs on multiple browsers
- Screenshot on failure
- Auto-starts frontend dev server

---

## 3️⃣ PERFORMANCE TESTING

### What Is Performance Testing?
- Tests how the system performs under **load/stress**
- Identifies bottlenecks, memory leaks, response times
- Ensures system can handle production traffic

### 📊 Performance Testing with JMeter

**Location**: `performance-tests/`

**Tool Used**: **Apache JMeter** - Industry-standard load testing tool

**Test Types Available**:
1. **Load Test**: Normal expected traffic (100 users)
2. **Stress Test**: Find breaking point (100 → 1000 users)
3. **Spike Test**: Sudden traffic surge (50 → 500 users)
4. **Endurance Test**: Long-duration stability (2 hours)

**Key Metrics Measured**:
- Response Time (avg, min, max, 95th percentile)
- Throughput (requests per second)
- Error Rate (%)
- Resource Utilization (CPU, memory)

**Key Concepts to Learn**:
- **Thread Groups**: Simulating concurrent users
- **HTTP Request Samplers**: API endpoint calls
- **Listeners**: Results visualization
- **Assertions**: Response validation
- **Test Data**: CSV files for parameterization
- **Ramp-up**: Gradually increasing load

**How to Run**:
```powershell
# GUI mode (for learning/building tests)
jmeter -t performance-tests/load-test.jmx

# CLI mode (for actual testing)
jmeter -n -t performance-tests/load-test.jmx -l results.jtl -e -o report/
```

**Read More**: [`performance-tests/README.md`](performance-tests/README.md)

---

## 4️⃣ API TESTING (Integration Testing)

### What Is API Testing?
- Tests API endpoints directly (without UI)
- Validates request/response, status codes, data format
- Faster than E2E, more comprehensive than unit tests

### Tools You Can Use:

**1. Playwright (can test APIs too!)**
```typescript
test('API: Get products', async ({ request }) => {
  const response = await request.get('/api/products');
  expect(response.ok()).toBeTruthy();
  const products = await response.json();
  expect(products).toHaveLength(greaterThan(0));
});
```

**2. Postman/Newman** (Not currently in project, but industry standard)
- Create collections of API requests
- Automated testing with Newman CLI

**3. REST Client VS Code Extension**
- Create `.http` files with requests
- Good for manual testing and documentation

---

## 🎓 LEARNING PATH RECOMMENDATION

### Week 1-2: Unit Testing Fundamentals
1. ✅ Start with **backend unit tests** (simpler, less setup)
   - Read [`ProductServiceTests.cs`](backend/ApparelStore.Tests/Services/ProductServiceTests.cs)
   - Learn AAA pattern, mocking with Moq
   - Run tests: `dotnet test`
   - **Practice**: Add tests for `CartService` or `OrderService`

2. ✅ Move to **frontend unit tests**
   - Read [`authService.test.ts`](frontend/src/__tests__/authService.test.ts) (logic)
   - Read [`ProductCard.test.tsx`](frontend/src/__tests__/ProductCard.test.tsx) (components)
   - Learn React Testing Library
   - **Practice**: Test another component

### Week 3: E2E Testing
1. ✅ **Playwright basics**
   - Run: `npm run test:ui` (interactive mode is AMAZING for learning)
   - Read [`auth.spec.ts`](e2e-tests/tests/auth.spec.ts)
   - Watch tests run in browser
   - **Practice**: Add a test for "forgot password" flow

2. ✅ **Advanced E2E**
   - Page Object Model pattern
   - Test data management
   - Handling authentication state

### Week 4: Performance Testing
1. ✅ **JMeter basics**
   - Install JMeter
   - Open `load-test.jmx` in GUI
   - Understand thread groups, samplers, listeners
   - Run a load test
   - **Practice**: Create a test for checkout flow

### Week 5: Integration & Best Practices
1. ✅ **API Testing**
   - Playwright API testing
   - Postman collections
   
2. ✅ **Best Practices**
   - Test naming conventions
   - Test data management
   - CI/CD integration
   - Code coverage analysis

---

## 🛠️ QUICK START COMMANDS

### Backend Tests
```powershell
cd backend
dotnet test                                           # Run all tests
dotnet test --logger "console;verbosity=detailed"     # Verbose output
dotnet test /p:CollectCoverage=true                   # With coverage
```

### Frontend Tests
```powershell
cd frontend
npm test                                              # Watch mode
npm test -- --coverage                                # Coverage report
npm test -- --watchAll=false                          # Single run (CI)
```

### E2E Tests  
```powershell
cd e2e-tests
npm run test:ui                                       # 🌟 BEST for learning
npm run test:headed                                   # Watch tests run
npm test                                              # Headless (fast)
```

### Performance Tests
```powershell
# Install JMeter first: https://jmeter.apache.org/
jmeter -t performance-tests/load-test.jmx             # GUI mode
```

---

## 📚 KEY TESTING CONCEPTS

### Test Doubles (Mocking)
- **Mock**: Fake object that verifies interactions
- **Stub**: Returns predefined values
- **Spy**: Records how it was called
- **Fake**: Simplified implementation

### Code Coverage
- Percentage of code executed by tests
- **Types**: Line, Branch, Function, Statement coverage
- **Target**: 70-80% (not 100%!)

### Test-Driven Development (TDD)
1. Write failing test (Red)
2. Write minimal code to pass (Green)
3. Refactor (Refactor)

### Behavior-Driven Development (BDD)
- Write tests in natural language
- Given-When-Then format
- Example: Playwright tests

---

## 🎯 TESTING BEST PRACTICES

### ✅ DO
- Test behavior, not implementation
- Keep tests independent (no shared state)
- Use descriptive test names
- Follow AAA pattern
- Mock external dependencies
- Run tests frequently

### ❌ DON'T
- Test private methods directly
- Create brittle tests (over-mocking)
- Ignore failing tests
- Write tests that depend on order
- Test framework code
- Aim for 100% coverage

---

## 🔗 USEFUL RESOURCES

### Documentation
- [Jest](https://jestjs.io/)
- [React Testing Library](https://testing-library.com/react)
- [Playwright](https://playwright.dev/)
- [xUnit](https://xunit.net/)
- [Moq](https://github.com/moq/moq4)
- [JMeter](https://jmeter.apache.org/)

### Learning Platforms
- [Test Automation University](https://testautomationu.applitools.com/) (FREE!)
- [Playwright Tutorial](https://playwright.dev/docs/intro)
- [Kent C. Dodds Testing Course](https://testingjavascript.com/)

---

## 🚀 YOUR NEXT STEPS

1. **Set up the project**
   - Install dependencies (backend and frontend)
   - Run the application locally

2. **Run existing tests**
   - Start with unit tests (fastest feedback)
   - Move to E2E (use `test:ui` mode!)
   - Try JMeter with GUI

3. **Write your first test**
   - Pick a simple component/function
   - Write a unit test
   - Watch it pass!

4. **Build a testing portfolio**
   - Document what you learn
   - Create test strategies
   - Add new test cases to this project

5. **Explore advanced topics**
   - CI/CD integration (GitHub Actions)
   - Visual regression testing
   - Accessibility testing
   - Contract testing

---

## 💡 TESTING CAREER PATHS

### QA Engineer / SDET
- Manual + Automated testing
- All testing types
- Tools: Selenium, Playwright, Cypress

### Performance Engineer
- Load/Stress testing
- Tools: JMeter, K6, Gatling

### Test Automation Engineer
- Focus on automation frameworks
- CI/CD pipelines
- Tools: Playwright, Selenium, Robot Framework

### QA Lead
- Strategy + Team management
- Test planning
- Quality metrics

---

## 📝 PRACTICE EXERCISES

### Beginner
1. Add a unit test for a new function in `ProductService`
2. Test a simple React component (e.g., Button)
3. Run E2E tests and fix a failing test

### Intermediate
4. Create E2E test for entire shopping flow
5. Add API tests using Playwright
6. Generate code coverage report and improve it

### Advanced
7. Build JMeter test for checkout API
8. Implement Page Object Model for E2E tests
9. Set up CI/CD pipeline for automated testing
10. Create custom test reporting dashboard

---

Good luck on your testing journey! This project gives you hands-on experience with ALL major testing types used in the industry. 🚀

**Remember**: Testing is a skill that improves with practice. Start small, be consistent, and build from there!
