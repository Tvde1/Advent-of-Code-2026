using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using AoC.Console.Framework;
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
/// | Method | Mean         | Error      | StdDev     | Allocated |
/// |------- |-------------:|-----------:|-----------:|----------:|
/// | Part1  |     4.069 us |  0.0812 us |  0.1084 us |  15.77 KB |
/// | Part2  | 1,446.385 us | 28.6000 us | 59.0640 us | 4275.8 KB |
/// </summary>
[Puzzle(2026, 05)]
public partial class Day05 : IPuzzle<int>
{
    public int SolvePart1(ReadOnlySpan<char> input)
    {
        // input = "[9] [*9] [/2] [1->9] [oct] [bksp]";

        var buttons = Button.Parse(input.ToString()).ToList();

        var seen = new HashSet<int>();

        var queue = new Queue<(int Val, int Count
            // , string Diagnostic
            )>();

        // var outcomes = new HashSet<(int Total, string Diagnostic)>();

        var total = 0;

        foreach (var button in buttons)
        {
            queue.Enqueue((button.ModifyScreen(0), 1
                // , button.ToString()
                ));
        }

        while (queue.TryDequeue(out var item))
        {
            if (!seen.Add(item.Val))
            {
                continue;
            }

            total += item.Val;
            // outcomes.Add((item.Val, item.Diagnostic));

            if (item.Count == 3) continue;

            foreach (var button in buttons)
            {
                queue.Enqueue(
                    (
                        button.ModifyScreen(item.Val),
                        item.Count + 1
                        //, $"{item.Diagnostic} {button}"
                    )
                );
            }
        }

        // foreach (var outcome in outcomes.OrderBy(x => x.Total))
        // {
        //     AnsiConsole.WriteLine($"{outcome.Total}: {outcome.Diagnostic}");
        // }

        return total;
    }

    public int SolvePart2(ReadOnlySpan<char> input)
    {
        // input = "[9] [*9] [/2] [1->9] [oct] [bksp]";

        var buttons = Button.Parse(input.ToString()).ToList();

        var seen = new HashSet<int>();

        var queue = new Queue<(int Val, int Count
            //, string Diagnostic
            )>();

        // var outcomes = new HashSet<(int Total, string Diagnostic)>();

        var total = 0;

        foreach (var button in buttons)
        {
            queue.Enqueue((button.ModifyScreen(0), 1
                //, button.ToString()
                ));
        }

        while (queue.TryDequeue(out var item))
        {
            if (item.Val.ToString().Length > 4) continue;

            if (!seen.Add(item.Val))
            {
                continue;
            }

            total += item.Val;
            // outcomes.Add((item.Val, item.Diagnostic));

            foreach (var button in buttons)
            {
                queue.Enqueue(
                    (
                        button.ModifyScreen(item.Val),
                        item.Count + 1
                        //, $"{item.Diagnostic} {button}"
                    )
                );
            }
        }

        // foreach (var outcome in outcomes.OrderBy(x => x.Total))
        // {
        //     AnsiConsole.WriteLine($"{outcome.Total}: {outcome.Diagnostic}");
        // }

        return total;
    }

    public string PrettyPrint(int output) => output.ToString();

    public void AssertTests()
    {
        var testMicrowave = "[9] [*9] [/2] [1->9] [oct] [bksp]";

        var buttons = Button.Parse(testMicrowave).ToList();

        Debug.Assert(buttons.Count == 6);
        Debug.Assert(buttons[0] is AppendButton { Value: 9 });
        Debug.Assert(buttons[1] is MultiplyButton { Value: 9 });
        Debug.Assert(buttons[2] is DivideButton { Value: 2 });
        Debug.Assert(buttons[3] is ReplaceButton { From: 1, To: 9 });
        Debug.Assert(buttons[4] is OctalButton);
        Debug.Assert(buttons[5] is BackspaceButon);
    }

    [GeneratedRegex(
        @"\[(?:(?:\*(?<mul>\d))|(?:/(?<div>\d))|(?<replace>(?<from>\d)->(?<to>\d))|(?<oct>oct)|(?<bksp>bksp)|(?<append>\d))\]"
    )]
    private static partial Regex ButtonRegex();

    private abstract record Button
    {
        public abstract int ModifyScreen(int screenValue);

        public abstract override string ToString();

        public static IEnumerable<Button> Parse(string text)
        {
            foreach (var captures in
                     text.Split(' ').Select(x => ButtonRegex().Match(x)))
            {
                if (captures.Groups["append"].Success)
                {
                    yield return new AppendButton(int.Parse(captures.Groups["append"].Value));
                }

                if (captures.Groups["mul"].Success)
                {
                    yield return new MultiplyButton(int.Parse(captures.Groups["mul"].Value));
                }

                if (captures.Groups["div"].Success)
                {
                    yield return new DivideButton(int.Parse(captures.Groups["div"].Value));
                }

                if (captures.Groups["replace"].Success)
                {
                    yield return new ReplaceButton(
                        int.Parse(captures.Groups["from"].Value),
                        int.Parse(captures.Groups["to"].Value)
                    );
                }

                if (captures.Groups["oct"].Success)
                {
                    yield return new OctalButton();
                }

                if (captures.Groups["bksp"].Success)
                {
                    yield return new BackspaceButon();
                }
            }
        }
    }

    record AppendButton(int Value) : Button
    {
        public override int ModifyScreen(int screenValue)
            => screenValue * 10 + Value;

        public override string ToString() => $"[{Value}]";
    }

    record MultiplyButton(int Value) : Button
    {
        public override int ModifyScreen(int screenValue)
            => screenValue * Value;

        public override string ToString() => $"[*{Value}]";
    }

    record DivideButton(int Value) : Button
    {
        public override int ModifyScreen(int screenValue) => screenValue / Value;

        public override string ToString() => $"[/{Value}]";
    }

    record ReplaceButton : Button
    {
        private readonly int _operation;
        public int From { get; }
        private string FromString { get; }
        public int To { get; }
        private string TooString { get; }

        public ReplaceButton(int from, int to)
        {
            From = from;
            FromString = from.ToString();
            To = to;
            TooString = to.ToString();
            _operation = To - From;
        }

        public override int ModifyScreen(int screenValue)
        {
            return int.Parse(screenValue.ToString().Replace(FromString, TooString));
            //
            // for (int pos = 1; pos < screenValue; pos++)
            // {
            //     if (screenValue % (pos * 10) == From)
            //     {
            //         screenValue += _operation * pos;
            //     }
            // }
            //
            // return screenValue;
        }

        public override string ToString() => $"[{From}->{To}]";
    }

    record OctalButton : Button
    {
        public override int ModifyScreen(int screenValue)
            => Convert.ToInt32(Convert.ToString(screenValue, 8));

        public override string ToString() => "[oct]";
    }

    record BackspaceButon : Button
    {
        public override int ModifyScreen(int screenValue)
        {
            return (int)Math.Floor(screenValue / (float)10);
        }

        public override string ToString() => "[bksp]";
    }
}
