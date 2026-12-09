using System;
using System.Collections;
using System.Collections.Generic;

namespace CMS.Unit.RuntimeValue.Expressions;

public class TimeTrackedDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable where TKey : notnull
{
	private readonly int _maxCapacity;

	private readonly Dictionary<TKey, TValue> _dictionary;

	private readonly SortedList<long, TKey> _timeTracker;

	public TValue this[TKey key]
	{
		get
		{
			if (TryGetValue(key, out var value))
			{
				return value;
			}
			throw new KeyNotFoundException();
		}
		set
		{
			Add(key, value);
		}
	}

	public int Count => _dictionary.Count;

	public bool IsReadOnly => false;

	public ICollection<TKey> Keys => _dictionary.Keys;

	public ICollection<TValue> Values => _dictionary.Values;

	public TimeTrackedDictionary(int maxCapacity)
	{
		if (maxCapacity <= 0)
		{
			throw new ArgumentOutOfRangeException("maxCapacity", "Maximum capacity must be greater than zero.");
		}
		_maxCapacity = maxCapacity;
		_dictionary = new Dictionary<TKey, TValue>();
		_timeTracker = new SortedList<long, TKey>();
	}

	public void Add(TKey key, TValue value)
	{
		if (key == null)
		{
			throw new ArgumentNullException("key");
		}
		if (_dictionary.ContainsKey(key))
		{
			Remove(key);
		}
		else if (_dictionary.Count >= _maxCapacity)
		{
			RemoveOldest();
		}
		_dictionary[key] = value;
		_timeTracker.Add(DateTime.Now.Ticks, key);
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		if (_dictionary.TryGetValue(key, out value))
		{
			UpdateTime(key);
			return true;
		}
		return false;
	}

	public bool ContainsKey(TKey key)
	{
		return _dictionary.ContainsKey(key);
	}

	public bool Remove(TKey key)
	{
		if (_dictionary.Remove(key))
		{
			RemoveTime(key);
			return true;
		}
		return false;
	}

	public void Clear()
	{
		_dictionary.Clear();
		_timeTracker.Clear();
	}

	public void Add(KeyValuePair<TKey, TValue> item)
	{
		Add(item.Key, item.Value);
	}

	public bool Contains(KeyValuePair<TKey, TValue> item)
	{
		return _dictionary.ContainsKey(item.Key);
	}

	public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
	{
		throw new NotImplementedException();
	}

	public bool Remove(KeyValuePair<TKey, TValue> item)
	{
		return Remove(item.Key);
	}

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		return _dictionary.GetEnumerator();
	}

	private void RemoveOldest()
	{
		long key = _timeTracker.Keys[0];
		TKey key2 = _timeTracker[key];
		_timeTracker.RemoveAt(0);
		_dictionary.Remove(key2);
	}

	private void UpdateTime(TKey key)
	{
		RemoveTime(key);
		_timeTracker.Add(DateTime.Now.Ticks, key);
	}

	private void RemoveTime(TKey key)
	{
		foreach (long key2 in _timeTracker.Keys)
		{
			TKey val = _timeTracker[key2];
			if (val != null && val.Equals(key))
			{
				_timeTracker.Remove(key2);
				break;
			}
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return _dictionary.GetEnumerator();
	}
}
