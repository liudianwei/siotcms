using System.Collections.Generic;

namespace CMS.Framework.DataPipline.Services;

public class DynamicExpressResultLastValueShareCache
{
	private Dictionary<string, object> _lockerMap = new Dictionary<string, object>();

	private Dictionary<string, int> _dataReferenceCountMap = new Dictionary<string, int>();

	private Dictionary<string, Dictionary<string, object>> _dataMap = new Dictionary<string, Dictionary<string, object>>();

	public void SetValue(string key, Dictionary<string, object> value)
	{
		lock (this)
		{
			if (_dataReferenceCountMap.ContainsKey(key))
			{
				_dataMap[key] = value;
			}
		}
	}

	public Dictionary<string, object> GetValue(string key)
	{
		if (_dataMap.TryGetValue(key, out Dictionary<string, object> value))
		{
			return value;
		}
		return new Dictionary<string, object>();
	}

	public object GetLocker(string key)
	{
		if (_lockerMap.TryGetValue(key, out object value))
		{
			return value;
		}
		throw new KeyNotFoundException(key);
	}

	public void ApplicationCahceKey(string key)
	{
		lock (this)
		{
			int value = 0;
			if (!_dataReferenceCountMap.TryGetValue(key, out value))
			{
				_lockerMap[key] = new object();
			}
			value = (_dataReferenceCountMap[key] = value + 1);
		}
	}

	public void ReleaseCahceKey(string key)
	{
		lock (this)
		{
			int value = 0;
			_dataReferenceCountMap.TryGetValue(key, out value);
			value = (_dataReferenceCountMap[key] = value - 1);
			if (value <= 0)
			{
				_lockerMap.Remove(key);
				_dataReferenceCountMap.Remove(key);
				_dataMap.Remove(key);
			}
		}
	}
}
