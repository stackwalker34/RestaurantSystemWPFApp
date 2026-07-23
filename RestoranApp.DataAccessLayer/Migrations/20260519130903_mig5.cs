using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestoranApp.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class mig5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BolumId",
                table: "Masalar",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Bolumler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BolumAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Renk = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bolumler", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Masalar_BolumId",
                table: "Masalar",
                column: "BolumId");

            migrationBuilder.AddForeignKey(
                name: "FK_Masalar_Bolumler_BolumId",
                table: "Masalar",
                column: "BolumId",
                principalTable: "Bolumler",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Masalar_Bolumler_BolumId",
                table: "Masalar");

            migrationBuilder.DropTable(
                name: "Bolumler");

            migrationBuilder.DropIndex(
                name: "IX_Masalar_BolumId",
                table: "Masalar");

            migrationBuilder.DropColumn(
                name: "BolumId",
                table: "Masalar");
        }
    }
}
