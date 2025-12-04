namespace Provisio.WebAPI.Entities;

public class PortfolioHolding
{
    public int Id { get; set; }
    public string Ticker { get; set; } = string.Empty;
    public string FundName { get; set; } = string.Empty;
    public int Shares { get; set; }
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
}
