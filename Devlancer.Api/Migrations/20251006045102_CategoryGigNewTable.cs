using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Devlancer.Api.Migrations
{
    /// <inheritdoc />
    public partial class CategoryGigNewTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "Gigs",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CategoryGigs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoryGigs", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Gigs_CategoryId",
                table: "Gigs",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Gigs_CategoryGigs_CategoryId",
                table: "Gigs",
                column: "CategoryId",
                principalTable: "CategoryGigs",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Gigs_CategoryGigs_CategoryId",
                table: "Gigs");

            migrationBuilder.DropTable(
                name: "CategoryGigs");

            migrationBuilder.DropIndex(
                name: "IX_Gigs_CategoryId",
                table: "Gigs");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "Gigs");
        }
    }
}
