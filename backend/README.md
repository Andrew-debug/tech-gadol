# Trade Enricher API - Backend Documentation

ASP.NET Core Web API for enriching trade data by joining it with product information from a CSV lookup table.

## Architecture

The service uses a layered architecture:

```
Controllers (HTTP)
    ↓
Models (Data)
    ↓
Services (Business Logic)
    ↓
Data (CSV Files)
```

**Components:**
- `TradeController` - Handles file upload and enrichment requests
- `ProductLookupService` - Loads product data at startup, provides O(1) lookups via FrozenDictionary
- `Trade` / `EnrichedTrade` - Data models for input/output
- `Product` - Internal model for product master data

The implementation uses async/await for non-blocking I/O and streams CSV files to handle large datasets without loading everything into memory.

## Getting Started

**Prerequisites:** .NET 10.0 SDK or later

**Setup:**
```bash
cd backend/TradeEnricher.Api
dotnet restore
dotnet run --environment Development
```

API starts at `http://localhost:5242`

**Docker:**
```bash
docker-compose up
```

## API Documentation

### Endpoint: POST /api/trade/enrich

Enriches trade data by joining with product information.

**Content-Type:** `multipart/form-data`

**Parameters:**

| Name | Type | Required | Description |
|------|------|----------|-------------|
| `file` | FormFile | Yes | CSV file containing trade data |

**CSV Input Format:**

```csv
date,productId,currency,price
20250605,75301,GBP,244.72
20250810,92139,USD,61.14
```

**Headers:** (case-insensitive, whitespace trimmed)
- `date` - Trade date (string)
- `productId` - Product identifier to lookup (string)
- `currency` - Currency code (string)
- `price` - Trade price (decimal)

**Response:**

- **Content-Type:** `text/csv`
- **Content-Disposition:** `attachment; filename="enriched_trades_YYYYMMDD_HHmmss.csv"`
- **Body:** CSV with enriched data

**CSV Output Format:**

```csv
date,productName,currency,price
20250605,Treasury Bills Domestic,GBP,244.72
20250810,REPO International,USD,61.14
```

### HTTP Examples

**Using curl:**

```bash
# From file
curl -X POST \
  -F "file=@trades.csv" \
  http://localhost:5242/api/trade/enrich \
  --output enriched.csv

# From stdin
cat trades.csv | curl -X POST \
  -F "file=@-" \
  http://localhost:5242/api/trade/enrich \
  -o enriched.csv
```

**Using PowerShell:**

```powershell
$file = Get-Item -Path "trades.csv"
$form = @{
    file = $file
}
Invoke-RestMethod -Uri "http://localhost:5242/api/trade/enrich" `
  -Method Post `
  -Form $form `
  -OutFile "enriched.csv"
```

**Using Python:**

```python
import requests

with open('trades.csv', 'rb') as f:
    files = {'file': f}
    response = requests.post('http://localhost:5242/api/trade/enrich', files=files)
    
with open('enriched.csv', 'wb') as f:
    f.write(response.content)
```

### Error Responses

| Status | Description | Example |
|--------|-------------|---------|
| 400 | Empty or null file | `{"message": "Empty or null file uploaded"}` |
| 400 | Invalid CSV format | Check logs for parsing errors |
| 500 | Server error | Check application logs |

## 🔧 Configuration

### appsettings.json

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

### Environment Variables

| Variable | Description | Default |
|----------|-------------|---------|
| `ASPNETCORE_ENVIRONMENT` | Deployment environment | `Production` |
| `ASPNETCORE_URLS` | Server URLs | `http://localhost:5242` |

### CORS Configuration

Currently configured to accept requests from `http://localhost:3000` (frontend).

To change, modify `Program.cs`:

```csharp
.WithOrigins("your-frontend-url")
```

## 📊 Data Files

**Product Master Data:** `TradeEnricher.Api/Data/largeSizeProduct.csv`

Format:
```csv
productId,productName
1,Treasury Bills Domestic
2,Corporate Bonds Domestic
```

Requirements: Must exist at startup with headers `productId` and `productName`. The file is loaded into memory using FrozenDictionary for case-insensitive lookups.

**Sample Data:** Located in `../../Data/`:
- `sample-products.csv` - Example product data
- `sample-trades.csv` - Example trade data for testing

## Testing

**Test:**
```bash
# Create a CSV file
curl -F "file=@trades.csv" http://localhost:5242/api/trade/enrich -o output.csv
```

Handles: missing product IDs (output as "Missing Product Name"), empty files (rejected), large files (350+ MB tested), different encodings, whitespace in IDs.

## Performance

Product lookups use FrozenDictionary for O(1) constant-time access. File processing streams data to avoid loading entire file into memory.

**Benchmarks:**
- Product lookup: < 1 microsecond
- 10K rows: ~200ms
- 100K rows: ~2 seconds
- 1M rows: ~20 seconds
- Memory for 2M products: ~150 MB

## Thread Safety

Thread-safe by design:
- FrozenDictionary (immutable)
- Singleton ProductLookupService
- ConcurrentDictionary for logging state
- CancellationToken support for request cancellation
- Thread-safe logger

## Limitations

- Product data loaded at startup from CSV (not updated without restart)
- Product lookups case-insensitive but whitespace-sensitive
- All products loaded into memory (not suitable for >1GB datasets)
- Enriched trades returned in response only (not persisted)
- No authentication or authorization

## Troubleshooting

### Issue: "Could not find the product CSV file"

**Cause:** Product data file not in expected location

**Solution:**
1. Verify file exists: `TradeEnricher.Api/Data/largeSizeProduct.csv`
2. Check working directory when running
3. Ensure file is copied to output directory (handled by `.csproj`)

### Issue: Product IDs not matching

**Cause:** Whitespace or case differences

**Solution:**
1. Ensure no leading/trailing spaces in product IDs
2. Check case-insensitivity is working (already implemented)
3. Verify ProductId column name is exact match (case-insensitive)

### Issue: Slow processing for large files

**Cause:** Single-threaded CSV parsing

**Solution:**
1. Current implementation is optimal for this architecture
2. For extreme scale (>1GB), implement streaming database writes
3. Consider chunking file into parallel batches

### Issue: CORS errors from frontend

**Cause:** Incorrect CORS configuration

**Solution:**
1. Check `Program.cs` CORS policy
2. Verify frontend URL matches configuration
3. Ensure API started before frontend

## 📞 Support

For issues or questions:
1. Check application logs: `Log` entries in console
2. Verify sample data files exist
3. Test with curl command from API Documentation section
4. Check GitHub issues

## 📄 License

MIT - See LICENSE file

## 🤝 Contributing

Contributions welcome! Please:
1. Follow the layered architecture
2. Add unit tests for new features
3. Update this documentation
4. Use conventional commits
**"Could not find the product CSV file"**

Verify `TradeEnricher.Api/Data/largeSizeProduct.csv` exists. Check the working directory and ensure the `.csproj` copies the file to output.

**Product IDs not matching**

Whitespace-sensitive - product IDs must not have leading/trailing spaces. Column name must match header (case-insensitive).

**CORS errors from frontend**

Check CORS configuration in `Program.cs` matches frontend URL.

## Dependencies

- CsvHelper 33.1.0 - CSV parsing
- Microsoft.AspNetCore.OpenApi 10.0.7 - OpenAPI documentation

## License

MIT