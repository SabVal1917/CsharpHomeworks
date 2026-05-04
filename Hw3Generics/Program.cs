

Console.WriteLine("Первая задача:");
TestRepository();

Console.WriteLine("Вторая задача");
TestCollectionUtils();

Console.ReadLine();

static void TestRepository()
{
    var productRepo = new Repository<Product>();
    productRepo.Add(new Product { Id = 1, Name = "Ноутбук", Price = 1500 });
    productRepo.Add(new Product { Id = 2, Name = "Мышка", Price = 50 });
    productRepo.Add(new Product { Id = 3, Name = "Клавиатура", Price = 120 });

    Console.WriteLine($"Количество продуктов: {productRepo.Count}");

    var foundProduct = productRepo.GetById(2);
    Console.WriteLine($"Найден продукт по Id=2: {foundProduct?.Name}");

    var expensiveProducts = productRepo.Find(p => p.Price > 100);
    Console.WriteLine("Продукты дороже 100:");
    foreach (var p in expensiveProducts)
    {
        Console.WriteLine($"- {p.Name} ({p.Price}$)");
    }

    try
    {
        productRepo.Add(new Product { Id = 1, Name = "Дубликат", Price = 0 });
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"Ожидаемая ошибка при дубликате: {ex.Message}");
    }

    var userRepo = new Repository<User>();
    userRepo.Add(new User { Id = 10, Username = "admin" });
    Console.WriteLine($"Добавлен пользователь: {userRepo.GetById(10)?.Username}");
}

static void TestCollectionUtils()
{
    var numbers = new List<int> { 1, 2, 2, 3, 4, 4, 5, 1 };
    var distinctNumbers = CollectionUtils.Distinct(numbers);
    Console.WriteLine($"Distinct: {string.Join(", ", distinctNumbers)}");

    var words = new List<string> { "apple", "cat", "dog", "banana", "car" };
    var grouped = CollectionUtils.GroupBy(words, w => w.Length);
    Console.WriteLine("GroupBy (по длине слова):");
    foreach (var group in grouped)
    {
        Console.WriteLine($" Длина {group.Key}: {string.Join(", ", group.Value)}");
    }

    var dict1 = new Dictionary<string, int> { { "apple", 2 }, { "banana", 3 } };
    var dict2 = new Dictionary<string, int> { { "apple", 5 }, { "orange", 4 } };
    var merged = CollectionUtils.Merge(dict1, dict2, (val1, val2) => val1 + val2);

    Console.WriteLine("Merge (сумма значений при конфликте):");
    foreach (var kvp in merged)
    {
        Console.WriteLine($" {kvp.Key}: {kvp.Value}");
    }

    var products = new List<Product>
    {
        new Product { Id = 1, Name = "Pen", Price = 2 },
        new Product { Id = 2, Name = "Laptop", Price = 2000 },
        new Product { Id = 3, Name = "Mouse", Price = 50 }
    };
    var mostExpensive = CollectionUtils.MaxBy(products, p => p.Price);
    Console.WriteLine($"MaxBy: Самый дорогой товар - {mostExpensive.Name} ({mostExpensive.Price}$)");
}


public interface IEntity
{
    int Id { get; }
}

public class Product : IEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}

public class User : IEntity
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
}

public class Repository<T> where T : class, IEntity 
{
    private readonly Dictionary<int, T> _storage = new Dictionary<int, T>();

    public void Add(T item)
    {
        if (_storage.ContainsKey(item.Id))
        {
            throw new InvalidOperationException($"Элемент с Id {item.Id} уже существует.");
        }
        _storage.Add(item.Id, item);
    }

    public bool Remove(int id)
    {
        return _storage.Remove(id);
    }

    public T? GetById(int id)
    {
        if (_storage.TryGetValue(id, out T? item))
        {
            return item;
        }
        return null;
    }

    public IReadOnlyList<T> GetAll()
    {
        return new List<T>(_storage.Values);
    }

    public int Count => _storage.Count;

    public IReadOnlyList<T> Find(Predicate<T> predicate)
    {
        var result = new List<T>();
        foreach (var item in _storage.Values)
        {
            if (predicate(item))
            {
                result.Add(item);
            }
        }
        return result;
    }
}


public static class CollectionUtils
{
    public static List<T> Distinct<T>(List<T> source)
    {
        var result = new List<T>();
        var seen = new HashSet<T>(); 

        foreach (var item in source)
        {
            if (seen.Add(item)) 
            {
                result.Add(item);
            }
        }
        return result;
    }

    public static Dictionary<TKey, List<TValue>> GroupBy<TValue, TKey>(
        List<TValue> source,
        Func<TValue, TKey> keySelector) where TKey : notnull
    {
        var result = new Dictionary<TKey, List<TValue>>();

        foreach (var item in source)
        {
            TKey key = keySelector(item);

            if (!result.ContainsKey(key))
            {
                result[key] = new List<TValue>();
            }

            result[key].Add(item);
        }

        return result;
    }

    public static Dictionary<TKey, TValue> Merge<TKey, TValue>(
        Dictionary<TKey, TValue> first,
        Dictionary<TKey, TValue> second,
        Func<TValue, TValue, TValue> conflictResolver) where TKey : notnull
    {
        var result = new Dictionary<TKey, TValue>();

        foreach (var kvp in first)
        {
            result[kvp.Key] = kvp.Value;
        }

        foreach (var kvp in second)
        {
            if (result.ContainsKey(kvp.Key))
            {
                result[kvp.Key] = conflictResolver(result[kvp.Key], kvp.Value);
            }
            else
            {
                result.Add(kvp.Key, kvp.Value);
            }
        }

        return result;
    }

    public static T MaxBy<T, TKey>(List<T> source, Func<T, TKey> selector)
        where TKey : IComparable<TKey>
    {
        if (source == null || source.Count == 0)
        {
            throw new InvalidOperationException("Коллекция не должна быть пустой.");
        }

        T maxItem = source[0];
        TKey maxKey = selector(maxItem);

        for (int i = 1; i < source.Count; i++)
        {
            T currentItem = source[i];
            TKey currentKey = selector(currentItem);

            if (currentKey.CompareTo(maxKey) > 0)
            {
                maxItem = currentItem;
                maxKey = currentKey;
            }
        }

        return maxItem;
    }
}