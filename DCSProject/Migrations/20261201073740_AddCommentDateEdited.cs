using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DCSProject.Migrations;

/// <inheritdoc />
public partial class _20261201073740_AddCommentDateEdited : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTime>(
            name: "DateEdited",
            table: "Comments",
            type: "datetime2",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "DateEdited",
            table: "Comments");
    }
}
