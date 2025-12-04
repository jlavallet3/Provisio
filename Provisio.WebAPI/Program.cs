using Provisio.WebAPI.Data;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Provisio.WebAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddNpgsqlDbContext<ProvisioDbContext>("provisiodb");

builder.Services.AddControllers();

// 1. REGISTER NATIVE GENERATOR
builder.Services.AddOpenApi();

// Register Alpha Vantage Client
var alphaVantageApiKey = builder.Configuration["AlphaVantage:ApiKey"] 
  ?? throw new InvalidOperationException("Alpha Vantage API Key is not configured");

builder.Services.AddHttpClient<AlphaVantageClient>()
  .ConfigureHttpClient(client => {
    client.BaseAddress = new Uri("https://www.alphavantage.co/");
  });

builder.Services.AddScoped<AlphaVantageClient>(sp => 
{
  var httpClientFactory = sp.GetRequiredService<IHttpClientFactory>();
  var httpClient = httpClientFactory.CreateClient(nameof(AlphaVantageClient));
  var logger = sp.GetRequiredService<ILogger<AlphaVantageClient>>();
  return new AlphaVantageClient(httpClient, alphaVantageApiKey, logger);
});

// Register services
builder.Services.AddScoped<StockAnalysisService>();
builder.Services.AddScoped<RateLimitService>();
builder.Services.AddScoped<EmailNotificationService>();

var app = builder.Build();

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
  using (var scope = app.Services.CreateScope())
  {
    var db = scope.ServiceProvider.GetRequiredService<ProvisioDbContext>();
    
    // Use EnsureCreated for development - simpler than migrations
    db.Database.EnsureCreated();
  }

  // 2. GENERATE JSON
  app.MapOpenApi();

  // 3. GENERATE SCALAR UI
  app.MapScalarApiReference(options =>
  {
    options.WithEndpointPrefix("/docs");
    options.WithOpenApiRoutePattern("/openapi/v1.json");
    options.WithTitle("Provisio API");
    options.WithTheme(ScalarTheme.DeepSpace);
  });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();