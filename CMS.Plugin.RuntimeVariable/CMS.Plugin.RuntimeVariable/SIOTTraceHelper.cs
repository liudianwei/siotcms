namespace CMS.Plugin.RuntimeVariable;

internal static class SIOTTraceHelper
{
	public static readonly SimpleLruCache<string> traceLru = new SimpleLruCache<string>(10000);
}
