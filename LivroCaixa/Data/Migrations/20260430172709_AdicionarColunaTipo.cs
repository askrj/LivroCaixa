using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LivroCaixa.Data.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarColunaTipo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Tipo",
                table: "Lancamentos",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Tipo",
                table: "Lancamentos");
        }
    }
}
