using System.Runtime.InteropServices;
using AoC.Console.Framework;

namespace AoC.Console._2026;

/// <summary>
/// BenchmarkDotNet v0.14.0, Windows 11 (10.0.26300.9974)
/// Unknown processor
///     .NET SDK 11.0.100
///     [Host]     : .NET 11.0.0 (11.0.26.53018), X64 RyuJIT AVX2
/// DefaultJob : .NET 11.0.0 (11.0.26.53018), X64 RyuJIT AVX2
///
///
///     | Method | Mean     | Error    | StdDev   | Allocated |
///     |------- |---------:|---------:|---------:|----------:|
///     | Part1  | 42.59 us | 0.819 us | 0.766 us |  139.3 KB |
///     | Part2  | 43.67 us | 0.819 us | 0.805 us |  139.3 KB |
/// </summary>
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

    public void AssertTests()
    {
    }
}

/// <summary>
/// BenchmarkDotNet v0.14.0, Windows 11 (10.0.26300.9974)
/// Unknown processor
///     .NET SDK 11.0.100
///     [Host]     : .NET 11.0.0 (11.0.26.53018), X64 RyuJIT AVX2
/// DefaultJob : .NET 11.0.0 (11.0.26.53018), X64 RyuJIT AVX2
///
///
///     | Method | Mean     | Error    | StdDev   | Allocated |
///     |------- |---------:|---------:|---------:|----------:|
///     | Part1  | 21.69 us | 0.434 us | 0.846 us |  62.97 KB |
///     | Part2  | 47.07 us | 0.921 us | 1.775 us | 139.34 KB |
/// </summary>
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

    public void AssertTests()
    {
    }
}
