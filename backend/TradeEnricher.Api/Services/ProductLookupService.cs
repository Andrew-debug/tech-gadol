using CsvHelper;
using CsvHelper.Configuration;
using System.Collections.Concurrent;
using System.Collections.Frozen;
using System.Globalization;

/// <summary>
/// Service for loading and looking up product information by product ID.
/// 
/// Design:
/// - Loads all products from CSV file into memory at startup (singleton pattern)
/// - Uses FrozenDictionary for thread-safe O(1) lookups
/// - Case-insensitive lookups with automatic whitespace trimming
/// - Thread-safe logging of missing products (logged only once per ID)
/// 
/// Performance:
/// - Product lookup: O(1) constant time
/// - Memory usage: ~75 bytes per product entry
/// - Thread-safe for concurrent request handling
/// </summary>
public class ProductLookupService
{
    private readonly FrozenDictionary<string, string> _productDictionary;
    private readonly ILogger<ProductLookupService> _logger;
    
    /// <summary>
    /// Tracks which product IDs have been logged as missing.
    /// Prevents duplicate warning logs for the same missing ID.
    /// </summary>
    private readonly ConcurrentDictionary<string, bool> _alreadyLoggedMissing = new();

    /// <summary>
    /// Initializes the ProductLookupService by loading product data from CSV.
    /// 
    /// Expected CSV format:
    /// productId, productName
    /// 1, Treasury Bills Domestic
    /// 2, Corporate Bonds Domestic
    /// ...
    /// 
    /// Throws FileNotFoundException if product CSV not found.
    /// </summary>
    /// <param name="logger">Logger instance for recording events and errors.</param>
    /// <exception cref="FileNotFoundException">Thrown if product CSV file is not found.</exception>
    public ProductLookupService(ILogger<ProductLookupService> logger)
    {
        _logger = logger;
        
        var filePath = Path.Combine(AppContext.BaseDirectory, "Data", "largeSizeProduct.csv"); 
        
        if (!File.Exists(filePath))
        {
            var errorMsg = $"CRITICAL ERROR: Could not find the product CSV file. Looked in: {filePath}";
            _logger.LogCritical(errorMsg);
            throw new FileNotFoundException(errorMsg, filePath);
        }

        var config = new CsvConfiguration(CultureInfo.InvariantCulture) 
        { 
            HasHeaderRecord = true,
            PrepareHeaderForMatch = args => args.Header.ToLower()
        };
        
        using var reader = new StreamReader(filePath);
        using var csv = new CsvReader(reader, config);
        
        // Load all products into dictionary (case-insensitive keys)
        var dict = csv.GetRecords<Product>()
                      .ToDictionary(
                          p => p.ProductId?.Trim() ?? string.Empty, 
                          p => p.ProductName?.Trim() ?? string.Empty,
                          StringComparer.OrdinalIgnoreCase 
                      );
                      
        // Convert to FrozenDictionary for thread-safety and performance
        _productDictionary = dict.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);
        _logger.LogInformation("Loaded {Count} products into memory.", _productDictionary.Count);

        // DEBUG: Print sample keys to verify data loading
        var sampleKeys = string.Join(", ", _productDictionary.Keys.Take(3).Select(k => $"'{k}'"));
        _logger.LogInformation("Data Check - First 3 Product IDs in dictionary: {Samples}", sampleKeys);
    }

    /// <summary>
    /// Looks up a product name by product ID.
    /// 
    /// Behavior:
    /// - Returns product name if found (case-insensitive lookup)
    /// - Returns "Missing Product Name" if ID not found
    /// - Handles null/whitespace IDs gracefully
    /// - Logs missing IDs only once per unique ID (no spam logging)
    /// 
    /// Performance: O(1) constant time lookup
    /// </summary>
    /// <param name="productId">The product ID to look up (case-insensitive)</param>
    /// <returns>Product name if found, "Missing Product Name" otherwise</returns>
    public string GetProductName(string productId)
    {
        if (string.IsNullOrWhiteSpace(productId))
            return "Missing Product Name";

        var cleanId = productId.Trim();

        // Fast path: found in dictionary
        if (_productDictionary.TryGetValue(cleanId, out var name))
        {
            return name;
        }

        // Log missing ID (only once per unique ID to avoid log spam)
        if (_alreadyLoggedMissing.TryAdd(cleanId, true))
        {
            _logger.LogWarning("Missing Product Name for ProductId: '{ProductId}'", cleanId);
        }

        return "Missing Product Name";
    }
}