namespace Syc.ScriptExecuter.Requests;

public class CreateScriptRequest
{
    public string[] Arguments { get; set; } = Array.Empty<string>();
    public string[] PackageSource { get; set; } = Array.Empty<string>();
    public bool Wait { get; set; }
    public bool Run { get; set; }
}
