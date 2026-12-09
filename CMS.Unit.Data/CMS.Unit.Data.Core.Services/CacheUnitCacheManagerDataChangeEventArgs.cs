using System;
using System.Collections.Generic;
using CMS.Unit.Data.Core.Services.Cache;

namespace CMS.Unit.Data.Core.Services;

public class CacheUnitCacheManagerDataChangeEventArgs<T> : EventArgs
{
	public string CacheInstanceID { get; private set; }

	public List<T> Data { get; private set; }

	public NotifyType NotifyType { get; protected set; }

	public CacheUnitCacheManagerDataChangeEventArgs(string cacheInstanceID, List<T> data, NotifyType notifyType)
	{
		CacheInstanceID = cacheInstanceID;
		Data = data;
		NotifyType = notifyType;
	}
}
