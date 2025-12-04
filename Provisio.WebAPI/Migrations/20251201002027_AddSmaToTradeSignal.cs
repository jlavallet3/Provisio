using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Provisio.WebAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddSmaToTradeSignal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Sma200",
                table: "TradeSignals",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Sma200",
                table: "TradeSignals");
        }
    }
}
