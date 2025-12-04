using System.Text.Json;
using System.Text.Json.Serialization;

namespace Provisio.WebAPI.Services;

public class AlphaVantageClient
{
  private readonly HttpClient _httpClient;
  private readonly string _apiKey;
  private readonly ILogger<AlphaVantageClient> _logger;

  public AlphaVantageClient(HttpClient httpClient, string apiKey, ILogger<AlphaVantageClient> logger)
  {
    _httpClient = httpClient;
    _apiKey = apiKey;
    _logger = logger;
    _httpClient.BaseAddress = new Uri("https://www.alphavantage.co/");
  }

  public async Task<List<DailyStockData>> GetDailyTimeSeriesAsync(string symbol)
  {
    try
    {
      // Changed from 'full' to 'compact' - free tier only supports compact (last 100 days)
      var url = $"query?function=TIME_SERIES_DAILY&symbol={symbol}&outputsize=compact&apikey={_apiKey}";
      
      _logger.LogInformation("Calling Alpha Vantage API for {Symbol}", symbol);
      
      var response = await _httpClient.GetAsync(url);
      response.EnsureSuccessStatusCode();
      
      var jsonString = await response.Content.ReadAsStringAsync();
      
      // Log the response for debugging
      _logger.LogDebug("Alpha Vantage response (first 500 chars): {Response}", jsonString.Substring(0, Math.Min(500, jsonString.Length)));
      
      var data = JsonSerializer.Deserialize<AlphaVantageResponse>(jsonString, new JsonSerializerOptions 
      { 
        PropertyNameCaseInsensitive = false 
      });
      
      // Check for API limit error
      if (jsonString.Contains("API call frequency") || jsonString.Contains("premium endpoint"))
      {
        _logger.LogError("Alpha Vantage API limit reached or premium endpoint required");
        return new List<DailyStockData>();
      }
      
      if (data?.TimeSeries == null || !data.TimeSeries.Any())
      {
        _logger.LogWarning("No time series data returned for {Symbol}. Response: {Response}", symbol, jsonString.Substring(0, Math.Min(200, jsonString.Length)));
        return new List<DailyStockData>();
      }
      
      var result = data.TimeSeries
        .Select(kvp => new DailyStockData
        {
          Date = DateTime.Parse(kvp.Key),
          Open = decimal.Parse(kvp.Value.Open),
          High = decimal.Parse(kvp.Value.High),
          Low = decimal.Parse(kvp.Value.Low),
          Close = decimal.Parse(kvp.Value.Close),
          Volume = long.Parse(kvp.Value.Volume)
        })
        .OrderBy(x => x.Date)
        .ToList();
      
      _logger.LogInformation("Successfully retrieved {Count} data points for {Symbol}", result.Count, symbol);
      
      return result;
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error fetching data from Alpha Vantage for {Symbol}", symbol);
      throw;
    }
  }
}

public class DailyStockData
{
  public DateTime Date { get; set; }
  public decimal Open { get; set; }
  public decimal High { get; set; }
  public decimal Low { get; set; }
  public decimal Close { get; set; }
  public long Volume { get; set; }
}

public class AlphaVantageResponse
{
  [JsonPropertyName("Time Series (Daily)")]
  public Dictionary<string, DailyData>? TimeSeries { get; set; }
}

public class DailyData
{
  [JsonPropertyName("1. open")]
  public string Open { get; set; } = string.Empty;
  
  [JsonPropertyName("2. high")]
  public string High { get; set; } = string.Empty;
  
  [JsonPropertyName("3. low")]
  public string Low { get; set; } = string.Empty;
  
  [JsonPropertyName("4. close")]
  public string Close { get; set; } = string.Empty;
  
  [JsonPropertyName("5. volume")]
  public string Volume { get; set; } = string.Empty;
}
