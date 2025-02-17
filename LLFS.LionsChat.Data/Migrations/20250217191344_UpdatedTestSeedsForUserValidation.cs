using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LLFS.LionsChat.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedTestSeedsForUserValidation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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
                    { new Guid("1dc88c37-a8fd-4634-ab45-5232bfd7f340"), new DateTimeOffset(new DateTime(2025, 2, 17, 22, 13, 43, 673, DateTimeKind.Unspecified).AddTicks(5496), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), false, "71D23A02540A0A75AADA47A299F9A9797838F8815C8E36EE8682B05B9CD61657952DA77405CD5E1F17A88E84FE48B2A2F4146AFF39A5434D42B0E80451E04ABA", "B5713ED0F5EA89E6F5C3F98BCDC40F2090241FF846751466CD8275C2F5ACF1B3E83D3046B3B177B50A7D2FAD4EDBD65ADE9F1BB6ABE2DC01599315A0F186B1FB", new DateTimeOffset(new DateTime(2025, 2, 17, 22, 13, 43, 673, DateTimeKind.Unspecified).AddTicks(5502), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "Jerry" },
                    { new Guid("9ace8a69-6418-427e-9e7f-92c81c4b10c0"), new DateTimeOffset(new DateTime(2025, 2, 17, 22, 13, 43, 673, DateTimeKind.Unspecified).AddTicks(1845), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), true, "A4081C9A20A33A651BE4AD330CDB1E7336CDC30E696696F7495F9656AED761A1FB419D138AEFB591A0588D6FED56509B21E7B2B2C0C1F72CBA592336D8F60A3C", "AC32458E2455C5DEC99A78243A70998B903F28F041BA5DB5737F635AC97F6EF33785DC5C9C7AAB42548C37A0C4636587F8D70022879B5230EBB62B0F312FB7BC", new DateTimeOffset(new DateTime(2025, 2, 17, 22, 13, 43, 673, DateTimeKind.Unspecified).AddTicks(1870), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "admin" },
                    { new Guid("b89e1851-7e0f-4089-b418-5be24f1880ec"), new DateTimeOffset(new DateTime(2025, 2, 17, 22, 13, 43, 673, DateTimeKind.Unspecified).AddTicks(2458), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), false, "CA7B641627980AD8D9F8593C2A61F656FD86F8F4A146995E7EFCEBF12BE86D3E0AF3AB5FA1B3D05C206231FBCAD032F67FE7F1B1D373FE987E5B72253DCF2DBF", "EE88631641FCAF01A25DAA1A4CB1A57F9628A09FED314D35E5950CBD63C0803D1DC6E2A8AD22467491090A59E5CC37CDDE0C84A602305C24A8DA0B213FF5D3E1", new DateTimeOffset(new DateTime(2025, 2, 17, 22, 13, 43, 673, DateTimeKind.Unspecified).AddTicks(2459), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "user" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("1dc88c37-a8fd-4634-ab45-5232bfd7f340"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("9ace8a69-6418-427e-9e7f-92c81c4b10c0"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("b89e1851-7e0f-4089-b418-5be24f1880ec"));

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
    }
}
