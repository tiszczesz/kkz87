using System;

namespace cw10_models.Models;

public class Student
{
    public int Id { get; set; }
    public string Firstname { get; set; }
    public string Lastname { get; set; }
    public int DepartmentId { get; set; }
    public int Age { get; set; }
}
