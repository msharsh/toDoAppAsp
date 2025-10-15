using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace toDoAppAsp.Migrations
{
    /// <inheritdoc />
    public partial class ToDoTaskTableRename : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ToDoItems_Categories_CategoryId",
                table: "ToDoItems");

            migrationBuilder.DropForeignKey(
                name: "FK_ToDoItems_Users_UserId",
                table: "ToDoItems");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ToDoItems",
                table: "ToDoItems");

            migrationBuilder.RenameTable(
                name: "ToDoItems",
                newName: "ToDoTasks");

            migrationBuilder.RenameIndex(
                name: "IX_ToDoItems_UserId",
                table: "ToDoTasks",
                newName: "IX_ToDoTasks_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_ToDoItems_CategoryId",
                table: "ToDoTasks",
                newName: "IX_ToDoTasks_CategoryId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ToDoTasks",
                table: "ToDoTasks",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ToDoTasks_Categories_CategoryId",
                table: "ToDoTasks",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ToDoTasks_Users_UserId",
                table: "ToDoTasks",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ToDoTasks_Categories_CategoryId",
                table: "ToDoTasks");

            migrationBuilder.DropForeignKey(
                name: "FK_ToDoTasks_Users_UserId",
                table: "ToDoTasks");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ToDoTasks",
                table: "ToDoTasks");

            migrationBuilder.RenameTable(
                name: "ToDoTasks",
                newName: "ToDoItems");

            migrationBuilder.RenameIndex(
                name: "IX_ToDoTasks_UserId",
                table: "ToDoItems",
                newName: "IX_ToDoItems_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_ToDoTasks_CategoryId",
                table: "ToDoItems",
                newName: "IX_ToDoItems_CategoryId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ToDoItems",
                table: "ToDoItems",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ToDoItems_Categories_CategoryId",
                table: "ToDoItems",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ToDoItems_Users_UserId",
                table: "ToDoItems",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
