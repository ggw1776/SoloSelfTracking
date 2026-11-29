using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoloSelfTracking.Migrations
{
    /// <inheritdoc />
    public partial class FixZigguratSpelling : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
            UPDATE KillRecords
            SET Boss = 'Ziggurat'
            WHERE Boss = 'Ziggaurat';
            """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
            UPDATE KillRecords
            SET Boss = 'Ziggaurat'
            WHERE Boss = 'Ziggurat';
            """);
        }
    }
}
