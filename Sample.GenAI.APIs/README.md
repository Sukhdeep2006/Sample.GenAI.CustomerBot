# GenAI Customer Bot REST API

A comprehensive REST API designed for GenAI application integration, providing full CRUD operations for inventory, orders, order details, and returns management.

## ? Features

- **MCP-Friendly**: Designed for Model Context Protocol integration
- **Full Documentation**: XML comments on all endpoints for AI consumption
- **Swagger/OpenAPI**: Interactive API documentation at `/swagger`
- **RESTful Design**: Consistent, predictable endpoint structure
- **GenAI Optimized**: Clear descriptions and semantic naming for AI agents

## ?? API Endpoints

### Inventory Management (`/api/inventory`)
- ? Get all inventory items
- ? Get by product SKU
- ? Filter by category
- ? Search by product name
- ? Find low-stock items
- ? Add, update, delete products
- ? Update stock and price independently

### Order Management (`/api/orders`)
- ? Get all orders
- ? Get by order ID
- ? Filter by customer name
- ? Filter by order status
- ? Query by date range
- ? Create, update, delete orders
- ? Update order status

### Order Details (`/api/orderdetails`)
- ? Get all order line items
- ? Get by detail ID
- ? Get all items for an order
- ? Get orders containing a product
- ? Add, update, delete line items
- ? Update quantities
- ? Bulk delete by order

### Returns & Refunds (`/api/returns`)
- ? Get all returns
- ? Get by return ID
- ? Filter by order ID
- ? Filter by return status
- ? Filter by refund status
- ? Create, update, delete returns
- ? Update return and refund statuses independently

## ?? Getting Started

### Prerequisites
- .NET 8 SDK
- Visual Studio 2022 or VS Code

### Running the API

1. **Build the project:**
   ```bash
   dotnet build
   ```

2. **Run the API:**
   ```bash
   dotnet run --project Sample.GenAI.APIs
   ```

3. **Access Swagger UI:**
   Navigate to `http://localhost:5001/swagger`

### Testing Endpoints

Use the provided `.http` file (`Sample.GenAI.APIs.http`) with Visual Studio or REST Client extension:
- 40+ pre-configured test requests
- Examples for all CRUD operations
- Sample data for quick testing

## ?? GenAI Integration

### Key Design Principles

1. **Comprehensive Documentation**: Every endpoint includes detailed XML comments explaining:
   - What the endpoint does
   - When to use it
   - Parameter descriptions
   - Response types and status codes

2. **Semantic Naming**: Endpoint names clearly indicate their purpose
   ```
   GET /api/inventory/low-stock/10
   GET /api/orders/customer/John
   PATCH /api/returns/RET001/refund-status
   ```

3. **Consistent Patterns**: All controllers follow the same structure:
   - `GET` for retrieval
   - `POST` for creation
   - `PUT` for full updates
   - `PATCH` for partial updates
   - `DELETE` for removal

### Example GenAI Conversations

**Scenario 1: Customer Inquiry**
```
User: "What's in order ORD001?"
AI: GET /api/orderdetails/order/ORD001
AI: "Order ORD001 contains: [list of products with quantities]"
```

**Scenario 2: Inventory Management**
```
User: "Show me products that need restocking"
AI: GET /api/inventory/low-stock/10
AI: "5 products have stock below 10 units: [list]"
```

**Scenario 3: Return Processing**
```
User: "Approve return RET001"
AI: PATCH /api/returns/RET001/return-status with body "Approved"
AI: "Return RET001 has been approved"
```

## ?? Documentation Files

- **`API_DOCUMENTATION.md`**: Complete API reference with all endpoints
- **`MCP_INTEGRATION_GUIDE.md`**: Detailed guide for MCP and GenAI integration
- **`Sample.GenAI.APIs.http`**: Ready-to-use test requests for all endpoints

## ?? API Response Codes

| Code | Meaning | Usage |
|------|---------|-------|
| 200 | OK | Successful GET request |
| 201 | Created | Successful POST, resource created |
| 204 | No Content | Successful PUT/PATCH/DELETE |
| 400 | Bad Request | Invalid input data |
| 404 | Not Found | Resource doesn't exist |

## ??? Data Models

### Inventory
```json
{
  "productSKU": "string",
  "productName": "string",
  "category": "string",
  "stockQuantity": "string",
  "price": "string",
  "lastRestocked": "string"
}
```

### Order
```json
{
  "orderID": "string",
  "customerName": "string",
  "orderDate": "string",
  "status": "string",
  "shippingDate": "string",
  "deliveryDate": "string",
  "totalAmount": "string"
}
```

### OrderDetail
```json
{
  "detailID": "string",
  "orderID": "string",
  "productSKU": "string",
  "productName": "string",
  "quantity": "string",
  "unitPrice": "string"
}
```

### Return
```json
{
  "returnID": "string",
  "orderID": "string",
  "returnDate": "string",
  "returnStatus": "string",
  "refundAmount": "string",
  "refundStatus": "string"
}
```

## ?? Use Cases

### Customer Service Bot
- Look up order status
- Check product availability
- Process returns
- Track shipments

### Inventory Assistant
- Monitor stock levels
- Alert on low inventory
- Track restocking needs
- Manage product catalog

### Sales Analytics
- Analyze order patterns
- Track product performance
- Monitor return rates
- Generate reports

### Order Management
- Create new orders
- Update order statuses
- Manage order details
- Process cancellations

## ?? Security Note

This API is designed for internal use and GenAI integration. For production:
- Add authentication/authorization
- Implement rate limiting
- Add input validation
- Enable CORS as needed
- Add logging and monitoring

## ?? OpenAPI Schema

The complete OpenAPI schema is available at:
- **JSON**: `http://localhost:5001/swagger/v1/swagger.json`
- **Swagger UI**: `http://localhost:5001/swagger`

This schema can be used for:
- Automatic client generation
- AI model training
- Integration testing
- Documentation generation

## ?? Contributing

This API is designed to be extended. To add new functionality:
1. Add methods to repository classes
2. Create controller endpoints with XML documentation
3. Add test cases to `.http` file
4. Update documentation

## ?? Support

For questions or issues:
- Check the `MCP_INTEGRATION_GUIDE.md` for integration help
- Review `API_DOCUMENTATION.md` for endpoint details
- Test with the `.http` file examples
- Explore the Swagger UI for interactive documentation
