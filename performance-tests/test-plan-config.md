# JMeter Test Plan Configuration

## Load Test Configuration
```
Thread Group: Load Test
- Number of Threads (users): 100
- Ramp-Up Period (seconds): 60
- Loop Count: Infinite
- Duration (seconds): 300

HTTP Request Defaults:
- Server Name: localhost
- Port: 5000
- Protocol: http

Samplers:
1. GET /api/products
2. GET /api/products/${productId}
3. GET /api/products/search?q=shirt
4. GET /api/products/featured?count=10

Assertions:
- Response Code: 200
- Response Time: < 1000ms

Listeners:
- View Results Tree
- Summary Report
- Aggregate Report
- Graph Results
```

## Stress Test Configuration
```
Thread Group: Stress Test
- Number of Threads: 1000
- Ramp-Up Period: 300 seconds
- Loop Count: 10

Ultimate Thread Group (stepped load):
- Step 1: 100 users, hold for 2 minutes
- Step 2: 300 users, hold for 3 minutes
- Step 3: 500 users, hold for 3 minutes
- Step 4: 1000 users, hold for 5 minutes
- Shutdown: 60 seconds
```

## Key Performance Indicators

### Response Time Targets
- Homepage: < 1000ms
- Product List: < 800ms
- Product Detail: < 600ms
- Add to Cart: < 500ms
- Checkout: < 1500ms

### Throughput Targets
- Minimum: 50 req/sec
- Target: 100 req/sec
- Maximum: 200 req/sec

### Error Rate
- Maximum acceptable: 1%
- Critical threshold: 5%

## Monitoring Points

### Application Metrics
- API response times
- Database query times
- Cache hit/miss ratio
- Thread pool utilization

### System Metrics
- CPU usage
- Memory usage
- Network I/O
- Disk I/O
- Database connections

## Test Execution Schedule

### Regular Performance Tests
- **Daily**: Quick load test (100 users, 5 minutes)
- **Weekly**: Full load test (100 users, 30 minutes)
- **Monthly**: Stress test (up to 1000 users)
- **Quarterly**: Endurance test (24 hours)

### Before Release
- Full regression test suite
- Load test with production-like data
- Stress test to determine capacity
- Spike test for resilience verification
