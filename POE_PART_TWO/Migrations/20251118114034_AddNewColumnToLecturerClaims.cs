using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace POE_PART_TWO.Migrations
{
    /// <inheritdoc />
    public partial class AddNewColumnToLecturerClaims : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "ClaimFile",
                table: "LecturerClaims",
                type: "varbinary(max)",
                nullable: false,
                defaultValue: new byte[0]);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ClaimFile",
                table: "LecturerClaims");
        }
    }
}
