namespace Provisio.WebAPI.Entities;

public class Position
{
  public int Id { get; set; }
  public int AccountId { get; set; }
  public string AssetTicker { get; set; } = string.Empty;
  public decimal Shares { get; set; }
  public decimal AverageCost { get; set; }
}