using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlogSite.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261215220547_ExternalLinksNowComplexType : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ExternalLinkEntity");

        migrationBuilder.AddColumn<string>(
            name: "ExternalLinks",
            table: "Profiles",
            type: "jsonb",
            nullable: false,
            defaultValue: "[]");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "ExternalLinks",
            table: "Profiles");

        migrationBuilder.CreateTable(
            name: "ExternalLinkEntity",
            columns: table => new
            {
                ExternalLinkEntityId = table.Column<Guid>(type: "uuid", nullable: false),
                DisplayName = table.Column<string>(type: "text", nullable: false),
                IconPath = table.Column<string>(type: "text", nullable: false),
                ProfileEntityId = table.Column<Guid>(type: "uuid", nullable: true),
                SocialPath = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ExternalLinkEntity", x => x.ExternalLinkEntityId);
                table.ForeignKey(
                    name: "FK_ExternalLinkEntity_Profiles_ProfileEntityId",
                    column: x => x.ProfileEntityId,
                    principalTable: "Profiles",
                    principalColumn: "ProfileEntityId");
            });

        migrationBuilder.CreateIndex(
            name: "IX_ExternalLinkEntity_ProfileEntityId",
            table: "ExternalLinkEntity",
            column: "ProfileEntityId");
    }
}
