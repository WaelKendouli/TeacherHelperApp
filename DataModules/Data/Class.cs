using System;
using System.Collections.Generic;

namespace DataModules.Data;

public partial class Class
{
    public int Id { get; set; }

    public string ClassName { get; set; } = null!;

    public string Level { get; set; } = null!;

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
