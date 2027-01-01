
namespace GameLibrary;

public interface ILogger
{
    void Log(string message);
}

public interface IRepository<T> where T : Entity
{
    List<T> Load();
    void Save(IEnumerable<T> items);
}

public interface ISortStrategy<T>
{
    string Name { get; }
    void Sort(List<T> items, Comparison<T> comparison);
}