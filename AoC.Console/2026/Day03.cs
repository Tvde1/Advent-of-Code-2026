using System.Diagnostics;
using System.Runtime.CompilerServices;
using AoC.Console.Framework;
using CommandLine.Text;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace AoC.Console._2026;

/// <summary>
/// BenchmarkDotNet v0.14.0, Windows 11 (10.0.26300.9974)
/// Unknown processor
///     .NET SDK 11.0.100
///     [Host]     : .NET 11.0.0 (11.0.26.53018), X64 AOT AVX2
/// DefaultJob : .NET 11.0.0 (11.0.26.53018), X64 RyuJIT AVX2
///
///
///     | Method | Mean       | Error     | StdDev    | Allocated |
///     |------- |-----------:|----------:|----------:|----------:|
///     | Part1  |   160.3 us |   3.48 us |  10.22 us |         - |
///     | Part2  | 9,424.4 us | 213.24 us | 618.65 us |         - |
/// </summary>
[Puzzle(2026, 03)]
public class Day03 : IPuzzle<int>
{
    public int SolvePart1(ReadOnlySpan<char> input)
    {
        var squares = 0;
        var actualMap = new TwoDimensionalSpan(input);

        // do -1 cause a square cannot start at the bottom row
        for (var cursorY = 0; cursorY < actualMap.Height - 1; cursorY++)
        {
            for (var cursorX = 0; cursorX < actualMap.Width; cursorX++)
            {
                if (actualMap.At(cursorX, cursorY) != '#')
                {
                    continue;
                }

                for (var neighborCursorX = cursorX + 1; neighborCursorX < actualMap.Width; neighborCursorX++)
                {
                    if (actualMap.At(neighborCursorX, cursorY) != '#')
                    {
                        continue;
                    }

                    if (FormsSquare(actualMap, (cursorX, cursorY), (neighborCursorX, cursorY)))
                    {
                        squares++;
                    }
                }
            }
        }


        return squares;
    }

    public int SolvePart2(ReadOnlySpan<char> input)
    {
        var squares = 0;
        var actualMap = new TwoDimensionalSpan(input);

        // do -1 cause a square cannot start at the bottom row
        for (var cursorY = 0; cursorY < actualMap.Height - 1; cursorY++)
        {
            for (var cursorX = 0; cursorX < actualMap.Width; cursorX++)
            {
                if (actualMap.At(cursorX, cursorY) != '#')
                {
                    continue;
                }

                // look at possibilities from here to the right and map down
                // we could save some time by not looking all the way down,
                // because the 3rd (bottom) one would be off screen

                for (var neighborCursorY = cursorY;
                     neighborCursorY < actualMap.Height;
                     neighborCursorY++)
                {
                    for (var neighborCursorX = cursorX + 1; neighborCursorX < actualMap.Width; neighborCursorX++)
                    {
                        if (actualMap.At(neighborCursorX, neighborCursorY) != '#')
                        {
                            continue;
                        }

                        if (FormsSquare(actualMap, (cursorX, cursorY), (neighborCursorX, neighborCursorY)))
                        {
                            squares++;
                        }
                    }
                }
            }
        }


        return squares;
    }

    private static bool FormsSquare(TwoDimensionalSpan map, (int X, int Y) cursor, (int X, int Y) rightNeighbor)
    {
        var xDistance = rightNeighbor.X - cursor.X;
        var yDistance = rightNeighbor.Y - cursor.Y;

        return map.At(cursor.X - yDistance, cursor.Y + xDistance) == '#'
               && map.At(rightNeighbor.X - yDistance, rightNeighbor.Y + xDistance) == '#';
    }

    public string PrettyPrint(int output) => output.ToString();

    public void AssertTests()
    {
        var tc1 = """
                  #...#
                  .....
                  .....
                  .....
                  #...#
                  """;
        var map1 = new TwoDimensionalSpan(tc1);

        var tc3 = """
                  ....
                  ....
                  """;
        var map3 = new TwoDimensionalSpan(tc3);

        Assert.Equal((map1.Width, map1.Height), (5, 5));
        Assert.Equal((map3.Width, map3.Height), (4, 2));

        Assert.Equal(map1.At(0, 0), '#');
        Assert.Equal(map1.At(0, 1), '.');
        Assert.Equal(map1.At(1, 0), '.');
        Assert.Equal(map1.At(4, 4), '#');
    }

    private readonly ref struct TwoDimensionalSpan
    {
        private readonly ReadOnlySpan<char> _data;

        public readonly int Width;
        public readonly int Height;

        public TwoDimensionalSpan(ReadOnlySpan<char> input)
        {
            _data = input;
            Width = input.IndexOf(Environment.NewLine);
            Height = (input.Length + Environment.NewLine.Length) / (Width + Environment.NewLine.Length);
        }

        public char? At(int x, int y)
        {
            if (x < 0 || x >= Width)
            {
                return null;
            }

            if (y < 0 || y >= Height)
            {
                return null;
            }

            return _data[y * (Width + Environment.NewLine.Length) + x];
        }
    }
}
