using DCSProject.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DCSProject.Migrations;

[DbContext(typeof(DcsDb))]
[Migration("20261130221000_AddCommentModeration")]
public partial class AddCommentModeration : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "IsHidden",
            table: "Comments",
            type: "bit",
            nullable: false,
            defaultValue: false);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "IsHidden",
            table: "Comments");
    }
}
