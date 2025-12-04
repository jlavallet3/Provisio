using Microsoft.AspNetCore.Mvc;
using Provisio.WebAPI.Data;
using Provisio.WebAPI.Services;

namespace Provisio.WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class AnalysisController : ControllerBase
{
  private readonly StockAnalysisService _service;
  private readonly ProvisioDbContext _context;
  private readonly RateLimitService _rateLimitService;

  // Inject both the Service (for math), the Context (for reading data),
  // and the RateLimitService (for quota management)
  public AnalysisController(
    StockAnalysisService service,
    ProvisioDbContext context,
    RateLimitService rateLimitService)
  {
    _service = service;
    _context = context;
    _rateLimitService = rateLimitService;
  }

  // POST: /Analysis/analyze/AAPL
  // This calculates the signal and saves it.
  [HttpPost("analyze/{ticker}")]
  public async Task<IActionResult> Analyze(string ticker)
  {
    // Check daily limit before proceeding
    var (canProceed, callsRemaining, resetAt) = await _rateLimitService.CheckDailyLimitAsync();
    
    if (!canProceed)
    {
      return StatusCode(429, new 
      { 
        error = "Daily API limit reached (25 calls/day)",
        callsRemaining = 0,
        resetAt = resetAt
      });
    }

    await _service.AnalyzeStockAsync(ticker);
    await _rateLimitService.IncrementCallCountAsync();
    
    return Ok(new 
    { 
      message = $"Analysis complete for {ticker}",
      callsRemaining = callsRemaining - 1
    });
  }

  // GET: /Analysis/history
  // This reads the signals back so you can see them in the browser.
  [HttpGet("history")]
  public IActionResult GetHistory()
  {
    var signals = _context.TradeSignals
        .OrderByDescending(s => s.GeneratedAt)
        .Take(50)
        .ToList();

    return Ok(signals);
  }

  // DELETE: /Analysis/signal/{id}
  [HttpDelete("signal/{id}")]
  public async Task<IActionResult> DeleteSignal(int id)
  {
    var signal = await _context.TradeSignals.FindAsync(id);
    
    if (signal == null)
    {
      return NotFound($"Signal with ID {id} not found.");
    }

    _context.TradeSignals.Remove(signal);
    await _context.SaveChangesAsync();

    return Ok($"Signal {id} deleted successfully.");
  }

  // GET: /Analysis/quota
  [HttpGet("quota")]
  public async Task<IActionResult> GetQuota()
  {
    var (used, total) = await _rateLimitService.GetDailyUsageAsync();
    var (canProceed, callsRemaining, resetAt) = await _rateLimitService.CheckDailyLimitAsync();

    return Ok(new
    {
      used,
      total,
      remaining = callsRemaining,
      canAnalyze = canProceed,
      resetAt
    });
  }
}