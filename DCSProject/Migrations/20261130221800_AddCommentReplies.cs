using DCSProject.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DCSProject.Migrations;

[DbContext(typeof(DcsDb))]
[Migration("20261130221800_AddCommentReplies")]
public partial class AddCommentReplies : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "ParentCommentId",
            table: "Comments",
            type: "int",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Comments_ParentCommentId",
            table: "Comments",
            column: "ParentCommentId");

        migrationBuilder.AddForeignKey(
            name: "FK_Comments_Comments_ParentCommentId",
            table: "Comments",
            column: "ParentCommentId",
            principalTable: "Comments",
            principalColumn: "CommentId",
            onDelete: ReferentialAction.Restrict);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Comments_Comments_ParentCommentId",
            table: "Comments");

        migrationBuilder.DropIndex(
            name: "IX_Comments_ParentCommentId",
            table: "Comments");

        migrationBuilder.DropColumn(
            name: "ParentCommentId",
            table: "Comments");
    }
}
