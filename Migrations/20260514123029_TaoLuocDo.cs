using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ExamWeb_ThachHien.Migrations
{
    /// <inheritdoc />
    public partial class TaoLuocDo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DiaNhacs",
                columns: table => new
                {
                    MaDia = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenDia = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CaSi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GiaBan = table.Column<double>(type: "float", nullable: false),
                    SoLuong = table.Column<int>(type: "int", nullable: false),
                    TrongNuoc = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiaNhacs", x => x.MaDia);
                });

            migrationBuilder.InsertData(
                table: "DiaNhacs",
                columns: new[] { "MaDia", "CaSi", "GiaBan", "SoLuong", "TenDia", "TrongNuoc" },
                values: new object[,]
                {
                    { 1, "Son Tung", 150000.0, 10, "Noi Nay Co Anh", true },
                    { 2, "Ed Sheeran", 200000.0, 15, "Perfect", false },
                    { 3, "Son Tung", 180000.0, 12, "Hay Trao Cho Anh", true },
                    { 4, "Ed Sheeran", 250000.0, 20, "Shape Of You", false },
                    { 5, "Son Tung", 170000.0, 8, "Lac Troi", true }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DiaNhacs");
        }
    }
}
