using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentManagement.Web.Migrations;

/// <inheritdoc />
public partial class _20261219045619_AddConstraints : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Payments_Students_StudentId",
            table: "Payments");

        migrationBuilder.CreateIndex(
            name: "IX_Students_Email",
            table: "Students",
            column: "Email",
            unique: true);

        migrationBuilder.AddCheckConstraint(
            name: "CK_Students_Age",
            table: "Students",
            sql: "[Age] BETWEEN 5 AND 100");

        migrationBuilder.AddCheckConstraint(
            name: "CK_Payments_Amount",
            table: "Payments",
            sql: "[Amount] > 0");

        migrationBuilder.AddCheckConstraint(
            name: "CK_Courses_Duration",
            table: "Courses",
            sql: "[DurationInMonths] BETWEEN 1 AND 60");

        migrationBuilder.AddCheckConstraint(
            name: "CK_Courses_Fee",
            table: "Courses",
            sql: "[Fee] >= 0");

        migrationBuilder.AddForeignKey(
            name: "FK_Payments_Students_StudentId",
            table: "Payments",
            column: "StudentId",
            principalTable: "Students",
            principalColumn: "StudentId",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Payments_Students_StudentId",
            table: "Payments");

        migrationBuilder.DropIndex(
            name: "IX_Students_Email",
            table: "Students");

        migrationBuilder.DropCheckConstraint(
            name: "CK_Students_Age",
            table: "Students");

        migrationBuilder.DropCheckConstraint(
            name: "CK_Payments_Amount",
            table: "Payments");

        migrationBuilder.DropCheckConstraint(
            name: "CK_Courses_Duration",
            table: "Courses");

        migrationBuilder.DropCheckConstraint(
            name: "CK_Courses_Fee",
            table: "Courses");

        migrationBuilder.AddForeignKey(
            name: "FK_Payments_Students_StudentId",
            table: "Payments",
            column: "StudentId",
            principalTable: "Students",
            principalColumn: "StudentId",
            onDelete: ReferentialAction.Cascade);
    }
}
