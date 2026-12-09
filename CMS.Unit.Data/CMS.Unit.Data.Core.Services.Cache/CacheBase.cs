using System;

namespace CMS.Unit.Data.Core.Services.Cache;

public class CacheBase<T>
{
	public string ID { get; set; }

	public T CacheItem { get; set; }

	public DateTime Time { get; set; } = DateTime.Now;
}
