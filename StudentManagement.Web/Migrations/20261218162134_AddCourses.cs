using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentManagement.Web.Migrations;

/// <inheritdoc />
public partial class _20261218162134_AddCourses : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Courses",
            columns: table => new
            {
                CourseId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                Fee = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                DurationInMonths = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Courses", x => x.CourseId);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Courses_Name",
            table: "Courses",
            column: "Name",
            unique: true);

        migrationBuilder.AddColumn<int>(
            name: "CourseId",
            table: "Students",
            type: "int",
            nullable: true);

        // Carry existing data across: one course per distinct course name
        migrationBuilder.Sql(@"
            INSERT INTO Courses (Name, Description, Fee, DurationInMonths)
            SELECT Course, NULL, MAX(Fees), 6
            FROM Students
            GROUP BY Course;");

        migrationBuilder.Sql(@"
            UPDATE s
            SET s.CourseId = c.CourseId
            FROM Students s
            INNER JOIN Courses c ON c.Name = s.Course;");

        migrationBuilder.AlterColumn<int>(
            name: "CourseId",
            table: "Students",
            type: "int",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int",
            oldNullable: true);

        migrationBuilder.DropColumn(name: "Course", table: "Students");
        migrationBuilder.DropColumn(name: "Fees", table: "Students");

        migrationBuilder.CreateIndex(
            name: "IX_Students_CourseId",
            table: "Students",
            column: "CourseId");

        migrationBuilder.AddForeignKey(
            name: "FK_Students_Courses_CourseId",
            table: "Students",
            column: "CourseId",
            principalTable: "Courses",
            principalColumn: "CourseId",
            onDelete: ReferentialAction.Restrict);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(name: "FK_Students_Courses_CourseId", table: "Students");
        migrationBuilder.DropIndex(name: "IX_Students_CourseId", table: "Students");

        migrationBuilder.AddColumn<string>(
            name: "Course",
            table: "Students",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<decimal>(
            name: "Fees",
            table: "Students",
            type: "decimal(18,2)",
            precision: 18,
            scale: 2,
            nullable: false,
            defaultValue: 0m);

        migrationBuilder.Sql(@"
            UPDATE s
            SET s.Course = c.Name, s.Fees = c.Fee
            FROM Students s
            INNER JOIN Courses c ON c.CourseId = s.CourseId;");

        migrationBuilder.DropColumn(name: "CourseId", table: "Students");
        migrationBuilder.DropTable(name: "Courses");
    }
}
