using Microsoft.AspNetCore.Mvc;
using Sample.GenAI.DataAccessLayer.Models;
using Sample.GenAI.DataAccessLayer.Repositories;

namespace Sample.GenAI.APIs.Controllers;

/// <summary>
/// Manages order line items and detailed product information for each order.
/// Each order can have multiple order details representing different products.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class OrderDetailsController : ControllerBase
{
    private readonly OrderDetailRepository _repository;

    public OrderDetailsController()
    {
        _repository = new OrderDetailRepository();
    }

    /// <summary>
    /// Retrieves all order details across all orders in the system.
    /// </summary>
    /// <returns>A complete list of all order line items with product details, quantities, and prices.</returns>
    /// <response code="200">Returns the complete list of order details.</response>
    [HttpGet]
    [ProducesResponseType(typeof(List<OrderDetail>), StatusCodes.Status200OK)]
    public ActionResult<List<OrderDetail>> GetAll()
    {
        var details = _repository.GetAll();
        return Ok(details);
    }

    /// <summary>
    /// Retrieves a specific order detail by its unique detail ID.
    /// </summary>
    /// <param name="detailId">The unique order detail identifier (e.g., DET001).</param>
    /// <returns>The order detail including order ID, product information, quantity, and unit price.</returns>
    /// <response code="200">Returns the requested order detail.</response>
    /// <response code="404">If the order detail with the specified ID is not found.</response>
    [HttpGet("{detailId}")]
    [ProducesResponseType(typeof(OrderDetail), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<OrderDetail> GetByDetailId(string detailId)
    {
        var detail = _repository.GetByDetailId(detailId);
        if (detail == null)
            return NotFound($"Order detail with ID '{detailId}' not found.");
        return Ok(detail);
    }

    /// <summary>
    /// Retrieves all line items for a specific order.
    /// Use this to see what products were included in an order.
    /// </summary>
    /// <param name="orderId">The order ID to retrieve details for.</param>
    /// <returns>A list of all line items (products) in the specified order.</returns>
    /// <response code="200">Returns all order details for the specified order.</response>
    [HttpGet("order/{orderId}")]
    [ProducesResponseType(typeof(List<OrderDetail>), StatusCodes.Status200OK)]
    public ActionResult<List<OrderDetail>> GetByOrderId(string orderId)
    {
        var details = _repository.GetByOrderId(orderId);
        return Ok(details);
    }

    /// <summary>
    /// Retrieves all order details that include a specific product.
    /// Useful for tracking which orders contain a particular product.
    /// </summary>
    /// <param name="productSKU">The product SKU to search for.</param>
    /// <returns>A list of order details containing the specified product.</returns>
    /// <response code="200">Returns all order details for the specified product.</response>
    [HttpGet("product/{productSKU}")]
    [ProducesResponseType(typeof(List<OrderDetail>), StatusCodes.Status200OK)]
    public ActionResult<List<OrderDetail>> GetByProductSKU(string productSKU)
    {
        var details = _repository.GetByProductSKU(productSKU);
        return Ok(details);
    }

    /// <summary>
    /// Adds a new line item to an order.
    /// Use this when adding products to an existing order or creating order details for a new order.
    /// </summary>
    /// <param name="orderDetail">The order detail including detail ID, order ID, product information, quantity, and unit price.</param>
    /// <returns>The newly created order detail.</returns>
    /// <response code="201">Returns the newly created order detail.</response>
    /// <response code="400">If the order detail data is invalid.</response>
    [HttpPost]
    [ProducesResponseType(typeof(OrderDetail), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult Add([FromBody] OrderDetail orderDetail)
    {
        _repository.Add(orderDetail);
        return CreatedAtAction(nameof(GetByDetailId), new { detailId = orderDetail.DetailID }, orderDetail);
    }

    /// <summary>
    /// Updates all fields of an existing order detail.
    /// </summary>
    /// <param name="detailId">The detail ID of the order detail to update.</param>
    /// <param name="orderDetail">The updated order detail data.</param>
    /// <returns>No content on successful update.</returns>
    /// <response code="204">The order detail was successfully updated.</response>
    /// <response code="404">If the order detail with the specified ID is not found.</response>
    [HttpPut("{detailId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult Update(string detailId, [FromBody] OrderDetail orderDetail)
    {
        var existing = _repository.GetByDetailId(detailId);
        if (existing == null)
            return NotFound($"Order detail with ID '{detailId}' not found.");

        _repository.Update(detailId, d =>
        {
            d.OrderID = orderDetail.OrderID;
            d.ProductSKU = orderDetail.ProductSKU;
            d.ProductName = orderDetail.ProductName;
            d.Quantity = orderDetail.Quantity;
            d.UnitPrice = orderDetail.UnitPrice;
        });

        return NoContent();
    }

    /// <summary>
    /// Updates only the quantity for a specific order detail.
    /// Use this when adjusting the number of units for a product in an order.
    /// </summary>
    /// <param name="detailId">The detail ID of the order detail to update.</param>
    /// <param name="newQuantity">The new quantity value.</param>
    /// <returns>No content on successful update.</returns>
    /// <response code="204">The quantity was successfully updated.</response>
    /// <response code="404">If the order detail with the specified ID is not found.</response>
    [HttpPatch("{detailId}/quantity")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult UpdateQuantity(string detailId, [FromBody] string newQuantity)
    {
        var existing = _repository.GetByDetailId(detailId);
        if (existing == null)
            return NotFound($"Order detail with ID '{detailId}' not found.");

        _repository.UpdateQuantity(detailId, newQuantity);
        return NoContent();
    }

    /// <summary>
    /// Deletes a specific order detail line item.
    /// Use this to remove a product from an order.
    /// </summary>
    /// <param name="detailId">The detail ID of the order detail to delete.</param>
    /// <returns>No content on successful deletion.</returns>
    /// <response code="204">The order detail was successfully deleted.</response>
    /// <response code="404">If the order detail with the specified ID is not found.</response>
    [HttpDelete("{detailId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult Delete(string detailId)
    {
        var existing = _repository.GetByDetailId(detailId);
        if (existing == null)
            return NotFound($"Order detail with ID '{detailId}' not found.");

        _repository.Delete(detailId);
        return NoContent();
    }

    /// <summary>
    /// Deletes all order details (line items) for a specific order.
    /// Use this when cancelling an entire order or removing all products from an order.
    /// </summary>
    /// <param name="orderId">The order ID to delete all details for.</param>
    /// <returns>No content on successful deletion.</returns>
    /// <response code="204">All order details for the specified order were successfully deleted.</response>
    [HttpDelete("order/{orderId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public ActionResult DeleteByOrderId(string orderId)
    {
        _repository.DeleteByOrderId(orderId);
        return NoContent();
    }
}
