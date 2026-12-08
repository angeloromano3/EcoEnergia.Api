using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EcoEnergia.Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedAdmin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "TB_ECO_USUARIO",
                columns: new[] { "NM_USUARIO", "DS_SENHA_HASH", "ST_ATIVO" },
                values: new object[] { "admin", "$2b$11$DOthS0l6sSz2w6Bjjnb5HuchKsve2P31MGtNnRCKSXotgElwdaQuy", "S" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "TB_ECO_USUARIO",
                keyColumn: "NM_USUARIO",
                keyValue: "admin");
        }
    }
}
