namespace CMS.Framework.DataPipline.Abstractions;

public interface IQueueCacheable
{
	int CurrentQueueLength { get; }
}
