namespace GameLibrary;

public class DuplicatePlayerException : Exception
{
    public DuplicatePlayerException(string username)
        : base($"A player named '{username}' already exists.") { }
}

public class PlayerNotFoundException : Exception
{
    public PlayerNotFoundException(int id)
        : base($"No player found with ID {id}.") { }
}