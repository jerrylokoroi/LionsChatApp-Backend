using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LLFS.LionsChat.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedNormalUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("7128d97d-d64e-4005-b63b-b4acc8b989af"));

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "CreatedById", "IsAdmin", "PasswordHash", "PasswordSalt", "UpdatedAt", "UpdatedById", "UserName" },
                values: new object[,]
                {
                    { new Guid("70cbeaf6-3e39-43fe-8048-9ce781bd2388"), new DateTimeOffset(new DateTime(2025, 2, 17, 9, 33, 12, 336, DateTimeKind.Unspecified).AddTicks(7508), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), false, "3AB98823C354CDC841CCCA8C44DF1C347680A94DC2EC472A8CDCC50D6D85E86B312A6159971B5CC45EDB117CEFF71C8C88E088C85F8F33B3F63E50351D624D67", "F0388562F5EC800707AD508BEB5D2BBBFCF1E5BBF4875F2C4E7B6BCFB38D1B8A1F27404CDD874CC3C5E6A1737C493E5BB501FC8EFCAC08A0E49C4C17C6DEC087", new DateTimeOffset(new DateTime(2025, 2, 17, 9, 33, 12, 336, DateTimeKind.Unspecified).AddTicks(7510), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "user" },
                    { new Guid("a0b72c94-b8e8-4d75-aebf-2168ddb275a1"), new DateTimeOffset(new DateTime(2025, 2, 17, 9, 33, 12, 336, DateTimeKind.Unspecified).AddTicks(6868), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), true, "4153B6D40385AC3CFAC4F951DBD1DAB0EF66B1AD92290A4E343A008B058C2836754C7B794EDEE55A8AFF76222701636817347C6EDAB786E1A46459672830D699", "5492CF77FEC4F4AD5AA1E23C6E28FBE8EE9536090E92A91CAF08B424D621BDAD43867A6BAECE588E3B6E714943EC5EA933050101D2F36CF1CD2254CDCC3EFA0C", new DateTimeOffset(new DateTime(2025, 2, 17, 9, 33, 12, 336, DateTimeKind.Unspecified).AddTicks(6892), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "admin" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("70cbeaf6-3e39-43fe-8048-9ce781bd2388"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("a0b72c94-b8e8-4d75-aebf-2168ddb275a1"));

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "CreatedById", "IsAdmin", "PasswordHash", "PasswordSalt", "UpdatedAt", "UpdatedById", "UserName" },
                values: new object[] { new Guid("7128d97d-d64e-4005-b63b-b4acc8b989af"), new DateTimeOffset(new DateTime(2025, 2, 14, 21, 40, 29, 964, DateTimeKind.Unspecified).AddTicks(9214), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), true, "49262DD0364F039F17635EDABBE1A88248A730743EA875CA897C19F062E2B4780DCD8CFA68118A6C6944F70856A49EE16AB316AB27C726F8A05B122870FF29C9", "FEE6B394605267C9DFC454ED261119809E8D3DB983C1729DCB6FCBDF885FB30C28F2E5269ED0C12D3C58A39C9E239D3D546D703F90C7667BE44940FB6C52E257", new DateTimeOffset(new DateTime(2025, 2, 14, 21, 40, 29, 964, DateTimeKind.Unspecified).AddTicks(9286), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "admin" });
        }
    }
}
