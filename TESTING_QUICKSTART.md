# Testing Quick Start - Hands-On Tutorial

This guide will walk you through running each type of test in this project **right now**. Follow along and get your hands dirty!

---

## 🚀 PART 1: Backend Unit Tests (5 minutes)

### Step 1: Navigate to Backend
```powershell
cd backend
```

### Step 2: Run All Backend Tests
```powershell
dotnet test
```

**What to expect:**
- ✅ Green output showing passed tests
- Summary: "X tests passed"
- Execution time

### Step 3: Run Tests with Details
```powershell
dotnet test --logger "console;verbosity=detailed"
```

**What to look for:**
- Individual test names
- Test duration
- Which test class is running

### Step 4: Run Specific Test File
```powershell
dotnet test --filter "ProductServiceTests"
```

### Step 5: Generate Code Coverage
```powershell
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

### 🎓 What You Learned
- xUnit test execution
- Console output interpretation
- Test filtering
- Code coverage basics

**💡 Try This**: Open [`backend/ApparelStore.Tests/Services/ProductServiceTests.cs`](backend/ApparelStore.Tests/Services/ProductServiceTests.cs) and read through a test. Can you identify the Arrange-Act-Assert sections?

---

## 🎨 PART 2: Frontend Unit Tests (5 minutes)

### Step 1: Navigate to Frontend
```powershell
cd ../frontend  # If coming from backend
# OR
cd frontend     # From root
```

### Step 2: Install Dependencies (if not done)
```powershell
npm install
```

### Step 3: Run Tests in Watch Mode
```powershell
npm test
```

**What happens:**
- Jest starts in watch mode
- Tests run automatically when files change
- Interactive menu appears

**Interactive commands:**
- Press `a` to run all tests
- Press `f` to run only failed tests
- Press `p` to filter by filename
- Press `q` to quit

### Step 4: Run Tests with Coverage
```powershell
npm test -- --coverage --watchAll=false
```

**What to look for:**
- Coverage table showing %
- Which files are tested
- Untested lines

### Step 5: Run Single Test File
```powershell
npm test -- ProductCard
```

### 🎓 What You Learned
- Jest watch mode
- Code coverage reports
- Test filtering
- React component testing basics

**💡 Try This**: 
1. Open [`frontend/src/__tests__/ProductCard.test.tsx`](frontend/src/__tests__/ProductCard.test.tsx)
2. Change `'Test Product'` to `'Wrong Product'` in the test
3. Watch the test fail in watch mode
4. Change it back and watch it pass!

---

## 🎭 PART 3: E2E Tests with Playwright (10 minutes) ⭐ MOST FUN!

### Step 1: Navigate to E2E Tests
```powershell
cd ../e2e-tests  # From frontend
# OR
cd e2e-tests     # From root
```

### Step 2: Install Dependencies
```powershell
npm install
npx playwright install  # Downloads browsers
```

### Step 3: Start in UI Mode (RECOMMENDED for learning!)
```powershell
npm run test:ui
```

**What happens:**
- Playwright UI opens in browser
- You can see all test files
- Click any test to run it
- Watch it execute step-by-step!

**UI Features:**
- ▶️ Click test to run
- 👁️ See browser actions in real-time
- 🔍 Inspect each step
- ⏱️ See timing for each action
- 📸 Screenshots at each step

### Step 4: Run Tests in Headed Mode (See Browser)
```powershell
npm run test:headed
```

**What to watch:**
- Browser opens automatically
- Test actions happen (typing, clicking)
- Each test runs independently
- Browser closes when done

### Step 5: Run Tests Headless (CI Mode)
```powershell
npm test
```

**Fastest execution** - no browser UI shown

### Step 6: View HTML Report
```powershell
npm run test:report
```

**Beautiful HTML report** with:
- Pass/fail status
- Screenshots of failures
- Execution traces
- Timeline

### 🎓 What You Learned
- Playwright UI mode (amazing for debugging!)
- Browser automation
- Test execution modes
- HTML reporting

**💡 Try This**:
1. Open UI mode: `npm run test:ui`
2. Click on [`auth.spec.ts`](e2e-tests/tests/auth.spec.ts)
3. Run the "should allow user to login" test
4. Watch each step execute
5. See the checkmarks appear!

---

## 📊 PART 4: Performance Testing with JMeter (15 minutes)

### Step 1: Install JMeter
**Download**: https://jmeter.apache.org/download_jmeter.cgi

**Windows Installation:**
1. Download ZIP
2. Extract to `C:\JMeter`
3. Add to PATH or run from `bin` folder

**Verify Installation:**
```powershell
# Navigate to JMeter bin directory
cd C:\JMeter\bin
jmeter --version
```

### Step 2: Open JMeter GUI
```powershell
# From JMeter bin directory
jmeter.bat

