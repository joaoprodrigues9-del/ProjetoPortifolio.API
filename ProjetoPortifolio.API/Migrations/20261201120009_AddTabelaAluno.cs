using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjetoPortifolio.API.Migrations
{
    /// <inheritdoc />
    public partial class AddTabelaAluno : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Senha",
                table: "Turma",
                newName: "Disciplina");

            migrationBuilder.AddColumn<string>(
                name: "Nome",
                table: "Usuario",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Nome",
                table: "Usuario");

            migrationBuilder.RenameColumn(
                name: "Disciplina",
                table: "Turma",
                newName: "Senha");
        }
    }
}
