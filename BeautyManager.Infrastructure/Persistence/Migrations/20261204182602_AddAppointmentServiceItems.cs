using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BeautyManager.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAppointmentServiceItems : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AppointmentServiceItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AppointmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    ServiceId = table.Column<Guid>(type: "uuid", nullable: false),
                    ServiceName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    ServiceColor = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false),
                    DurationMinutes = table.Column<int>(type: "integer", nullable: false),
                    Price = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppointmentServiceItems", x => x.Id);
                    table.CheckConstraint("CK_AppointmentServiceItems_Duration", "\"DurationMinutes\" BETWEEN 1 AND 1440");
                    table.CheckConstraint("CK_AppointmentServiceItems_Price", "\"Price\" >= 0");
                    table.CheckConstraint("CK_AppointmentServiceItems_SortOrder", "\"SortOrder\" >= 0");
                    table.ForeignKey(
                        name: "FK_AppointmentServiceItems_Appointments_AppointmentId",
                        column: x => x.AppointmentId,
                        principalTable: "Appointments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AppointmentServiceItems_Services_ServiceId",
                        column: x => x.ServiceId,
                        principalTable: "Services",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppointmentServiceItems_AppointmentId_SortOrder",
                table: "AppointmentServiceItems",
                columns: new[] { "AppointmentId", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_AppointmentServiceItems_ServiceId",
                table: "AppointmentServiceItems",
                column: "ServiceId");
                migrationBuilder.Sql("""
    INSERT INTO "AppointmentServiceItems"
    (
        "Id",
        "AppointmentId",
        "ServiceId",
        "ServiceName",
        "ServiceColor",
        "DurationMinutes",
        "Price",
        "SortOrder",
        "CreatedAt",
        "UpdatedAt"
    )
    SELECT
        gen_random_uuid(),
        a."Id",
        a."ServiceId",
        s."Name",
        s."Color",
        CAST(
            EXTRACT(EPOCH FROM
                (a."EndAt" - a."StartAt")
            ) / 60 AS integer
        ),
        a."Price",
        0,
        a."CreatedAt",
        a."UpdatedAt"
    FROM "Appointments" a
    INNER JOIN "Services" s
        ON a."ServiceId" = s."Id";
    """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppointmentServiceItems");
        }
    }
}
