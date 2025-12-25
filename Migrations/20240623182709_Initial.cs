using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Project_Prn212.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Category",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Category", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Customer",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customer", x => x.CustomerId);
                });

            migrationBuilder.CreateTable(
                name: "LibraryBranch",
                columns: table => new
                {
                    BranchId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BranchName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LibraryBranch", x => x.BranchId);
                });

            migrationBuilder.CreateTable(
                name: "Book",
                columns: table => new
                {
                    BookId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Author = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ISBN = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PublishedYear = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Book", x => x.BookId);
                    table.ForeignKey(
                        name: "FK_Book_Category_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Category",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Loan",
                columns: table => new
                {
                    LoanId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    BookId = table.Column<int>(type: "int", nullable: false),
                    LoanDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReturnDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Loan", x => x.LoanId);
                    table.ForeignKey(
                        name: "FK_Loan_Book_BookId",
                        column: x => x.BookId,
                        principalTable: "Book",
                        principalColumn: "BookId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Loan_Customer_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customer",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Reservation",
                columns: table => new
                {
                    ReservationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    BookId = table.Column<int>(type: "int", nullable: false),
                    ReservationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PickupDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservation", x => x.ReservationId);
                    table.ForeignKey(
                        name: "FK_Reservation_Book_BookId",
                        column: x => x.BookId,
                        principalTable: "Book",
                        principalColumn: "BookId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Reservation_Customer_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customer",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Category",
                columns: new[] { "CategoryId", "CategoryName" },
                values: new object[,]
                {
                    { 1, "Programming" },
                    { 2, "Fiction" },
                    { 3, "History" },
                    { 4, "Science" },
                    { 5, "Self-Help" },
                    { 6, "Biography" }
                });

            migrationBuilder.InsertData(
                table: "Customer",
                columns: new[] { "CustomerId", "Email", "FirstName", "LastName", "Phone" },
                values: new object[,]
                {
                    { 1, "john.doe@email.com", "John", "Doe", "1234567890" },
                    { 2, "jane.smith@email.com", "Jane", "Smith", "9876543210" },
                    { 3, "michael.johnson@email.com", "Michael", "Johnson", "5555555555" },
                    { 4, "emily.davis@email.com", "Emily", "Davis", "1111111111" },
                    { 5, "david.wilson@email.com", "David", "Wilson", "9999999999" },
                    { 6, "sarah.martinez@email.com", "Sarah", "Martinez", "4444444444" }
                });

            migrationBuilder.InsertData(
                table: "LibraryBranch",
                columns: new[] { "BranchId", "Address", "BranchName", "Phone" },
                values: new object[,]
                {
                    { 1, "123 Main St", "Main Library", "555-1234" },
                    { 2, "456 Elm St", "Downtown Branch", "555-5678" },
                    { 3, "789 Oak St", "Westside Branch", "555-9012" },
                    { 4, "321 Pine St", "Eastside Branch", "555-3456" },
                    { 5, "654 Maple St", "Northside Branch", "555-7890" },
                    { 6, "987 Birch St", "Southside Branch", "555-2345" }
                });

            migrationBuilder.InsertData(
                table: "Book",
                columns: new[] { "BookId", "Author", "CategoryId", "ISBN", "PublishedYear", "Title" },
                values: new object[,]
                {
                    { 1, "John Smith", 1, "978-0134177410", 2020, "C# Programming" },
                    { 2, "F. Scott Fitzgerald", 2, "978-0743273565", 1925, "The Great Gatsby" },
                    { 3, "John Keegan", 3, "978-0143035732", 1997, "World War II: A History" },
                    { 4, "Carl Sagan", 4, "978-0345539434", 1980, "Cosmos" },
                    { 5, "Stephen R. Covey", 5, "978-1982137274", 1989, "The 7 Habits of Highly Effective People" },
                    { 6, "Walter Isaacson", 6, "978-1451648546", 2011, "Steve Jobs" }
                });

            migrationBuilder.InsertData(
                table: "Loan",
                columns: new[] { "LoanId", "BookId", "CustomerId", "LoanDate", "ReturnDate" },
                values: new object[,]
                {
                    { 1, 1, 1, new DateTime(2024, 6, 24, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9664), new DateTime(2024, 7, 8, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9676) },
                    { 2, 2, 2, new DateTime(2024, 6, 24, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9682), new DateTime(2024, 7, 4, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9683) },
                    { 3, 3, 3, new DateTime(2024, 6, 24, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9684), new DateTime(2024, 7, 6, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9685) },
                    { 4, 4, 4, new DateTime(2024, 6, 24, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9690), new DateTime(2024, 7, 9, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9690) },
                    { 5, 5, 5, new DateTime(2024, 6, 24, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9691), new DateTime(2024, 7, 5, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9691) },
                    { 6, 6, 6, new DateTime(2024, 6, 24, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9693), new DateTime(2024, 7, 7, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9693) }
                });

            migrationBuilder.InsertData(
                table: "Reservation",
                columns: new[] { "ReservationId", "BookId", "CustomerId", "PickupDate", "ReservationDate" },
                values: new object[,]
                {
                    { 1, 2, 1, new DateTime(2024, 6, 26, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9712), new DateTime(2024, 6, 24, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9711) },
                    { 2, 3, 2, new DateTime(2024, 6, 25, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9713), new DateTime(2024, 6, 24, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9713) },
                    { 3, 4, 3, new DateTime(2024, 6, 27, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9715), new DateTime(2024, 6, 24, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9714) },
                    { 4, 5, 4, new DateTime(2024, 6, 28, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9716), new DateTime(2024, 6, 24, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9716) },
                    { 5, 6, 5, new DateTime(2024, 6, 29, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9718), new DateTime(2024, 6, 24, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9717) },
                    { 6, 1, 6, new DateTime(2024, 6, 30, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9719), new DateTime(2024, 6, 24, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9719) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Book_CategoryId",
                table: "Book",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Loan_BookId",
                table: "Loan",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_Loan_CustomerId",
                table: "Loan",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Reservation_BookId",
                table: "Reservation",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_Reservation_CustomerId",
                table: "Reservation",
                column: "CustomerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LibraryBranch");

            migrationBuilder.DropTable(
                name: "Loan");

            migrationBuilder.DropTable(
                name: "Reservation");

            migrationBuilder.DropTable(
                name: "Book");

            migrationBuilder.DropTable(
                name: "Customer");

            migrationBuilder.DropTable(
                name: "Category");
        }
    }
}
