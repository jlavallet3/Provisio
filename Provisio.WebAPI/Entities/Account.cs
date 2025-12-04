namespace Provisio.WebAPI.Entities;

public class Account
{
  public int Id { get; set; }
  public string Name { get; set; } = string.Empty; // e.g. "Robinhood"
  public string Type { get; set; } = string.Empty; // "Brokerage"
  public decimal CashBalance { get; set; }
  public List<Position> Positions { get; set; } = new();
  public List<Transaction> Transactions { get; set; } = new();
}