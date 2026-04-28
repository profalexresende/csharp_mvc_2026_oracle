using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PlaylistMusicasMVC.Migrations
{
    /// <inheritdoc />
    public partial class PrimeiraMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MUSICAS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    Titulo = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    Artista = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    Genero = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    DuracaoMinutos = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    Favorita = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MUSICAS", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MUSICAS");
        }
    }
}
