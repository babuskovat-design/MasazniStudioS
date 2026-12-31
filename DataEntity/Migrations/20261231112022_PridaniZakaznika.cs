using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataEntity.Migrations
{
    /// <inheritdoc />
    public partial class PridaniZakaznika : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EmailZakaznika",
                table: "Rezervace");

            migrationBuilder.DropColumn(
                name: "JmenoZakaznika",
                table: "Rezervace");

            migrationBuilder.DropColumn(
                name: "PrijmeniZakaznika",
                table: "Rezervace");

            migrationBuilder.DropColumn(
                name: "TelefonZakaznika",
                table: "Rezervace");

            migrationBuilder.AddColumn<int>(
                name: "IdZakaznika",
                table: "Rezervace",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Zakaznici",
                columns: table => new
                {
                    IdZakaznika = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Jmeno = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Prijmeni = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Zakaznici", x => x.IdZakaznika);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Rezervace_IdZakaznika",
                table: "Rezervace",
                column: "IdZakaznika");

            migrationBuilder.AddForeignKey(
                name: "FK_Rezervace_Zakaznici_IdZakaznika",
                table: "Rezervace",
                column: "IdZakaznika",
                principalTable: "Zakaznici",
                principalColumn: "IdZakaznika",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Rezervace_Zakaznici_IdZakaznika",
                table: "Rezervace");

            migrationBuilder.DropTable(
                name: "Zakaznici");

            migrationBuilder.DropIndex(
                name: "IX_Rezervace_IdZakaznika",
                table: "Rezervace");

            migrationBuilder.DropColumn(
                name: "IdZakaznika",
                table: "Rezervace");

            migrationBuilder.AddColumn<string>(
                name: "EmailZakaznika",
                table: "Rezervace",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "JmenoZakaznika",
                table: "Rezervace",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PrijmeniZakaznika",
                table: "Rezervace",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TelefonZakaznika",
                table: "Rezervace",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");
        }
    }
}
