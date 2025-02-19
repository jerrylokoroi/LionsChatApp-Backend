using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LLFS.LionsChat.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedChatrooms : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.AddColumn<Guid>(
                name: "ChatroomId",
                table: "Users",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Chatrooms",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uuid", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedById = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Chatrooms", x => x.Id);
                });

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

            migrationBuilder.CreateIndex(
                name: "IX_Users_ChatroomId",
                table: "Users",
                column: "ChatroomId");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Chatrooms_ChatroomId",
                table: "Users",
                column: "ChatroomId",
                principalTable: "Chatrooms",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Chatrooms_ChatroomId",
                table: "Users");

            migrationBuilder.DropTable(
                name: "Chatrooms");

            migrationBuilder.DropIndex(
                name: "IX_Users_ChatroomId",
                table: "Users");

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

            migrationBuilder.DropColumn(
                name: "ChatroomId",
                table: "Users");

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
    }
}
