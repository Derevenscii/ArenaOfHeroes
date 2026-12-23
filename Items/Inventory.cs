namespace ArenaOfHeroes.Items;

public class Inventory
{
    private readonly List<IUsable> _items = new();
    public int Capacity { get; }
    public IReadOnlyList<IUsable> Items => _items.AsReadOnly();
    public int Count => _items.Count;

    public Inventory(int capacity = 6)
    {
        Capacity = capacity;
    }

    public bool TryAdd(IUsable item)
    {
        if (_items.Count >= Capacity) return false;
        _items.Add(item);
        return true;
    }

    public IUsable? TakeAt(int index)
    {
        if (index < 0 || index >= _items.Count) return null;
        var item = _items[index];
        _items.RemoveAt(index);
        return item;
    }
}
