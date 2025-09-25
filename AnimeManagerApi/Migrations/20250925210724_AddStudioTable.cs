using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AnimeManagerApi.Migrations
{
    /// <inheritdoc />
    public partial class AddStudioTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AnimeGenre_Animes_AnimeId",
                table: "AnimeGenre");

            migrationBuilder.RenameColumn(
                name: "AnimeId",
                table: "AnimeGenre",
                newName: "AnimesId");

            migrationBuilder.AddForeignKey(
                name: "FK_AnimeGenre_Animes_AnimesId",
                table: "AnimeGenre",
                column: "AnimesId",
                principalTable: "Animes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AnimeGenre_Animes_AnimesId",
                table: "AnimeGenre");

            migrationBuilder.RenameColumn(
                name: "AnimesId",
                table: "AnimeGenre",
                newName: "AnimeId");

            migrationBuilder.AddForeignKey(
                name: "FK_AnimeGenre_Animes_AnimeId",
                table: "AnimeGenre",
                column: "AnimeId",
                principalTable: "Animes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
