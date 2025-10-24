using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NguyenVietAnh_231230710_de01.Migrations
{
    /// <inheritdoc />
    public partial class V1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "NvaComputer",
                columns: table => new
                {
                    nvaComId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nvaComName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    nvaComPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    nvaComImage = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    nvaComStatus = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NvaComputer", x => x.nvaComId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "NvaComputer");
        }
    }
}
