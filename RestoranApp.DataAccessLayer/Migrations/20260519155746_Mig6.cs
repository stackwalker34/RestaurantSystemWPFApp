using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestoranApp.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class Mig6 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "KapanisTarihi",
                table: "Adisyonlar",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OdemeTuru",
                table: "Adisyonlar",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "KapanisTarihi",
                table: "Adisyonlar");

            migrationBuilder.DropColumn(
                name: "OdemeTuru",
                table: "Adisyonlar");
        }
    }
}
