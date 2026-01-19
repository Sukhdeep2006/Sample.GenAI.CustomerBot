using Microsoft.AspNetCore.Mvc;
using Sample.GenAI.DataAccessLayer.Models;
using Sample.GenAI.DataAccessLayer.Repositories;

namespace Sample.GenAI.APIs.Controllers;

/// <summary>
/// Manages product inventory operations including stock levels, pricing, and product information.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class InventoryController : ControllerBase
{
    private readonly InventoryRepository _repository;

    public InventoryController()
    {
        _repository = new InventoryRepository();
    }

    /// <summary>
    /// Retrieves all inventory items from the system.
    /// </summary>
    /// <returns>A list of all inventory items with their current stock levels, prices, and categories.</returns>
    /// <response code="200">Returns the complete list of inventory items.</response>
    [HttpGet]
    [ProducesResponseType(typeof(List<Inventory>), StatusCodes.Status200OK)]
    public ActionResult<List<Inventory>> GetAll()
    {
        var items = _repository.GetAll();
        return Ok(items);
    }

    /// <summary>
    /// Retrieves a specific inventory item by its product SKU.
    /// </summary>
    /// <param name="productSKU">The unique product SKU identifier (e.g., PROD001).</param>
    /// <returns>The inventory item matching the specified SKU.</returns>
    /// <response code="200">Returns the requested inventory item.</response>
    /// <response code="404">If the product with the specified SKU is not found.</response>
    [HttpGet("{productSKU}")]
    [ProducesResponseType(typeof(Inventory), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Inventory> GetByProductSKU(string productSKU)
    {
        var item = _repository.GetByProductSKU(productSKU);
        if (item == null)
            return NotFound($"Product with SKU '{productSKU}' not found.");
        return Ok(item);
    }

    /// <summary>
    /// Retrieves all inventory items belonging to a specific category.
    /// </summary>
    /// <param name="category">The product category name (e.g., Electronics, Clothing, Furniture).</param>
    /// <returns>A list of inventory items in the specified category.</returns>
    /// <response code="200">Returns all items in the specified category.</response>
    [HttpGet("category/{category}")]
    [ProducesResponseType(typeof(List<Inventory>), StatusCodes.Status200OK)]
    public ActionResult<List<Inventory>> GetByCategory(string category)
    {
        var items = _repository.GetByCategory(category);
        return Ok(items);
    }

    /// <summary>
    /// Searches for inventory items by product name using case-insensitive partial matching.
    /// </summary>
    /// <param name="productName">The product name or partial name to search for.</param>
    /// <returns>A list of inventory items matching the search criteria.</returns>
    /// <response code="200">Returns all matching inventory items.</response>
    [HttpGet("search/{productName}")]
    [ProducesResponseType(typeof(List<Inventory>), StatusCodes.Status200OK)]
    public ActionResult<List<Inventory>> SearchByProductName(string productName)
    {
        var items = _repository.SearchByProductName(productName);
        return Ok(items);
    }

    /// <summary>
    /// Retrieves all inventory items with stock quantity at or below the specified threshold.
    /// Useful for identifying products that need restocking.
    /// </summary>
    /// <param name="threshold">The stock quantity threshold (e.g., 10 for items with 10 or fewer units).</param>
    /// <returns>A list of inventory items with low stock.</returns>
    /// <response code="200">Returns all items meeting the low stock criteria.</response>
    [HttpGet("low-stock/{threshold}")]
    [ProducesResponseType(typeof(List<Inventory>), StatusCodes.Status200OK)]
    public ActionResult<List<Inventory>> GetLowStock(int threshold)
    {
        var items = _repository.GetLowStock(threshold);
        return Ok(items);
    }

    /// <summary>
    /// Adds a new inventory item to the system.
    /// </summary>
    /// <param name="inventory">The inventory item details including SKU, name, category, stock, and price.</param>
    /// <returns>The newly created inventory item.</returns>
    /// <response code="201">Returns the newly created inventory item.</response>
    /// <response code="400">If the inventory data is invalid.</response>
    [HttpPost]
    [ProducesResponseType(typeof(Inventory), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult Add([FromBody] Inventory inventory)
    {
        _repository.Add(inventory);
        return CreatedAtAction(nameof(GetByProductSKU), new { productSKU = inventory.ProductSKU }, inventory);
    }

    /// <summary>
    /// Updates all fields of an existing inventory item.
    /// </summary>
    /// <param name="productSKU">The product SKU of the item to update.</param>
    /// <param name="inventory">The updated inventory item data.</param>
    /// <returns>No content on successful update.</returns>
    /// <response code="204">The inventory item was successfully updated.</response>
    /// <response code="404">If the product with the specified SKU is not found.</response>
    [HttpPut("{productSKU}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult Update(string productSKU, [FromBody] Inventory inventory)
    {
        var existing = _repository.GetByProductSKU(productSKU);
        if (existing == null)
            return NotFound($"Product with SKU '{productSKU}' not found.");

        _repository.Update(productSKU, item =>
        {
            item.ProductName = inventory.ProductName;
            item.Category = inventory.Category;
            item.StockLevel = inventory.StockLevel;
            item.UnitPrice = inventory.UnitPrice;
            item.LastRestocked = inventory.LastRestocked;
        });

        return NoContent();
    }

    /// <summary>
    /// Updates only the stock quantity for a specific inventory item.
    /// </summary>
    /// <param name="productSKU">The product SKU of the item to update.</param>
    /// <param name="newStockQuantity">The new stock quantity value.</param>
    /// <returns>No content on successful update.</returns>
    /// <response code="204">The stock quantity was successfully updated.</response>
    /// <response code="404">If the product with the specified SKU is not found.</response>
    [HttpPatch("{productSKU}/stock")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult UpdateStock(string productSKU, [FromBody] string newStockQuantity)
    {
        var existing = _repository.GetByProductSKU(productSKU);
        if (existing == null)
            return NotFound($"Product with SKU '{productSKU}' not found.");

        _repository.UpdateStock(productSKU, newStockQuantity);
        return NoContent();
    }

    /// <summary>
    /// Updates only the price for a specific inventory item.
    /// </summary>
    /// <param name="productSKU">The product SKU of the item to update.</param>
    /// <param name="newPrice">The new price value.</param>
    /// <returns>No content on successful update.</returns>
    /// <response code="204">The price was successfully updated.</response>
    /// <response code="404">If the product with the specified SKU is not found.</response>
    [HttpPatch("{productSKU}/price")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult UpdatePrice(string productSKU, [FromBody] string newPrice)
    {
        var existing = _repository.GetByProductSKU(productSKU);
        if (existing == null)
            return NotFound($"Product with SKU '{productSKU}' not found.");

        _repository.UpdatePrice(productSKU, newPrice);
        return NoContent();
    }

    /// <summary>
    /// Deletes an inventory item from the system.
    /// </summary>
    /// <param name="productSKU">The product SKU of the item to delete.</param>
    /// <returns>No content on successful deletion.</returns>
    /// <response code="204">The inventory item was successfully deleted.</response>
    /// <response code="404">If the product with the specified SKU is not found.</response>
    [HttpDelete("{productSKU}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult Delete(string productSKU)
    {
        var existing = _repository.GetByProductSKU(productSKU);
        if (existing == null)
            return NotFound($"Product with SKU '{productSKU}' not found.");

        _repository.Delete(productSKU);
        return NoContent();
    }
}
