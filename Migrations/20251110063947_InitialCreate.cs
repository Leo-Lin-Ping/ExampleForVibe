using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyDashboardApp.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ClockInRecords",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    EmployeeNo = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    EmployeeName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Department = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    ClockInType = table.Column<int>(type: "INTEGER", nullable: false),
                    ClockInDateTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClockInRecords", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LeaveRecords",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    FormNo = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    EmployeeNo = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    EmployeeName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Department = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    LeaveType = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    StartDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    EndDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    LeaveDays = table.Column<decimal>(type: "decimal(18, 2)", nullable: false),
                    Reason = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    Status = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    ApprovalNote = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeaveRecords", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "LeaveRecords",
                columns: new[] { "Id", "ApprovalNote", "CreatedDate", "Department", "EmployeeName", "EmployeeNo", "EndDate", "FormNo", "LeaveDays", "LeaveType", "Reason", "StartDate", "Status", "UpdatedDate" },
                values: new object[] { new Guid("6a5f8b7c-a454-46ab-b94e-2a1abfd3d4a0"), null, new DateTime(2024, 10, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "資訊部", "張三", "E001", new DateTime(2024, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "L001", 1m, "病假", "感冒就醫", new DateTime(2024, 10, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "已核准", null });

            migrationBuilder.CreateIndex(
                name: "IX_ClockInRecords_ClockInDateTime",
                table: "ClockInRecords",
                column: "ClockInDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_ClockInRecords_EmployeeNo",
                table: "ClockInRecords",
                column: "EmployeeNo");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRecords_EmployeeNo",
                table: "LeaveRecords",
                column: "EmployeeNo");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRecords_FormNo",
                table: "LeaveRecords",
                column: "FormNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRecords_Status",
                table: "LeaveRecords",
                column: "Status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClockInRecords");

            migrationBuilder.DropTable(
                name: "LeaveRecords");
        }
    }
}
