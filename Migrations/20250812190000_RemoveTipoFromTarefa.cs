using Microsoft.EntityFrameworkCore.Migrations;

namespace app_tarefas.Migrations
{
    public partial class RemoveTipoFromTarefa : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tarefas_Tipos_TipoId",
                table: "Tarefas");
            migrationBuilder.DropIndex(
                name: "IX_Tarefas_TipoId",
                table: "Tarefas");
            migrationBuilder.DropColumn(
                name: "TipoId",
                table: "Tarefas");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TipoId",
                table: "Tarefas",
                type: "int",
                nullable: false,
                defaultValue: 0);
            migrationBuilder.CreateIndex(
                name: "IX_Tarefas_TipoId",
                table: "Tarefas",
                column: "TipoId");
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
