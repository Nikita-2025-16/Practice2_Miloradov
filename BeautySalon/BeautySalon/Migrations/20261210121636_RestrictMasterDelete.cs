using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BeautySalon.Migrations
{
    /// <inheritdoc />
    public partial class RestrictMasterDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Appointments_MasterId_VisitTime",
                table: "Appointments");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_MasterId",
                table: "Appointments",
                column: "MasterId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Appointments_MasterId",
                table: "Appointments");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_MasterId_VisitTime",
                table: "Appointments",
                columns: new[] { "MasterId", "VisitTime" },
                unique: true);
        }
    }
}