# OR from anywhere if in PATH
jmeter
```

### Step 3: Open the Load Test Plan
1. In JMeter GUI: **File → Open**
2. Navigate to: `<your-project>\performance-tests\load-test.jmx`
3. Click Open

### Step 4: Understand the Test Plan Structure

**Expand the tree to see:**
```
Load Test Plan
├── Thread Group (100 users)
│   ├── HTTP Request Defaults
│   ├── Product Endpoints
│   │   ├── GET /api/products
│   │   ├── GET /api/products/{id}
│   │   └── Search Products
│   ├── Cart Endpoints
│   │   └── GET /api/cart
│   └── View Results Tree (Listener)
└── Summary Report (Listener)
```

### Step 5: Make Sure API is Running

**In another terminal:**
```powershell
cd backend/ApparelStore.API
dotnet run
```

**Verify it's running:**
- Open browser to http://localhost:5000/api/products
- Should see JSON response

### Step 6: Run the Load Test (GUI Mode)

1. Click on **"View Results Tree"** (listener)
2. Click the **Green Play button** ▶️ at the top
3. Watch requests execute in real-time!

**What to observe:**
- Green = Success (200 OK)
- Red = Failure
- Response time for each request
- Response data (JSON)

### Step 7: View Summary Report

1. Click on **"Summary Report"** (listener)
2. See the metrics:
   - **# Samples**: Total requests
   - **Average**: Avg response time (ms)
   - **Min/Max**: Response time range
   - **Error %**: Failure rate
   - **Throughput**: Requests per second

### Step 8: Clear Results and Run Again
- Click **broom icon** 🧹 (Clear All)
- Click **Play** ▶️ again
- Compare results

### Step 9: Run from Command Line (Professional Mode)

```powershell
# Navigate to JMeter bin directory
cd C:\JMeter\bin

# Run test and generate HTML report
jmeter -n -t "<your-project-path>\performance-tests\load-test.jmx" -l results.jtl -e -o report
```

**Parameters:**
- `-n`: Non-GUI mode (faster)
- `-t`: Test plan file
- `-l`: Results log file
- `-e`: Generate report
- `-o`: Output folder

### Step 10: View HTML Report
```powershell
# Open the report
start report/index.html
```

**Beautiful dashboard with:**
- Response times over time
- Throughput
- Error rate
- Percentiles (90th, 95th, 99th)

### 🎓 What You Learned
- JMeter GUI basics
- Thread groups (virtual users)
- HTTP samplers
- Listeners (viewing results)
- CLI execution
- Performance metrics interpretation

**💡 Try This**:
1. Modify thread count: Click "Thread Group" → Change "Number of Threads" to 10
2. Run the test
3. Compare results with 100 threads
4. Which had better response times?

---

## 🧪 PART 5: API Testing with Playwright (Bonus!)

### Create a Simple API Test

**Create new file**: `e2e-tests/tests/api-products.spec.ts`

```typescript
import { test, expect } from '@playwright/test';

