using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class create : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Apoteker",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Navn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Adresse = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Apoteker", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Laegehuse",
                columns: table => new
                {
                    Ydernummer = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Navn = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Laegehuse", x => x.Ydernummer);
                });

            migrationBuilder.CreateTable(
                name: "Recepter",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ydernummer = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cpr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Oprettet = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Lukket = table.Column<bool>(type: "bit", nullable: false),
                    ApotekId = table.Column<int>(type: "int", nullable: true),
                    LaegehusYdernummer = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recepter", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Recepter_Apoteker_ApotekId",
                        column: x => x.ApotekId,
                        principalTable: "Apoteker",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Recepter_Laegehuse_LaegehusYdernummer",
                        column: x => x.LaegehusYdernummer,
                        principalTable: "Laegehuse",
                        principalColumn: "Ydernummer");
                });

            migrationBuilder.CreateTable(
                name: "Ordinationer",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Laegemiddel = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Dosis = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AntalUdleveringer = table.Column<int>(type: "int", nullable: false),
                    ForetagneUdleveringer = table.Column<int>(type: "int", nullable: false),
                    ReceptId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ordinationer", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ordinationer_Recepter_ReceptId",
                        column: x => x.ReceptId,
                        principalTable: "Recepter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Apoteker",
                columns: new[] { "Id", "Adresse", "Navn" },
                values: new object[,]
                {
                    { 1, "Centervej 1", "København Apotek" },
                    { 2, "Hovedgade 22", "Glostrup Apotek" },
                    { 3, "Torvet 3", "Køge Apotek" }
                });

            migrationBuilder.InsertData(
                table: "Laegehuse",
                columns: new[] { "Ydernummer", "Navn" },
                values: new object[,]
                {
                    { "1001", "Lægehus A" },
                    { "1002", "Lægehus B" },
                    { "1003", "Lægehus C" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Ordinationer_ReceptId",
                table: "Ordinationer",
                column: "ReceptId");

            migrationBuilder.CreateIndex(
                name: "IX_Recepter_ApotekId",
                table: "Recepter",
                column: "ApotekId");

            migrationBuilder.CreateIndex(
                name: "IX_Recepter_LaegehusYdernummer",
                table: "Recepter",
                column: "LaegehusYdernummer");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Ordinationer");

            migrationBuilder.DropTable(
                name: "Recepter");

            migrationBuilder.DropTable(
                name: "Apoteker");

            migrationBuilder.DropTable(
                name: "Laegehuse");
        }
    }
}
