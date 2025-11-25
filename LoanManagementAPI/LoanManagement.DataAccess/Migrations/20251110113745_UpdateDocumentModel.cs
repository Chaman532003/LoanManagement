using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LoanManagement.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDocumentModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DefaultInterestRate",
                table: "LoanTypes",
                newName: "InterestRate");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "LoanTypes",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "LoanTypes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "MaxAmount",
                table: "LoanTypes",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "MinAmount",
                table: "LoanTypes",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "MinTenureMonths",
                table: "LoanTypes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "ProcessingFee",
                table: "LoanTypes",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "LoanTypes",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<int>(
                name: "LoanApplicationId",
                table: "Documents",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "FilePath",
                table: "Documents",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AddColumn<byte[]>(
                name: "DocumentData",
                table: "Documents",
                type: "varbinary(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Remarks",
                table: "Documents",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "Documents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "VerifiedAt",
                table: "Documents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "LoanTypes",
                keyColumn: "LoanTypeId",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Description", "InterestRate", "IsActive", "MaxAmount", "MinAmount", "MinTenureMonths", "ProcessingFee", "UpdatedAt" },
                values: new object[] { new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Quick personal loans for your immediate needs", 10.5m, true, 500000m, 10000m, 6, 1.5m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "LoanTypes",
                keyColumn: "LoanTypeId",
                keyValue: 2,
                columns: new[] { "CreatedAt", "Description", "InterestRate", "IsActive", "MaxAmount", "MaxTenureMonths", "MinAmount", "MinTenureMonths", "ProcessingFee", "UpdatedAt" },
                values: new object[] { new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Affordable home loans with flexible repayment options", 8.5m, true, 10000000m, 360, 500000m, 60, 0.5m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "LoanTypes",
                keyColumn: "LoanTypeId",
                keyValue: 3,
                columns: new[] { "CreatedAt", "Description", "InterestRate", "IsActive", "MaxAmount", "MinAmount", "MinTenureMonths", "ProcessingFee", "UpdatedAt" },
                values: new object[] { new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Drive your dream car with our competitive car loans", 9.0m, true, 2000000m, 100000m, 12, 1.0m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "LoanTypes",
                keyColumn: "LoanTypeId",
                keyValue: 4,
                columns: new[] { "CreatedAt", "Description", "InterestRate", "IsActive", "MaxAmount", "MaxTenureMonths", "MinAmount", "MinTenureMonths", "ProcessingFee", "UpdatedAt" },
                values: new object[] { new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Invest in your future with our education loans", 7.5m, true, 2000000m, 180, 50000m, 12, 0.5m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "LoanTypes",
                keyColumn: "LoanTypeId",
                keyValue: 5,
                columns: new[] { "CreatedAt", "Description", "InterestRate", "IsActive", "MaxAmount", "MaxTenureMonths", "MinAmount", "MinTenureMonths", "ProcessingFee", "UpdatedAt" },
                values: new object[] { new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Grow your business with our flexible business loans", 11.0m, true, 5000000m, 120, 100000m, 12, 2.0m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.CreateIndex(
                name: "IX_Documents_UserId",
                table: "Documents",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Documents_Users_UserId",
                table: "Documents",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Documents_Users_UserId",
                table: "Documents");

            migrationBuilder.DropIndex(
                name: "IX_Documents_UserId",
                table: "Documents");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "LoanTypes");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "LoanTypes");

            migrationBuilder.DropColumn(
                name: "MaxAmount",
                table: "LoanTypes");

            migrationBuilder.DropColumn(
                name: "MinAmount",
                table: "LoanTypes");

            migrationBuilder.DropColumn(
                name: "MinTenureMonths",
                table: "LoanTypes");

            migrationBuilder.DropColumn(
                name: "ProcessingFee",
                table: "LoanTypes");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "LoanTypes");

            migrationBuilder.DropColumn(
                name: "DocumentData",
                table: "Documents");

            migrationBuilder.DropColumn(
                name: "Remarks",
                table: "Documents");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Documents");

            migrationBuilder.DropColumn(
                name: "VerifiedAt",
                table: "Documents");

            migrationBuilder.RenameColumn(
                name: "InterestRate",
                table: "LoanTypes",
                newName: "DefaultInterestRate");

            migrationBuilder.AlterColumn<int>(
                name: "LoanApplicationId",
                table: "Documents",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FilePath",
                table: "Documents",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "LoanTypes",
                keyColumn: "LoanTypeId",
                keyValue: 1,
                columns: new[] { "DefaultInterestRate", "Description" },
                values: new object[] { 12.50m, "Unsecured personal loan for various needs" });

            migrationBuilder.UpdateData(
                table: "LoanTypes",
                keyColumn: "LoanTypeId",
                keyValue: 2,
                columns: new[] { "DefaultInterestRate", "Description", "MaxTenureMonths" },
                values: new object[] { 8.75m, "Secured loan for purchasing or constructing home", 240 });

            migrationBuilder.UpdateData(
                table: "LoanTypes",
                keyColumn: "LoanTypeId",
                keyValue: 3,
                columns: new[] { "DefaultInterestRate", "Description" },
                values: new object[] { 9.25m, "Secured loan for purchasing vehicles" });

            migrationBuilder.UpdateData(
                table: "LoanTypes",
                keyColumn: "LoanTypeId",
                keyValue: 4,
                columns: new[] { "DefaultInterestRate", "Description", "MaxTenureMonths" },
                values: new object[] { 10.50m, "Loan for educational expenses", 120 });

            migrationBuilder.UpdateData(
                table: "LoanTypes",
                keyColumn: "LoanTypeId",
                keyValue: 5,
                columns: new[] { "DefaultInterestRate", "Description", "MaxTenureMonths" },
                values: new object[] { 14.00m, "Loan for business purposes", 60 });
        }
    }
}
