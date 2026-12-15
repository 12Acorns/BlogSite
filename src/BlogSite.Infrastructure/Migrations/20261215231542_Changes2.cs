using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlogSite.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261215231542_Changes2 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "BlogEntityProfileEntity");

        migrationBuilder.DropTable(
            name: "Blogs");

        migrationBuilder.CreateTable(
            name: "Posts",
            columns: table => new
            {
                PostEntityId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Posts", x => x.PostEntityId);
            });

        migrationBuilder.CreateTable(
            name: "PostEntityProfileEntity",
            columns: table => new
            {
                AuthorsProfileEntityId = table.Column<Guid>(type: "uuid", nullable: false),
                BlogsPostEntityId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PostEntityProfileEntity", x => new { x.AuthorsProfileEntityId, x.BlogsPostEntityId });
                table.ForeignKey(
                    name: "FK_PostEntityProfileEntity_Posts_BlogsPostEntityId",
                    column: x => x.BlogsPostEntityId,
                    principalTable: "Posts",
                    principalColumn: "PostEntityId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_PostEntityProfileEntity_Profiles_AuthorsProfileEntityId",
                    column: x => x.AuthorsProfileEntityId,
                    principalTable: "Profiles",
                    principalColumn: "ProfileEntityId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_PostEntityProfileEntity_BlogsPostEntityId",
            table: "PostEntityProfileEntity",
            column: "BlogsPostEntityId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "PostEntityProfileEntity");

        migrationBuilder.DropTable(
            name: "Posts");

        migrationBuilder.CreateTable(
            name: "Blogs",
            columns: table => new
            {
                BlogEntityId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Blogs", x => x.BlogEntityId);
            });

        migrationBuilder.CreateTable(
            name: "BlogEntityProfileEntity",
            columns: table => new
            {
                AuthorsProfileEntityId = table.Column<Guid>(type: "uuid", nullable: false),
                BlogsBlogEntityId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BlogEntityProfileEntity", x => new { x.AuthorsProfileEntityId, x.BlogsBlogEntityId });
                table.ForeignKey(
                    name: "FK_BlogEntityProfileEntity_Blogs_BlogsBlogEntityId",
                    column: x => x.BlogsBlogEntityId,
                    principalTable: "Blogs",
                    principalColumn: "BlogEntityId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_BlogEntityProfileEntity_Profiles_AuthorsProfileEntityId",
                    column: x => x.AuthorsProfileEntityId,
                    principalTable: "Profiles",
                    principalColumn: "ProfileEntityId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_BlogEntityProfileEntity_BlogsBlogEntityId",
            table: "BlogEntityProfileEntity",
            column: "BlogsBlogEntityId");
    }
}
