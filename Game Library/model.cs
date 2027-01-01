using System.Text.Json.Serialization;

namespace GameLibrary;

/// <summary>Base class for any record identified by a numeric ID.</summary>
public abstract class Entity
{
    public int Id { get; }

    protected Entity(int id)
    {
        if (id <= 0) throw new ArgumentException("ID must be a positive number.");
        Id = id;
    }

    public abstract string Describe();
}

/// <summary>A player's statistics for one game.</summary>
public class GameStat
{
    public string Game { get; }
    public double HoursPlayed { get; private set; }
    public int HighScore { get; private set; }

    [JsonConstructor]
    public GameStat(string game, double hoursPlayed = 0, int highScore = 0)
    {
        if (string.IsNullOrWhiteSpace(game)) throw new ArgumentException("Game name is required.");
        Game = game.Trim();
        Record(hoursPlayed, highScore);
    }

    /// <summary>Adds hours and keeps the best score.</summary>
    public void Record(double hours, int score)
    {
        if (!double.IsFinite(hours) || hours < 0) throw new ArgumentException("Hours must be zero or more.");
        if (score < 0) throw new ArgumentException("Score must be zero or more.");
        HoursPlayed += hours;
        HighScore = Math.Max(HighScore, score);
    }
}

public class Player : Entity
{
    private readonly List<GameStat> _stats;

    public string Username { get; }
    public IReadOnlyList<GameStat> Stats => _stats;

    [JsonIgnore] public double TotalHours => _stats.Sum(s => s.HoursPlayed);
    [JsonIgnore] public int TopScore => _stats.Count == 0 ? 0 : _stats.Max(s => s.HighScore);

    [JsonConstructor]
    public Player(int id, string username, IReadOnlyList<GameStat>? stats = null) : base(id)
    {
        if (string.IsNullOrWhiteSpace(username)) throw new ArgumentException("Username is required.");
        Username = username.Trim();
        _stats = stats?.Where(s => s is not null).ToList() ?? new List<GameStat>();
    }

    public void RecordSession(string game, double hours, int score)
    {
        var existing = _stats.FirstOrDefault(s =>
            s.Game.Equals(game?.Trim(), StringComparison.OrdinalIgnoreCase));

        if (existing is null) _stats.Add(new GameStat(game!, hours, score));
        else existing.Record(hours, score);
    }

    public override string Describe() =>
        $"#{Id} {Username} | Hours: {TotalHours:F1} | Top score: {TopScore}";
}