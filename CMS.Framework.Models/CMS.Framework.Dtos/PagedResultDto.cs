using System.Collections.Generic;

namespace CMS.Framework.Dtos;

public class PagedResultDto<T>
{
	public long TotalCount { get; set; }

	public List<T> Items { get; set; } = new List<T>();
}
