# crypto-market-stream

Real-time crypto market data platform built with C#/.NET on the Coinbase Exchange API.

The current version is a console application that connects to the Coinbase Exchange WebSocket feed, reassembles fragmented messages, parses ticker data into typed objects and prints the price change between consecutive trades.

## Tech

- C# / .NET 10
- `System.Net.WebSockets` (ClientWebSocket)
- `System.Text.Json`
- Coinbase Exchange WebSocket feed (public market data, no authentication)

## Running

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet run
```

Example output:

```
BTC-USD 80704.19 (+4.19)
BTC-USD 80703.88 (-0.31)
```

## Status

- [x] Connect to the WebSocket feed and subscribe to the `ticker` channel
- [x] Reassemble messages split across multiple receives
- [x] Parse JSON into a typed `Ticker` record (`decimal` prices)
- [x] Filter message types and track price change between trades
- [x] Reconnect on dropped connection
- [ ] Store candles in PostgreSQL
- [ ] REST API with ASP.NET Core
- [ ] React/TypeScript dashboard with real-time updates
- [ ] Tests and CI/CD with GitHub Actions
- [ ] Docker and deployment to Azure

## Learning log

This project is also a learning exercise in C#/.NET. Notes on problems encountered and how they were solved are in [LEARNING.md](docs/LEARNING.md).
