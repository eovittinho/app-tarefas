using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace apptarefas.Migrations
{
    /// <inheritdoc />
    public partial class RemoveTipoIdFromTarefas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tarefas_Tipos_TipoId",
                table: "Tarefas");

            migrationBuilder.AlterColumn<int>(
                name: "TipoId",
                table: "Tarefas",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Tarefas_Tipos_TipoId",
                table: "Tarefas",
                column: "TipoId",
                principalTable: "Tipos",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tarefas_Tipos_TipoId",
                table: "Tarefas");

            migrationBuilder.AlterColumn<int>(
                name: "TipoId",
                table: "Tarefas",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Tarefas_Tipos_TipoId",
                table: "Tarefas",
                column: "TipoId",
                principalTable: "Tipos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
