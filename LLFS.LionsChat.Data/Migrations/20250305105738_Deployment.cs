using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LLFS.LionsChat.Data.Migrations
{
    /// <inheritdoc />
    public partial class Deployment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Chatrooms",
                keyColumn: "Id",
                keyValue: new Guid("ae151f38-9abe-4257-a6cd-aae79c8ac7a4"));

            migrationBuilder.DeleteData(
                table: "Chatrooms",
                keyColumn: "Id",
                keyValue: new Guid("d39edb5e-0bb8-48e3-8cc6-ce0d6aab439e"));

            migrationBuilder.DeleteData(
                table: "Chatrooms",
                keyColumn: "Id",
                keyValue: new Guid("f4817ece-3eee-4ef6-9ee1-3a53b6bdcc53"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("8982098f-b0f1-4146-a0c5-250d94410c42"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("8a118dbb-717b-4081-af91-aa0ae5fa802b"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("971fcb80-6ec1-47aa-8ab9-8590fd364269"));

            migrationBuilder.InsertData(
                table: "Chatrooms",
                columns: new[] { "Id", "CreatedAt", "CreatedById", "Name", "UpdatedAt", "UpdatedById" },
                values: new object[,]
                {
                    { new Guid("1a1e9cf2-3361-40af-8a4e-79062d718a4b"), new DateTimeOffset(new DateTime(2025, 3, 5, 10, 57, 34, 568, DateTimeKind.Unspecified).AddTicks(5336), new TimeSpan(0, 0, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "Futura Lions", new DateTimeOffset(new DateTime(2025, 3, 5, 10, 57, 34, 568, DateTimeKind.Unspecified).AddTicks(5337), new TimeSpan(0, 0, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000") },
                    { new Guid("467bb80b-b836-455c-8751-f906af7c916b"), new DateTimeOffset(new DateTime(2025, 3, 5, 10, 57, 34, 568, DateTimeKind.Unspecified).AddTicks(5340), new TimeSpan(0, 0, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "Loropio Gaming", new DateTimeOffset(new DateTime(2025, 3, 5, 10, 57, 34, 568, DateTimeKind.Unspecified).AddTicks(5341), new TimeSpan(0, 0, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000") },
                    { new Guid("7df1b6e8-1c9f-45b9-9c2b-b7159839e077"), new DateTimeOffset(new DateTime(2025, 3, 5, 10, 57, 34, 568, DateTimeKind.Unspecified).AddTicks(5331), new TimeSpan(0, 0, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "Digital Lions", new DateTimeOffset(new DateTime(2025, 3, 5, 10, 57, 34, 568, DateTimeKind.Unspecified).AddTicks(5332), new TimeSpan(0, 0, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000") }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "ChatroomId", "CreatedAt", "CreatedById", "IsAdmin", "PasswordHash", "PasswordSalt", "UpdatedAt", "UpdatedById", "UserName" },
                values: new object[,]
                {
                    { new Guid("54cae3aa-9ec4-45bc-98d6-5416362fac92"), null, new DateTimeOffset(new DateTime(2025, 3, 5, 13, 57, 34, 567, DateTimeKind.Unspecified).AddTicks(9992), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), true, "F95A0797917DA7D5F36EC0270127C4D95780AA13D13D6FAB8C753C2D7B04E6B09A5CAA1A51730986119CEBD60B9DF212E3E738B67A91FDA0491DAEFF6FF66CE5", "DA238FB0F0CB02CB4579CBC7FD5CAB156CD9A5EBFA63E2ACD58BD85AB2A8CA51B1DCB733B14DD5F5D8C5E0F1474CD58A67A6226C6A6D04D0C0F7AAF35AE8DAF8", new DateTimeOffset(new DateTime(2025, 3, 5, 13, 57, 34, 568, DateTimeKind.Unspecified).AddTicks(20), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "admin" },
                    { new Guid("618a3d50-cd7b-42e6-bbf0-8d340e32f2ca"), null, new DateTimeOffset(new DateTime(2025, 3, 5, 13, 57, 34, 568, DateTimeKind.Unspecified).AddTicks(5153), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), false, "1DC1BB1403998DC2A9FB1FB38F8C3F8D8BAC2D1AA575B9D669C58F0CC6868BF402838260E882AF4A35F0708566DAB3D34F606ECBFC284FFFB0731A4C6586F898", "77132CADDC2901196E885C6B58AF477D2242D7EDD1BA4352DCF402CEE3B1D1D7AC2A2A0DE7FEED0EABFE9EE8F0883ED225996C991FDEC964DEF84CB57CB78043", new DateTimeOffset(new DateTime(2025, 3, 5, 13, 57, 34, 568, DateTimeKind.Unspecified).AddTicks(5161), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "Jerry" },
                    { new Guid("e9162eaa-560d-4ead-ae8d-c9cf00845bcc"), null, new DateTimeOffset(new DateTime(2025, 3, 5, 13, 57, 34, 568, DateTimeKind.Unspecified).AddTicks(741), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), false, "60E9F7CC0FA70FA1C9E54AA303D0A19013A923A40A07673761BBED835613FDB50DF2599A46B8D3F1A62E06AD9AB040BBC568BA34425A48CA3773692CA247876C", "9F32AD651938F20312C753D1359C2A2B2B8E39C6F8DABFDC287FF6D600190C5432450F19C9B240AC0F3A77C0E6DC0937B18FE5E7823BD8E20C622BD48366005A", new DateTimeOffset(new DateTime(2025, 3, 5, 13, 57, 34, 568, DateTimeKind.Unspecified).AddTicks(742), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "user" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Chatrooms",
                keyColumn: "Id",
                keyValue: new Guid("1a1e9cf2-3361-40af-8a4e-79062d718a4b"));

            migrationBuilder.DeleteData(
                table: "Chatrooms",
                keyColumn: "Id",
                keyValue: new Guid("467bb80b-b836-455c-8751-f906af7c916b"));

            migrationBuilder.DeleteData(
                table: "Chatrooms",
                keyColumn: "Id",
                keyValue: new Guid("7df1b6e8-1c9f-45b9-9c2b-b7159839e077"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("54cae3aa-9ec4-45bc-98d6-5416362fac92"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("618a3d50-cd7b-42e6-bbf0-8d340e32f2ca"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("e9162eaa-560d-4ead-ae8d-c9cf00845bcc"));

            migrationBuilder.InsertData(
                table: "Chatrooms",
                columns: new[] { "Id", "CreatedAt", "CreatedById", "Name", "UpdatedAt", "UpdatedById" },
                values: new object[,]
                {
                    { new Guid("ae151f38-9abe-4257-a6cd-aae79c8ac7a4"), new DateTimeOffset(new DateTime(2025, 2, 24, 19, 36, 25, 634, DateTimeKind.Unspecified).AddTicks(7245), new TimeSpan(0, 0, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "Loropio Gaming", new DateTimeOffset(new DateTime(2025, 2, 24, 19, 36, 25, 634, DateTimeKind.Unspecified).AddTicks(7246), new TimeSpan(0, 0, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000") },
                    { new Guid("d39edb5e-0bb8-48e3-8cc6-ce0d6aab439e"), new DateTimeOffset(new DateTime(2025, 2, 24, 19, 36, 25, 634, DateTimeKind.Unspecified).AddTicks(7240), new TimeSpan(0, 0, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "Futura Lions", new DateTimeOffset(new DateTime(2025, 2, 24, 19, 36, 25, 634, DateTimeKind.Unspecified).AddTicks(7241), new TimeSpan(0, 0, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000") },
                    { new Guid("f4817ece-3eee-4ef6-9ee1-3a53b6bdcc53"), new DateTimeOffset(new DateTime(2025, 2, 24, 19, 36, 25, 634, DateTimeKind.Unspecified).AddTicks(7232), new TimeSpan(0, 0, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "Digital Lions", new DateTimeOffset(new DateTime(2025, 2, 24, 19, 36, 25, 634, DateTimeKind.Unspecified).AddTicks(7234), new TimeSpan(0, 0, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000") }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "ChatroomId", "CreatedAt", "CreatedById", "IsAdmin", "PasswordHash", "PasswordSalt", "UpdatedAt", "UpdatedById", "UserName" },
                values: new object[,]
                {
                    { new Guid("8982098f-b0f1-4146-a0c5-250d94410c42"), null, new DateTimeOffset(new DateTime(2025, 2, 24, 22, 36, 25, 634, DateTimeKind.Unspecified).AddTicks(2852), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), true, "6EF38BA447A30C7258595D8C4EAD2E1EA8D6279507BB47E5F90C5E3D1A3F8CC189ACF6173BB646DC47F0F71DBA21C93C2EA58FC29423F70435E7D658853BF2E0", "147FC30E6985621F00FCC4231A1DDE64FECBD91A0219D35969049177331FF8CB3E97BAA324D6E254F6E6CD93F616F20C9156871BBC27FF6832FD638542500ED0", new DateTimeOffset(new DateTime(2025, 2, 24, 22, 36, 25, 634, DateTimeKind.Unspecified).AddTicks(2878), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "admin" },
                    { new Guid("8a118dbb-717b-4081-af91-aa0ae5fa802b"), null, new DateTimeOffset(new DateTime(2025, 2, 24, 22, 36, 25, 634, DateTimeKind.Unspecified).AddTicks(3630), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), false, "DE5AD0C95B0D0B98CBA6FEE8761D81BCBCAA6E9794F72DA291BE23AA1550083FBCF4F0389622F76D01AFD01B25C2146152A28DF52E93D1DAF3E6BC150EDF0CA3", "496E2513A27F6A9473626DAD2F14E32B884B503AC1E7FD2C4B3E0A296BCF312D2563E7A3C0916E655CAB65D81DD444563691A47DBCC266DA8775E6A54DAD3DFD", new DateTimeOffset(new DateTime(2025, 2, 24, 22, 36, 25, 634, DateTimeKind.Unspecified).AddTicks(3633), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "user" },
                    { new Guid("971fcb80-6ec1-47aa-8ab9-8590fd364269"), null, new DateTimeOffset(new DateTime(2025, 2, 24, 22, 36, 25, 634, DateTimeKind.Unspecified).AddTicks(7053), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), false, "C30ABB370A22AAF0E0FDB09735F482A70B53FA63F5038DCD4306694E2656E593032172CDC3B8B73C133AABDDA49407FBDDDF822452260A6FD6AAB471E6CD6667", "D70AD09A0C1921F777B6C825426ADD4C8ACC31F0DE1EF4532534BF6EDCE7050E8E3873FFB1B106CD24B1EC8D0A3F3D64A1ADE91F0BC67173B9760D9F07D1D921", new DateTimeOffset(new DateTime(2025, 2, 24, 22, 36, 25, 634, DateTimeKind.Unspecified).AddTicks(7062), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "Jerry" }
                });
        }
    }
}
