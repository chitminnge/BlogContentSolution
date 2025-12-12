using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BlogContent.Migrations
{
    /// <inheritdoc />
    public partial class SeedingInitalData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryDescription", "CategoryName" },
                values: new object[,]
                {
                    { 1, null, "Plant" },
                    { 2, null, "Technology" },
                    { 3, null, "Health" }
                });

            migrationBuilder.InsertData(
                table: "Posts",
                columns: new[] { "PostId", "CategoryId", "PostAuthor", "PostContent", "PostFeatureImagePath", "PostPublishedDate", "PostTitle" },
                values: new object[,]
                {
                    { 1, 1, "John Dee", "Content of Plant Post 1", "plant_post_one.jpg", new DateTime(2020, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Plant Post 1" },
                    { 2, 2, "Dee Morgan", "Content of Technology Post 1", "tech_post_one.jpg", new DateTime(2019, 4, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Technology Post 1" },
                    { 3, 3, "Dr May Yi Win", "Content of Health Post 1", "heal_post_one.jpg", new DateTime(2023, 1, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Health Post 1" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Posts",
                keyColumn: "PostId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Posts",
                keyColumn: "PostId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Posts",
                keyColumn: "PostId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3);
        }
    }
}
