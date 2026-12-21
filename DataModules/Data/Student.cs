using System;
using System.Collections.Generic;

namespace DataModules.Data;

public partial class Student
{
    public int Id { get; set; }

    public string? IdentificationNumber { get; set; }

    public string LastName { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public DateTime DateOfBirth { get; set; }

    public double ActivityEvaluationAvg { get; set; }

    public double TestMark { get; set; }

    public double ExamMark { get; set; }

    public string? Estimates { get; set; }

    public int ClassId { get; set; }

    public virtual Class Class { get; set; } = null!;
}
