using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GeoAssets.Web.Shared.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialPostGis : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:postgis", ",,");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
