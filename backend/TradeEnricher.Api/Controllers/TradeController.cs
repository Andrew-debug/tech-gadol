using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace TradeEnricher.Api.Controllers
{
    /// <summary>
    /// API endpoint for enriching trade data with product information.
    /// Handles CSV file uploads and returns enriched CSV with product names.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class TradeController : ControllerBase
    {
        private readonly ProductLookupService _productLookup;
        private readonly ILogger<TradeController> _logger;

        /// <summary>
        /// Initializes a new instance of the TradeController.
        /// </summary>
        /// <param name="productLookup">Service for looking up product information by ID.</param>
        /// <param name="logger">Logger instance for recording events and errors.</param>
        public TradeController(ProductLookupService productLookup, ILogger<TradeController> logger)
        {
            _productLookup = productLookup;
            _logger = logger;
        }

        /// <summary>
        /// Enriches trade data by joining with product information.
        /// 
        /// Accepts a CSV file containing trades (date, productId, currency, price)
        /// and returns a CSV with product names included.
        /// 
        /// Process:
        /// 1. Validates input file
        /// 2. Streams through CSV records (memory-efficient)
        /// 3. Looks up product name for each trade
        /// 4. Writes enriched records to output CSV
        /// 5. Returns CSV file as attachment
        /// </summary>
        /// <param name="file">CSV file containing trade data (required headers: date, productId, currency, price)</param>
        /// <param name="cancellationToken">Cancellation token for request cancellation support</param>
        /// <returns>CSV file stream containing enriched trades</returns>
        [HttpPost("enrich")]
        [DisableRequestSizeLimit] // Allows handling of large files (350+ MB tested)
        [RequestFormLimits(MultipartBodyLengthLimit = long.MaxValue, ValueLengthLimit = int.MaxValue)]
        public async Task<IActionResult> EnrichTrades(
            IFormFile file, 
            CancellationToken cancellationToken)
        {
            if (file == null || file.Length == 0)
            {
                _logger.LogError("Empty or null file uploaded.");
                return BadRequest("Empty or null file uploaded.");
            }

            try
            {
                // Create output directory if it doesn't exist
                var outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Data");
                Directory.CreateDirectory(outputDir);

                var outputFileName = $"enriched_trades_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
                var outputPath = Path.Combine(outputDir, outputFileName);

                var config = new CsvConfiguration(CultureInfo.InvariantCulture) 
                { 
                    HasHeaderRecord = true,
                    MissingFieldFound = null,
                    PrepareHeaderForMatch = args => args.Header.ToLower(),
                    IgnoreBlankLines = true,
                    BadDataFound = null,
                    ReadingExceptionOccurred = args => 
                    {
                        var rowNumber = args.Exception.Context?.Parser?.RawRow ?? 0;
                        _logger.LogWarning("Skipped malformed row at line {Row}.", rowNumber);
                        return false; 
                    }
                };

                long enrichedCount = 0;

                using var stream = file.OpenReadStream();
                using var reader = new StreamReader(stream);
                using var csv = new CsvReader(reader, config);

                var records = csv.GetRecordsAsync<Trade>(cancellationToken);
                await using var enumerator = records.GetAsyncEnumerator(cancellationToken);

                // Write enriched trades directly to CSV file (streaming, not in-memory)
                using var outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write);
                using var outputWriter = new StreamWriter(outputStream);
                using var csvWriter = new CsvWriter(outputWriter, config);

                // Write header
                csvWriter.WriteHeader<EnrichedTrade>();
                await csvWriter.NextRecordAsync();

                while (true)
                {
                    Trade? trade = null;
                    try
                    {
                        if (!await enumerator.MoveNextAsync())
                        {
                            break;
                        }
                        trade = enumerator.Current;
                    }
                    catch (OperationCanceledException)
                    {
                        _logger.LogWarning("Trade enrichment was cancelled by the client.");
                        break;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error reading CSV record.");
                        break; 
                    }

                    if (trade != null)
                    {
                        // Data Validation: Validate Date
                        if (!DateTime.TryParseExact(trade.Date, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
                        {
                            _logger.LogError("Invalid date format for row: '{Date}'. Expected yyyyMMdd format.", trade.Date);
                            continue; // Skip invalid dates
                        }

                        // Data Enrichment
                        var productName = _productLookup.GetProductName(trade.ProductId);

                        var enrichedTrade = new EnrichedTrade(
                            Date: trade.Date,
                            ProductName: productName,
                            Currency: trade.Currency,
                            Price: trade.Price
                        );

                        // Write record directly to file
                        csvWriter.WriteRecord(enrichedTrade);
                        await csvWriter.NextRecordAsync();
                        enrichedCount++;
                    }
                }

                await csvWriter.FlushAsync();
                await outputWriter.FlushAsync();

                _logger.LogInformation("Successfully enriched {Count} trades and saved to {FilePath}.", enrichedCount, outputPath);
                
                return Ok(new { 
                    message = "Trade enrichment completed successfully",
                    totalTrades = enrichedCount,
                    downloadUrl = $"/api/trade/download/{outputFileName}",
                    fileName = outputFileName
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during trade enrichment.");
                return StatusCode(500, new { message = "An error occurred while processing the file.", error = ex.Message });
            }
        }

        [HttpGet("download/{fileName}")]
        public IActionResult DownloadEnrichedTrades(string fileName)
        {
            try
            {
                // Security: Validate filename to prevent directory traversal attacks
                if (fileName.Contains("..") || fileName.Contains("/") || fileName.Contains("\\"))
                {
                    return BadRequest("Invalid file name.");
                }

                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Data", fileName);
                
                if (!System.IO.File.Exists(filePath))
                {
                    return NotFound("File not found.");
                }

                var fileBytes = System.IO.File.ReadAllBytes(filePath);
                return File(fileBytes, "text/csv", fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading enriched trades file.");
                return StatusCode(500, new { message = "An error occurred while downloading the file.", error = ex.Message });
            }
        }
    }
}