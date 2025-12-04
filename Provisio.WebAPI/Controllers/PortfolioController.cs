using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Provisio.WebAPI.Data;
using Provisio.WebAPI.Entities;

namespace Provisio.WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class PortfolioController : ControllerBase
{
    private readonly ProvisioDbContext _context;

    public PortfolioController(ProvisioDbContext context)
    {
        _context = context;
    }

    // GET: /Portfolio
    [HttpGet]
    public async Task<IActionResult> GetHoldings()
    {
        var holdings = await _context.PortfolioHoldings
            .OrderBy(h => h.Ticker)
            .ToListAsync();
        
        return Ok(holdings);
    }

    // POST: /Portfolio
    [HttpPost]
    public async Task<IActionResult> AddHolding([FromBody] PortfolioHolding holding)
    {
        // Check if already exists
        var existing = await _context.PortfolioHoldings
            .FirstOrDefaultAsync(h => h.Ticker == holding.Ticker);
        
        if (existing != null)
        {
            return BadRequest($"Ticker {holding.Ticker} already exists in portfolio.");
        }

        holding.AddedAt = DateTime.UtcNow;
        _context.PortfolioHoldings.Add(holding);
        await _context.SaveChangesAsync();

        return Ok(holding);
    }

    // DELETE: /Portfolio/{ticker}
    [HttpDelete("{ticker}")]
    public async Task<IActionResult> RemoveHolding(string ticker)
    {
        var holding = await _context.PortfolioHoldings
            .FirstOrDefaultAsync(h => h.Ticker == ticker);
        
        if (holding == null)
        {
            return NotFound($"Ticker {ticker} not found in portfolio.");
        }

        _context.PortfolioHoldings.Remove(holding);
        await _context.SaveChangesAsync();

        return Ok($"Ticker {ticker} removed from portfolio.");
    }
}
