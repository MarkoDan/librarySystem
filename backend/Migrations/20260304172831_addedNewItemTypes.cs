using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class addedNewItemTypes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Book_Genre",
                table: "Items",
                newName: "Studio");

            migrationBuilder.AddColumn<string>(
                name: "Album",
                table: "Items",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Artist",
                table: "Items",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Cast",
                table: "Items",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Director",
                table: "Items",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DurationMinutes",
                table: "Items",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Film_AgeRating",
                table: "Items",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Film_ReleaseYear",
                table: "Items",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Format",
                table: "Items",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Label",
                table: "Items",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Magazine_PageCount",
                table: "Items",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Music_DurationMinutes",
                table: "Items",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Music_Format",
                table: "Items",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Music_ReleaseYear",
                table: "Items",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TrackCount",
                table: "Items",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Album",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "Artist",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "Cast",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "Director",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "DurationMinutes",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "Film_AgeRating",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "Film_ReleaseYear",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "Format",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "Label",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "Magazine_PageCount",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "Music_DurationMinutes",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "Music_Format",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "Music_ReleaseYear",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "TrackCount",
                table: "Items");

            migrationBuilder.RenameColumn(
                name: "Studio",
                table: "Items",
                newName: "Book_Genre");
        }
    }
}
