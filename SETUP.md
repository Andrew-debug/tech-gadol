# Setup Guide

Quick start for local development.

## Prerequisites

- .NET 10.0 SDK or later
- Node.js 18+
- Git

## Installation

**Backend:**
```bash
cd backend
dotnet restore
```

**Frontend:**
```bash
cd frontend
npm install
```

## Running the Application

**Terminal 1 - Backend:**
```bash
cd backend/TradeEnricher.Api
dotnet run --environment Development
```

API available at `http://localhost:5242`

**Terminal 2 - Frontend:**
```bash
cd frontend
npm run dev
```

Application available at `http://localhost:3000`

## Product Data

The application requires a product data CSV file at `backend/TradeEnricher.Api/Data/largeSizeProduct.csv` with columns: `productId`, `productName`.

**For testing:** Copy a sample file to the location above:
```bash
copy backend/Data/sample-products.csv backend/TradeEnricher.Api/Data/largeSizeProduct.csv
```

## Project Structure

```
backend/
├── TradeEnricher.Api/       # ASP.NET Core API
│   ├── Controllers/         # HTTP endpoints
│   ├── Services/            # Business logic
│   ├── Models/              # Data models
│   └── Data/                # CSV files
└── Data/                    # Sample data

frontend/
├── src/
│   ├── app/                 # Next.js pages
│   ├── components/          # React components
│   └── globals.css          # Styling
└── public/                  # Static assets
```

## Troubleshooting

**Port already in use:**
```bash
dotnet run --environment Development -- --urls "http://localhost:5001"
```

**CORS errors:** Verify backend is running and CORS is configured for your frontend URL in `Program.cs`.

**"Could not find product CSV file":** Ensure `backend/TradeEnricher.Api/Data/largeSizeProduct.csv` exists.

## Docker

To run with Docker:
```bash
docker-compose up
```
