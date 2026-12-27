namespace CourseDepartmentApp.Entities;

public class Course
{
    public int Id { get; set; }

    public string Code { get; set; } = "";

    public string Title { get; set; } = "";

    public string? Description { get; set; }

    public decimal CreditHours { get; set; }

    public decimal PassingScore { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public decimal Price { get; set; }

    public CourseLevel Level { get; set; }

    public int MaxStudents { get; set; }
}

public enum CourseLevel : byte
{
    Beginner = 1,
    Itermediate = 2,
    Advanced = 3
}
