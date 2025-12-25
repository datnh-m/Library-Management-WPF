using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Project_Prn212.Migrations
{
    /// <inheritdoc />
    public partial class update01 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Loan",
                keyColumn: "LoanId",
                keyValue: 1,
                columns: new[] { "LoanDate", "ReturnDate" },
                values: new object[] { new DateTime(2024, 7, 1, 14, 17, 23, 408, DateTimeKind.Local).AddTicks(8750), new DateTime(2024, 7, 15, 14, 17, 23, 408, DateTimeKind.Local).AddTicks(8766) });

            migrationBuilder.UpdateData(
                table: "Loan",
                keyColumn: "LoanId",
                keyValue: 2,
                columns: new[] { "LoanDate", "ReturnDate" },
                values: new object[] { new DateTime(2024, 7, 1, 14, 17, 23, 408, DateTimeKind.Local).AddTicks(8774), new DateTime(2024, 7, 11, 14, 17, 23, 408, DateTimeKind.Local).AddTicks(8774) });

            migrationBuilder.UpdateData(
                table: "Loan",
                keyColumn: "LoanId",
                keyValue: 3,
                columns: new[] { "LoanDate", "ReturnDate" },
                values: new object[] { new DateTime(2024, 7, 1, 14, 17, 23, 408, DateTimeKind.Local).AddTicks(8775), new DateTime(2024, 7, 13, 14, 17, 23, 408, DateTimeKind.Local).AddTicks(8776) });

            migrationBuilder.UpdateData(
                table: "Loan",
                keyColumn: "LoanId",
                keyValue: 4,
                columns: new[] { "LoanDate", "ReturnDate" },
                values: new object[] { new DateTime(2024, 7, 1, 14, 17, 23, 408, DateTimeKind.Local).AddTicks(8777), new DateTime(2024, 7, 16, 14, 17, 23, 408, DateTimeKind.Local).AddTicks(8778) });

            migrationBuilder.UpdateData(
                table: "Loan",
                keyColumn: "LoanId",
                keyValue: 5,
                columns: new[] { "LoanDate", "ReturnDate" },
                values: new object[] { new DateTime(2024, 7, 1, 14, 17, 23, 408, DateTimeKind.Local).AddTicks(8779), new DateTime(2024, 7, 12, 14, 17, 23, 408, DateTimeKind.Local).AddTicks(8779) });

            migrationBuilder.UpdateData(
                table: "Loan",
                keyColumn: "LoanId",
                keyValue: 6,
                columns: new[] { "LoanDate", "ReturnDate" },
                values: new object[] { new DateTime(2024, 7, 1, 14, 17, 23, 408, DateTimeKind.Local).AddTicks(8780), new DateTime(2024, 7, 14, 14, 17, 23, 408, DateTimeKind.Local).AddTicks(8781) });

            migrationBuilder.UpdateData(
                table: "Reservation",
                keyColumn: "ReservationId",
                keyValue: 1,
                columns: new[] { "PickupDate", "ReservationDate" },
                values: new object[] { new DateTime(2024, 7, 3, 14, 17, 23, 408, DateTimeKind.Local).AddTicks(8799), new DateTime(2024, 7, 1, 14, 17, 23, 408, DateTimeKind.Local).AddTicks(8798) });

            migrationBuilder.UpdateData(
                table: "Reservation",
                keyColumn: "ReservationId",
                keyValue: 2,
                columns: new[] { "PickupDate", "ReservationDate" },
                values: new object[] { new DateTime(2024, 7, 2, 14, 17, 23, 408, DateTimeKind.Local).AddTicks(8801), new DateTime(2024, 7, 1, 14, 17, 23, 408, DateTimeKind.Local).AddTicks(8800) });

            migrationBuilder.UpdateData(
                table: "Reservation",
                keyColumn: "ReservationId",
                keyValue: 3,
                columns: new[] { "PickupDate", "ReservationDate" },
                values: new object[] { new DateTime(2024, 7, 4, 14, 17, 23, 408, DateTimeKind.Local).AddTicks(8803), new DateTime(2024, 7, 1, 14, 17, 23, 408, DateTimeKind.Local).AddTicks(8802) });

            migrationBuilder.UpdateData(
                table: "Reservation",
                keyColumn: "ReservationId",
                keyValue: 4,
                columns: new[] { "PickupDate", "ReservationDate" },
                values: new object[] { new DateTime(2024, 7, 5, 14, 17, 23, 408, DateTimeKind.Local).AddTicks(8804), new DateTime(2024, 7, 1, 14, 17, 23, 408, DateTimeKind.Local).AddTicks(8804) });

            migrationBuilder.UpdateData(
                table: "Reservation",
                keyColumn: "ReservationId",
                keyValue: 5,
                columns: new[] { "PickupDate", "ReservationDate" },
                values: new object[] { new DateTime(2024, 7, 6, 14, 17, 23, 408, DateTimeKind.Local).AddTicks(8806), new DateTime(2024, 7, 1, 14, 17, 23, 408, DateTimeKind.Local).AddTicks(8805) });

            migrationBuilder.UpdateData(
                table: "Reservation",
                keyColumn: "ReservationId",
                keyValue: 6,
                columns: new[] { "PickupDate", "ReservationDate" },
                values: new object[] { new DateTime(2024, 7, 7, 14, 17, 23, 408, DateTimeKind.Local).AddTicks(8807), new DateTime(2024, 7, 1, 14, 17, 23, 408, DateTimeKind.Local).AddTicks(8807) });

            migrationBuilder.UpdateData(
                table: "UserLogins",
                keyColumn: "UserId",
                keyValue: 1,
                columns: new[] { "CreatedDate", "LastLoginDate" },
                values: new object[] { new DateTime(2024, 7, 1, 14, 17, 23, 408, DateTimeKind.Local).AddTicks(9506), new DateTime(2024, 7, 1, 14, 17, 23, 408, DateTimeKind.Local).AddTicks(9509) });

            migrationBuilder.UpdateData(
                table: "UserLogins",
                keyColumn: "UserId",
                keyValue: 2,
                columns: new[] { "CreatedDate", "LastLoginDate" },
                values: new object[] { new DateTime(2024, 7, 1, 14, 17, 23, 408, DateTimeKind.Local).AddTicks(9510), new DateTime(2024, 7, 1, 14, 17, 23, 408, DateTimeKind.Local).AddTicks(9510) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.UpdateData(
                table: "UserLogins",
                keyColumn: "UserId",
                keyValue: 1,
                columns: new[] { "CreatedDate", "LastLoginDate" },
                values: new object[] { new DateTime(2024, 6, 30, 23, 43, 58, 684, DateTimeKind.Local).AddTicks(6607), new DateTime(2024, 6, 30, 23, 43, 58, 684, DateTimeKind.Local).AddTicks(6609) });

            migrationBuilder.UpdateData(
                table: "UserLogins",
                keyColumn: "UserId",
                keyValue: 2,
                columns: new[] { "CreatedDate", "LastLoginDate" },
                values: new object[] { new DateTime(2024, 6, 30, 23, 43, 58, 684, DateTimeKind.Local).AddTicks(6610), new DateTime(2024, 6, 30, 23, 43, 58, 684, DateTimeKind.Local).AddTicks(6611) });
        }
    }
}
