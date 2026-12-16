# KYC Aggregation Service

Aggregates customer and KYC data from the Customer Data API. The first request for a social security number (SSN) calls the remote API and stores the result in SQLite. Later requests for the same SSN are served from that file, including after a restart.

Requires the .NET 10 SDK.

## Run

```bash
dotnet run --project src/KycAggregation.Api
```

The API listens on http://localhost:5129.

```bash
curl http://localhost:5129/kyc-data/19800115-1234
```

The SSN goes in the path: `GET /kyc-data/{ssn}`. In the example above, `19800115-1234` is the SSN.

Stored data is written to `src/KycAggregation.Api/kyc.db`. That file is not committed.

Test SSNs:

```text
19800115-1234
19900220-5678
19751230-9101
19850505-4321
19951212-3456
```

## Tests

From the repository root:

```bash
dotnet test
```
