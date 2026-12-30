using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Helpdesk.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddReviewAndFailureTracking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_tickets_State_CreatedAt",
                table: "tickets");

            migrationBuilder.AddColumn<string>(
                name: "AiError",
                table: "tickets",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ClosedAt",
                table: "tickets",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ClosedByUserId",
                table: "tickets",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "NoKbMatch",
                table: "tickets",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ReceivedAt",
                table: "tickets",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<string>(
                name: "SendStatus",
                table: "tickets",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "NotSent");

            migrationBuilder.AddColumn<Guid>(
                name: "SentByUserId",
                table: "tickets",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Version",
                table: "tickets",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "OriginalAiBody",
                table: "drafts",
                type: "text",
                nullable: true);

            // Backfill existing rows with the closest values we have.
            migrationBuilder.Sql("""
                UPDATE tickets SET "ReceivedAt" = "CreatedAt";
                UPDATE tickets SET "SendStatus" = 'Sent' WHERE "State" = 'Sent';
                UPDATE drafts SET "OriginalAiBody" = "Body"
                WHERE "IsAiGenerated" AND "UpdatedAt" = "CreatedAt";
                """);

            migrationBuilder.CreateIndex(
                name: "IX_tickets_State_ReceivedAt",
                table: "tickets",
                columns: new[] { "State", "ReceivedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_tickets_State_ReceivedAt",
                table: "tickets");

            migrationBuilder.DropColumn(
                name: "AiError",
                table: "tickets");

            migrationBuilder.DropColumn(
                name: "ClosedAt",
                table: "tickets");

            migrationBuilder.DropColumn(
                name: "ClosedByUserId",
                table: "tickets");

            migrationBuilder.DropColumn(
                name: "NoKbMatch",
                table: "tickets");

            migrationBuilder.DropColumn(
                name: "ReceivedAt",
                table: "tickets");

            migrationBuilder.DropColumn(
                name: "SendStatus",
                table: "tickets");

            migrationBuilder.DropColumn(
                name: "SentByUserId",
                table: "tickets");

            migrationBuilder.DropColumn(
                name: "Version",
                table: "tickets");

            migrationBuilder.DropColumn(
                name: "OriginalAiBody",
                table: "drafts");

            migrationBuilder.CreateIndex(
                name: "IX_tickets_State_CreatedAt",
                table: "tickets",
                columns: new[] { "State", "CreatedAt" });
        }
    }
}
