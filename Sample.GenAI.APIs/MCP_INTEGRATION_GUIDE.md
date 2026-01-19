# MCP Integration Guide for GenAI Applications

This document explains how the REST API endpoints are designed for Model Context Protocol (MCP) integration and GenAI application consumption.

## MCP-Friendly Design Principles

### 1. Comprehensive XML Documentation
All API endpoints include detailed XML documentation comments that are:
- **Descriptive**: Clear explanations of what each endpoint does
- **Contextual**: Includes use cases and when to use each endpoint
- **Complete**: Documents all parameters, return types, and response codes
- **AI-Readable**: Structured in a way that LLMs can easily parse and understand

### 2. RESTful Architecture
The API follows REST best practices:
- **Resource-based URLs**: `/api/inventory`, `/api/orders`, etc.
- **HTTP verbs**: GET (retrieve), POST (create), PUT (update all), PATCH (partial update), DELETE (remove)
- **Stateless**: Each request contains all necessary information
- **Predictable patterns**: Consistent URL structure across all endpoints

### 3. Semantic Endpoint Naming
Endpoints use clear, descriptive names that indicate their purpose:
- `/api/inventory/low-stock/{threshold}` - Self-explanatory purpose
- `/api/orders/date-range` - Clear filtering capability
- `/api/returns/refund-status/{status}` - Specific status type indicated

### 4. Swagger/OpenAPI Integration
The API includes full Swagger documentation accessible at `/swagger`:
- Interactive API explorer
- Complete schema definitions
- Request/response examples
- Try-it-out functionality

## Using the API with GenAI Applications

### Natural Language to API Mapping

GenAI applications can map natural language queries to API endpoints:

| User Query | API Endpoint | Method |
|------------|-------------|--------|
| "Show me all products" | `/api/inventory` | GET |
| "What items are low in stock?" | `/api/inventory/low-stock/10` | GET |
| "Find orders for customer John" | `/api/orders/customer/John` | GET |
| "Get all pending returns" | `/api/returns/return-status/Pending` | GET |
| "Update order status to shipped" | `/api/orders/{orderId}/status` | PATCH |
| "Add a new product to inventory" | `/api/inventory` | POST |

### Response Structure

All endpoints return consistent JSON structures:

**Success Responses:**
```json
{
  "field1": "value1",
  "field2": "value2"
}
```

**Error Responses:**
```json
"Error message describing the issue"
```

### Status Codes for AI Decision Making

The API uses standard HTTP status codes that GenAI can interpret:

- **200 OK**: Successful GET request
- **201 Created**: Successful POST request, resource created
- **204 No Content**: Successful PUT/PATCH/DELETE, no content to return
- **400 Bad Request**: Invalid input data
- **404 Not Found**: Resource doesn't exist

## API Capabilities by Domain

### Inventory Management
GenAI applications can:
- Check stock levels and identify low inventory
- Search products by name or category
- Update prices and stock quantities
- Add new products or remove discontinued ones

**Key Endpoints:**
- `GET /api/inventory/low-stock/{threshold}` - Proactive stock monitoring
- `PATCH /api/inventory/{productSKU}/stock` - Quick stock updates
- `GET /api/inventory/search/{productName}` - Product discovery

### Order Management
GenAI applications can:
- Track order status and history
- Find orders by customer or date range
- Update order statuses through lifecycle
- Create new orders programmatically

**Key Endpoints:**
- `GET /api/orders/customer/{customerName}` - Customer order history
- `GET /api/orders/date-range` - Time-based reporting
- `PATCH /api/orders/{orderId}/status` - Order tracking updates

### Order Details Management
GenAI applications can:
- View complete order breakdowns
- Analyze product sales by SKU
- Modify order line items
- Calculate order totals

**Key Endpoints:**
- `GET /api/orderdetails/order/{orderId}` - Complete order contents
- `GET /api/orderdetails/product/{productSKU}` - Product sales analysis
- `PATCH /api/orderdetails/{detailId}/quantity` - Order modifications

### Returns & Refunds Management
GenAI applications can:
- Process return requests
- Track refund status
- Identify return patterns
- Update return and refund statuses independently

**Key Endpoints:**
- `GET /api/returns/order/{orderId}` - Order-specific returns
- `PATCH /api/returns/{returnId}/return-status` - Return workflow
- `PATCH /api/returns/{returnId}/refund-status` - Refund processing

## Integration Examples for GenAI

### Example 1: Customer Service Bot
```
User: "What's the status of my order O1001?"
AI Action: GET /api/orders/O1001
AI Response: "Your order is currently Shipped and was sent out on [date]."
```

### Example 2: Inventory Assistant
```
User: "Which products need restocking?"
AI Action: GET /api/inventory/low-stock/10
AI Response: "You have 5 products with stock below 10 units: [list products]."
```

### Example 3: Return Processing
```
User: "Customer wants to return order ORD123"
AI Action 1: GET /api/orders/ORD123 (verify order exists)
AI Action 2: POST /api/returns (create return record)
AI Response: "Return request RET456 has been created for order ORD123."
```

### Example 4: Sales Analysis
```
User: "How many times was PROD001 ordered this month?"
AI Action 1: GET /api/orders/date-range?startDate=2024-01-01&endDate=2024-01-31
AI Action 2: GET /api/orderdetails/product/PROD001
AI Response: "Product PROD001 was ordered [X] times in January 2024."
```

## OpenAPI/Swagger Schema

Access the complete OpenAPI schema at:
- **Swagger UI**: `http://localhost:5001/swagger`
- **OpenAPI JSON**: `http://localhost:5001/swagger/v1/swagger.json`

This schema can be:
- Used for automatic client generation
- Parsed by GenAI systems for API understanding
- Referenced for complete type definitions
- Integrated into AI training or context

## Best Practices for GenAI Integration

1. **Always check 404 responses** - Handle missing resources gracefully
2. **Use specific endpoints** - Prefer `/inventory/low-stock/10` over fetching all and filtering
3. **Batch related operations** - Get order details after retrieving an order
4. **Handle partial updates** - Use PATCH for single-field updates to avoid overwriting data
5. **Validate before creation** - Check if resources exist before creating duplicates
6. **Use meaningful status values** - Consistent status strings (Pending, Shipped, etc.)

## MCP Server Implementation

This API is ready for MCP server integration:
- All endpoints have descriptive names and documentation
- Function signatures are clear and consistent
- Response types are well-defined
- Error handling is standardized
- No authentication required (suitable for internal AI agents)

## Testing with AI

The `.http` file includes comprehensive test cases that can be:
- Used as examples for AI learning
- Referenced for request/response formats
- Executed for validation
- Modified for edge case testing
