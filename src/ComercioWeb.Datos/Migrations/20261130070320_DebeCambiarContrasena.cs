using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComercioWeb.Datos.Migrations
{
    /// <inheritdoc />
    public partial class DebeCambiarContrasena : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "DebeCambiarContraseña",
                table: "AspNetUsers",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DebeCambiarContraseña",
                table: "AspNetUsers");
        }
    }
}
