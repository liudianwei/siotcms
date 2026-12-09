namespace CMS.Environment;

public enum AppMode
{
    Server = 0,
    Editor = 1,
    Vision = 2
}

public class AppEnvironment
{
    public AppMode RunMode { get; set; }
    public string? SN { get; set; }
    public string? InstanceHash { get; set; }
    public long StartupTimestamp { get; set; }
}

public class HashItemInfo
{
    public string Name { get; set; } = string.Empty;
    public Dictionary<string, string> Properties { get; set; } = new();
}
