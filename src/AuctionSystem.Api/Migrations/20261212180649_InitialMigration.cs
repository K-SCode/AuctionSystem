using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuctionSystem.Api.Migrations;

/// <inheritdoc />
public partial class _20261212180649_InitialMigration : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "outbox_messages",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                type = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                payload = table.Column<string>(type: "jsonb", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                processed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                attempts = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_outbox_messages", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "auctions",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                seller_id = table.Column<Guid>(type: "uuid", nullable: false),
                title = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                start_price = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                min_increment = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                current_price = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                highest_bidder_id = table.Column<Guid>(type: "uuid", nullable: true),
                bid_count = table.Column<int>(type: "integer", nullable: false),
                status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                starts_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ends_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                closed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_auctions", x => x.id);
                table.CheckConstraint("ck_auctions_price", "current_price >= start_price");
            });

        migrationBuilder.CreateTable(
            name: "bids",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                bidder_id = table.Column<Guid>(type: "uuid", nullable: false),
                auction_id = table.Column<Guid>(type: "uuid", nullable: false),
                amount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                placed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                idempotency_key = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_bids", x => x.id);
                table.ForeignKey(
                    name: "fk_bids_auctions_auction_id",
                    column: x => x.auction_id,
                    principalTable: "auctions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "users",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                password_hash = table.Column<string>(type: "text", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                wallet_user_id = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_users", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "wallets",
            columns: table => new
            {
                user_id = table.Column<Guid>(type: "uuid", nullable: false),
                available = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                reserved = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_wallets", x => x.user_id);
                table.CheckConstraint("ck_wallets_non_negative", "available >= 0 AND reserved >= 0");
                table.ForeignKey(
                    name: "fk_wallets_users_user_id",
                    column: x => x.user_id,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "wallet_reservations",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                user_id = table.Column<Guid>(type: "uuid", nullable: false),
                auction_id = table.Column<Guid>(type: "uuid", nullable: false),
                status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                amount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_wallet_reservations", x => x.id);
                table.ForeignKey(
                    name: "fk_wallet_reservations_auctions_auction_id",
                    column: x => x.auction_id,
                    principalTable: "auctions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_wallet_reservations_wallets_user_id",
                    column: x => x.user_id,
                    principalTable: "wallets",
                    principalColumn: "user_id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "ix_auctions_highest_bidder_id",
            table: "auctions",
            column: "highest_bidder_id");

        migrationBuilder.CreateIndex(
            name: "ix_auctions_seller_id",
            table: "auctions",
            column: "seller_id");

        migrationBuilder.CreateIndex(
            name: "ix_bids_auction_id_amount",
            table: "bids",
            columns: new[] { "auction_id", "amount" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_bids_auction_id_placed_at",
            table: "bids",
            columns: new[] { "auction_id", "placed_at" },
            descending: new[] { false, true });

        migrationBuilder.CreateIndex(
            name: "ix_bids_bidder_id_idempotency_key",
            table: "bids",
            columns: new[] { "bidder_id", "idempotency_key" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_users_email",
            table: "users",
            column: "email",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_users_wallet_user_id",
            table: "users",
            column: "wallet_user_id");

        migrationBuilder.CreateIndex(
            name: "ix_wallet_reservations_auction_id",
            table: "wallet_reservations",
            column: "auction_id");

        migrationBuilder.CreateIndex(
            name: "ix_wallet_reservations_user_id_auction_id",
            table: "wallet_reservations",
            columns: new[] { "user_id", "auction_id" },
            unique: true,
            filter: "status = 'Active'");

        migrationBuilder.AddForeignKey(
            name: "fk_auctions_users_highest_bidder_id",
            table: "auctions",
            column: "highest_bidder_id",
            principalTable: "users",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "fk_auctions_users_seller_id",
            table: "auctions",
            column: "seller_id",
            principalTable: "users",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "fk_bids_users_bidder_id",
            table: "bids",
            column: "bidder_id",
            principalTable: "users",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "fk_users_wallets_wallet_user_id",
            table: "users",
            column: "wallet_user_id",
            principalTable: "wallets",
            principalColumn: "user_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_wallets_users_user_id",
            table: "wallets");

        migrationBuilder.DropTable(
            name: "bids");

        migrationBuilder.DropTable(
            name: "outbox_messages");

        migrationBuilder.DropTable(
            name: "wallet_reservations");

        migrationBuilder.DropTable(
            name: "auctions");

        migrationBuilder.DropTable(
            name: "users");

        migrationBuilder.DropTable(
            name: "wallets");
    }
}
