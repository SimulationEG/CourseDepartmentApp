using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CourseDepartmentApp.Migrations
{
    /// <inheritdoc />
    public partial class SeedDepartmentsAndCourses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "Code", "CreatedAtUtc", "CreditHours", "Description", "IsActive", "Level", "MaxStudents", "PassingScore", "Price", "Title" },
                values: new object[,]
                {
                    { 1, "CS101", new DateTime(2026, 12, 24, 0, 0, 0, 0, DateTimeKind.Utc), 3m, "Basics of programming with C#.", true, (byte)1, 30, 60m, 1500m, "Introduction to Programming" },
                    { 2, "CS102", new DateTime(2026, 12, 24, 0, 0, 0, 0, DateTimeKind.Utc), 4m, "OOP concepts using C#.", true, (byte)1, 30, 60m, 2000m, "Object Oriented Programming" },
                    { 3, "CS103", new DateTime(2026, 12, 24, 0, 0, 0, 0, DateTimeKind.Utc), 3m, "Fundamental data structures.", true, (byte)2, 25, 50m, 1800m, "Data Structures" },
                    { 4, "CS104", new DateTime(2026, 12, 24, 0, 0, 0, 0, DateTimeKind.Utc), 4m, "Algorithm design and analysis.", true, (byte)2, 25, 60m, 2200m, "Algorithms" },
                    { 5, "CS105", new DateTime(2026, 12, 24, 0, 0, 0, 0, DateTimeKind.Utc), 3m, "SQL and relational databases.", true, (byte)1, 35, 50m, 1700m, "Database Fundamentals" },
                    { 6, "CS106", new DateTime(2026, 12, 24, 0, 0, 0, 0, DateTimeKind.Utc), 3m, "Advanced SQL Server queries.", true, (byte)2, 25, 60m, 1900m, "Advanced SQL" },
                    { 7, "CS107", new DateTime(2026, 12, 24, 0, 0, 0, 0, DateTimeKind.Utc), 4m, "Introduction to web development.", true, (byte)2, 30, 50m, 2500m, "Web Development" },
                    { 8, "CS108", new DateTime(2026, 12, 24, 0, 0, 0, 0, DateTimeKind.Utc), 4m, "Building APIs with ASP.NET Core.", true, (byte)3, 25, 60m, 3000m, "ASP.NET Core" },
                    { 9, "CS109", new DateTime(2026, 12, 24, 0, 0, 0, 0, DateTimeKind.Utc), 3m, "Software architecture principles.", true, (byte)3, 20, 60m, 2800m, "Software Architecture" },
                    { 10, "CS110", new DateTime(2026, 12, 24, 0, 0, 0, 0, DateTimeKind.Utc), 4m, "Scalable system design fundamentals.", true, (byte)3, 20, 60m, 3500m, "System Design" },
                    { 11, "IS101", new DateTime(2026, 12, 24, 0, 0, 0, 0, DateTimeKind.Utc), 3m, "How organizations use information systems.", true, (byte)1, 35, 60m, 1400m, "Information Systems Fundamentals" },
                    { 12, "SE201", new DateTime(2026, 12, 24, 0, 0, 0, 0, DateTimeKind.Utc), 3m, "Gathering and writing software requirements.", true, (byte)2, 25, 65m, 1700m, "Software Requirements" },
                    { 13, "SE301", new DateTime(2026, 12, 24, 0, 0, 0, 0, DateTimeKind.Utc), 3m, "Designing maintainable software systems.", true, (byte)3, 24, 65m, 2000m, "Software Architecture" },
                    { 14, "CY201", new DateTime(2026, 12, 24, 0, 0, 0, 0, DateTimeKind.Utc), 3m, "Protecting networks and systems.", true, (byte)2, 22, 70m, 2100m, "Network Security" },
                    { 15, "DS101", new DateTime(2026, 12, 24, 0, 0, 0, 0, DateTimeKind.Utc), 3m, "Data analysis and visualization basics.", true, (byte)1, 30, 60m, 1900m, "Introduction to Data Science" },
                    { 16, "AI301", new DateTime(2026, 12, 24, 0, 0, 0, 0, DateTimeKind.Utc), 3m, "Supervised learning fundamentals.", true, (byte)3, 20, 70m, 2400m, "Machine Learning Basics" },
                    { 17, "NW201", new DateTime(2026, 12, 24, 0, 0, 0, 0, DateTimeKind.Utc), 3m, "TCP/IP, routing, and switching.", true, (byte)2, 26, 60m, 1800m, "Computer Networks" },
                    { 18, "MA101", new DateTime(2026, 12, 24, 0, 0, 0, 0, DateTimeKind.Utc), 4m, "Limits, derivatives, and integrals.", true, (byte)1, 40, 60m, 1200m, "Calculus I" },
                    { 19, "MA201", new DateTime(2026, 12, 24, 0, 0, 0, 0, DateTimeKind.Utc), 3m, "Matrices, vectors, and linear systems.", true, (byte)2, 35, 60m, 1300m, "Linear Algebra" },
                    { 20, "BA101", new DateTime(2026, 12, 24, 0, 0, 0, 0, DateTimeKind.Utc), 3m, "Planning, organizing, and leading teams.", true, (byte)1, 40, 60m, 1100m, "Principles of Management" },
                    { 21, "AC101", new DateTime(2026, 12, 24, 0, 0, 0, 0, DateTimeKind.Utc), 3m, "Financial statements and bookkeeping.", true, (byte)1, 30, 60m, 1350m, "Financial Accounting" },
                    { 22, "MK201", new DateTime(2026, 12, 24, 0, 0, 0, 0, DateTimeKind.Utc), 3m, "Online channels and campaign basics.", true, (byte)2, 28, 60m, 1450m, "Digital Marketing" },
                    { 23, "EN101", new DateTime(2026, 12, 24, 0, 0, 0, 0, DateTimeKind.Utc), 2m, "Reading and writing for university study.", true, (byte)1, 25, 60m, 900m, "Academic English" },
                    { 24, "GD101", new DateTime(2026, 12, 24, 0, 0, 0, 0, DateTimeKind.Utc), 3m, "Typography, color, and layout.", true, (byte)1, 20, 60m, 1600m, "Visual Design Basics" },
                    { 25, "EE201", new DateTime(2026, 12, 24, 0, 0, 0, 0, DateTimeKind.Utc), 4m, "DC and AC circuit fundamentals.", true, (byte)2, 24, 65m, 1750m, "Circuit Analysis" },
                    { 26, "MD101", new DateTime(2026, 12, 24, 0, 0, 0, 0, DateTimeKind.Utc), 4m, "Introduction to body systems.", true, (byte)1, 30, 70m, 2600m, "Human Anatomy" },
                    { 27, "LW101", new DateTime(2026, 12, 24, 0, 0, 0, 0, DateTimeKind.Utc), 3m, "Legal systems and basic legal concepts.", true, (byte)1, 35, 60m, 1500m, "Introduction to Law" }
                });

            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "Id", "Code", "IsDeleted", "Name" },
                values: new object[,]
                {
                    { 1, 101, false, "Computer Science" },
                    { 2, 102, false, "Information Systems" },
                    { 3, 103, false, "Software Engineering" },
                    { 4, 104, false, "Cybersecurity" },
                    { 5, 105, false, "Data Science" },
                    { 6, 106, false, "Artificial Intelligence" },
                    { 7, 107, false, "Networks" },
                    { 8, 108, false, "Mathematics" },
                    { 9, 109, false, "Physics" },
                    { 10, 110, false, "Business Administration" },
                    { 11, 111, false, "Accounting" },
                    { 12, 112, false, "Marketing" },
                    { 13, 113, false, "English" },
                    { 14, 114, false, "Graphic Design" },
                    { 15, 115, false, "Electrical Engineering" },
                    { 16, 116, false, "Mechanical Engineering" },
                    { 17, 117, false, "Civil Engineering" },
                    { 18, 118, false, "Medicine" },
                    { 19, 119, false, "Pharmacy" },
                    { 20, 120, false, "Law" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 20);
        }
    }
}
