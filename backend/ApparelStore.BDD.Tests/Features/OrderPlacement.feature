Feature: Order Placement
    As a customer
    I want to place orders for products in my cart
    So that I can purchase the items I want

Background:
    Given I am a registered user "customer@example.com"
    And I am logged in
    And I have the following shipping address:
        | Street          | City        | State | ZipCode | Country |
        | 123 Main St     | Springfield | IL    | 62701   | USA     |

Scenario: Place order with single item
    Given I have the following items in my cart:
        | Product       | Quantity | Price |
        | Blue T-Shirt  | 1        | 24.99 |
    When I proceed to checkout
    And I confirm my shipping address
    And I select "Standard Shipping" delivery method
    And I enter valid payment information
    And I place the order
    Then the order should be created successfully
    And the order status should be "Pending"
    And the order total should be 24.99
    And my cart should be empty
    And I should receive an order confirmation email

Scenario: Place order with multiple items
    Given I have the following items in my cart:
        | Product       | Quantity | Price |
        | Blue T-Shirt  | 2        | 24.99 |
        | Black Jeans   | 1        | 69.99 |
        | Red Hoodie    | 1        | 45.00 |
    When I proceed to checkout
    And I confirm my shipping address
    And I select "Express Shipping" delivery method
    And I enter valid payment information
    And I place the order
    Then the order should be created successfully
    And the order should contain 3 unique items
    And the order total should be 164.97

Scenario: Cannot place order with empty cart
    Given my shopping cart is empty
    When I attempt to proceed to checkout
    Then I should see an error "Cart is empty"
    And I should remain on the cart page

Scenario: Order reduces product stock
    Given "Limited Edition Shirt" has 5 items in stock
    And I have the following items in my cart:
        | Product              | Quantity | Price |
        | Limited Edition Shirt| 3        | 89.99 |
    When I proceed to checkout
    And I confirm my shipping address
    And I select "Standard Shipping" delivery method
    And I enter valid payment information
    And I place the order
    Then the order should be created successfully
    And "Limited Edition Shirt" should have 2 items in stock

Scenario: Cannot place order if stock depleted during checkout
    Given "Popular Jacket" has 1 item in stock
    And I have 1 "Popular Jacket" in my cart
    And another customer purchases the last "Popular Jacket"
    When I attempt to place the order
    Then I should see an error "Product is no longer available"
    And the order should not be created

Scenario Outline: Calculate shipping costs correctly
    Given I have items totaling <Subtotal> in my cart
    When I proceed to checkout
    And I select "<ShippingMethod>" delivery method
    Then the shipping cost should be <ShippingCost>
    And the order total should be <OrderTotal>

    Examples:
        | Subtotal | ShippingMethod  | ShippingCost | OrderTotal |
        | 50.00    | Standard Shipping| 5.99        | 55.99      |
        | 50.00    | Express Shipping | 15.99       | 65.99      |
        | 150.00   | Standard Shipping| 0.00        | 150.00     |
        | 150.00   | Express Shipping | 15.99       | 165.99     |

Scenario: View order history
    Given I have placed the following orders:
        | OrderId | Date       | Total  | Status    |
        | 1001    | 2026-01-15 | 99.99  | Delivered |
        | 1002    | 2026-02-01 | 149.99 | Shipped   |
    When I view my order history
    Then I should see 2 orders
    And order "1001" should have status "Delivered"
    And order "1002" should have status "Shipped"

Scenario: Cancel pending order
    Given I have a pending order "2001" with total 75.50
    When I cancel order "2001"
    Then order "2001" status should be "Cancelled"
    And I should receive a cancellation confirmation email
    And the product stock should be restored

Scenario: Cannot cancel shipped order
    Given I have an order "3001" with status "Shipped"
    When I attempt to cancel order "3001"
    Then I should see an error "Cannot cancel order that has been shipped"
    And order "3001" status should remain "Shipped"
