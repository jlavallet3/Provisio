using Microsoft.EntityFrameworkCore;
using Provisio.WebAPI.Entities;

namespace Provisio.WebAPI.Data;

public class ProvisioDbContext : DbContext
{
  public ProvisioDbContext(DbContextOptions<ProvisioDbContext> options) : base(options) { }

  public DbSet<Account> Accounts { get; set; }
  public DbSet<Position> Positions { get; set; }
  public DbSet<Transaction> Transactions { get; set; }
  public DbSet<TradeSignal> TradeSignals { get; set; }
  public DbSet<PortfolioHolding> PortfolioHoldings { get; set; }
  public DbSet<ApiCallLog> ApiCallLogs { get; set; }

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    // Fix for Postgres "Money" type issue: Map all decimals to numeric
    foreach (var entityType in modelBuilder.Model.GetEntityTypes())
    {
      foreach (var property in entityType.GetProperties())
      {
        if (property.ClrType == typeof(decimal) || property.ClrType == typeof(decimal?))
        {
          property.SetColumnType("numeric(18,2)");
        }
      }
    }
  }
}