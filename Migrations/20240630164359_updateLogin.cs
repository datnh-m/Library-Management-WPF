using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Project_Prn212.Migrations
{
    /// <inheritdoc />
    public partial class updateLogin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UserLogins",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastLoginDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserLogins", x => x.UserId);
                });

            migrationBuilder.UpdateData(
                table: "Loan",
                keyColumn: "LoanId",
                keyValue: 1,
                columns: new[] { "LoanDate", "ReturnDate" },
                values: new object[] { new DateTime(2024, 6, 30, 23, 43, 58, 684, DateTimeKind.Local).AddTicks(5766), new DateTime(2024, 7, 14, 23, 43, 58, 684, DateTimeKind.Local).AddTicks(5779) });

            migrationBuilder.UpdateData(
                table: "Loan",
                keyColumn: "LoanId",
                keyValue: 2,
                columns: new[] { "LoanDate", "ReturnDate" },
                values: new object[] { new DateTime(2024, 6, 30, 23, 43, 58, 684, DateTimeKind.Local).AddTicks(5787), new DateTime(2024, 7, 10, 23, 43, 58, 684, DateTimeKind.Local).AddTicks(5787) });

            migrationBuilder.UpdateData(
                table: "Loan",
                keyColumn: "LoanId",
                keyValue: 3,
                columns: new[] { "LoanDate", "ReturnDate" },
                values: new object[] { new DateTime(2024, 6, 30, 23, 43, 58, 684, DateTimeKind.Local).AddTicks(5789), new DateTime(2024, 7, 12, 23, 43, 58, 684, DateTimeKind.Local).AddTicks(5789) });

            migrationBuilder.UpdateData(
                table: "Loan",
                keyColumn: "LoanId",
                keyValue: 4,
                columns: new[] { "LoanDate", "ReturnDate" },
                values: new object[] { new DateTime(2024, 6, 30, 23, 43, 58, 684, DateTimeKind.Local).AddTicks(5790), new DateTime(2024, 7, 15, 23, 43, 58, 684, DateTimeKind.Local).AddTicks(5791) });

            migrationBuilder.UpdateData(
                table: "Loan",
                keyColumn: "LoanId",
                keyValue: 5,
                columns: new[] { "LoanDate", "ReturnDate" },
                values: new object[] { new DateTime(2024, 6, 30, 23, 43, 58, 684, DateTimeKind.Local).AddTicks(5792), new DateTime(2024, 7, 11, 23, 43, 58, 684, DateTimeKind.Local).AddTicks(5793) });

            migrationBuilder.UpdateData(
                table: "Loan",
                keyColumn: "LoanId",
                keyValue: 6,
                columns: new[] { "LoanDate", "ReturnDate" },
                values: new object[] { new DateTime(2024, 6, 30, 23, 43, 58, 684, DateTimeKind.Local).AddTicks(5794), new DateTime(2024, 7, 13, 23, 43, 58, 684, DateTimeKind.Local).AddTicks(5794) });

            migrationBuilder.UpdateData(
                table: "Reservation",
                keyColumn: "ReservationId",
                keyValue: 1,
                columns: new[] { "PickupDate", "ReservationDate" },
                values: new object[] { new DateTime(2024, 7, 2, 23, 43, 58, 684, DateTimeKind.Local).AddTicks(5814), new DateTime(2024, 6, 30, 23, 43, 58, 684, DateTimeKind.Local).AddTicks(5813) });

            migrationBuilder.UpdateData(
                table: "Reservation",
                keyColumn: "ReservationId",
                keyValue: 2,
                columns: new[] { "PickupDate", "ReservationDate" },
                values: new object[] { new DateTime(2024, 7, 1, 23, 43, 58, 684, DateTimeKind.Local).AddTicks(5818), new DateTime(2024, 6, 30, 23, 43, 58, 684, DateTimeKind.Local).AddTicks(5818) });

            migrationBuilder.UpdateData(
                table: "Reservation",
                keyColumn: "ReservationId",
                keyValue: 3,
                columns: new[] { "PickupDate", "ReservationDate" },
                values: new object[] { new DateTime(2024, 7, 3, 23, 43, 58, 684, DateTimeKind.Local).AddTicks(5820), new DateTime(2024, 6, 30, 23, 43, 58, 684, DateTimeKind.Local).AddTicks(5819) });

            migrationBuilder.UpdateData(
                table: "Reservation",
                keyColumn: "ReservationId",
                keyValue: 4,
                columns: new[] { "PickupDate", "ReservationDate" },
                values: new object[] { new DateTime(2024, 7, 4, 23, 43, 58, 684, DateTimeKind.Local).AddTicks(5821), new DateTime(2024, 6, 30, 23, 43, 58, 684, DateTimeKind.Local).AddTicks(5820) });

            migrationBuilder.UpdateData(
                table: "Reservation",
                keyColumn: "ReservationId",
                keyValue: 5,
                columns: new[] { "PickupDate", "ReservationDate" },
                values: new object[] { new DateTime(2024, 7, 5, 23, 43, 58, 684, DateTimeKind.Local).AddTicks(5822), new DateTime(2024, 6, 30, 23, 43, 58, 684, DateTimeKind.Local).AddTicks(5822) });

            migrationBuilder.UpdateData(
                table: "Reservation",
                keyColumn: "ReservationId",
                keyValue: 6,
                columns: new[] { "PickupDate", "ReservationDate" },
                values: new object[] { new DateTime(2024, 7, 6, 23, 43, 58, 684, DateTimeKind.Local).AddTicks(5824), new DateTime(2024, 6, 30, 23, 43, 58, 684, DateTimeKind.Local).AddTicks(5823) });

            migrationBuilder.InsertData(
                table: "UserLogins",
                columns: new[] { "UserId", "CreatedDate", "LastLoginDate", "PasswordHash", "Username" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 6, 30, 23, 43, 58, 684, DateTimeKind.Local).AddTicks(6607), new DateTime(2024, 6, 30, 23, 43, 58, 684, DateTimeKind.Local).AddTicks(6609), "admin", "admin" },
                    { 2, new DateTime(2024, 6, 30, 23, 43, 58, 684, DateTimeKind.Local).AddTicks(6610), new DateTime(2024, 6, 30, 23, 43, 58, 684, DateTimeKind.Local).AddTicks(6611), "123", "dat" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserLogins");

            migrationBuilder.UpdateData(
                table: "Loan",
                keyColumn: "LoanId",
                keyValue: 1,
                columns: new[] { "LoanDate", "ReturnDate" },
                values: new object[] { new DateTime(2024, 6, 26, 19, 9, 29, 504, DateTimeKind.Local).AddTicks(4092), new DateTime(2024, 7, 10, 19, 9, 29, 504, DateTimeKind.Local).AddTicks(4107) });

            migrationBuilder.UpdateData(
                table: "Loan",
                keyColumn: "LoanId",
                keyValue: 2,
                columns: new[] { "LoanDate", "ReturnDate" },
                values: new object[] { new DateTime(2024, 6, 26, 19, 9, 29, 504, DateTimeKind.Local).AddTicks(4116), new DateTime(2024, 7, 6, 19, 9, 29, 504, DateTimeKind.Local).AddTicks(4116) });

            migrationBuilder.UpdateData(
                table: "Loan",
                keyColumn: "LoanId",
                keyValue: 3,
                columns: new[] { "LoanDate", "ReturnDate" },
                values: new object[] { new DateTime(2024, 6, 26, 19, 9, 29, 504, DateTimeKind.Local).AddTicks(4117), new DateTime(2024, 7, 8, 19, 9, 29, 504, DateTimeKind.Local).AddTicks(4118) });

            migrationBuilder.UpdateData(
                table: "Loan",
                keyColumn: "LoanId",
                keyValue: 4,
                columns: new[] { "LoanDate", "ReturnDate" },
                values: new object[] { new DateTime(2024, 6, 26, 19, 9, 29, 504, DateTimeKind.Local).AddTicks(4119), new DateTime(2024, 7, 11, 19, 9, 29, 504, DateTimeKind.Local).AddTicks(4120) });

            migrationBuilder.UpdateData(
                table: "Loan",
                keyColumn: "LoanId",
                keyValue: 5,
                columns: new[] { "LoanDate", "ReturnDate" },
                values: new object[] { new DateTime(2024, 6, 26, 19, 9, 29, 504, DateTimeKind.Local).AddTicks(4121), new DateTime(2024, 7, 7, 19, 9, 29, 504, DateTimeKind.Local).AddTicks(4121) });

            migrationBuilder.UpdateData(
                table: "Loan",
                keyColumn: "LoanId",
                keyValue: 6,
                columns: new[] { "LoanDate", "ReturnDate" },
                values: new object[] { new DateTime(2024, 6, 26, 19, 9, 29, 504, DateTimeKind.Local).AddTicks(4122), new DateTime(2024, 7, 9, 19, 9, 29, 504, DateTimeKind.Local).AddTicks(4123) });

            migrationBuilder.UpdateData(
                table: "Reservation",
                keyColumn: "ReservationId",
                keyValue: 1,
                columns: new[] { "PickupDate", "ReservationDate" },
                values: new object[] { new DateTime(2024, 6, 28, 19, 9, 29, 504, DateTimeKind.Local).AddTicks(4145), new DateTime(2024, 6, 26, 19, 9, 29, 504, DateTimeKind.Local).AddTicks(4144) });

            migrationBuilder.UpdateData(
                table: "Reservation",
                keyColumn: "ReservationId",
                keyValue: 2,
                columns: new[] { "PickupDate", "ReservationDate" },
                values: new object[] { new DateTime(2024, 6, 27, 19, 9, 29, 504, DateTimeKind.Local).AddTicks(4147), new DateTime(2024, 6, 26, 19, 9, 29, 504, DateTimeKind.Local).AddTicks(4147) });

            migrationBuilder.UpdateData(
                table: "Reservation",
                keyColumn: "ReservationId",
                keyValue: 3,
                columns: new[] { "PickupDate", "ReservationDate" },
                values: new object[] { new DateTime(2024, 6, 29, 19, 9, 29, 504, DateTimeKind.Local).AddTicks(4149), new DateTime(2024, 6, 26, 19, 9, 29, 504, DateTimeKind.Local).AddTicks(4149) });

            migrationBuilder.UpdateData(
                table: "Reservation",
                keyColumn: "ReservationId",
                keyValue: 4,
                columns: new[] { "PickupDate", "ReservationDate" },
                values: new object[] { new DateTime(2024, 6, 30, 19, 9, 29, 504, DateTimeKind.Local).AddTicks(4151), new DateTime(2024, 6, 26, 19, 9, 29, 504, DateTimeKind.Local).AddTicks(4150) });

            migrationBuilder.UpdateData(
                table: "Reservation",
                keyColumn: "ReservationId",
                keyValue: 5,
                columns: new[] { "PickupDate", "ReservationDate" },
                values: new object[] { new DateTime(2024, 7, 1, 19, 9, 29, 504, DateTimeKind.Local).AddTicks(4152), new DateTime(2024, 6, 26, 19, 9, 29, 504, DateTimeKind.Local).AddTicks(4152) });

            migrationBuilder.UpdateData(
                table: "Reservation",
                keyColumn: "ReservationId",
                keyValue: 6,
                columns: new[] { "PickupDate", "ReservationDate" },
                values: new object[] { new DateTime(2024, 7, 2, 19, 9, 29, 504, DateTimeKind.Local).AddTicks(4154), new DateTime(2024, 6, 26, 19, 9, 29, 504, DateTimeKind.Local).AddTicks(4154) });
        }
    }
}
