## Simple REST API (ASP.NET Core)

A minimal ASP.NET Core application that provides:
A REST API endpoint
This project is backend-focused and does not serve a frontend UI.

## Requirements
.NET 8 SDK
Node.js & npm
macOS / Linux / Windows (WSL supported)

## Build and Run on Linux
1. Restore dependencies
dotnet restore

2. Build the application
dotnet build

3. Run the application
dotnet run


The application will start and listen on a local port, for example:

http://localhost:5089

## Verify (these WILL work)
Swagger UI

👉 http://localhost:5089/swagger

Health check
curl http://localhost:5089/health