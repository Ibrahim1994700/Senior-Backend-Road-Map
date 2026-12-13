using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace bank_service.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class m5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_monthlyStatements_AccountId_StatementMonth_StatementYear",
                table: "monthlyStatements");

            migrationBuilder.CreateIndex(
                name: "IX_monthlyStatements_AccountId",
                table: "monthlyStatements",
                column: "AccountId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_monthlyStatements_AccountId",
                table: "monthlyStatements");

            migrationBuilder.CreateIndex(
                name: "IX_monthlyStatements_AccountId_StatementMonth_StatementYear",
                table: "monthlyStatements",
                columns: new[] { "AccountId", "StatementMonth", "StatementYear" },
                unique: true);
        }
    }
}
