using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmploymentManagement.Data.Migrations
{
    /// <inheritdoc />
    public partial class AjoutSuperviseurEmploye : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SuperviseurId",
                table: "Employes",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Employes_SuperviseurId",
                table: "Employes",
                column: "SuperviseurId");

            migrationBuilder.AddForeignKey(
                name: "FK_Employes_Employes_SuperviseurId",
                table: "Employes",
                column: "SuperviseurId",
                principalTable: "Employes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Employes_Employes_SuperviseurId",
                table: "Employes");

            migrationBuilder.DropIndex(
                name: "IX_Employes_SuperviseurId",
                table: "Employes");

            migrationBuilder.DropColumn(
                name: "SuperviseurId",
                table: "Employes");
        }
    }
}
