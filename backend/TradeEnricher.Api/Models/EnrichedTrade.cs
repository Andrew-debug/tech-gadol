/// <summary>
/// Represents an output trade record with enriched product information.
/// 
/// This is the result of joining Trade with Product lookup.
/// CSV Format:
/// date,productName,currency,price
/// 20250605,Treasury Bills Domestic,GBP,244.72
/// </summary>
/// <param name="Date">Trade date in yyyyMMdd format (unchanged from input)</param>
/// <param name="ProductName">Product name looked up from product ID (or "Missing Product Name")</param>
/// <param name="Currency">Currency code (unchanged from input)</param>
/// <param name="Price">Trade price (unchanged from input)</param>
public record EnrichedTrade(string Date, string ProductName, string Currency, decimal Price);