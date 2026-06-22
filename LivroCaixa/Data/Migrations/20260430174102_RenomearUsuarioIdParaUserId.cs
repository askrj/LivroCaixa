using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LivroCaixa.Data.Migrations
{
    /// <inheritdoc />
    public partial class RenomearUsuarioIdParaUserId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UsuarioId",
                table: "Categorias",
                newName: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "Categorias",
                newName: "UsuarioId");
        }
    }
}
