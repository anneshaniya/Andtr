using Microsoft.EntityFrameworkCore.Migrations;

namespace ANDtr.Web.Data.Migrations;

public partial class CustomerFeedbackReadAt : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTime>(
            name: "Read_At",
            table: "Comments",
            type: "datetime2",
            nullable: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "Read_At", table: "Comments");
    }
}
