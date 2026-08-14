using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Ecommerce.DAL.Migrations
{
    /// <inheritdoc />
    public partial class editproduct : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Brand", "CategorySlug", "CateogryId", "CreatedAt", "Description", "ImageBg", "ImageEmoji", "ImagePath", "ImageUrl", "Ingredients", "IsAvailable", "IsBestseller", "IsNew", "LongDescription", "Name", "Price", "Rating", "ReviewCount", "SkinType", "StockQuantity" },
                values: new object[,]
                {
                    { 1, "Botany", "skin", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Brightening vitamin C & rosehip oil", "#FFFDF9", "✨", null, "/Images/SkinCare/1.jpg", "", true, true, false, null, "Rose Hip Glow Serum", 42.00m, 4.7999999999999998, 312, 5, 50 },
                    { 2, "Botany", "skin", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Deep hydration for sensitive skin", "#F7F5F0", "🌼", null, "/Images/SkinCare/2.jpg", "", true, false, false, null, "Calendula Moisture Cream", 38.00m, 4.7000000000000002, 205, 4, 40 },
                    { 3, "Botany", "body", 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Creamy, gourmand hydration for dry winter skin", "#FCFBF7", "🍦", null, "/Images/BodyCare/11.png", "", true, true, false, null, "Vanilla Bean Body Butter", 36.00m, 4.9000000000000004, 540, 1, 30 },
                    { 4, "Botany", "hair", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Concentrated formula for thicker, fuller hair", "#F4F7F4", "🌿", null, "/Images/HairCare/Natural hair oil for hair growth 💗.jfif", "", true, true, true, null, "Biotin Growth Serum", 45.00m, 4.9000000000000004, 310, 5, 25 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
