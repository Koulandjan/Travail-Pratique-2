using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MonApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddGraineId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Graine",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Variety = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Area = table.Column<double>(type: "float", nullable: false),
                    Perimeter = table.Column<double>(type: "float", nullable: false),
                    Compactness = table.Column<double>(type: "float", nullable: false),
                    Kernel_Length = table.Column<double>(type: "float", nullable: false),
                    Kernel_Width = table.Column<double>(type: "float", nullable: false),
                    Asymmetry_Coefficient = table.Column<double>(type: "float", nullable: false),
                    Groove_Length = table.Column<double>(type: "float", nullable: false),
                    ClassifieurKNNId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Graine", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Graine_Classifieurs_ClassifieurKNNId",
                        column: x => x.ClassifieurKNNId,
                        principalTable: "Classifieurs",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Graine_ClassifieurKNNId",
                table: "Graine",
                column: "ClassifieurKNNId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Graine");
        }
    }
}
