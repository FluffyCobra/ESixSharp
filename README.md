# ESixSharp

.NET 8+ wrapper for the E621.net REST API with Clean Architecture.

## Structure

- **ESixSharp.Domain** — Entities (`Post`, `Tag`, `PostTags`), enums (`Rating`, `TagCategory`), interfaces
- **ESixSharp.Application** — `TagAggregator` service, `E621Options` configuration
- **ESixSharp.Infrastructure** — `E621HttpClient` with rate limiting, `PostService`, `TagService`

## Usage

```csharp
services.AddESixSharp(options =>
{
    options.UserAgent = "MyApp/1.0 (by username on e621)";
    options.Username = "your_username";
    options.ApiKey = "your_api_key";
});
```

## Build & Test

```bash
dotnet build
dotnet test
```
