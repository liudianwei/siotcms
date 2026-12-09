using System.Collections;

namespace Syc.ScriptExecuter;

public class Node<TKey, TValue>
{
    public TValue Value;
    public TKey Key;
    public Node<TKey, TValue>? Next;
    public Node<TKey, TValue>? Previous;

    public Node(TKey key, TValue value)
    {
        Key = key;
        Value = value;
    }

    public override string ToString()
    {
        return $"Key:{Key} Data:{Value} Previous:{GetNodeSummary(Previous)} Next:{GetNodeSummary(Next)}";
    }

    private static string GetNodeSummary(Node<TKey, TValue>? node)
    {
        return node is null ? "Null" : "Set";
    }
}

public class LruCache<TKey, TValue> : IDisposable where TKey : notnull
{
    public const int DefaultCacheSize = 100;
    public const int MinimumCacheSize = 2;

    private readonly Dictionary<TKey, Node<TKey, TValue>> data;
    private Node<TKey, TValue>? head;
    private Node<TKey, TValue>? tail;
    private readonly int cacheSize;
    private readonly object locker = new();

    public int Count
    {
        get
        {
            lock (locker)
            {
                return data.Count;
            }
        }
    }

    public int Capacity => cacheSize;
    public bool IsReadOnly => false;

    public LruCache(int capacity = DefaultCacheSize)
    {
        if (capacity < MinimumCacheSize)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), "Cache size must be at least 2");
        }

        cacheSize = capacity;
        data = new Dictionary<TKey, Node<TKey, TValue>>(capacity);
    }

    public TValue this[TKey key]
    {
        get
        {
            if (TryGetValue(key, out var value))
            {
                return value!;
            }
            throw new KeyNotFoundException(key.ToString());
        }
        set => AddOrUpdate(key, value);
    }

    public void RemoveWhen(Func<TKey, TValue, bool> predicate)
    {
        lock (locker)
        {
            var keysToRemove = new List<TKey>();
            foreach (var kv in data)
            {
                if (predicate(kv.Key, kv.Value.Value))
                {
                    keysToRemove.Add(kv.Key);
                }
            }

            foreach (var key in keysToRemove)
            {
                if (data.TryGetValue(key, out var node))
                {
                    RemoveNodeFromList(node);
                    data.Remove(key);
                    DisposeValue(node.Value);
                }
            }
        }
    }

    public TValue AddOrUpdate(TKey key, Func<TKey, TValue> dataFun)
    {
        lock (locker)
        {
            var value = dataFun(key);
            if (data.TryGetValue(key, out var node))
            {
                node.Value = value;
                MoveNodeUp(node);
                return value;
            }

            AddItem(key, value);
            return value;
        }
    }

    public TValue GetOrAdd(TKey key, Func<TKey, TValue> dataFun)
    {
        lock (locker)
        {
            if (data.TryGetValue(key, out var node))
            {
                MoveNodeUp(node);
                return node.Value;
            }

            var value = dataFun(key);
            AddItem(key, value);
            return value;
        }
    }

    public TValue AddOrUpdate(TKey key, TValue value)
    {
        lock (locker)
        {
            if (data.TryGetValue(key, out var node))
            {
                node.Value = value;
                MoveNodeUp(node);
                return value;
            }

            AddItem(key, value);
            return value;
        }
    }

    public bool TryPeek(TKey key, out TValue? value)
    {
        lock (locker)
        {
            if (data.TryGetValue(key, out var node))
            {
                value = node.Value;
                return true;
            }
            value = default;
            return false;
        }
    }

    public bool TryGetValue(TKey key, out TValue? value)
    {
        lock (locker)
        {
            if (data.TryGetValue(key, out var node))
            {
                MoveNodeUp(node);
                value = node.Value;
                return true;
            }
            value = default;
            return false;
        }
    }

    public bool Remove(TKey key)
    {
        lock (locker)
        {
            if (data.TryGetValue(key, out var node))
            {
                RemoveNodeFromList(node);
                data.Remove(key);
                DisposeValue(node.Value);
                return true;
            }
            return false;
        }
    }

    public bool ContainsKey(TKey key)
    {
        lock (locker)
        {
            return data.ContainsKey(key);
        }
    }

    public void Add(TKey key, TValue value)
    {
        lock (locker)
        {
            if (data.ContainsKey(key))
            {
                throw new ArgumentException("An item with the same key has already been added.", nameof(key));
            }
            AddItem(key, value);
        }
    }

    public void Add(KeyValuePair<TKey, TValue> item)
    {
        Add(item.Key, item.Value);
    }

    public void Clear()
    {
        lock (locker)
        {
            foreach (var kv in data)
            {
                DisposeValue(kv.Value.Value);
            }
            data.Clear();
            head = null;
            tail = null;
        }
    }

    private void AddItem(TKey key, TValue value)
    {
        lock (locker)
        {
            var node = new Node<TKey, TValue>(key, value);
            data[key] = node;
            if (head is null)
            {
                head = node;
                tail = node;
            }
            else
            {
                node.Next = head;
                head.Previous = node;
                head = node;
            }

            if (data.Count > cacheSize && tail is not null)
            {
                var oldTail = tail;
                RemoveNodeFromList(oldTail);
                data.Remove(oldTail.Key);
                DisposeValue(oldTail.Value);
            }
        }
    }

    private void MoveNodeUp(Node<TKey, TValue> node)
    {
        if (node == head)
        {
            return;
        }

        RemoveNodeFromList(node);
        node.Previous = null;
        node.Next = head;
        if (head is not null)
        {
            head.Previous = node;
        }
        head = node;
        tail ??= node;
    }

    private void RemoveNodeFromList(Node<TKey, TValue> node)
    {
        if (node.Previous is not null)
        {
            node.Previous.Next = node.Next;
        }
        else
        {
            head = node.Next;
        }

        if (node.Next is not null)
        {
            node.Next.Previous = node.Previous;
        }
        else
        {
            tail = node.Previous;
        }

        node.Previous = null;
        node.Next = null;
    }

    protected virtual void DisposeValue(TValue value)
    {
        if (value is IDisposable disposable)
        {
            disposable.Dispose();
        }
    }

    protected virtual void OnDisposed()
    {
    }

    public void Dispose()
    {
        Clear();
        OnDisposed();
        GC.SuppressFinalize(this);
    }
}
