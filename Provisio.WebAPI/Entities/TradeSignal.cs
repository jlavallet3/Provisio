namespace Provisio.WebAPI.Entities;

public class TradeSignal
{
  public int Id { get; set; }
  public string AssetTicker { get; set; } = string.Empty;
  public DateTime GeneratedAt { get; set; }
  public string SignalType { get; set; } = string.Empty;
  public double RsiValue { get; set; }
  public double MacdValue { get; set; }

  // ADD THIS LINE:
  public double Sma200 { get; set; }

  public string Reason { get; set; } = string.Empty;
}