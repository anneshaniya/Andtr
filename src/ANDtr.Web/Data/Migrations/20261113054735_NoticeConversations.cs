using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ANDtr.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class NoticeConversations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SharedNoticeId",
                table: "Comments",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Comments_SharedNoticeId",
                table: "Comments",
                column: "SharedNoticeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_SharedNotices_SharedNoticeId",
                table: "Comments",
                column: "SharedNoticeId",
                principalTable: "SharedNotices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comments_SharedNotices_SharedNoticeId",
                table: "Comments");

            migrationBuilder.DropIndex(
                name: "IX_Comments_SharedNoticeId",
                table: "Comments");

            migrationBuilder.DropColumn(
                name: "SharedNoticeId",
                table: "Comments");
        }
    }
}
