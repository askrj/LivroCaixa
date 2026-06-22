using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LivroCaixa.Data.Migrations
{
    /// <inheritdoc />
    public partial class ImplementacaoMultiplasNotas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LancamentoId",
                table: "NotasFiscais",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_NotasFiscais_LancamentoId",
                table: "NotasFiscais",
                column: "LancamentoId");

            migrationBuilder.AddForeignKey(
                name: "FK_NotasFiscais_Lancamentos_LancamentoId",
                table: "NotasFiscais",
                column: "LancamentoId",
                principalTable: "Lancamentos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NotasFiscais_Lancamentos_LancamentoId",
                table: "NotasFiscais");

            migrationBuilder.DropIndex(
                name: "IX_NotasFiscais_LancamentoId",
                table: "NotasFiscais");

            migrationBuilder.DropColumn(
                name: "LancamentoId",
                table: "NotasFiscais");
        }
    }
}
