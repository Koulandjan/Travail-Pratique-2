using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MonApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddUserTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Graine_Classifieurs_ClassifieurKNNId",
                table: "Graine");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Graine",
                table: "Graine");

            migrationBuilder.RenameTable(
                name: "Graine",
                newName: "Graines");

            migrationBuilder.RenameIndex(
                name: "IX_Graine_ClassifieurKNNId",
                table: "Graines",
                newName: "IX_Graines_ClassifieurKNNId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Graines",
                table: "Graines",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MotDePasse = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Graines_Classifieurs_ClassifieurKNNId",
                table: "Graines",
                column: "ClassifieurKNNId",
                principalTable: "Classifieurs",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Graines_Classifieurs_ClassifieurKNNId",
                table: "Graines");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Graines",
                table: "Graines");

            migrationBuilder.RenameTable(
                name: "Graines",
                newName: "Graine");

            migrationBuilder.RenameIndex(
                name: "IX_Graines_ClassifieurKNNId",
                table: "Graine",
                newName: "IX_Graine_ClassifieurKNNId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Graine",
                table: "Graine",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Graine_Classifieurs_ClassifieurKNNId",
                table: "Graine",
                column: "ClassifieurKNNId",
                principalTable: "Classifieurs",
                principalColumn: "Id");
        }
    }
}
