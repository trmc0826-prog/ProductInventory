namespace ProductInventory.Api.DTOs;

public class CreateProductRequest
{
    public string Name { get; set; } = string.Empty;
    public int? StockQuantity { get; set; }
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }

}

public class UpdateProductRequest
{
    public string Name { get; set; } = string.Empty;
    public int? StockQuantity { get; set; }
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
}

public class PatchProductRequest
{
    public int? StockQuantity { get; set; }
}