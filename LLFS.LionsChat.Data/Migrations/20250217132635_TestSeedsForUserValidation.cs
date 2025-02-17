using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LLFS.LionsChat.Data.Migrations
{
    /// <inheritdoc />
    public partial class TestSeedsForUserValidation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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
                values: new object[,]
                {
                    { new Guid("58fac595-92fd-4cd0-9260-ec3486fd4c9b"), new DateTimeOffset(new DateTime(2025, 2, 17, 16, 26, 34, 752, DateTimeKind.Unspecified).AddTicks(8786), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), false, "6DFF26A138FC66DEABCB88A1E19C037D411B2AA652111A573629627D610DAD6295D5258940A7DC578ED5B9E48DB752EA61D8751A7943697A03DD13FA8D49DD38", "4802B3D61E5A5501CFA51779135D13706278D6BBB7E467A69116C9A6853F21ADD683D070DD1EDCE160A58D8120FA9590B82B6AA92212B02A6234F719A83210EA", new DateTimeOffset(new DateTime(2025, 2, 17, 16, 26, 34, 752, DateTimeKind.Unspecified).AddTicks(8787), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "Jerry" },
                    { new Guid("c0c6dcfa-66b5-44b1-88b1-a3582fde984e"), new DateTimeOffset(new DateTime(2025, 2, 17, 16, 26, 34, 752, DateTimeKind.Unspecified).AddTicks(7033), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), true, "C7F68DD501222756DEE02444A65B78684EABAA52652D45D8653AF73E8DE0F27C3EFA102E289B50A70E71272434FD1B7F94F4A46110DA67BFC5D7F93A0A8E6A84", "FD2FE994114EA3E21EED75287BB8E859BC4088F11988B457D310C87EA2FAE2423E00A7EE0FF7A0AC750067EEE998EAD9A2CA054AA089B50DCFE4AB96C4185038", new DateTimeOffset(new DateTime(2025, 2, 17, 16, 26, 34, 752, DateTimeKind.Unspecified).AddTicks(7058), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "admin" },
                    { new Guid("d6877591-b597-4e20-8d2f-a507906bf178"), new DateTimeOffset(new DateTime(2025, 2, 17, 16, 26, 34, 752, DateTimeKind.Unspecified).AddTicks(8226), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), false, "6DFF26A138FC66DEABCB88A1E19C037D411B2AA652111A573629627D610DAD6295D5258940A7DC578ED5B9E48DB752EA61D8751A7943697A03DD13FA8D49DD38", "4802B3D61E5A5501CFA51779135D13706278D6BBB7E467A69116C9A6853F21ADD683D070DD1EDCE160A58D8120FA9590B82B6AA92212B02A6234F719A83210EA", new DateTimeOffset(new DateTime(2025, 2, 17, 16, 26, 34, 752, DateTimeKind.Unspecified).AddTicks(8227), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "j" },
                    { new Guid("f5bf3763-5f36-47d0-b77d-4c70cd02ed74"), new DateTimeOffset(new DateTime(2025, 2, 17, 16, 26, 34, 752, DateTimeKind.Unspecified).AddTicks(7663), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), false, "6DFF26A138FC66DEABCB88A1E19C037D411B2AA652111A573629627D610DAD6295D5258940A7DC578ED5B9E48DB752EA61D8751A7943697A03DD13FA8D49DD38", "4802B3D61E5A5501CFA51779135D13706278D6BBB7E467A69116C9A6853F21ADD683D070DD1EDCE160A58D8120FA9590B82B6AA92212B02A6234F719A83210EA", new DateTimeOffset(new DateTime(2025, 2, 17, 16, 26, 34, 752, DateTimeKind.Unspecified).AddTicks(7664), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "user" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("58fac595-92fd-4cd0-9260-ec3486fd4c9b"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("c0c6dcfa-66b5-44b1-88b1-a3582fde984e"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("d6877591-b597-4e20-8d2f-a507906bf178"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("f5bf3763-5f36-47d0-b77d-4c70cd02ed74"));

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "CreatedById", "IsAdmin", "PasswordHash", "PasswordSalt", "UpdatedAt", "UpdatedById", "UserName" },
                values: new object[,]
                {
                    { new Guid("70cbeaf6-3e39-43fe-8048-9ce781bd2388"), new DateTimeOffset(new DateTime(2025, 2, 17, 9, 33, 12, 336, DateTimeKind.Unspecified).AddTicks(7508), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), false, "3AB98823C354CDC841CCCA8C44DF1C347680A94DC2EC472A8CDCC50D6D85E86B312A6159971B5CC45EDB117CEFF71C8C88E088C85F8F33B3F63E50351D624D67", "F0388562F5EC800707AD508BEB5D2BBBFCF1E5BBF4875F2C4E7B6BCFB38D1B8A1F27404CDD874CC3C5E6A1737C493E5BB501FC8EFCAC08A0E49C4C17C6DEC087", new DateTimeOffset(new DateTime(2025, 2, 17, 9, 33, 12, 336, DateTimeKind.Unspecified).AddTicks(7510), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "user" },
                    { new Guid("a0b72c94-b8e8-4d75-aebf-2168ddb275a1"), new DateTimeOffset(new DateTime(2025, 2, 17, 9, 33, 12, 336, DateTimeKind.Unspecified).AddTicks(6868), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), true, "4153B6D40385AC3CFAC4F951DBD1DAB0EF66B1AD92290A4E343A008B058C2836754C7B794EDEE55A8AFF76222701636817347C6EDAB786E1A46459672830D699", "5492CF77FEC4F4AD5AA1E23C6E28FBE8EE9536090E92A91CAF08B424D621BDAD43867A6BAECE588E3B6E714943EC5EA933050101D2F36CF1CD2254CDCC3EFA0C", new DateTimeOffset(new DateTime(2025, 2, 17, 9, 33, 12, 336, DateTimeKind.Unspecified).AddTicks(6892), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "admin" }
                });
        }
    }
}
