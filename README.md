# crypto-market-stream

Real-time crypto market data platform built with C#/.NET on the Coinbase Exchange API.

The current version connects to the Coinbase Exchange WebSocket feed, reassembles fragmented messages and parses each trade into a typed Ticker object. The program builds 1-minute candles (open, high, low, close) from the trades and stores them in PostgreSQL.

## Tech

- C# / .NET 10
- `System.Net.WebSockets` (ClientWebSocket)
- `System.Text.Json`
- Coinbase Exchange WebSocket feed (public market data, no authentication)
- PostgreSQL 18 with Npgsql
- Docker Compose

## Running

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download) and [Docker](https://www.docker.com/products/docker-desktop/).

1. Create a `.env` file in the project root with the database credentials (no spaces around `=`):

   ```
   POSTGRES_USER=your_username
   POSTGRES_PASSWORD=your_password
   ```

2. Start the database:

   ```bash
   docker compose up -d
   ```

   On the first start, PostgreSQL runs `db/01-create-candles.sql` and creates the `candles` table automatically.

3. Load the credentials into the shell and run the program:

   ```bash
   set -a; source .env; set +a; dotnet run
   ```

## Status

- [x] Connect to the WebSocket feed and subscribe to the `ticker` channel
- [x] Reassemble messages split across multiple receives
- [x] Parse JSON into a typed `Ticker` record (`decimal` prices)
- [x] Filter message types and track price change between trades
- [x] Reconnect on dropped connection
- [x] Store candles in PostgreSQL
- [ ] REST API with ASP.NET Core
- [ ] React/TypeScript dashboard with real-time updates
- [ ] Tests and CI/CD with GitHub Actions
- [ ] Docker and deployment to Azure

## Learning log

This project is also a learning exercise in C#/.NET. Notes on problems encountered and how they were solved are in [LEARNING.md](docs/LEARNING.md).
