using Microsoft.EntityFrameworkCore.Migrations;

namespace app_tarefas.Migrations
{
    public partial class AddUserIdToTarefa : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Tarefas",
                type: "varchar(256)",
                nullable: false,
                defaultValue: ""
            );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Tarefas"
            );
        }
    }
}
