using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Provisio.WebAPI.Data;
using Provisio.WebAPI.Entities;
using Skender.Stock.Indicators;

namespace Provisio.WebAPI.Services;

public class StockAnalysisService
{
  private readonly ProvisioDbContext _context;
  private readonly ILogger<StockAnalysisService> _logger;
  private readonly AlphaVantageClient _alphaVantageClient;

  public StockAnalysisService(
    ProvisioDbContext context, 
    ILogger<StockAnalysisService> logger,
    AlphaVantageClient alphaVantageClient)
  {
    _context = context;
    _logger = logger;
    _alphaVantageClient = alphaVantageClient;
  }

  public async Task AnalyzeStockAsync(string ticker)
  {
    try
    {
      _logger.LogInformation("Fetching historical data for {Ticker} from Alpha Vantage", ticker);
      
      // 1. FETCH DATA from Alpha Vantage
      var stockData = await _alphaVantageClient.GetDailyTimeSeriesAsync(ticker);

      if (!stockData.Any())
      {
        _logger.LogWarning("No data returned from Alpha Vantage for {Ticker}", ticker);
        return;
      }

      // 2. Convert to Skender Quote format
      var quotes = stockData
        .Select(d => new Quote
        {
          Date = d.Date,
          Open = d.Open,
          High = d.High,
          Low = d.Low,
          Close = d.Close,
          Volume = d.Volume
        })
        .OrderBy(x => x.Date)
        .ToList();

      _logger.LogInformation("Successfully fetched {Count} data points for {Ticker}", quotes.Count, ticker);

      if (quotes.Count < 50)
      {
        _logger.LogWarning("Not enough data for {Ticker}. Got {Count} quotes, need at least 50 for RSI calculation", ticker, quotes.Count);
        return;
      }

      // 3. CALCULATE INDICATORS
      var rsiResults = quotes.GetRsi(14).ToList();
      
      // For SMA200, we'll use what we have (free tier gives ~100 days, so SMA will adapt)
      // If less than 200 days, use a shorter SMA period
      int smaPeriod = Math.Min(200, quotes.Count - 20); // Leave buffer for calculation
      var smaResults = quotes.GetSma(smaPeriod).ToList();

      // 4. GET LATEST VALUES
      var latestRsi = rsiResults.LastOrDefault()?.Rsi ?? 0;
      var latestSma = smaResults.LastOrDefault()?.Sma ?? 0;
      var currentPrice = (double)quotes.Last().Close;

      // 5. LOGIC: Long-Term "Buy the Dip"
      var signalType = "Hold";
      var reason = "No signal";

      if (currentPrice > (double)latestSma && latestRsi < 40)
      {
        signalType = "Buy";
        reason = $"Oversold (RSI: {latestRsi:F2}) in Uptrend (Price > SMA{smaPeriod})";
      }
      else if (latestRsi > 70)
      {
        signalType = "Sell";
        reason = $"Overbought (RSI: {latestRsi:F2})";
      }
      else if (currentPrice < (double)latestSma)
      {
        reason = $"Bearish Trend (Below SMA {smaPeriod})";
      }

      // 6. SAVE
      var signal = new TradeSignal
      {
        AssetTicker = ticker.ToUpper(),
        GeneratedAt = DateTime.UtcNow,
        SignalType = signalType,
        RsiValue = (double)latestRsi,
        Sma200 = (double)latestSma,
        Reason = reason
      };

      _context.TradeSignals.Add(signal);
      await _context.SaveChangesAsync();
      
      _logger.LogInformation("Successfully saved signal for {Ticker}: {SignalType}", ticker, signalType);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "ERROR fetching/analyzing {Ticker}. Exception Type: {ExceptionType}, Message: {Message}, InnerException: {InnerException}", 
        ticker, 
        ex.GetType().Name, 
        ex.Message,
        ex.InnerException?.Message ?? "None");
    }
  }
}