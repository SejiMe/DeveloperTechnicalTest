# Coffee Weather API

An ASP.NET Core API that brews a coffee response based on the current temperature from the Open-Meteo weather API.

When the selected location is warmer than 30 degrees C, the API returns an iced coffee message. Otherwise, it returns a hot coffee message.

## Tech Stack

- .NET 10
- ASP.NET Core Minimal APIs
- Scalar for API documentation
- Open-Meteo for weather data
- xUnit for tests

## Requirements

- .NET 10 SDK
- Internet access, because the API calls `https://api.open-meteo.com/`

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

Returns a brewed coffee response using the current temperature for the provided coordinates.

#### Query Parameters

| Name | Type | Required | Default | Description |
| --- | --- | --- | --- | --- |
| `lat` | `float` | No | `14.6042` | Latitude used for the weather lookup. Defaults to NCR/Manila when omitted. |
| `longi` | `float` | No | `120.9822` | Longitude used for the weather lookup. Defaults to NCR/Manila when omitted. |

#### Example Requests

Use the default location:

```bash
curl http://localhost:5115/brew-coffee
```

Use a custom location:

```bash
curl "http://localhost:5115/brew-coffee?lat=14.6042&longi=120.9822"
```

#### Success Response

Status: `200 OK`

```json
{
  "message": "Your piping hot coffee is ready",
  "prepared": "2026-05-01T16:00:00Z"
}
```

Possible `message` values:

- `Your refreshing iced coffee is ready` when the temperature is greater than 30 degrees C
- `Your piping hot coffee is ready` when the temperature is 30 degrees C or lower

#### Other Responses

| Status Code | Meaning |
| --- | --- |
| `418 I'm a Teapot` | Returned on April 1. |
| `503 Service Unavailable` | Returned every 5th successful brew attempt. |

## Run Tests

From the repository root:

```bash
dotnet test
```

The tests replace the real weather service with a stub, so they do not depend on Open-Meteo.

## Project Structure

```text
api/
  Program.cs
  common/
  infrastructure/weatherapi/
tests/
  CoffeeBrewerTests.cs
developer_technical_test.slnx
```
