using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoloSelfTracking.Migrations
{
    /// <inheritdoc />
    public partial class AddShippingRecord : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AmberBar",
                table: "KillRecords",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AmberOre",
                table: "KillRecords",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BismuthBar",
                table: "KillRecords",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BismuthOre",
                table: "KillRecords",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Corn",
                table: "KillRecords",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CrimsonBar",
                table: "KillRecords",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CrimsonOre",
                table: "KillRecords",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Dust",
                table: "KillRecords",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Location",
                table: "KillRecords",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Orgourd",
                table: "KillRecords",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OrichalcumBar",
                table: "KillRecords",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OrichalcumOre",
                table: "KillRecords",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Pumpkin",
                table: "KillRecords",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "QuotaOne",
                table: "KillRecords",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "QuotaThree",
                table: "KillRecords",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "QuotaTwo",
                table: "KillRecords",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VerisiumBar",
                table: "KillRecords",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VerisiumOre",
                table: "KillRecords",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Wheat",
                table: "KillRecords",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Zanthimum",
                table: "KillRecords",
                type: "INTEGER",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AmberBar",
                table: "KillRecords");

            migrationBuilder.DropColumn(
                name: "AmberOre",
                table: "KillRecords");

            migrationBuilder.DropColumn(
                name: "BismuthBar",
                table: "KillRecords");

            migrationBuilder.DropColumn(
                name: "BismuthOre",
                table: "KillRecords");

            migrationBuilder.DropColumn(
                name: "Corn",
                table: "KillRecords");

            migrationBuilder.DropColumn(
                name: "CrimsonBar",
                table: "KillRecords");

            migrationBuilder.DropColumn(
                name: "CrimsonOre",
                table: "KillRecords");

            migrationBuilder.DropColumn(
                name: "Dust",
                table: "KillRecords");

            migrationBuilder.DropColumn(
                name: "Location",
                table: "KillRecords");

            migrationBuilder.DropColumn(
                name: "Orgourd",
                table: "KillRecords");

            migrationBuilder.DropColumn(
                name: "OrichalcumBar",
                table: "KillRecords");

            migrationBuilder.DropColumn(
                name: "OrichalcumOre",
                table: "KillRecords");

            migrationBuilder.DropColumn(
                name: "Pumpkin",
                table: "KillRecords");

            migrationBuilder.DropColumn(
                name: "QuotaOne",
                table: "KillRecords");

            migrationBuilder.DropColumn(
                name: "QuotaThree",
                table: "KillRecords");

            migrationBuilder.DropColumn(
                name: "QuotaTwo",
                table: "KillRecords");

            migrationBuilder.DropColumn(
                name: "VerisiumBar",
                table: "KillRecords");

            migrationBuilder.DropColumn(
                name: "VerisiumOre",
                table: "KillRecords");

            migrationBuilder.DropColumn(
                name: "Wheat",
                table: "KillRecords");

            migrationBuilder.DropColumn(
                name: "Zanthimum",
                table: "KillRecords");
        }
    }
}
