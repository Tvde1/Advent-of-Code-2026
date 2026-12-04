using System.Buffers;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using AoC.Console.Framework;
using CommandLine.Text;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Spectre.Console;

namespace AoC.Console._2026;

/// <summary>
/// BenchmarkDotNet v0.14.0, Windows 11 (10.0.26300.9974)
/// Unknown processor
/// .NET SDK 11.0.100
///   [Host]     : .NET 11.0.0 (11.0.26.53018), X64 AOT AVX2
///   DefaultJob : .NET 11.0.0 (11.0.26.53018), X64 RyuJIT AVX2
///
///
/// | Method | Mean       | Error     | StdDev    | Allocated  |
/// |------- |-----------:|----------:|----------:|-----------:|
/// | Part1  |   300.6 us |   6.70 us |  19.22 us |  765.79 KB |
/// | Part2  | 4,593.4 us | 105.29 us | 310.46 us | 4073.41 KB |
/// </summary>
[Puzzle(2026, 04)]
public partial class Day04 : IPuzzle<int>
{
    public int SolvePart1(ReadOnlySpan<char> input)
    {
        // input = "??b?b??";
        var sum = 0;
        foreach (var barcodeSpan in input.EnumerateLines())
        {
            var pattern = CreateSmartInstruction(barcodeSpan);
            // AnsiConsole.WriteLine($"{barcodeSpan}: {pattern}");
            sum += pattern.Length;
        }

        return sum;
    }


    private static string CreateSmartInstruction(ReadOnlySpan<char> barcode)
    {
        barcode = barcode.ToString().Trim('?');

        if (barcode.Length is 0) return "*";

        smartOuter: for (var targetLength = 1; targetLength <= barcode.Length; targetLength++)
        {
            var instructionString = Enumerable.Repeat('?', targetLength).ToArray();
            // ?

            for (var cursor = 0; cursor < barcode.Length; cursor++)
            {
                var atBarcode = barcode[cursor];
                var atInstruction = instructionString[cursor % targetLength];

                // If we can fill in a spot, that's fine
                if (atInstruction is '?' && atBarcode is not '?')
                {
                    instructionString[cursor % targetLength] = atBarcode;
                    continue;
                }

                // If spot is filled and we encounter a question mark, that's fine, continue
                if (atInstruction is not '?' && atBarcode is '?')
                {
                    continue;
                }

                // If they are not equal, continue outer
                if (atInstruction is not '?' && atInstruction != atBarcode)
                {
                    // how do we break?
                    continue smartOuter;
                }

                Debug.Assert(atInstruction == atBarcode || atBarcode is '?');
            }

            return new string(instructionString);
        }

        throw new InvalidOperationException("huh");
    }
















    public int SolvePart2(ReadOnlySpan<char> input)
    {
        return CreateSmartInstruction(input.ToString().ReplaceLineEndings(string.Empty).AsSpan()).Length;
    }

    private static string CreateBarcodeFor(ReadOnlySpan<char> barcode)
    {
        var characterset = barcode.ToString()
            .Split('?', StringSplitOptions.RemoveEmptyEntries).ToHashSet();

        char[] characters = ['r', 'o', 'y', 'g', 'b', 'v'];
        _ = characters.Select(x =>
        {
             characterset.Add(x.ToString());
             return 0;
        }).ToList();

        var patternQueue = new PriorityQueue<StringBuilder, int>();
        foreach (var startingChar in characterset)
        {
            var initialSb = new StringBuilder().Append(startingChar);
            patternQueue.Enqueue(initialSb, initialSb.Length);
        }

        while (true)
        {
            var curr = patternQueue.Dequeue();

            // longer is not always better
            if (curr.Length > barcode.Length)
            {
                continue;
                // throw new InvalidOperationException("Pattern larger than barcode.");
            }

            if (MatchesPattern(barcode, curr))
            {
                return curr.ToString();
            }

            foreach (var character in characterset)
            {
                var newSb = new StringBuilder();
                newSb.Append(curr);
                newSb.Append(character);
                patternQueue.Enqueue(newSb, newSb.Length);
            }
        }
    }

    private static bool MatchesPattern(ReadOnlySpan<char> barcode, /* do not eat */ StringBuilder pattern)
    {
        var barcodeLength = barcode.Length;
        var patternLength = pattern.Length;

        var times = (int) Math.Ceiling(barcodeLength / (double) patternLength);

        outer: for (var startIndex = 0; startIndex < patternLength; startIndex++)
        {
            for (var barcodeIndex = 0; barcodeIndex < barcodeLength; barcodeIndex++)
            {
                var barcodeChar = barcode[barcodeIndex];
                if (barcodeChar == '?')
                {
                    continue;
                }

                var expectedInPattern = pattern[(startIndex + barcodeIndex) % patternLength];
                if (barcodeChar != expectedInPattern)
                {
                    continue outer;
                }
            }

            // we looped till the end; so succes!
            return true;
        }

        // we tried everything
        return false;
    }

    public string PrettyPrint(int output) => output.ToString();

    public void AssertTests()
    {
        Assert.Equal(CreateBarcodeFor("??b?????"), "b");
        Assert.Equal(CreateBarcodeFor("?rv"), "rv");
        Assert.Equal(CreateBarcodeFor("??bg?v??"), "bgvv");
        // Assert.Equal(CreateBarcodeFor("rro???g?g?????r???????g???yy?v?o???vb?g???y??v?or????r?o????????r??v?r"), "rrovbrgogryybvro");
    }
}

internal class QuestionMarkComparer : IEqualityComparer<char>
{
    public bool Equals(char x, char y)
    {
        return x == y || x == '?' || y == '?';
    }

    public int GetHashCode(char obj)
    {
        return obj.GetHashCode();
    }
}
