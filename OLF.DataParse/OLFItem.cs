using System;
using System.Collections.Generic;

namespace OLF;

internal class OLFItem
{
    public string? RawFileName { get; set; }

    public string? RawFilePath { get; set; }

    public DateTime LeftActivityTime { get; set; }

    public DateTime RightActivityTime { get; set; }

    public string? TreeFileName { get; set; }

    public string? MetricFileName { get; set; }

    public string? ExceptionFileName { get; set; }

    public string? ThreadStackFileName { get; set; }

    public int ActivityCount { get; set; }

    public int MetricCount { get; set; }

    public int ExceptionCount { get; set; }

    public int ActivityFailCount { get; set; }

    public List<CounterItem>? Counters { get; set; }
}
