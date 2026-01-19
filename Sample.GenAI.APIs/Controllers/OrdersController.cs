using Microsoft.AspNetCore.Mvc;
using Sample.GenAI.DataAccessLayer.Models;
using Sample.GenAI.DataAccessLayer.Repositories;

namespace Sample.GenAI.APIs.Controllers;

/// <summary>
/// Manages customer orders including order creation, tracking, status updates, and order lifecycle management.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class OrdersController : ControllerBase
{
    private readonly OrderRepository _repository;

    public OrdersController()
    {
        _repository = new OrderRepository();
    }

    /// <summary>
    /// Retrieves all orders in the system.
    /// </summary>
    /// <returns>A complete list of all orders with customer details, dates, and statuses.</returns>
    /// <response code="200">Returns the complete list of orders.</response>
    [HttpGet]
    [ProducesResponseType(typeof(List<Order>), StatusCodes.Status200OK)]
    public ActionResult<List<Order>> GetAll()
    {
        var orders = _repository.GetAll();
        return Ok(orders);
    }

    /// <summary>
    /// Retrieves a specific order by its unique order ID.
    /// </summary>
    /// <param name="orderId">The unique order identifier (e.g., ORD001).</param>
    /// <returns>The order details including customer information, dates, status, and total amount.</returns>
    /// <response code="200">Returns the requested order.</response>
    /// <response code="404">If the order with the specified ID is not found.</response>
    [HttpGet("{orderId}")]
    [ProducesResponseType(typeof(Order), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Order> GetByOrderId(string orderId)
    {
        var order = _repository.GetByOrderId(orderId);
        if (order == null)
            return NotFound($"Order with ID '{orderId}' not found.");
        return Ok(order);
    }

    /// <summary>
    /// Retrieves all orders for a specific customer using case-insensitive partial name matching.
    /// </summary>
    /// <param name="customerName">The customer name or partial name to search for.</param>
    /// <returns>A list of orders matching the customer name criteria.</returns>
    /// <response code="200">Returns all orders for the specified customer.</response>
    [HttpGet("customer/{customerName}")]
    [ProducesResponseType(typeof(List<Order>), StatusCodes.Status200OK)]
    public ActionResult<List<Order>> GetByCustomerName(string customerName)
    {
        var orders = _repository.GetByCustomerName(customerName);
        return Ok(orders);
    }

    /// <summary>
    /// Retrieves all orders with a specific status.
    /// Common statuses include: Pending, Processing, Shipped, Delivered, Cancelled.
    /// </summary>
    /// <param name="status">The order status to filter by (e.g., Shipped, Pending, Delivered).</param>
    /// <returns>A list of orders with the specified status.</returns>
    /// <response code="200">Returns all orders with the specified status.</response>
    [HttpGet("status/{status}")]
    [ProducesResponseType(typeof(List<Order>), StatusCodes.Status200OK)]
    public ActionResult<List<Order>> GetByStatus(string status)
    {
        var orders = _repository.GetByStatus(status);
        return Ok(orders);
    }

    /// <summary>
    /// Retrieves orders placed within a specific date range.
    /// Useful for reporting, analytics, and finding orders from a particular time period.
    /// </summary>
    /// <param name="startDate">The start date in YYYY-MM-DD format (e.g., 2024-01-01).</param>
    /// <param name="endDate">The end date in YYYY-MM-DD format (e.g., 2024-12-31).</param>
    /// <returns>A list of orders placed between the start and end dates (inclusive).</returns>
    /// <response code="200">Returns all orders within the specified date range.</response>
    [HttpGet("date-range")]
    [ProducesResponseType(typeof(List<Order>), StatusCodes.Status200OK)]
    public ActionResult<List<Order>> GetOrdersByDateRange([FromQuery] string startDate, [FromQuery] string endDate)
    {
        var orders = _repository.GetOrdersByDateRange(startDate, endDate);
        return Ok(orders);
    }

    /// <summary>
    /// Creates a new order in the system.
    /// </summary>
    /// <param name="order">The order details including order ID, customer name, dates, status, and total amount.</param>
    /// <returns>The newly created order.</returns>
    /// <response code="201">Returns the newly created order.</response>
    /// <response code="400">If the order data is invalid.</response>
    [HttpPost]
    [ProducesResponseType(typeof(Order), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult Add([FromBody] Order order)
    {
        _repository.Add(order);
        return CreatedAtAction(nameof(GetByOrderId), new { orderId = order.OrderID }, order);
    }

    /// <summary>
    /// Updates all fields of an existing order.
    /// </summary>
    /// <param name="orderId">The order ID of the order to update.</param>
    /// <param name="order">The updated order data.</param>
    /// <returns>No content on successful update.</returns>
    /// <response code="204">The order was successfully updated.</response>
    /// <response code="404">If the order with the specified ID is not found.</response>
    [HttpPut("{orderId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult Update(string orderId, [FromBody] Order order)
    {
        var existing = _repository.GetByOrderId(orderId);
        if (existing == null)
            return NotFound($"Order with ID '{orderId}' not found.");

        _repository.Update(orderId, o =>
        {
            o.CustomerName = order.CustomerName;
            o.OrderDate = order.OrderDate;
            o.Status = order.Status;
            o.ShippingDate = order.ShippingDate;
            o.DeliveryDate = order.DeliveryDate;
            o.TotalAmount = order.TotalAmount;
        });

        return NoContent();
    }

    /// <summary>
    /// Updates only the status of an existing order.
    /// Use this for order lifecycle management (e.g., marking as Shipped or Delivered).
    /// </summary>
    /// <param name="orderId">The order ID of the order to update.</param>
    /// <param name="newStatus">The new status value (e.g., Shipped, Delivered, Cancelled).</param>
    /// <returns>No content on successful update.</returns>
    /// <response code="204">The order status was successfully updated.</response>
    /// <response code="404">If the order with the specified ID is not found.</response>
    [HttpPatch("{orderId}/status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult UpdateStatus(string orderId, [FromBody] string newStatus)
    {
        var existing = _repository.GetByOrderId(orderId);
        if (existing == null)
            return NotFound($"Order with ID '{orderId}' not found.");

        _repository.UpdateStatus(orderId, newStatus);
        return NoContent();
    }

    /// <summary>
    /// Deletes an order from the system.
    /// Warning: This operation cannot be undone. Consider updating status instead.
    /// </summary>
    /// <param name="orderId">The order ID of the order to delete.</param>
    /// <returns>No content on successful deletion.</returns>
    /// <response code="204">The order was successfully deleted.</response>
    /// <response code="404">If the order with the specified ID is not found.</response>
    [HttpDelete("{orderId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult Delete(string orderId)
    {
        var existing = _repository.GetByOrderId(orderId);
        if (existing == null)
            return NotFound($"Order with ID '{orderId}' not found.");

        _repository.Delete(orderId);
        return NoContent();
    }
}
