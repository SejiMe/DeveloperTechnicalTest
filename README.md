# Coffee Brewer API

An ASP.NET Core Minimal API for brewing coffee responses.

This `main` version does not use any weather service or external weather API. The endpoint always returns a hot coffee message unless one of the built-in status rules applies.

## Tech Stack

- .NET 10
- ASP.NET Core Minimal APIs
- Scalar for API documentation
- xUnit for tests

## Requirements

- .NET 10 SDK

## Run the Project

From the repository root:

```bash
dotnet restore
dotnet run --project api
```

The API uses the ports configured in `api/Properties/launchSettings.json`:

- HTTP: `http://localhost:5115`


## API Documentation

After running the project, open Scalar in your browser:

```text
http://localhost:5115/scalar/v1
```

The OpenAPI JSON document is available at:

```text
http://localhost:5115/openapi/v1.json
```

## Endpoint

### `GET /brew-coffee`

Returns a brewed coffee response.

#### Parameters

This endpoint does not accept any route, query, or body parameters.

#### Example Request

```bash
curl http://localhost:5115/brew-coffee
```

#### Success Response

Status: `200 OK`

```json
{
  "message": "Your piping hot coffee is ready",
  "prepared": "2026-05-02T01:00:00Z"
}
```

| Field | Type | Description |
| --- | --- | --- |
| `message` | `string` | Coffee preparation message. |
| `prepared` | `datetime` | UTC date and time when the coffee was prepared. |

#### Other Responses

| Status Code | Meaning |
| --- | --- |
| `418 I'm a Teapot` | Returned on April 1. |
| `503 Service Unavailable` | Returned every 5th brew attempt. |

## Run Tests

From the repository root:

```bash
dotnet test
```

## Project Structure

```text
api/
  Program.cs
  common/
  features/
tests/
  CoffeeBrewerTests.cs
developer_technical_test.slnx
```
