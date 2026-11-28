
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BeFitAPI.Migrations
{
    public partial class AddDemoData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            BeFit.Data.DemoData.Up(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            BeFit.Data.DemoData.Down(migrationBuilder);
        }
    }
}
