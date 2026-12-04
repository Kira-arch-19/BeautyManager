using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BeautyManager.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAppointmentOverlapConstraint : Migration
    {
      protected override void Up(MigrationBuilder migrationBuilder)
{
    migrationBuilder.Sql("""
        ALTER TABLE "Appointments"
        ADD CONSTRAINT "EX_Appointments_NoOverlap"
        EXCLUDE USING gist
        (
            tstzrange("StartAt", "EndAt", '[)') WITH &&
        )
        WHERE ("Status" IN (0, 1));
        """);
}

protected override void Down(MigrationBuilder migrationBuilder)
{
    migrationBuilder.Sql("""
        ALTER TABLE "Appointments"
        DROP CONSTRAINT "EX_Appointments_NoOverlap";
        """);
}
    }
}
