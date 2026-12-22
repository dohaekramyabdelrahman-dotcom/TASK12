using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ToDoListApp.Migrations;

/// <inheritdoc />
public partial class _20261221221559_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "TodoLists",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DeadLine = table.Column<DateTime>(type: "datetime2", nullable: false),
                Filename = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                FileType = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TodoLists", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
            });

        migrationBuilder.InsertData(
            table: "TodoLists",
            columns: new[] { "Id", "DeadLine", "Description", "FilePath", "FileType", "Filename", "Title" },
            values: new object[,]
            {
                { 1, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Entity Framework Core Exercises", "/Files/EF-Core-Exercises.pdf", ".pdf", "EF-Core-Exercises.pdf", "EF Core Exercises" },
                { 2, new DateTime(2026, 12, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Examination System Project", "/Files/Examination_System_Task.pdf", ".pdf", "Examination_System_Task.pdf", "Examination System Task" },
                { 3, new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hospital Management System Project", "/Files/hospital management system.pdf", ".pdf", "hospital management system.pdf", "Hospital Management System" }
            });

        migrationBuilder.InsertData(
            table: "Users",
            columns: new[] { "Id", "Name" },
            values: new object[,]
            {
                { 1, "Doha" },
                { 2, "Ahmed" },
                { 3, "Mariam" },
                { 4, "Omar" },
                { 5, "Sara" }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "TodoLists");

        migrationBuilder.DropTable(
            name: "Users");
    }
}
