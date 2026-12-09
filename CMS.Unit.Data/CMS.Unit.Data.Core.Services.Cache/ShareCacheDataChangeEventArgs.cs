using System;
using System.Collections.Generic;

namespace CMS.Unit.Data.Core.Services.Cache;

public class ShareCacheDataChangeEventArgs<T> : EventArgs
{
	public List<T> Data { get; private set; }

	public NotifyType NotifyType { get; protected set; }

	public ShareCacheDataChangeEventArgs(List<T> data, NotifyType notifyType)
	{
		Data = data;
		NotifyType = notifyType;
	}
}
