/// <summary>
/// Represents a product record loaded from the product CSV file.
/// 
/// CSV Format:
/// productId,productName
/// 1,Treasury Bills Domestic
/// 2,Corporate Bonds Domestic
/// </summary>
/// <param name="ProductId">Unique product identifier (used as lookup key)</param>
/// <param name="ProductName">Human-readable product name</param>
public record Product(string ProductId, string ProductName);