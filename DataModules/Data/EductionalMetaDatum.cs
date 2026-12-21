using System;
using System.Collections.Generic;

namespace DataModules.Data;

public partial class EductionalMetaDatum
{
    public int Id { get; set; }

    public string InstutionName { get; set; } = null!;

    public string Wilaya { get; set; } = null!;

    public string Semester { get; set; } = null!;

    public string Year { get; set; } = null!;

    public string Subject { get; set; } = null!;

    public string DefaultExportNameFile { get; set; } = null!;
}
