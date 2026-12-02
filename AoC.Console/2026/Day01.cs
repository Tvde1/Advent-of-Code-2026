using System.Runtime.InteropServices;
using AoC.Console.Framework;

namespace AoC.Console._2026;

[Puzzle(2026, 01, "Linq")]
public class Day01Linq : IPuzzle<int>
{
    public int SolvePart1(ReadOnlySpan<char> input)
    {
        return input
            .ToString()
            .Split(Environment.NewLine)
            .Select(int.Parse)
            .CountBy(x => x)
            .OrderByDescending(x => x.Value)
            .Take(3)
            .Aggregate(1, (acc, item) => acc * item.Key);
    }

    public int SolvePart2(ReadOnlySpan<char> input)
    {
        return input
            .ToString()
            .Split(Environment.NewLine)
            .Select(int.Parse)
            .CountBy(x => x)
            .OrderBy(x => x.Value)
            .Take(3)
            .Aggregate(1, (acc, item) => acc * item.Key);
    }

    public string PrettyPrint(int output) => output.ToString();
}


[Puzzle(2026, 01, "Span")]
public class Day01Span : IPuzzle<string>
{
public string SolvePart1(ReadOnlySpan<char> input)
{
    var countDict = new Dictionary<int, int>(input.Length / 4);
    foreach (var line in input.EnumerateLines())
    {
        var num = int.Parse(line);
        ref var c = ref CollectionsMarshal.GetValueRefOrAddDefault(countDict, num, out _);
        c += 1;
    }

    return countDict
        .OrderByDescending(x => x.Value)
        .Take(3)
        .Aggregate(1, (acc, item) => acc * item.Key)
        .ToString();
}

    public string SolvePart2(ReadOnlySpan<char> input)
    {
        return input
            .ToString()
            .Split(Environment.NewLine)
            .Select(int.Parse)
            .CountBy(x => x)
            .OrderBy(x => x.Value)
            .Take(3)
            .Aggregate(1, (acc, item) => acc * item.Key).ToString();
    }

    public string PrettyPrint(string output) => output;

}
