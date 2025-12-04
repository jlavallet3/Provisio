using Aspire.Hosting;
using Microsoft.Extensions.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

// -----------------------------------------------------------
// BYPASS MODE: Connect to existing DB instead of creating one
// -----------------------------------------------------------

// 1. Define the connection string value
var connStringValue = "Host=localhost;Port=5432;Database=provisiodb;Username=postgres;Password=postgres;SSL Mode=Disable";

// 2. Create the Parameter resource
// CHANGED: We renamed this to "provisiodb-secret" to avoid the collision
var dbConnection = builder.AddParameter("provisiodb-secret", connStringValue);

// 3. Register the connection string
// We keep THIS name as "provisiodb" because your Web API looks for ConnectionStrings:provisiodb
var postgres = builder.AddConnectionString("provisiodb", ReferenceExpression.Create($"{dbConnection}"));

// 4. Add Alpha Vantage API Key parameter
var alphaVantageApiKey = builder.AddParameter("alphavantage-apikey", "UKL5P94HIPVAH592", secret: true);

// 5. Add the API and reference it
var api = builder.AddProject<Projects.Provisio_WebAPI>("webapi")
       .WithReference(postgres)
       .WithEnvironment("AlphaVantage__ApiKey", alphaVantageApiKey);

// 6. Add the UI and tell it about the API
builder.AddProject<Projects.Provisio_WebUI>("webui")
       .WithReference(api);

builder.Build().Run();