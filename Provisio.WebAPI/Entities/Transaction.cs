namespace Provisio.WebAPI.Entities;

public class Transaction
{
  public int Id { get; set; }
  public int AccountId { get; set; }
  public string AssetTicker { get; set; } = string.Empty;
  public DateTime Timestamp { get; set; } // UTC
  public string Type { get; set; } = string.Empty; // "Buy", "Sell"
  public decimal Shares { get; set; }
  public decimal Price { get; set; }
}