using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EFCoreAssignment_01.Context.Migrations
{
    /// <inheritdoc />
    public partial class TableInstructor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Instructor",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "VarChar(20)", maxLength: 20, nullable: false),
                    Bouns = table.Column<decimal>(type: "Decimal(3,2)", nullable: true),
                    Salary = table.Column<decimal>(type: "Decimal(10,2)", nullable: false),
                    hourrate = table.Column<decimal>(type: "Decimal(5,2)", nullable: true),
                    Dep_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Instructor", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Instructor");
        }
    }
}
