using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LLFS.LionsChat.Data.Migrations
{
    /// <inheritdoc />
    public partial class NewTestSeedsForUserValidation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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
                    { new Guid("0014b969-1855-469b-9112-297f22f91c98"), new DateTimeOffset(new DateTime(2025, 2, 17, 22, 32, 31, 590, DateTimeKind.Unspecified).AddTicks(2043), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), false, "954AB5A7C1CAC365359FBA49FCC1665926BDD5DF0852CE3851BBA4FB16197C69BD7B81F61E77D22DA7DD1E08042261B4F4121B88D4A9279DCCAAB3AAAAB6B47D", "4686F97FF8B5E2C36DD41EA08FF1EFDF517E6D0B717C55FA2DC21F5C995563B7C95C8F5886094676D039658899BB05059443CE9D3C91785DC853E59FA1DD339E", new DateTimeOffset(new DateTime(2025, 2, 17, 22, 32, 31, 590, DateTimeKind.Unspecified).AddTicks(2044), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "user" },
                    { new Guid("01ca30c0-52a4-4703-8672-c1af274856fd"), new DateTimeOffset(new DateTime(2025, 2, 17, 22, 32, 31, 590, DateTimeKind.Unspecified).AddTicks(5922), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), false, "B68E5EEF9C82B41F9BB1CE6A1B27285CF84E9381CC7CE6620144909305D91BB19A09FF8A0166E7B574BDFD3D221FBCB497F493DA37AFF9E8A425BD1563D30B4D", "59A71A8CA47AE3789AACA4D5194C2D8B88897B8889165DB7C66E993A2F25519E26E3A2EC524650F59F1DA471BD50AA0C1806A12E3E3097AAB0E78229F497ABC9", new DateTimeOffset(new DateTime(2025, 2, 17, 22, 32, 31, 590, DateTimeKind.Unspecified).AddTicks(5932), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "Jerry" },
                    { new Guid("2c52c47d-cc29-483a-bf1f-d5477e7d2145"), new DateTimeOffset(new DateTime(2025, 2, 17, 22, 32, 31, 590, DateTimeKind.Unspecified).AddTicks(1431), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), true, "FAF45FBB8360BF3333A3AAC47FC6F8EE2A415052EF76244F75AFB41F4DE5947EB942EB28435A7D346E81260DF0B29460FAFE82C2F1808FCF4C77B83D222A86D5", "697A082BA33AB0DCAA67707C25C8FE2E5CEE80887AD997A75E3EF9A59D6DF7F26DEDCCBAFAB71E694200B29F188C47243E80630F306CED799B55FB8B099D743F", new DateTimeOffset(new DateTime(2025, 2, 17, 22, 32, 31, 590, DateTimeKind.Unspecified).AddTicks(1453), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "admin" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("0014b969-1855-469b-9112-297f22f91c98"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("01ca30c0-52a4-4703-8672-c1af274856fd"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("2c52c47d-cc29-483a-bf1f-d5477e7d2145"));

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
    }
}
