using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LLFS.LionsChat.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddMessagesToChatroom : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Chatrooms",
                keyColumn: "Id",
                keyValue: new Guid("57b01c5a-d9c6-423e-a252-f11e56912d42"));

            migrationBuilder.DeleteData(
                table: "Chatrooms",
                keyColumn: "Id",
                keyValue: new Guid("9aa4a013-f5dd-4fae-94fe-f2d0a47a6916"));

            migrationBuilder.DeleteData(
                table: "Chatrooms",
                keyColumn: "Id",
                keyValue: new Guid("c2f91d44-b1e6-4ac0-8fa7-ccb88f03d427"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("2b780eab-d4b7-468e-9b03-8f7640751a91"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("9d4fd1d3-1ac0-4192-b9da-f77bb3b42ef2"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("ee1ddd14-9806-4d0c-b7f7-f777a1a0c302"));

            migrationBuilder.CreateTable(
                name: "Messages",
                columns: table => new
                {
                    ChatroomId = table.Column<Guid>(type: "uuid", nullable: false),
                    Content = table.Column<string>(type: "text", nullable: false),
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uuid", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedById = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Messages", x => x.ChatroomId);
                    table.ForeignKey(
                        name: "FK_Messages_Chatrooms_ChatroomId",
                        column: x => x.ChatroomId,
                        principalTable: "Chatrooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Messages");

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

            migrationBuilder.InsertData(
                table: "Chatrooms",
                columns: new[] { "Id", "CreatedAt", "CreatedById", "Name", "UpdatedAt", "UpdatedById" },
                values: new object[,]
                {
                    { new Guid("57b01c5a-d9c6-423e-a252-f11e56912d42"), new DateTimeOffset(new DateTime(2025, 2, 19, 8, 59, 51, 704, DateTimeKind.Unspecified).AddTicks(4175), new TimeSpan(0, 0, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "Futura Lions", new DateTimeOffset(new DateTime(2025, 2, 19, 8, 59, 51, 704, DateTimeKind.Unspecified).AddTicks(4176), new TimeSpan(0, 0, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000") },
                    { new Guid("9aa4a013-f5dd-4fae-94fe-f2d0a47a6916"), new DateTimeOffset(new DateTime(2025, 2, 19, 8, 59, 51, 704, DateTimeKind.Unspecified).AddTicks(4166), new TimeSpan(0, 0, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "Digital Lions", new DateTimeOffset(new DateTime(2025, 2, 19, 8, 59, 51, 704, DateTimeKind.Unspecified).AddTicks(4168), new TimeSpan(0, 0, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000") },
                    { new Guid("c2f91d44-b1e6-4ac0-8fa7-ccb88f03d427"), new DateTimeOffset(new DateTime(2025, 2, 19, 8, 59, 51, 704, DateTimeKind.Unspecified).AddTicks(4180), new TimeSpan(0, 0, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "Loropio Gaming", new DateTimeOffset(new DateTime(2025, 2, 19, 8, 59, 51, 704, DateTimeKind.Unspecified).AddTicks(4181), new TimeSpan(0, 0, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000") }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "ChatroomId", "CreatedAt", "CreatedById", "IsAdmin", "PasswordHash", "PasswordSalt", "UpdatedAt", "UpdatedById", "UserName" },
                values: new object[,]
                {
                    { new Guid("2b780eab-d4b7-468e-9b03-8f7640751a91"), null, new DateTimeOffset(new DateTime(2025, 2, 19, 11, 59, 51, 703, DateTimeKind.Unspecified).AddTicks(8536), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), false, "C741448227C99B4A8C3316F57444A457C7A3AE458AC8D55D9E6C6644E85E9BB6821A7DF0254F37C690CDABD90050A4C7958B6022CE9879A104E852E022AE73F1", "D9F50B9889C090247FABED3DAC9890549215CCC98BA4676B63A2F4EC0BEFFA1C8382AED57917BF0DB71580E732844C3C0EE3E1C2C2055239A6D4ACA43057B75C", new DateTimeOffset(new DateTime(2025, 2, 19, 11, 59, 51, 703, DateTimeKind.Unspecified).AddTicks(8538), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "user" },
                    { new Guid("9d4fd1d3-1ac0-4192-b9da-f77bb3b42ef2"), null, new DateTimeOffset(new DateTime(2025, 2, 19, 11, 59, 51, 704, DateTimeKind.Unspecified).AddTicks(3920), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), false, "77678B29F19EB91BF5A57C1DE2CE6F6734ED712F33FF61C1CA94CF6CB726718A45C3B413D71606859B786A5AA3F6FB9EA6C38F3FFA08926C0C5C9CE9450089B6", "FBAD243D7F2EA17F224F93A4E32B59F34A1C93E03E011A13380A09E2580C8D0985D4243194147DCCC197E0A5766C069B294A47D83D827A1065BBF630D45BACA7", new DateTimeOffset(new DateTime(2025, 2, 19, 11, 59, 51, 704, DateTimeKind.Unspecified).AddTicks(3935), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "Jerry" },
                    { new Guid("ee1ddd14-9806-4d0c-b7f7-f777a1a0c302"), null, new DateTimeOffset(new DateTime(2025, 2, 19, 11, 59, 51, 703, DateTimeKind.Unspecified).AddTicks(7325), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), true, "976F3C4D0DF5BEBBBC275ECA114CFDB21411739BDBAE6F59B32BC0D93F55F2660AB10B540DD9E9588C15A64CC1BB93AFAA14E23D5D5179AEF14B1A6044035325", "B2E08EBBDAF1C7BA62DAA719BF46E7B47E5695AA5F9722C743D6918C7AA1A700B033A613643F45761654A655A76A1F04BE6EFAB16134F56D248A7A94C3C557EB", new DateTimeOffset(new DateTime(2025, 2, 19, 11, 59, 51, 703, DateTimeKind.Unspecified).AddTicks(7358), new TimeSpan(0, 3, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "admin" }
                });
        }
    }
}
