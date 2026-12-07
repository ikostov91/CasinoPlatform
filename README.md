# CasinoPlatform

Small microservice casino platform, build with .NET 10, Postgresql, docker compose, and a console client to play.

Wallet owns money. Game owns betting and calls the wallet over HTTP.

## Run and play

Prerequisites: Docker Desktop and .NET SDK for local running.

Using docker compose:
```bash
docker compose up --build -d          # postgres + wallet + game
docker compose run --rm client        # interactive client
docker compose down -v                # stop and wipe data
```

Running locally:
`docker compose up -d postgres`
`dotnet run --project CasinoPlatform.Wallet/src/CasinoPlatform.Wallet.API`
`dotnet run --project CasinoPlatform.Game/src/CasinoPlatform.Game.API`
`dotnet run --project CasinoPlatform.Client/CasinoPlatform.Client`

Begin game by entering a player id which would create a wallet.

Commands are:
```
deposit 100
bet 5          # 1.00 – 10.00
withdraw 25
exit
```

Swagger (Development): `http://localhost:5081/swagger`, `http://localhost:5022/swagger`.

## Design decisions

- One database per service.
- Deposit, Withdraw,Create and Get wallet are public calls, SettleBet is S2S only.
- Using a client-generate key for idempotency: operationId.
- Bet round is persisted as pending, before settling a bet and updating round in order to handle settling failures and retry rounds.
- Random number generation uses cryptographic generator since Random class can be predicted.
- Using distributed locking per operation in order to handle concurrent issues when more than one service instance is running.

## Consciously left out (predominantly due to time constraints)

- **Authentication/authorization** — everything is trusted.
- **Integration and unit tests** — GameEngine covered for demonstration purposes.
- **Input validation** — only the bet endpoint has a FluentValidation validator for demonstration purposes.
- **User secrets** — connection strings/credentials are hardcoded.
- **Logging and metrics** — only logging, no metrics.
- **Code documentation** — none.
- **Database migration** — handling more than one service instance running.
- **Code organization** — moving related logic into its own method in some parts of the codebase.
