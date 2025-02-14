using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LLFS.LionsChat.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedAdminUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "CreatedById", "IsAdmin", "PasswordHash", "PasswordSalt", "UpdatedAt", "UpdatedById", "UserName" },
                values: new object[] { new Guid("7128d97d-d64e-4005-b63b-b4acc8b989af"), new DateTimeOffset(new DateTime(2025, 2, 14, 21, 40, 29, 964, DateTimeKind.Unspecified).AddTicks(9214), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), true, "49262DD0364F039F17635EDABBE1A88248A730743EA875CA897C19F062E2B4780DCD8CFA68118A6C6944F70856A49EE16AB316AB27C726F8A05B122870FF29C9", "FEE6B394605267C9DFC454ED261119809E8D3DB983C1729DCB6FCBDF885FB30C28F2E5269ED0C12D3C58A39C9E239D3D546D703F90C7667BE44940FB6C52E257", new DateTimeOffset(new DateTime(2025, 2, 14, 21, 40, 29, 964, DateTimeKind.Unspecified).AddTicks(9286), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "admin" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("7128d97d-d64e-4005-b63b-b4acc8b989af"));
        }
    }
}
