## Getting Started

### Backend

```bash
cd backend
dotnet restore
dotnet run --project TradeEnricher.Api
```

API available at `http://localhost:5242`

### Frontend

```bash
cd frontend
npm install
npm run dev
```

Application available at `http://localhost:3000`

## How It Works

The service takes a CSV file with trade data and enriches it by looking up product names:

**Input:**

```csv
date,productId,currency,price
20250605,75301,GBP,244.72
20250810,92139,USD,61.14
```

**Output:**

```csv
date,productName,currency,price
20250605,Treasury Bills Domestic,GBP,244.72
20250810,REPO International,USD,61.14
```

## Technology

- **Backend:** ASP.NET Core 10 with CsvHelper
- **Frontend:** Next.js, React, TypeScript with Tailwind CSS
- **CSV Parsing:** PapaParse (frontend), CsvHelper (backend)

## API Endpoint

### POST /api/trade/enrich

Uploads a CSV file and returns enriched data with product names.

**Request:**

```bash
curl -X POST \
  -F "file=@trades.csv" \
  http://localhost:5242/api/trade/enrich
```

**Expected Input Columns:** date, productId, currency, price

**Response:** CSV file with columns: date, productName, currency, price

See [backend/README.md](backend/README.md) for complete API documentation.

## Implementation Details

- Product data is loaded from CSV at startup into a FrozenDictionary for O(1) lookups
- CSV processing uses streaming to handle large files efficiently
- Missing product IDs are logged and output as "Missing Product Name"
- Date validation enforces yyyyMMdd format
