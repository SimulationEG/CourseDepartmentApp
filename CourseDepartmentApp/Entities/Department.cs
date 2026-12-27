namespace CourseDepartmentApp.Entities;

public class Department
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int Code { get; set; }

    public bool IsDeleted { get; set; }
}
