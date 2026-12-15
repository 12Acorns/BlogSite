using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlogSite.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261215220332_RemovedUnnesesaryEntitiesAndUsedComplexTypesWithOtherChangesMadeToo : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Profiles_Blogs_BlogEntityId",
            table: "Profiles");

        migrationBuilder.DropForeignKey(
            name: "FK_Profiles_ProfileIconEntity_ProfileIconEntityId",
            table: "Profiles");

        migrationBuilder.DropTable(
            name: "ContactLinkEntity");

        migrationBuilder.DropTable(
            name: "ProfileIconEntity");

        migrationBuilder.DropTable(
            name: "PronounEntity");

        migrationBuilder.DropTable(
            name: "SocialsLinkEntitiy");

        migrationBuilder.DropIndex(
            name: "IX_Profiles_BlogEntityId",
            table: "Profiles");

        migrationBuilder.DropIndex(
            name: "IX_Profiles_ProfileIconEntityId",
            table: "Profiles");

        migrationBuilder.DropColumn(
            name: "BlogEntityId",
            table: "Profiles");

        migrationBuilder.DropColumn(
            name: "ProfileIconEntityId",
            table: "Profiles");

        migrationBuilder.AlterColumn<string>(
            name: "Name",
            table: "Profiles",
            type: "character varying(36)",
            maxLength: 36,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "text");

        migrationBuilder.AlterColumn<string>(
            name: "Handle",
            table: "Profiles",
            type: "character varying(12)",
            maxLength: 12,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "text");

        migrationBuilder.AlterColumn<string>(
            name: "Description",
            table: "Profiles",
            type: "character varying(1500)",
            maxLength: 1500,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "text");

        migrationBuilder.AddColumn<string>(
            name: "ProfileIcon",
            table: "Profiles",
            type: "jsonb",
            nullable: false,
            defaultValue: "{}");

        migrationBuilder.AddColumn<List<string>>(
            name: "Pronouns",
            table: "Profiles",
            type: "text[]",
            nullable: false);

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

        migrationBuilder.CreateTable(
            name: "ExternalLinkEntity",
            columns: table => new
            {
                ExternalLinkEntityId = table.Column<Guid>(type: "uuid", nullable: false),
                DisplayName = table.Column<string>(type: "text", nullable: false),
                SocialPath = table.Column<string>(type: "text", nullable: false),
                IconPath = table.Column<string>(type: "text", nullable: false),
                ProfileEntityId = table.Column<Guid>(type: "uuid", nullable: true)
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
            name: "IX_BlogEntityProfileEntity_BlogsBlogEntityId",
            table: "BlogEntityProfileEntity",
            column: "BlogsBlogEntityId");

        migrationBuilder.CreateIndex(
            name: "IX_ExternalLinkEntity_ProfileEntityId",
            table: "ExternalLinkEntity",
            column: "ProfileEntityId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "BlogEntityProfileEntity");

        migrationBuilder.DropTable(
            name: "ExternalLinkEntity");

        migrationBuilder.DropColumn(
            name: "ProfileIcon",
            table: "Profiles");

        migrationBuilder.DropColumn(
            name: "Pronouns",
            table: "Profiles");

        migrationBuilder.AlterColumn<string>(
            name: "Name",
            table: "Profiles",
            type: "text",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(36)",
            oldMaxLength: 36);

        migrationBuilder.AlterColumn<string>(
            name: "Handle",
            table: "Profiles",
            type: "text",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(12)",
            oldMaxLength: 12);

        migrationBuilder.AlterColumn<string>(
            name: "Description",
            table: "Profiles",
            type: "text",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(1500)",
            oldMaxLength: 1500);

        migrationBuilder.AddColumn<Guid>(
            name: "BlogEntityId",
            table: "Profiles",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "ProfileIconEntityId",
            table: "Profiles",
            type: "uuid",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.CreateTable(
            name: "ContactLinkEntity",
            columns: table => new
            {
                ContactLinkEntityId = table.Column<Guid>(type: "uuid", nullable: false),
                ContactPath = table.Column<string>(type: "text", nullable: false),
                IconPath = table.Column<string>(type: "text", nullable: false),
                Label = table.Column<string>(type: "text", nullable: false),
                ProfileEntityId = table.Column<Guid>(type: "uuid", nullable: true)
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
            name: "ProfileIconEntity",
            columns: table => new
            {
                ProfileIconEntityId = table.Column<Guid>(type: "uuid", nullable: false),
                IconPath = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProfileIconEntity", x => x.ProfileIconEntityId);
            });

        migrationBuilder.CreateTable(
            name: "PronounEntity",
            columns: table => new
            {
                PronounEntityId = table.Column<Guid>(type: "uuid", nullable: false),
                Identifier = table.Column<string>(type: "text", nullable: false),
                ProfileEntityId = table.Column<Guid>(type: "uuid", nullable: true)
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
                SocialsLinkEntitiyId = table.Column<Guid>(type: "uuid", nullable: false),
                DisplayName = table.Column<string>(type: "text", nullable: false),
                IconPath = table.Column<string>(type: "text", nullable: false),
                ProfileEntityId = table.Column<Guid>(type: "uuid", nullable: true),
                SocialPath = table.Column<string>(type: "text", nullable: false)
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
            name: "IX_Profiles_BlogEntityId",
            table: "Profiles",
            column: "BlogEntityId");

        migrationBuilder.CreateIndex(
            name: "IX_Profiles_ProfileIconEntityId",
            table: "Profiles",
            column: "ProfileIconEntityId");

        migrationBuilder.CreateIndex(
            name: "IX_ContactLinkEntity_ProfileEntityId",
            table: "ContactLinkEntity",
            column: "ProfileEntityId");

        migrationBuilder.CreateIndex(
            name: "IX_PronounEntity_ProfileEntityId",
            table: "PronounEntity",
            column: "ProfileEntityId");

        migrationBuilder.CreateIndex(
            name: "IX_SocialsLinkEntitiy_ProfileEntityId",
            table: "SocialsLinkEntitiy",
            column: "ProfileEntityId");

        migrationBuilder.AddForeignKey(
            name: "FK_Profiles_Blogs_BlogEntityId",
            table: "Profiles",
            column: "BlogEntityId",
            principalTable: "Blogs",
            principalColumn: "BlogEntityId");

        migrationBuilder.AddForeignKey(
            name: "FK_Profiles_ProfileIconEntity_ProfileIconEntityId",
            table: "Profiles",
            column: "ProfileIconEntityId",
            principalTable: "ProfileIconEntity",
            principalColumn: "ProfileIconEntityId",
            onDelete: ReferentialAction.Cascade);
    }
}