test.describe('Product API Tests', () => {
  
  test('GET /api/products returns product list', async ({ request }) => {
    const response = await request.get('http://localhost:5000/api/products');
    
    expect(response.ok()).toBeTruthy();
    expect(response.status()).toBe(200);
    
    const products = await response.json();
    expect(Array.isArray(products)).toBeTruthy();
    expect(products.length).toBeGreaterThan(0);
  });
  
  test('GET /api/products/{id} returns single product', async ({ request }) => {
    const response = await request.get('http://localhost:5000/api/products/1');
    
    expect(response.ok()).toBeTruthy();
    
    const product = await response.json();
    expect(product).toHaveProperty('id');
    expect(product).toHaveProperty('name');
    expect(product).toHaveProperty('price');
  });
  
  test('GET /api/products/{invalid} returns 404', async ({ request }) => {
    const response = await request.get('http://localhost:5000/api/products/99999');
    
    expect(response.status()).toBe(404);
  });
  
});
```

### Run API Tests
```powershell
cd e2e-tests
npm test api-products
```

**🎓 What You Learned:**
- API testing without UI
- Status code validation
- JSON response validation
- Error handling tests

---

## 📊 SUMMARY OF TOOLS

| Test Type | Tool | Location | Best For |
|-----------|------|----------|----------|
| Backend Unit | xUnit + Moq | `backend/ApparelStore.Tests/` | Business logic |
| Frontend Unit | Jest + RTL | `frontend/src/__tests__/` | Components & services |
| E2E | Playwright | `e2e-tests/tests/` | User workflows |
| Performance | JMeter | `performance-tests/` | Load & stress |
| API | Playwright | `e2e-tests/tests/` | API endpoints |

---

## 🎯 DAILY PRACTICE ROUTINE

### Week 1: Unit Testing
- **Day 1**: Run all backend tests, read 1 test file
- **Day 2**: Run all frontend tests, read 1 test file  
- **Day 3**: Write 1 simple backend unit test
- **Day 4**: Write 1 simple frontend unit test
- **Day 5**: Generate coverage reports, identify gaps

### Week 2: E2E Testing
- **Day 1**: Run E2E in UI mode, watch all tests
- **Day 2**: Read [`auth.spec.ts`](e2e-tests/tests/auth.spec.ts), understand structure
- **Day 3**: Modify 1 test, see it fail and pass
- **Day 4**: Write 1 new E2E test
- **Day 5**: Run tests on different browsers

### Week 3: Performance Testing
- **Day 1**: Install JMeter, open load test
- **Day 2**: Understand thread groups and samplers
- **Day 3**: Run load test, interpret results
- **Day 4**: Modify test parameters, compare results
- **Day 5**: Create custom test for 1 endpoint

---

## 🆘 TROUBLESHOOTING

### Backend Tests Fail
```powershell
# Clean and rebuild
cd backend
dotnet clean
dotnet restore
dotnet build
dotnet test
```

### Frontend Tests Fail
```powershell
# Clear cache and reinstall
cd frontend
rm -r node_modules
rm package-lock.json
npm install
npm test
```

### Playwright Tests Fail
```powershell
# Reinstall browsers
cd e2e-tests
npx playwright install
```

### JMeter Connection Errors
- ✅ Make sure API is running: `dotnet run` in `backend/ApparelStore.API`
- ✅ Check port 5000 is not blocked
- ✅ Verify URL in JMeter: `http://localhost:5000`

---

## ✅ CHECKLIST: Your First Hour

- [ ] Run backend unit tests
- [ ] Run frontend unit tests  
- [ ] Run E2E tests in UI mode (MUST TRY!)
- [ ] Open 1 test file and understand it
- [ ] Generate a coverage report
- [ ] Install JMeter
- [ ] Open load test in JMeter GUI
- [ ] Run 1 performance test
- [ ] View HTML performance report
- [ ] Bookmark useful documentation links

---

## 🎓 NEXT STEPS

After completing this quick start:

1. **Read the full guide**: [`TESTING_GUIDE.md`](TESTING_GUIDE.md)
2. **Practice writing tests**: Start with simple unit tests
3. **Explore CI/CD**: How to run tests automatically
4. **Join communities**: 
   - [Ministry of Testing](https://www.ministryoftesting.com/)
   - [Test Automation University](https://testautomationu.applitools.com/)
   - Playwright Discord

---

**🎉 Congratulations!** You've now run all major types of tests. The best way to learn is by doing - keep practicing!

**Remember**: Every expert was once a beginner. The fact that you're starting this journey shows initiative. Keep going! 🚀
