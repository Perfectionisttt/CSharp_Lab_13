using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CSharp_Lab_13.Migrations
{
    /// <inheritdoc />
    public partial class addData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Instructors",
                columns: new[] { "Id", "Email", "FirstName", "IsActive", "LastName", "Specialization" },
                values: new object[,]
                {
                    { new Guid("7c2d91f3-45e7-41b8-8f2a-12bc34d56ef0"), "SaraKhan@gmail.com", "Sara", true, "Khan", 2 },
                    { new Guid("a1f5c8e4-9d6b-4f7a-b1c2-3d4e5f6789ab"), "AhmedAli@gmail.com", "Ahmed", true, "Ali", 0 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Instructors",
                keyColumn: "Id",
                keyValue: new Guid("7c2d91f3-45e7-41b8-8f2a-12bc34d56ef0"));

            migrationBuilder.DeleteData(
                table: "Instructors",
                keyColumn: "Id",
                keyValue: new Guid("a1f5c8e4-9d6b-4f7a-b1c2-3d4e5f6789ab"));
        }
    }
}
