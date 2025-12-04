using Microsoft.EntityFrameworkCore;
using Provisio.WebAPI.Data;
using Provisio.WebAPI.Entities;

namespace Provisio.WebAPI.Services;

public class RateLimitService
{
    private readonly ProvisioDbContext _context;
    private readonly ILogger<RateLimitService> _logger;
    private const int DAILY_LIMIT = 25;

    public RateLimitService(ProvisioDbContext context, ILogger<RateLimitService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<(bool CanProceed, int CallsRemaining, DateTime? ResetAt)> CheckDailyLimitAsync()
    {
        var today = DateTime.UtcNow.Date;
        
        var log = await _context.ApiCallLogs
            .FirstOrDefaultAsync(l => l.CallDate == today);

        if (log == null)
        {
            // First call of the day - create new log
            log = new ApiCallLog
            {
                CallDate = today,
                CallCount = 0,
                LastResetAt = DateTime.UtcNow
            };
            _context.ApiCallLogs.Add(log);
            await _context.SaveChangesAsync();
        }

        var callsRemaining = DAILY_LIMIT - log.CallCount;
        var canProceed = log.CallCount < DAILY_LIMIT;
        var resetAt = today.AddDays(1); // Midnight UTC

        return (canProceed, callsRemaining, resetAt);
    }

    public async Task IncrementCallCountAsync()
    {
        var today = DateTime.UtcNow.Date;
        
        var log = await _context.ApiCallLogs
            .FirstOrDefaultAsync(l => l.CallDate == today);

        if (log == null)
        {
            log = new ApiCallLog
            {
                CallDate = today,
                CallCount = 1,
                LastResetAt = DateTime.UtcNow
            };
            _context.ApiCallLogs.Add(log);
        }
        else
        {
            log.CallCount++;
        }

        await _context.SaveChangesAsync();
        
        _logger.LogInformation($"API call logged. Total today: {log.CallCount}/{DAILY_LIMIT}");
    }

    public async Task<(int Used, int Total)> GetDailyUsageAsync()
    {
        var today = DateTime.UtcNow.Date;
        
        var log = await _context.ApiCallLogs
            .FirstOrDefaultAsync(l => l.CallDate == today);

        return (log?.CallCount ?? 0, DAILY_LIMIT);
    }
}
