Feature: Shopping Cart Management
    As a customer
    I want to manage items in my shopping cart
    So that I can control what I'm going to purchase

Background:
    Given I am a registered user "john@example.com"
    And I am logged in
    And the following products are available:
        | ProductId | Name              | Price | Stock |
        | 1         | White T-Shirt     | 19.99 | 50    |
        | 2         | Blue Jeans        | 59.99 | 20    |
        | 3         | Red Hoodie        | 45.00 | 15    |

Scenario: Add single item to empty cart
    Given my shopping cart is empty
    When I add 1 "White T-Shirt" to my cart
    Then my cart should contain 1 item
    And the cart total should be 19.99

Scenario: Add multiple quantities of same item
    Given my shopping cart is empty
    When I add 3 "White T-Shirt" to my cart
    Then my cart should contain 1 unique item
    And the quantity of "White T-Shirt" should be 3
    And the cart total should be 59.97

Scenario: Add different items to cart
    Given my shopping cart is empty
    When I add 1 "White T-Shirt" to my cart
    And I add 2 "Blue Jeans" to my cart
    Then my cart should contain 2 unique items
    And the cart total should be 139.97

Scenario: Update item quantity in cart
    Given I have the following items in my cart:
        | Product       | Quantity |
        | White T-Shirt | 2        |
        | Blue Jeans    | 1        |
    When I update "White T-Shirt" quantity to 4
    Then the quantity of "White T-Shirt" should be 4
    And the cart total should be 139.96

Scenario: Remove item from cart
    Given I have the following items in my cart:
        | Product       | Quantity |
        | White T-Shirt | 2        |
        | Blue Jeans    | 1        |
    When I remove "Blue Jeans" from my cart
    Then my cart should contain 1 unique item
    And the cart should not contain "Blue Jeans"
    And the cart total should be 39.98

Scenario: Clear entire cart
    Given I have the following items in my cart:
        | Product       | Quantity |
        | White T-Shirt | 2        |
        | Blue Jeans    | 1        |
        | Red Hoodie    | 1        |
    When I clear my cart
    Then my cart should be empty
    And the cart total should be 0

Scenario: Cannot add out of stock item
    Given a product "Limited Jacket" with 0 stock exists
    When I attempt to add 1 "Limited Jacket" to my cart
    Then I should see an error "Product is out of stock"
    And my cart should not contain "Limited Jacket"

Scenario: Cannot exceed available stock
    Given "White T-Shirt" has 50 items in stock
    When I attempt to add 51 "White T-Shirt" to my cart
    Then I should see an error "Insufficient stock available"
    And the quantity of "White T-Shirt" should be 0

Scenario: Cart persists across sessions
    Given I have the following items in my cart:
        | Product       | Quantity |
        | White T-Shirt | 2        |
    When I log out
    And I log in as "john@example.com"
    Then my cart should contain 1 unique item
    And the cart should contain "White T-Shirt" with quantity 2
