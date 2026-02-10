# JMeter Performance Testing Guide

## Overview
This directory contains JMeter test plans for performance testing the Apparel Store API.

## Test Plans

### 1. Load Test (`load-test.jmx`)
- **Purpose**: Test system performance under expected load
- **Configuration**:
  - Users: 100 concurrent users
  - Ramp-up: 60 seconds
  - Duration: 5 minutes
  - Loops: Until duration complete

### 2. Stress Test (`stress-test.jmx`)
- **Purpose**: Identify system breaking point
- **Configuration**:
  - Users: Start at 100, increase to 1000
  - Ramp-up: 300 seconds
  - Duration: 15 minutes

### 3. Spike Test (`spike-test.jmx`)
- **Purpose**: Test system behavior under sudden traffic spikes
- **Configuration**:
  - Normal load: 50 users
  - Spike: 500 users
  - Spike duration: 1 minute

### 4. Endurance Test (`endurance-test.jmx`)
- **Purpose**: Test system stability over extended period
- **Configuration**:
  - Users: 200 concurrent users
  - Duration: 2 hours

## API Endpoints Tested

### Product Endpoints
- GET /api/products (Get all products)
- GET /api/products/{id} (Get product by ID)
- GET /api/products/search?q={query} (Search products)
- GET /api/products/featured (Get featured products)

### Cart Endpoints  
- GET /api/cart (Get user cart)
- POST /api/cart/items (Add item to cart)
- PUT /api/cart/items/{id} (Update cart item)
- DELETE /api/cart/items/{id} (Remove cart item)

### Order Endpoints
- POST /api/orders (Create order)
- GET /api/orders (Get user orders)
- GET /api/orders/{id} (Get order details)

### Authentication Endpoints
- POST /api/auth/login
- POST /api/auth/register

## How to Run

### Prerequisites
1. Install Apache JMeter (https://jmeter.apache.org/)
2. Ensure the API is running on http://localhost:5000

### Running Tests

#### Using JMeter GUI (Development)
```bash
jmeter -t performance-tests/load-test.jmx
```

#### Using JMeter CLI (Production/CI)
```bash
jmeter -n -t performance-tests/load-test.jmx -l results/load-test-results.jtl -e -o results/load-test-report
```

#### Parameters:
- `-n`: Non-GUI mode
- `-t`: Test plan file
- `-l`: Log file for results
- `-e`: Generate report dashboard
- `-o`: Output folder for report

## Performance Metrics

### Key Metrics to Monitor
1. **Response Time**:
   - Average: < 500ms
   - 95th Percentile: < 1000ms
   - 99th Percentile: < 2000ms

2. **Throughput**:
   - Target: > 100 requests/second
   - With 100 concurrent users

3. **Error Rate**:
   - Target: < 1%
   - Success rate: > 99%

4. **Resource Utilization**:
   - CPU: < 70% average
   - Memory: < 80% usage
   - Database connections: Monitor pool usage

## Test Scenarios

### Scenario 1: Browse Products
1. Load homepage
2. Get all products
3. Search for specific products
4. View product details

### Scenario 2: Shopping Flow
1. Register/Login
2. Browse products
3. Add items to cart
4. View cart
5. Update cart quantities
6. Remove items from cart

### Scenario 3: Checkout Flow
1. Login
2. Add products to cart
3. Create order
4. View order confirmation

## Results Interpretation

### Understanding JMeter Reports

#### Summary Report
- **Label**: Request name
- **Samples**: Number of requests
- **Average**: Average response time
- **Min/Max**: Minimum and maximum response times
- **Std. Dev.**: Standard deviation
- **Error %**: Percentage of failed requests
- **Throughput**: Requests per second
- **KB/sec**: Data transfer rate

#### Aggregate Report
Similar to summary but with additional percentiles (90%, 95%, 99%)

### Common Issues and Solutions

1. **High Response Times**
   - Check database query performance
   - Review API endpoint optimization
   - Consider caching strategies

2. **High Error Rates**
   - Check server logs
   - Verify database connection pool size
   - Check for resource exhaustion

3. **Low Throughput**
   - Scale horizontally (add more servers)
   - Optimize database indexes
   - Implement caching

## Configuration Files

### HTTP Request Defaults
- Server: localhost
- Port: 5000
- Protocol: http
- Content Encoding: UTF-8

### HTTP Header Manager
Headers included:
- Content-Type: application/json
- Accept: application/json
- Authorization: Bearer ${token} (for authenticated requests)

### CSV Data Sets
Location: `test-data/`
- users.csv: Test user credentials
- products.csv: Product IDs for testing

## Best Practices

1. **Start Small**: Begin with low load and gradually increase
2. **Monitor Resources**: Watch CPU, memory, disk I/O during tests
3. **Isolate Tests**: Run performance tests in isolated environment
4. **Consistent Data**: Use consistent test data for reproducibility
5. **Regular Testing**: Run performance tests regularly, not just before release

## Continuous Integration

### Jenkins Integration
```groovy
stage('Performance Tests') {
    steps {
        sh 'jmeter -n -t performance-tests/load-test.jmx -l results.jtl'
        perfReport sourceDataFiles: 'results.jtl'
    }
}
```

### Azure DevOps Integration
```yaml
- task: JMeter@1
  inputs:
    testPlan: 'performance-tests/load-test.jmx'
    outputDir: '$(Build.ArtifactStagingDirectory)'
```

## Troubleshooting

### Common Errors

1. **Connection Timeout**
   - Increase timeout in HTTP Request
   - Check if API is running

2. **Out of Memory**
   - Increase JMeter heap size: `jmeter -Xmx4g`
   - Use non-GUI mode for better performance

3. **Too Many Open Files**
   - Increase system file descriptor limit
   - Reduce number of threads

## Support

For issues or questions:
- Check JMeter documentation: https://jmeter.apache.org/usermanual/
- Review API logs for errors
- Monitor database performance
