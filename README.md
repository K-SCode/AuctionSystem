# Auction System

![.NET](https://img.shields.io/badge/.NET-11-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-4169E1)
![Redis](https://img.shields.io/badge/Redis-D82C20)
![SignalR](https://img.shields.io/badge/SignalR-0078D4)
![Docker](https://img.shields.io/badge/Docker-2496ED)

Backend for an auction system with real-time bidding. Users can create an account, deposit funds into a wallet, create auctions and place bids. Other users are notified about new bids.

## Stack
.NET 11 (Minimal API), PostgreSQL 17, EF Core, SignalR, Redis, Polly, FluentValidation, FluentResults, Docker, xUnit, Testcontainers

## Features

- Registration and login (JWT)
- Wallet: deposits, account balance and reservations
- Creating, browsing and bidding on auctions, with cursor pagination
- Funds are reserved when bidding, released when outbid and charged after winning
- Safe concurrent bidding (optimistic and pessimistic concurrency control)
- Retrying operations after a conflict or deadlock
- Idempotency keys for bids
- Anti-sniping: a bid in the last 2 minutes extends the auction
- Automatic auction closing and settlement
- Real-time notifications about bids and auction results (SignalR)
- Transactional outbox for events
- Support for multiple instances (Redis)
- Data validation and rate limiting
- Unit and integration tests

## Concurrency

Many users can bid on the same auction at the same time. The bidding strategy is selected in the configuration:

| Strategy | How it works |
|---|---|
| Pessimistic (default) | Locks the auction and wallet rows with `SELECT ... FOR UPDATE`, with a 5 s lock timeout. |
| Optimistic | Takes no explicit locks and detects conflicts using the row version (`xmin`). |
| Unsafe | No explicit locks or retries; a baseline for comparison. |

- `Pessimistic` and `Optimistic` retry up to 3 times with exponential backoff (Polly).
- Wallets are locked in a fixed order to reduce the risk of deadlocks.
- Database constraints prevent negative balances and two equal bids on one auction.
- Background workers use `FOR UPDATE SKIP LOCKED`, so instances do not process the same rows at once.

## Database

<img width="2276" height="2600" alt="auctionsystem" src="https://github.com/user-attachments/assets/601628a5-4c53-4a31-9000-d2d9bd79e258" />

## API

| Method | Endpoint | Description | Auth |
|---|---|---|---|
| POST | `/api/auth/register` | Register | No |
| POST | `/api/auth/login` | Log in | No |
| GET | `/api/auctions` | List auctions | No |
| GET | `/api/auctions/{id}` | Auction details | No |
| POST | `/api/auctions` | Create an auction | Yes |
| POST | `/api/auctions/{id}/bids` | Place a bid | Yes |
| GET | `/api/wallets` | Wallet balance | Yes |
| POST | `/api/wallets/deposit` | Deposit funds | Yes |

## Tests

- **Unit tests:** rules for accepting bids, and for reserving and releasing funds.
- **Integration tests:** 100 parallel bids on one auction, a repeated `Idempotency-Key`, conflicting bids with the same amount, auction extension and auction closing.

```bash
dotnet test tests/AuctionSystem.Tests
```

## Run

```bash
git clone https://github.com/K-SCode/AuctionSystem.git
cd AuctionSystem
docker compose up --build
```

The API runs on ports `8080` and `8081`, and the documentation (Scalar) is available at http://localhost:8080/scalar. The bidding strategy is controlled by the `BIDDING_STRATEGY` variable.

## Roadmap
[ ] Web frontend built with HTML, CSS and JavaScript
