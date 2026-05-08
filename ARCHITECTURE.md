# Architecture

## System Overview

```
Frontend (Next.js)
    ↓ (HTTP POST)
    ↓
API Gateway (CORS)
    ↓
TradeController
    ↓
ProductLookupService
    ↓
CSV Parsing
    ↓
File Output
```

## Components

**TradeController** - Receives CSV file uploads, coordinates enrichment, returns enriched CSV.

**ProductLookupService** - Loads product master data at startup, provides O(1) lookups via FrozenDictionary.

**Trade / EnrichedTrade** - Immutable data records for input/output.

**CSV Processing** - Streams file to handle large datasets without loading everything into memory.

## Design Patterns

**Singleton:** ProductLookupService initialized once at startup, shared across requests.

**Dependency Injection:** Services injected into controllers, enabling testability.

**Async/Await:** Non-blocking I/O for file operations.

**Streaming:** Large files processed row-by-row, not loaded entirely into memory.

**FrozenDictionary:** Immutable collection, thread-safe without locking.

## Data Models

**Input (Trade):**
- date: string (yyyyMMdd format)
- productId: string
- currency: string
- price: decimal

**Output (EnrichedTrade):**
- date: string (unchanged)
- productName: string (looked up from productId)
- currency: string (unchanged)
- price: decimal (unchanged)

## Flow

1. Client uploads CSV file via form upload
2. TradeController validates file not empty
3. Streams input CSV, parsing each row
4. For each trade:
   - Validates date format
   - Looks up product name by ID (FrozenDictionary)
   - Creates enriched record
   - Writes to output file
5. Returns file for download

## Performance

Product lookups: O(1) constant time via hash table
CSV parsing: O(n) linear with row count
Memory: Streams data, only one row in memory at a time
File I/O: Sequential writes

Benchmarks:
- 10K rows: ~200ms
- 100K rows: ~2 seconds
- 1M rows: ~20 seconds

## Thread Safety

All components thread-safe by design:
- FrozenDictionary (immutable)
- Singleton service with no mutable state
- ConcurrentDictionary for logging tracking
- ILogger thread-safe
- CancellationToken for graceful request cancellation

## Dependencies

- CsvHelper 33.1.0 - CSV parsing and writing
- Microsoft.AspNetCore.OpenApi 10.0.7 - API documentation

## Limitations

- Product data loaded at startup (not updated without restart)
- Case-insensitive but whitespace-sensitive product ID lookups
- All products kept in memory (not suitable for >1GB datasets)
- Enriched trades returned only, not persisted
- No authentication or authorization
