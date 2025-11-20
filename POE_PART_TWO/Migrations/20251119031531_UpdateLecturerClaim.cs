using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace POE_PART_TWO.Migrations
{
    /// <inheritdoc />
    public partial class UpdateLecturerClaim : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TrackClaims");

            migrationBuilder.RenameColumn(
                name: "Role",
                table: "LecturerClaims",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "LecturerClaims",
                newName: "ClaimId");

            migrationBuilder.AlterColumn<double>(
                name: "TotalAmount",
                table: "LecturerClaims",
                type: "float",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<double>(
                name: "HoursWorked",
                table: "LecturerClaims",
                type: "float",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<double>(
                name: "HourlyRate",
                table: "LecturerClaims",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<DateTime>(
                name: "SubmissionDate",
                table: "LecturerClaims",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HourlyRate",
                table: "LecturerClaims");

            migrationBuilder.DropColumn(
                name: "SubmissionDate",
                table: "LecturerClaims");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "LecturerClaims",
                newName: "Role");

            migrationBuilder.RenameColumn(
                name: "ClaimId",
                table: "LecturerClaims",
                newName: "Id");

            migrationBuilder.AlterColumn<decimal>(
                name: "TotalAmount",
                table: "LecturerClaims",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "float");

            migrationBuilder.AlterColumn<decimal>(
                name: "HoursWorked",
                table: "LecturerClaims",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "float");

            migrationBuilder.CreateTable(
                name: "TrackClaims",
                columns: table => new
                {
                    ClaimId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LecturerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SubmissionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalHours = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrackClaims", x => x.ClaimId);
                });
        }
    }
}
