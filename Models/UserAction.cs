namespace GameCleintTest.Models;

public class UserAction
{
    public UserActionType ActionType { get; set; }
    public string? Destination { get; set; }
    public string? Target { get; set; }

    public static UserAction Skip() => new() { Destination = null, Target = null };
    public static UserAction Move(string destination) => new() { Destination = destination, Target = null };
    public static UserAction Attack(string target) => new() { Destination = null, Target = target };
}

public enum UserActionType
{
    Skip,
    Move,
    Attack
}