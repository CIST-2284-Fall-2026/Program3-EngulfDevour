using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace EngulfDevour.Data.Migrations;

public partial class SeedBlogPosts : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "BlogPosts",
            columns: new[] { "Id", "Title", "Body", "PublishedOn" },
            values: new object[]
            {
                1,
                "Welcome to Engulf & Devour",
                "Use the Balance Sheet to see what you own and owe. Then use the Reserve Study to plan for expenses that don’t come every month, like equipment replacements.",
                new DateTime(2026, 12, 5)
            });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(table: "BlogPosts", keyColumn: "Id", keyValue: 1);
    }
}