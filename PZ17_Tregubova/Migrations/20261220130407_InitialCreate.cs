using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PZ17_Tregubova.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Members",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Members", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Rooms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rooms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tasks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsCompleted = table.Column<bool>(type: "bit", nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RoomId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tasks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tasks_Rooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Rooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Executions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaskId = table.Column<int>(type: "int", nullable: false),
                    MemberId = table.Column<int>(type: "int", nullable: false),
                    ExecutedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Executions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Executions_Members_MemberId",
                        column: x => x.MemberId,
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Executions_Tasks_TaskId",
                        column: x => x.TaskId,
                        principalTable: "Tasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Members",
                columns: new[] { "Id", "FullName", "Role" },
                values: new object[,]
                {
                    { 1, "Иван Иванов", "Отец" },
                    { 2, "Анна Иванова", "Мать" },
                    { 3, "Петр Иванов", "Сын" },
                    { 4, "Мария Иванова", "Дочь" },
                    { 5, "Елена Иванова", "Бабушка" }
                });

            migrationBuilder.InsertData(
                table: "Rooms",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Кухонное помещение", "Кухня" },
                    { 2, "Общая комната для отдыха", "Гостиная" },
                    { 3, "Спальная комната", "Спальня" },
                    { 4, "Ванная комната", "Ванная" },
                    { 5, "Входная зона дома", "Прихожая" }
                });

            migrationBuilder.InsertData(
                table: "Tasks",
                columns: new[] { "Id", "Description", "DueDate", "IsCompleted", "RoomId", "Title" },
                values: new object[,]
                {
                    { 1, "Вымыть всю посуду после ужина", new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 1, "Помыть посуду" },
                    { 2, "Убрать пыль и мусор с пола", new DateTime(2026, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 2, "Пропылесосить пол" },
                    { 3, "Привести кровать в порядок", new DateTime(2026, 12, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 3, "Заправить кровать" },
                    { 4, "Очистить раковину и смеситель", new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 4, "Помыть раковину" },
                    { 5, "Расставить обувь по местам", new DateTime(2026, 12, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 5, "Убрать обувь" }
                });

            migrationBuilder.InsertData(
                table: "Executions",
                columns: new[] { "Id", "Comment", "ExecutedAt", "MemberId", "TaskId" },
                values: new object[,]
                {
                    { 1, "Кровать заправлена", new DateTime(2026, 12, 19, 8, 0, 0, 0, DateTimeKind.Unspecified), 1, 3 },
                    { 2, "Обувь расставлена", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), 2, 5 },
                    { 3, "Посуду вымыл после ужина", new DateTime(2026, 12, 18, 19, 0, 0, 0, DateTimeKind.Unspecified), 3, 1 },
                    { 4, "Проведена уборка гостиной", new DateTime(2026, 12, 18, 17, 0, 0, 0, DateTimeKind.Unspecified), 4, 2 },
                    { 5, "Раковина очищена", new DateTime(2026, 12, 18, 10, 0, 0, 0, DateTimeKind.Unspecified), 5, 4 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Executions_MemberId",
                table: "Executions",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_Executions_TaskId",
                table: "Executions",
                column: "TaskId");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_RoomId",
                table: "Tasks",
                column: "RoomId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Executions");

            migrationBuilder.DropTable(
                name: "Members");

            migrationBuilder.DropTable(
                name: "Tasks");

            migrationBuilder.DropTable(
                name: "Rooms");
        }
    }
}
