/// <summary>
/// Represents an input trade record from CSV upload.
/// 
/// CSV Format:
/// date,productId,currency,price
/// 20250605,75301,GBP,244.72
/// </summary>
/// <param name="Date">Trade date in yyyyMMdd format (e.g., "20250605")</param>
/// <param name="ProductId">Product identifier to be enriched with product name</param>
/// <param name="Currency">Currency code (e.g., "GBP", "USD", "EUR")</param>
/// <param name="Price">Trade price as decimal value</param>
public record Trade(string Date, string ProductId, string Currency, decimal Price);