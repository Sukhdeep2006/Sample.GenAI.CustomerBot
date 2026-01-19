# REST API Endpoints Documentation

This document provides an overview of all REST API endpoints exposed for the DataAccessLayer functionality.

## Base URL
`http://localhost:5001/api`

## Controllers Overview

### 1. Inventory Controller (`/api/inventory`)

Manages product inventory operations.

#### Endpoints:

- **GET** `/api/inventory` - Get all inventory items
- **GET** `/api/inventory/{productSKU}` - Get inventory by product SKU
- **GET** `/api/inventory/category/{category}` - Get inventory items by category
- **GET** `/api/inventory/search/{productName}` - Search inventory by product name
- **GET** `/api/inventory/low-stock/{threshold}` - Get items with stock below threshold
- **POST** `/api/inventory` - Add new inventory item
- **PUT** `/api/inventory/{productSKU}` - Update complete inventory item
- **PATCH** `/api/inventory/{productSKU}/stock` - Update only stock quantity
- **PATCH** `/api/inventory/{productSKU}/price` - Update only price
- **DELETE** `/api/inventory/{productSKU}` - Delete inventory item

### 2. Orders Controller (`/api/orders`)

Manages customer orders.

#### Endpoints:

- **GET** `/api/orders` - Get all orders
- **GET** `/api/orders/{orderId}` - Get order by ID
- **GET** `/api/orders/customer/{customerName}` - Get orders by customer name
- **GET** `/api/orders/status/{status}` - Get orders by status
- **GET** `/api/orders/date-range?startDate={start}&endDate={end}` - Get orders within date range
- **POST** `/api/orders` - Create new order
- **PUT** `/api/orders/{orderId}` - Update complete order
- **PATCH** `/api/orders/{orderId}/status` - Update only order status
- **DELETE** `/api/orders/{orderId}` - Delete order

### 3. Order Details Controller (`/api/orderdetails`)

Manages order line items and details.

#### Endpoints:

- **GET** `/api/orderdetails` - Get all order details
- **GET** `/api/orderdetails/{detailId}` - Get order detail by detail ID
- **GET** `/api/orderdetails/order/{orderId}` - Get all details for an order
- **GET** `/api/orderdetails/product/{productSKU}` - Get order details by product SKU
- **POST** `/api/orderdetails` - Add new order detail
- **PUT** `/api/orderdetails/{detailId}` - Update complete order detail
- **PATCH** `/api/orderdetails/{detailId}/quantity` - Update only quantity
- **DELETE** `/api/orderdetails/{detailId}` - Delete order detail by detail ID
- **DELETE** `/api/orderdetails/order/{orderId}` - Delete all details for an order

### 4. Returns Controller (`/api/returns`)

Manages product returns and refunds.

#### Endpoints:

- **GET** `/api/returns` - Get all returns
- **GET** `/api/returns/{returnId}` - Get return by return ID
- **GET** `/api/returns/order/{orderId}` - Get returns for an order
- **GET** `/api/returns/return-status/{returnStatus}` - Get returns by return status
- **GET** `/api/returns/refund-status/{refundStatus}` - Get returns by refund status
- **POST** `/api/returns` - Create new return
- **PUT** `/api/returns/{returnId}` - Update complete return record
- **PATCH** `/api/returns/{returnId}/return-status` - Update only return status
- **PATCH** `/api/returns/{returnId}/refund-status` - Update only refund status
- **DELETE** `/api/returns/{returnId}` - Delete return record

## Data Models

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

## Testing

Use the `Sample.GenAI.APIs.http` file to test all endpoints. The file contains sample requests for all operations.

## Swagger Documentation

When running in development mode, access Swagger UI at:
`http://localhost:5001/swagger`

This provides an interactive API documentation and testing interface.
