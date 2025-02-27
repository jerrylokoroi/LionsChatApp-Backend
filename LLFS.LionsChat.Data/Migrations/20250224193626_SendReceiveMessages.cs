using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LLFS.LionsChat.Data.Migrations
{
    /// <inheritdoc />
    public partial class SendReceiveMessages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Messages",
                table: "Messages");

            migrationBuilder.DeleteData(
                table: "Chatrooms",
                keyColumn: "Id",
                keyValue: new Guid("32cbb5fc-b8d7-452d-b4bf-d62a005b6647"));

            migrationBuilder.DeleteData(
                table: "Chatrooms",
                keyColumn: "Id",
                keyValue: new Guid("8a29d026-c27c-4658-9c97-3d8d58b74161"));

            migrationBuilder.DeleteData(
                table: "Chatrooms",
                keyColumn: "Id",
                keyValue: new Guid("cd69a2ac-f23b-4475-ba58-d978dafbbf68"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("3fc03237-3388-4c06-abec-ee85fb653113"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("67620855-11c2-4119-a415-9613240dc3c9"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("99b9df65-ab6c-44d5-a3b1-12cc50f842f9"));

            migrationBuilder.AddPrimaryKey(
                name: "PK_Messages",
                table: "Messages",
                column: "Id");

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

            migrationBuilder.CreateIndex(
                name: "IX_Messages_ChatroomId",
                table: "Messages",
                column: "ChatroomId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Messages",
                table: "Messages");

            migrationBuilder.DropIndex(
                name: "IX_Messages_ChatroomId",
                table: "Messages");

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

            migrationBuilder.AddPrimaryKey(
                name: "PK_Messages",
                table: "Messages",
                column: "ChatroomId");

            migrationBuilder.InsertData(
                table: "Chatrooms",
                columns: new[] { "Id", "CreatedAt", "CreatedById", "Name", "UpdatedAt", "UpdatedById" },
                values: new object[,]
                {
                    { new Guid("32cbb5fc-b8d7-452d-b4bf-d62a005b6647"), new DateTimeOffset(new DateTime(2025, 2, 20, 7, 37, 43, 215, DateTimeKind.Unspecified).AddTicks(9375), new TimeSpan(0, 0, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "Futura Lions", new DateTimeOffset(new DateTime(2025, 2, 20, 7, 37, 43, 215, DateTimeKind.Unspecified).AddTicks(9376), new TimeSpan(0, 0, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000") },
                    { new Guid("8a29d026-c27c-4658-9c97-3d8d58b74161"), new DateTimeOffset(new DateTime(2025, 2, 20, 7, 37, 43, 215, DateTimeKind.Unspecified).AddTicks(9370), new TimeSpan(0, 0, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "Digital Lions", new DateTimeOffset(new DateTime(2025, 2, 20, 7, 37, 43, 215, DateTimeKind.Unspecified).AddTicks(9371), new TimeSpan(0, 0, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000") },
                    { new Guid("cd69a2ac-f23b-4475-ba58-d978dafbbf68"), new DateTimeOffset(new DateTime(2025, 2, 20, 7, 37, 43, 215, DateTimeKind.Unspecified).AddTicks(9379), new TimeSpan(0, 0, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "Loropio Gaming", new DateTimeOffset(new DateTime(2025, 2, 20, 7, 37, 43, 215, DateTimeKind.Unspecified).AddTicks(9379), new TimeSpan(0, 0, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000") }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "ChatroomId", "CreatedAt", "CreatedById", "IsAdmin", "PasswordHash", "PasswordSalt", "UpdatedAt", "UpdatedById", "UserName" },
                values: new object[,]
                {
                    { new Guid("3fc03237-3388-4c06-abec-ee85fb653113"), null, new DateTimeOffset(new DateTime(2025, 2, 20, 10, 37, 43, 215, DateTimeKind.Unspecified).AddTicks(9220), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), false, "D8AF10DDC8F9BAC2B8AB8AD841D71350E74F03B070C2CAB4FBF7914DE35523ADC0B068C359D53C2C411A93B7829E249F035E49D8A6DA9899C248522ED40669B4", "CDF07DC1E328844029EEFB004FAB6B9EE692CA2A3167D4CF2225C98556C8E78E17BB786E1D2E7FD64D5448CA6C9B96D046DD3245BFCD301EF7F96528B83957B5", new DateTimeOffset(new DateTime(2025, 2, 20, 10, 37, 43, 215, DateTimeKind.Unspecified).AddTicks(9226), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "Jerry" },
                    { new Guid("67620855-11c2-4119-a415-9613240dc3c9"), null, new DateTimeOffset(new DateTime(2025, 2, 20, 10, 37, 43, 215, DateTimeKind.Unspecified).AddTicks(5524), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), true, "FD9DAE4E8D916C0349245F4AE664BB94714999943A82F942F7C0E6EEC551E3A3A8D8208851BAE4F7AF9CCC6B72AF1CB4FB1146A3E483E0DFA6C51E24E7A02378", "E3ECD535C7E3AB83BCD849307418FA84A2797F4F5CBEAC682FED36ED067663CEE0060136AA8210F3B1BD57495FC360BCDFBC18D60EFA10EFEF975F7EE629E677", new DateTimeOffset(new DateTime(2025, 2, 20, 10, 37, 43, 215, DateTimeKind.Unspecified).AddTicks(5546), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "admin" },
                    { new Guid("99b9df65-ab6c-44d5-a3b1-12cc50f842f9"), null, new DateTimeOffset(new DateTime(2025, 2, 20, 10, 37, 43, 215, DateTimeKind.Unspecified).AddTicks(6104), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), false, "A94815543511677715D09B57AC97F44B03570A6368FE43A8FE5F5081A8857C642897BFE073F989309939DB19DAE72646377F1DB6507B842E59B624D3E34D4CD0", "685DAC53C916510E3B8B8EDC1F6F675DCCE3C1638BB4AA5FFE7367E24708339EA37656FACE8FBE8AE4C2B283F02F0AF41F2D3A2DE9DCF8C23EBB953DC9F03E62", new DateTimeOffset(new DateTime(2025, 2, 20, 10, 37, 43, 215, DateTimeKind.Unspecified).AddTicks(6105), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "user" }
                });
        }
    }
}
