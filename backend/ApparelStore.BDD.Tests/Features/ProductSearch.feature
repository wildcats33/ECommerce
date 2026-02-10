Feature: Product Search
    As a customer
    I want to search for products
    So that I can find items I'm interested in purchasing

Background:
    Given the following products exist in the catalog:
        | Name                | Category | Price | Stock |
        | Blue Denim Jeans    | Pants    | 59.99 | 10    |
        | Red Cotton T-Shirt  | Shirts   | 24.99 | 25    |
        | Black Leather Jacket| Jackets  | 199.99| 5     |
        | White Sneakers      | Shoes    | 79.99 | 15    |
        | Summer Dress        | Dresses  | 89.99 | 8     |

Scenario: Search products by name
    Given I am on the products page
    When I search for "Jeans"
    Then I should see 1 product in the results
    And the results should contain "Blue Denim Jeans"

Scenario: Search products by category
    Given I am on the products page
    When I filter by category "Shirts"
    Then I should see products only from "Shirts" category
    And the results should contain "Red Cotton T-Shirt"

Scenario: Filter products by price range
    Given I am on the products page
    When I filter products with price between 50 and 100
    Then I should see 3 products in the results
    And all products should have prices between 50 and 100

Scenario: Search with no results
    Given I am on the products page
    When I search for "Nonexistent Product"
    Then I should see 0 products in the results
    And I should see a "No products found" message

Scenario Outline: Search multiple product types
    Given I am on the products page
    When I search for "<SearchTerm>"
    Then I should see <ResultCount> product in the results
    And the results should contain "<ProductName>"

    Examples:
        | SearchTerm | ResultCount | ProductName             |
        | Jacket     | 1           | Black Leather Jacket    |
        | Sneakers   | 1           | White Sneakers          |
        | Dress      | 1           | Summer Dress            |

Scenario: Sort products by price ascending
    Given I am on the products page
    When I sort products by "price" in "ascending" order
    Then the first product should be "Red Cotton T-Shirt"
    And the last product should be "Black Leather Jacket"

Scenario: View out of stock products
    Given a product "Limited Edition Coat" with 0 stock exists
    When I am on the products page
    Then "Limited Edition Coat" should be marked as "Out of Stock"
    And the add to cart button should be disabled for "Limited Edition Coat"
