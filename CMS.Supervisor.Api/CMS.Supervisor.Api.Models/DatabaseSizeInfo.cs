using System.Collections.Generic;
using System.Linq;

namespace CMS.Supervisor.Api.Models;

public class DatabaseSizeInfo
{
	public List<DatabaseSizeInfoItem> Items { get; set; }

	public long? Free { get; set; }

	public long Total
	{
		get
		{
			if (Items == null)
			{
				return 0L;
			}
			return Items.Sum((DatabaseSizeInfoItem x) => x.Size);
		}
	}
}
