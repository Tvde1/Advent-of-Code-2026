namespace AoC.Console.Framework;

[AttributeUsage(AttributeTargets.Class)]
public class PuzzleAttribute(int year, int day, string? strategy = null) : Attribute
{
    public int Year { get; } = year;
    public int Day { get; } = day;
    public string? Strategy { get; } = strategy;
}
