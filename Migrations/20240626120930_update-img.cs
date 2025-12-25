using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Project_Prn212.Migrations
{
    /// <inheritdoc />
    public partial class updateimg : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Img",
                table: "Book",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Book",
                keyColumn: "BookId",
                keyValue: 1,
                column: "Img",
                value: "img/1.jpg");

            migrationBuilder.UpdateData(
                table: "Book",
                keyColumn: "BookId",
                keyValue: 2,
                column: "Img",
                value: "img/2.jpg");

            migrationBuilder.UpdateData(
                table: "Book",
                keyColumn: "BookId",
                keyValue: 3,
                column: "Img",
                value: "img/3.jpg");

            migrationBuilder.UpdateData(
                table: "Book",
                keyColumn: "BookId",
                keyValue: 4,
                column: "Img",
                value: "img/4.jpg");

            migrationBuilder.UpdateData(
                table: "Book",
                keyColumn: "BookId",
                keyValue: 5,
                column: "Img",
                value: "img/5.jpg");

            migrationBuilder.UpdateData(
                table: "Book",
                keyColumn: "BookId",
                keyValue: 6,
                column: "Img",
                value: "img/6.jpg");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Img",
                table: "Book");

            migrationBuilder.UpdateData(
                table: "Loan",
                keyColumn: "LoanId",
                keyValue: 1,
                columns: new[] { "LoanDate", "ReturnDate" },
                values: new object[] { new DateTime(2024, 6, 24, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9664), new DateTime(2024, 7, 8, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9676) });

            migrationBuilder.UpdateData(
                table: "Loan",
                keyColumn: "LoanId",
                keyValue: 2,
                columns: new[] { "LoanDate", "ReturnDate" },
                values: new object[] { new DateTime(2024, 6, 24, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9682), new DateTime(2024, 7, 4, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9683) });

            migrationBuilder.UpdateData(
                table: "Loan",
                keyColumn: "LoanId",
                keyValue: 3,
                columns: new[] { "LoanDate", "ReturnDate" },
                values: new object[] { new DateTime(2024, 6, 24, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9684), new DateTime(2024, 7, 6, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9685) });

            migrationBuilder.UpdateData(
                table: "Loan",
                keyColumn: "LoanId",
                keyValue: 4,
                columns: new[] { "LoanDate", "ReturnDate" },
                values: new object[] { new DateTime(2024, 6, 24, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9690), new DateTime(2024, 7, 9, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9690) });

            migrationBuilder.UpdateData(
                table: "Loan",
                keyColumn: "LoanId",
                keyValue: 5,
                columns: new[] { "LoanDate", "ReturnDate" },
                values: new object[] { new DateTime(2024, 6, 24, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9691), new DateTime(2024, 7, 5, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9691) });

            migrationBuilder.UpdateData(
                table: "Loan",
                keyColumn: "LoanId",
                keyValue: 6,
                columns: new[] { "LoanDate", "ReturnDate" },
                values: new object[] { new DateTime(2024, 6, 24, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9693), new DateTime(2024, 7, 7, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9693) });

            migrationBuilder.UpdateData(
                table: "Reservation",
                keyColumn: "ReservationId",
                keyValue: 1,
                columns: new[] { "PickupDate", "ReservationDate" },
                values: new object[] { new DateTime(2024, 6, 26, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9712), new DateTime(2024, 6, 24, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9711) });

            migrationBuilder.UpdateData(
                table: "Reservation",
                keyColumn: "ReservationId",
                keyValue: 2,
                columns: new[] { "PickupDate", "ReservationDate" },
                values: new object[] { new DateTime(2024, 6, 25, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9713), new DateTime(2024, 6, 24, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9713) });

            migrationBuilder.UpdateData(
                table: "Reservation",
                keyColumn: "ReservationId",
                keyValue: 3,
                columns: new[] { "PickupDate", "ReservationDate" },
                values: new object[] { new DateTime(2024, 6, 27, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9715), new DateTime(2024, 6, 24, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9714) });

            migrationBuilder.UpdateData(
                table: "Reservation",
                keyColumn: "ReservationId",
                keyValue: 4,
                columns: new[] { "PickupDate", "ReservationDate" },
                values: new object[] { new DateTime(2024, 6, 28, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9716), new DateTime(2024, 6, 24, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9716) });

            migrationBuilder.UpdateData(
                table: "Reservation",
                keyColumn: "ReservationId",
                keyValue: 5,
                columns: new[] { "PickupDate", "ReservationDate" },
                values: new object[] { new DateTime(2024, 6, 29, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9718), new DateTime(2024, 6, 24, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9717) });

            migrationBuilder.UpdateData(
                table: "Reservation",
                keyColumn: "ReservationId",
                keyValue: 6,
                columns: new[] { "PickupDate", "ReservationDate" },
                values: new object[] { new DateTime(2024, 6, 30, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9719), new DateTime(2024, 6, 24, 1, 27, 8, 775, DateTimeKind.Local).AddTicks(9719) });
        }
    }
}
