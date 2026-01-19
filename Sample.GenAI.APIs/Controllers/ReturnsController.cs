using Microsoft.AspNetCore.Mvc;
using Sample.GenAI.DataAccessLayer.Models;
using Sample.GenAI.DataAccessLayer.Repositories;

namespace Sample.GenAI.APIs.Controllers;

/// <summary>
/// Manages product returns, refund processing, and return status tracking.
/// Handles the complete return lifecycle from initiation to refund completion.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ReturnsController : ControllerBase
{
    private readonly ReturnRepository _repository;

    public ReturnsController()
    {
        _repository = new ReturnRepository();
    }

    /// <summary>
    /// Retrieves all returns in the system.
    /// </summary>
    /// <returns>A complete list of all return records with status, refund information, and associated order IDs.</returns>
    /// <response code="200">Returns the complete list of returns.</response>
    [HttpGet]
    [ProducesResponseType(typeof(List<Return>), StatusCodes.Status200OK)]
    public ActionResult<List<Return>> GetAll()
    {
        var returns = _repository.GetAll();
        return Ok(returns);
    }

    /// <summary>
    /// Retrieves a specific return by its unique return ID.
    /// </summary>
    /// <param name="returnId">The unique return identifier (e.g., RET001).</param>
    /// <returns>The return details including order ID, dates, return status, refund amount, and refund status.</returns>
    /// <response code="200">Returns the requested return record.</response>
    /// <response code="404">If the return with the specified ID is not found.</response>
    [HttpGet("{returnId}")]
    [ProducesResponseType(typeof(Return), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Return> GetByReturnId(string returnId)
    {
        var returnRecord = _repository.GetByReturnId(returnId);
        if (returnRecord == null)
            return NotFound($"Return with ID '{returnId}' not found.");
        return Ok(returnRecord);
    }

    /// <summary>
    /// Retrieves all returns associated with a specific order.
    /// An order can have multiple returns if different products were returned separately.
    /// </summary>
    /// <param name="orderId">The order ID to retrieve returns for.</param>
    /// <returns>A list of all returns associated with the specified order.</returns>
    /// <response code="200">Returns all returns for the specified order.</response>
    [HttpGet("order/{orderId}")]
    [ProducesResponseType(typeof(List<Return>), StatusCodes.Status200OK)]
    public ActionResult<List<Return>> GetByOrderId(string orderId)
    {
        var returns = _repository.GetByOrderId(orderId);
        return Ok(returns);
    }

    /// <summary>
    /// Retrieves all returns with a specific return status.
    /// Common return statuses include: Pending, Approved, Rejected, Received, Completed.
    /// </summary>
    /// <param name="returnStatus">The return status to filter by (e.g., Pending, Approved, Rejected).</param>
    /// <returns>A list of returns with the specified return status.</returns>
    /// <response code="200">Returns all returns with the specified status.</response>
    [HttpGet("return-status/{returnStatus}")]
    [ProducesResponseType(typeof(List<Return>), StatusCodes.Status200OK)]
    public ActionResult<List<Return>> GetByReturnStatus(string returnStatus)
    {
        var returns = _repository.GetByReturnStatus(returnStatus);
        return Ok(returns);
    }

    /// <summary>
    /// Retrieves all returns with a specific refund status.
    /// Common refund statuses include: Pending, Processing, Completed, Failed.
    /// </summary>
    /// <param name="refundStatus">The refund status to filter by (e.g., Pending, Completed, Processing).</param>
    /// <returns>A list of returns with the specified refund status.</returns>
    /// <response code="200">Returns all returns with the specified refund status.</response>
    [HttpGet("refund-status/{refundStatus}")]
    [ProducesResponseType(typeof(List<Return>), StatusCodes.Status200OK)]
    public ActionResult<List<Return>> GetByRefundStatus(string refundStatus)
    {
        var returns = _repository.GetByRefundStatus(refundStatus);
        return Ok(returns);
    }

    /// <summary>
    /// Creates a new return request in the system.
    /// Use this when a customer initiates a return for products from an order.
    /// </summary>
    /// <param name="returnRecord">The return details including return ID, order ID, dates, statuses, and refund amount.</param>
    /// <returns>The newly created return record.</returns>
    /// <response code="201">Returns the newly created return record.</response>
    /// <response code="400">If the return data is invalid.</response>
    [HttpPost]
    [ProducesResponseType(typeof(Return), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult Add([FromBody] Return returnRecord)
    {
        _repository.Add(returnRecord);
        return CreatedAtAction(nameof(GetByReturnId), new { returnId = returnRecord.ReturnID }, returnRecord);
    }

    /// <summary>
    /// Updates all fields of an existing return record.
    /// </summary>
    /// <param name="returnId">The return ID of the return to update.</param>
    /// <param name="returnRecord">The updated return data.</param>
    /// <returns>No content on successful update.</returns>
    /// <response code="204">The return was successfully updated.</response>
    /// <response code="404">If the return with the specified ID is not found.</response>
    [HttpPut("{returnId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult Update(string returnId, [FromBody] Return returnRecord)
    {
        var existing = _repository.GetByReturnId(returnId);
        if (existing == null)
            return NotFound($"Return with ID '{returnId}' not found.");

        _repository.Update(returnId, r =>
        {
            r.OrderID = returnRecord.OrderID;
            r.ReturnDate = returnRecord.ReturnDate;
            r.ReturnStatus = returnRecord.ReturnStatus;
            r.RefundAmount = returnRecord.RefundAmount;
            r.RefundStatus = returnRecord.RefundStatus;
        });

        return NoContent();
    }

    /// <summary>
    /// Updates only the return status for a specific return.
    /// Use this to track the return lifecycle (e.g., from Pending to Approved to Received).
    /// </summary>
    /// <param name="returnId">The return ID of the return to update.</param>
    /// <param name="newStatus">The new return status value (e.g., Approved, Rejected, Received).</param>
    /// <returns>No content on successful update.</returns>
    /// <response code="204">The return status was successfully updated.</response>
    /// <response code="404">If the return with the specified ID is not found.</response>
    [HttpPatch("{returnId}/return-status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult UpdateReturnStatus(string returnId, [FromBody] string newStatus)
    {
        var existing = _repository.GetByReturnId(returnId);
        if (existing == null)
            return NotFound($"Return with ID '{returnId}' not found.");

        _repository.UpdateReturnStatus(returnId, newStatus);
        return NoContent();
    }

    /// <summary>
    /// Updates only the refund status for a specific return.
    /// Use this to track refund processing (e.g., from Pending to Processing to Completed).
    /// </summary>
    /// <param name="returnId">The return ID of the return to update.</param>
    /// <param name="newStatus">The new refund status value (e.g., Processing, Completed, Failed).</param>
    /// <returns>No content on successful update.</returns>
    /// <response code="204">The refund status was successfully updated.</response>
    /// <response code="404">If the return with the specified ID is not found.</response>
    [HttpPatch("{returnId}/refund-status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult UpdateRefundStatus(string returnId, [FromBody] string newStatus)
    {
        var existing = _repository.GetByReturnId(returnId);
        if (existing == null)
            return NotFound($"Return with ID '{returnId}' not found.");

        _repository.UpdateRefundStatus(returnId, newStatus);
        return NoContent();
    }

    /// <summary>
    /// Deletes a return record from the system.
    /// Warning: This operation cannot be undone. Consider updating status instead.
    /// </summary>
    /// <param name="returnId">The return ID of the return to delete.</param>
    /// <returns>No content on successful deletion.</returns>
    /// <response code="204">The return was successfully deleted.</response>
    /// <response code="404">If the return with the specified ID is not found.</response>
    [HttpDelete("{returnId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult Delete(string returnId)
    {
        var existing = _repository.GetByReturnId(returnId);
        if (existing == null)
            return NotFound($"Return with ID '{returnId}' not found.");

        _repository.Delete(returnId);
        return NoContent();
    }
}
