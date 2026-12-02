using System.Diagnostics;
using System.Runtime.InteropServices;
using AoC.Console.Framework;

namespace AoC.Console._2026;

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
        Debug.Assert(new string(SortForLongestPath("vrvbvg")) == "rvvvbg");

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
            'r' => 1,
            'o' => 6,
            'y' => 5,
            'g' => 4,
            'b' => 3,
            'v' => 2,
        }).ToArray();
        return sorted;
    }

    public string PrettyPrint(int output) => output.ToString();
}
