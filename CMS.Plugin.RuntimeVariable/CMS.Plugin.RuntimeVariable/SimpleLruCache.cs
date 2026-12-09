using System;
using System.Collections.Generic;

namespace CMS.Plugin.RuntimeVariable;

public class SimpleLruCache<TKey> where TKey : notnull
{
	private const int MinimumCacheSize = 2;

	private readonly int _cacheSize;

	private readonly Dictionary<TKey, int> _data;

	private readonly TKey[] _keys;

	private readonly int[] _next;

	private readonly int[] _prev;

	private int _head = -1;

	private int _tail = -1;

	private int _freeHead;

	private int _count;

	private readonly object _lock = new object();

	public int Count
	{
		get
		{
			lock (_lock)
			{
				return _data.Count;
			}
		}
	}

	public SimpleLruCache(int capacity)
	{
		if (capacity < 2)
		{
			throw new ArgumentException("Cache size must be at least 2", "capacity");
		}
		_cacheSize = capacity;
		_data = new Dictionary<TKey, int>(capacity);
		_keys = new TKey[capacity];
		_next = new int[capacity];
		_prev = new int[capacity];
		for (int i = 0; i < capacity - 1; i++)
		{
			_next[i] = i + 1;
		}
		_next[capacity - 1] = -1;
		for (int j = 0; j < capacity; j++)
		{
			_prev[j] = -1;
		}
		_freeHead = 0;
		_count = 0;
	}

	public bool TryAdd(TKey key)
	{
		lock (_lock)
		{
			if (_data.ContainsKey(key))
			{
				return false;
			}
			AddItem(key);
			return true;
		}
	}

	public void AddOrUpdate(TKey key)
	{
		lock (_lock)
		{
			if (_data.TryGetValue(key, out var value))
			{
				MoveToHead(value);
			}
			else
			{
				AddItem(key);
			}
		}
	}

	public void Clear()
	{
		lock (_lock)
		{
			_data.Clear();
			_head = -1;
			_tail = -1;
			_count = 0;
			for (int i = 0; i < _cacheSize - 1; i++)
			{
				_next[i] = i + 1;
			}
			_next[_cacheSize - 1] = -1;
			for (int j = 0; j < _cacheSize; j++)
			{
				_keys[j] = default;
				_prev[j] = -1;
			}
			_freeHead = 0;
		}
	}

	public bool TryGetValue(TKey key)
	{
		lock (_lock)
		{
			return _data.ContainsKey(key);
		}
	}

	public bool Remove(TKey key)
	{
		lock (_lock)
		{
			if (_data.TryGetValue(key, out var value))
			{
				RemoveIndex(value);
				return true;
			}
			return false;
		}
	}

	public bool ContainsKey(TKey key)
	{
		lock (_lock)
		{
			return _data.ContainsKey(key);
		}
	}

	private void RemoveIndex(int index)
	{
		_data.Remove(_keys[index]);
		Unlink(index);
		Free(index);
	}

	private void AddItem(TKey key)
	{
		if (_count == _cacheSize)
		{
			int tail = _tail;
			if (tail >= 0)
			{
				_data.Remove(_keys[tail]);
				Unlink(tail);
				_keys[tail] = key;
				_data[key] = tail;
				LinkToHead(tail);
			}
		}
		else
		{
			int num = Allocate();
			_keys[num] = key;
			_data[key] = num;
			LinkToHead(num);
		}
	}

	private int Allocate()
	{
		int freeHead = _freeHead;
		_freeHead = _next[freeHead];
		_next[freeHead] = -1;
		_prev[freeHead] = -1;
		_count++;
		return freeHead;
	}

	private void Free(int index)
	{
		_keys[index] = default;
		_prev[index] = -1;
		_next[index] = _freeHead;
		_freeHead = index;
		_count--;
	}

	private void MoveToHead(int index)
	{
		if (index != _head)
		{
			Unlink(index);
			LinkToHead(index);
		}
	}

	private void Unlink(int index)
	{
		int num = _prev[index];
		int num2 = _next[index];
		if (num >= 0)
		{
			_next[num] = num2;
		}
		if (num2 >= 0)
		{
			_prev[num2] = num;
		}
		if (_head == index)
		{
			_head = num2;
		}
		if (_tail == index)
		{
			_tail = num;
		}
		_prev[index] = -1;
		_next[index] = -1;
	}

	private void LinkToHead(int index)
	{
		if (_head < 0)
		{
			_head = index;
			_tail = index;
			return;
		}
		_prev[_head] = index;
		_next[index] = _head;
		_prev[index] = -1;
		_head = index;
	}
}
