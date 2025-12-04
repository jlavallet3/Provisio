namespace Provisio.WebUI;

public class StockApiClient
{
  private readonly HttpClient _httpClient;

  public StockApiClient(HttpClient httpClient)
  {
    _httpClient = httpClient;
  }

  public async Task<TradeSignal[]> GetHistoryAsync()
  {
    return await _httpClient.GetFromJsonAsync<TradeSignal[]>("/Analysis/history") ?? [];
  }

  public async Task<AnalysisResult> AnalyzeTickerAsync(string ticker)
  {
    var response = await _httpClient.PostAsync($"/Analysis/analyze/{ticker}", null);
    
    if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
    {
      var error = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();
      return new AnalysisResult 
      { 
        Success = false, 
        ErrorMessage = error?.Error ?? "Daily limit reached",
        CallsRemaining = 0
      };
    }

    var result = await response.Content.ReadFromJsonAsync<AnalysisSuccessResponse>();
    return new AnalysisResult 
    { 
      Success = true, 
      CallsRemaining = result?.CallsRemaining ?? 0 
    };
  }

  public async Task DeleteSignalAsync(int signalId)
  {
    await _httpClient.DeleteAsync($"/Analysis/signal/{signalId}");
  }

  public async Task<ApiQuota> GetQuotaAsync()
  {
    return await _httpClient.GetFromJsonAsync<ApiQuota>("/Analysis/quota") 
      ?? new ApiQuota(0, 25, 25, true, DateTime.UtcNow.AddDays(1));
  }

  // Portfolio endpoints
  public async Task<PortfolioHoldingDto[]> GetPortfolioHoldingsAsync()
  {
    return await _httpClient.GetFromJsonAsync<PortfolioHoldingDto[]>("/Portfolio") ?? [];
  }

  public async Task AddPortfolioHoldingAsync(PortfolioHoldingDto holding)
  {
    await _httpClient.PostAsJsonAsync("/Portfolio", holding);
  }

  public async Task RemovePortfolioHoldingAsync(string ticker)
  {
    await _httpClient.DeleteAsync($"/Portfolio/{ticker}");
  }
}

public record TradeSignal(
    int Id,
    string AssetTicker,
    string SignalType,
    double RsiValue,
    double Sma200,
    string Reason,
    DateTime GeneratedAt
);

public record PortfolioHoldingDto(
    int Id,
    string Ticker,
    string FundName,
    int Shares,
    DateTime AddedAt
);

public record ApiQuota(
    int Used,
    int Total,
    int Remaining,
    bool CanAnalyze,
    DateTime ResetAt
);

public record AnalysisResult
{
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    public int CallsRemaining { get; set; }
}

public record ApiErrorResponse(string Error, int CallsRemaining, DateTime? ResetAt);
public record AnalysisSuccessResponse(string Message, int CallsRemaining);
