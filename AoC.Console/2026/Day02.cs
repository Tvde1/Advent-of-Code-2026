using System.Diagnostics;
using AoC.Console.Framework;

namespace AoC.Console._2026;


/// <summary>
/// BenchmarkDotNet v0.14.0, Windows 11 (10.0.26300.9974)
/// Unknown processor
/// .NET SDK 11.0.100
/// [Host]     : .NET 11.0.0 (11.0.26.53018), X64 RyuJIT AVX2
/// DefaultJob : .NET 11.0.0 (11.0.26.53018), X64 RyuJIT AVX2
///
///
/// | Method | Mean      | Error     | StdDev    | Allocated |
/// |------- |----------:|----------:|----------:|----------:|
/// | Part1  |  2.151 us | 0.0353 us | 0.0330 us |         - |
/// | Part2  | 14.177 us | 0.2614 us | 0.2446 us |   13408 B |
/// </summary>
[Puzzle(2026, 02)]
public class Day02 : IPuzzle<int>
{
    public int SolvePart1(ReadOnlySpan<char> input)
    {
        // input = "obbvb"; // tc 1 → 16
        return GetDistanceLength(input);
    }

    public int SolvePart2(ReadOnlySpan<char> input)
    {
        var sorted = SortForLongestPath(input);

        return GetDistanceLength(sorted);
    }

    private static int GetDistanceLength(ReadOnlySpan<char> input)
    {
        const string pattern = "roygbv";
        var cursor = 0;

        foreach (var instruction in input)
        {
            cursor++;
            while (pattern[cursor % pattern.Length] != instruction)
            {
                cursor++;
            }
        }

        return cursor;
    }

    private static ReadOnlySpan<char> SortForLongestPath(ReadOnlySpan<char> input)
    {
        var sorted = input.ToString().OrderBy(x => x switch
        {
            // Because we start at R, put those first
            'r' => 1,
            // Then go from back to front to maximize length
            'v' => 2,
            'b' => 3,
            'g' => 4,
            'y' => 5,
            'o' => 6,
        }).ToArray();
        return sorted;
    }

    public string PrettyPrint(int output) => output.ToString();

    public void AssertTests()
    {
        Debug.Assert(new string(SortForLongestPath("yvyorvbvg")) == "rvvvbgyyo");
    }
}
