namespace Syc.ScriptExecuter;

public class ServerAddressModel
{
    public IReadOnlyList<string> Addresses { get; init; } = Array.Empty<string>();
    public IReadOnlyList<string> RawAddresses { get; init; } = Array.Empty<string>();
    public IReadOnlyList<string> Maked { get; init; } = Array.Empty<string>();
}
