using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Clivera.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Constraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddCheckConstraint(
                name: "CK_Receivables_Status",
                table: "Receivables",
                sql: "[Status] IN ('Pending', 'Partial', 'Settled')");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Payments_Method",
                table: "Payments",
                sql: "[Method] IN ('Cash', 'DigitalTransfer')");

            migrationBuilder.AddCheckConstraint(
                name: "CK_OrderStatusHistories_Status",
                table: "OrderStatusHistories",
                sql: "[Status] IN ('Queued', 'InMachine', 'Finished', 'Delivered')");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_Status_CommitmentDate",
                table: "Orders",
                columns: new[] { "Status", "CommitmentDate" });

            migrationBuilder.AddCheckConstraint(
                name: "CK_Orders_Status",
                table: "Orders",
                sql: "[Status] IN ('Queued', 'InMachine', 'Finished', 'Delivered')");

            migrationBuilder.AddCheckConstraint(
                name: "CK_OperationalClosures_EstimatedMinutes_Positive",
                table: "OperationalClosures",
                sql: "[EstimatedMinutes] > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Designs_StitchCount_Range",
                table: "Designs",
                sql: "[StitchCount] IS NULL OR ([StitchCount] >= 1 AND [StitchCount] <= 500000)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Customers_Type",
                table: "Customers",
                sql: "[Type] IN ('Person', 'Company')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Receivables_Status",
                table: "Receivables");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Payments_Method",
                table: "Payments");

            migrationBuilder.DropCheckConstraint(
                name: "CK_OrderStatusHistories_Status",
                table: "OrderStatusHistories");

            migrationBuilder.DropIndex(
                name: "IX_Orders_Status_CommitmentDate",
                table: "Orders");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Orders_Status",
                table: "Orders");

            migrationBuilder.DropCheckConstraint(
                name: "CK_OperationalClosures_EstimatedMinutes_Positive",
                table: "OperationalClosures");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Designs_StitchCount_Range",
                table: "Designs");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Customers_Type",
                table: "Customers");
        }
    }
}
