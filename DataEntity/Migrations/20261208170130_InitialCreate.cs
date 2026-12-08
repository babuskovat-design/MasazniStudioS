using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataEntity.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Maseri",
                columns: table => new
                {
                    IdMasera = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Jmeno = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Prijmeni = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Maseri", x => x.IdMasera);
                });

            migrationBuilder.CreateTable(
                name: "Sluzby",
                columns: table => new
                {
                    IdSluzby = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nazev = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Popis = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DelkaTrvani = table.Column<int>(type: "int", nullable: false),
                    Cena = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sluzby", x => x.IdSluzby);
                });

            migrationBuilder.CreateTable(
                name: "Rezervace",
                columns: table => new
                {
                    IdRezervace = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdSluzby = table.Column<int>(type: "int", nullable: false),
                    IdMasera = table.Column<int>(type: "int", nullable: false),
                    JmenoZakaznika = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PrijmeniZakaznika = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TelefonZakaznika = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    EmailZakaznika = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    DatumCasZacatku = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DelkaRezervace = table.Column<int>(type: "int", nullable: false),
                    KonecnaCena = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    Stav = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rezervace", x => x.IdRezervace);
                    table.ForeignKey(
                        name: "FK_Rezervace_Maseri_IdMasera",
                        column: x => x.IdMasera,
                        principalTable: "Maseri",
                        principalColumn: "IdMasera",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Rezervace_Sluzby_IdSluzby",
                        column: x => x.IdSluzby,
                        principalTable: "Sluzby",
                        principalColumn: "IdSluzby",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Rezervace_IdMasera",
                table: "Rezervace",
                column: "IdMasera");

            migrationBuilder.CreateIndex(
                name: "IX_Rezervace_IdSluzby",
                table: "Rezervace",
                column: "IdSluzby");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Rezervace");

            migrationBuilder.DropTable(
                name: "Maseri");

            migrationBuilder.DropTable(
                name: "Sluzby");
        }
    }
}
