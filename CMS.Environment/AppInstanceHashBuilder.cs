using System.Security.Cryptography;
using System.Text;

namespace CMS.Environment;

public class AppInstanceHashBuilder
{
    private readonly List<HashItemInfo> _hashItemInfos = new();

    public AppInstanceHashBuilder AddItem(HashItemInfo item)
    {
        _hashItemInfos.Add(item);
        return this;
    }

    public AppInstanceHashBuilder AddItems(IEnumerable<HashItemInfo> items)
    {
        _hashItemInfos.AddRange(items);
        return this;
    }

    public string Build()
    {
        var sb = new StringBuilder();
        foreach (var item in _hashItemInfos.OrderBy(x => x.Name, StringComparer.Ordinal))
        {
            sb.Append(item.Name).Append(':');
            foreach (var kv in item.Properties.OrderBy(x => x.Key, StringComparer.Ordinal))
            {
                sb.Append(kv.Key).Append('=').Append(kv.Value).Append(';');
            }
            sb.AppendLine();
        }
        return ComputeHash(sb.ToString());
    }

    private static string ComputeHash(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
