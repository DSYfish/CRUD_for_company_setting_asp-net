using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CRUD11210360.Migrations
{
    /// <inheritdoc />
    public partial class InitialDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Product60",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pNum = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    pName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    pInprice = table.Column<int>(type: "int", nullable: false),
                    pPrice = table.Column<int>(type: "int", nullable: false),
                    pStore = table.Column<int>(type: "int", nullable: false),
                    pImg = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Product60", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Product60");
        }
    }
}
