using System;
using System.Collections.Generic;

namespace OLF;

internal class CounterItem
{
    public string? Name { get; set; }

    public long Count { get; set; }

    public string? FileName { get; set; }

    public DateTime? StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    public List<string>? Columns { get; set; }
}
