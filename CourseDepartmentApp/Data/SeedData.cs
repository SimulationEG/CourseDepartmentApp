using CourseDepartmentApp.Entities;

namespace CourseDepartmentApp.Data;

// HasData needs fixed values: explicit Ids and a constant date.
// A changing value such as DateTime.UtcNow would make EF see a model change every time.
public static class SeedData
{
    private static readonly DateTime CreatedAt = new(2026, 12, 24, 0, 0, 0, DateTimeKind.Utc);

    public static Department[] Departments =>
    [
        new() { Id = 1, Name = "Computer Science", Code = 101 },
        new() { Id = 2, Name = "Information Systems", Code = 102 },
        new() { Id = 3, Name = "Software Engineering", Code = 103 },
        new() { Id = 4, Name = "Cybersecurity", Code = 104 },
        new() { Id = 5, Name = "Data Science", Code = 105 },
        new() { Id = 6, Name = "Artificial Intelligence", Code = 106 },
        new() { Id = 7, Name = "Networks", Code = 107 },
        new() { Id = 8, Name = "Mathematics", Code = 108 },
        new() { Id = 9, Name = "Physics", Code = 109 },
        new() { Id = 10, Name = "Business Administration", Code = 110 },
        new() { Id = 11, Name = "Accounting", Code = 111 },
        new() { Id = 12, Name = "Marketing", Code = 112 },
        new() { Id = 13, Name = "English", Code = 113 },
        new() { Id = 14, Name = "Graphic Design", Code = 114 },
        new() { Id = 15, Name = "Electrical Engineering", Code = 115 },
        new() { Id = 16, Name = "Mechanical Engineering", Code = 116 },
        new() { Id = 17, Name = "Civil Engineering", Code = 117 },
        new() { Id = 18, Name = "Medicine", Code = 118 },
        new() { Id = 19, Name = "Pharmacy", Code = 119 },
        new() { Id = 20, Name = "Law", Code = 120 }
    ];

    public static Course[] Courses =>
    [
        Course(1, "CS101", "Introduction to Programming", "Basics of programming with C#.", 3, 60, 1500, CourseLevel.Beginner, 30),
        Course(2, "CS102", "Object Oriented Programming", "OOP concepts using C#.", 4, 60, 2000, CourseLevel.Beginner, 30),
        Course(3, "CS103", "Data Structures", "Fundamental data structures.", 3, 50, 1800, CourseLevel.Itermediate, 25),
        Course(4, "CS104", "Algorithms", "Algorithm design and analysis.", 4, 60, 2200, CourseLevel.Itermediate, 25),
        Course(5, "CS105", "Database Fundamentals", "SQL and relational databases.", 3, 50, 1700, CourseLevel.Beginner, 35),
        Course(6, "CS106", "Advanced SQL", "Advanced SQL Server queries.", 3, 60, 1900, CourseLevel.Itermediate, 25),
        Course(7, "CS107", "Web Development", "Introduction to web development.", 4, 50, 2500, CourseLevel.Itermediate, 30),
        Course(8, "CS108", "ASP.NET Core", "Building APIs with ASP.NET Core.", 4, 60, 3000, CourseLevel.Advanced, 25),
        Course(9, "CS109", "Software Architecture", "Software architecture principles.", 3, 60, 2800, CourseLevel.Advanced, 20),
        Course(10, "CS110", "System Design", "Scalable system design fundamentals.", 4, 60, 3500, CourseLevel.Advanced, 20),
        Course(11, "IS101", "Information Systems Fundamentals", "How organizations use information systems.", 3, 60, 1400, CourseLevel.Beginner, 35),
        Course(12, "SE201", "Software Requirements", "Gathering and writing software requirements.", 3, 65, 1700, CourseLevel.Itermediate, 25),
        Course(13, "SE301", "Software Architecture", "Designing maintainable software systems.", 3, 65, 2000, CourseLevel.Advanced, 24),
        Course(14, "CY201", "Network Security", "Protecting networks and systems.", 3, 70, 2100, CourseLevel.Itermediate, 22),
        Course(15, "DS101", "Introduction to Data Science", "Data analysis and visualization basics.", 3, 60, 1900, CourseLevel.Beginner, 30),
        Course(16, "AI301", "Machine Learning Basics", "Supervised learning fundamentals.", 3, 70, 2400, CourseLevel.Advanced, 20),
        Course(17, "NW201", "Computer Networks", "TCP/IP, routing, and switching.", 3, 60, 1800, CourseLevel.Itermediate, 26),
        Course(18, "MA101", "Calculus I", "Limits, derivatives, and integrals.", 4, 60, 1200, CourseLevel.Beginner, 40),
        Course(19, "MA201", "Linear Algebra", "Matrices, vectors, and linear systems.", 3, 60, 1300, CourseLevel.Itermediate, 35),
        Course(20, "BA101", "Principles of Management", "Planning, organizing, and leading teams.", 3, 60, 1100, CourseLevel.Beginner, 40),
        Course(21, "AC101", "Financial Accounting", "Financial statements and bookkeeping.", 3, 60, 1350, CourseLevel.Beginner, 30),
        Course(22, "MK201", "Digital Marketing", "Online channels and campaign basics.", 3, 60, 1450, CourseLevel.Itermediate, 28),
        Course(23, "EN101", "Academic English", "Reading and writing for university study.", 2, 60, 900, CourseLevel.Beginner, 25),
        Course(24, "GD101", "Visual Design Basics", "Typography, color, and layout.", 3, 60, 1600, CourseLevel.Beginner, 20),
        Course(25, "EE201", "Circuit Analysis", "DC and AC circuit fundamentals.", 4, 65, 1750, CourseLevel.Itermediate, 24),
        Course(26, "MD101", "Human Anatomy", "Introduction to body systems.", 4, 70, 2600, CourseLevel.Beginner, 30),
        Course(27, "LW101", "Introduction to Law", "Legal systems and basic legal concepts.", 3, 60, 1500, CourseLevel.Beginner, 35)
    ];

    private static Course Course(
        int id,
        string code,
        string title,
        string description,
        decimal creditHours,
        decimal passingScore,
        decimal price,
        CourseLevel level,
        int maxStudents) => new()
    {
        Id = id,
        Code = code,
        Title = title,
        Description = description,
        CreditHours = creditHours,
        PassingScore = passingScore,
        Price = price,
        Level = level,
        MaxStudents = maxStudents,
        IsActive = true,
        CreatedAtUtc = CreatedAt
    };
}
