using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace BlogSite.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261215193457_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Blogs",
            columns: table => new
            {
                BlogEntityId = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Reference = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Blogs", x => x.BlogEntityId);
            });

        migrationBuilder.CreateTable(
            name: "ProfileIconEntity",
            columns: table => new
            {
                ProfileIconEntityId = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                IconPath = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProfileIconEntity", x => x.ProfileIconEntityId);
            });

        migrationBuilder.CreateTable(
            name: "Profiles",
            columns: table => new
            {
                ProfileEntityId = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "text", nullable: false),
                Handle = table.Column<string>(type: "text", nullable: false),
                Description = table.Column<string>(type: "text", nullable: false),
                ProfileIconEntityId = table.Column<int>(type: "integer", nullable: false),
                BlogEntityId = table.Column<int>(type: "integer", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Profiles", x => x.ProfileEntityId);
                table.ForeignKey(
                    name: "FK_Profiles_Blogs_BlogEntityId",
                    column: x => x.BlogEntityId,
                    principalTable: "Blogs",
                    principalColumn: "BlogEntityId");
                table.ForeignKey(
                    name: "FK_Profiles_ProfileIconEntity_ProfileIconEntityId",
                    column: x => x.ProfileIconEntityId,
                    principalTable: "ProfileIconEntity",
                    principalColumn: "ProfileIconEntityId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ContactLinkEntity",
            columns: table => new
            {
                ContactLinkEntityId = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Label = table.Column<string>(type: "text", nullable: false),
                ContactPath = table.Column<string>(type: "text", nullable: false),
                IconPath = table.Column<string>(type: "text", nullable: false),
                ProfileEntityId = table.Column<int>(type: "integer", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ContactLinkEntity", x => x.ContactLinkEntityId);
                table.ForeignKey(
                    name: "FK_ContactLinkEntity_Profiles_ProfileEntityId",
                    column: x => x.ProfileEntityId,
                    principalTable: "Profiles",
                    principalColumn: "ProfileEntityId");
            });

        migrationBuilder.CreateTable(
            name: "PronounEntity",
            columns: table => new
            {
                PronounEntityId = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Identifier = table.Column<string>(type: "text", nullable: false),
                ProfileEntityId = table.Column<int>(type: "integer", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PronounEntity", x => x.PronounEntityId);
                table.ForeignKey(
                    name: "FK_PronounEntity_Profiles_ProfileEntityId",
                    column: x => x.ProfileEntityId,
                    principalTable: "Profiles",
                    principalColumn: "ProfileEntityId");
            });

        migrationBuilder.CreateTable(
            name: "SocialsLinkEntitiy",
            columns: table => new
            {
                SocialsLinkEntitiyId = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                DisplayName = table.Column<string>(type: "text", nullable: false),
                SocialPath = table.Column<string>(type: "text", nullable: false),
                IconPath = table.Column<string>(type: "text", nullable: false),
                ProfileEntityId = table.Column<int>(type: "integer", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SocialsLinkEntitiy", x => x.SocialsLinkEntitiyId);
                table.ForeignKey(
                    name: "FK_SocialsLinkEntitiy_Profiles_ProfileEntityId",
                    column: x => x.ProfileEntityId,
                    principalTable: "Profiles",
                    principalColumn: "ProfileEntityId");
            });

        migrationBuilder.CreateIndex(
            name: "IX_ContactLinkEntity_ProfileEntityId",
            table: "ContactLinkEntity",
            column: "ProfileEntityId");

        migrationBuilder.CreateIndex(
            name: "IX_Profiles_BlogEntityId",
            table: "Profiles",
            column: "BlogEntityId");

        migrationBuilder.CreateIndex(
            name: "IX_Profiles_ProfileIconEntityId",
            table: "Profiles",
            column: "ProfileIconEntityId");

        migrationBuilder.CreateIndex(
            name: "IX_PronounEntity_ProfileEntityId",
            table: "PronounEntity",
            column: "ProfileEntityId");

        migrationBuilder.CreateIndex(
            name: "IX_SocialsLinkEntitiy_ProfileEntityId",
            table: "SocialsLinkEntitiy",
            column: "ProfileEntityId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ContactLinkEntity");

        migrationBuilder.DropTable(
            name: "PronounEntity");

        migrationBuilder.DropTable(
            name: "SocialsLinkEntitiy");

        migrationBuilder.DropTable(
            name: "Profiles");

        migrationBuilder.DropTable(
            name: "Blogs");

        migrationBuilder.DropTable(
            name: "ProfileIconEntity");
    }
}
