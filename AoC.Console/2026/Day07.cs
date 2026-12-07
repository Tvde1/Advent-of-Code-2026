using System.Collections;
using System.Runtime.InteropServices;
using System.Text;
using AoC.Console.Framework;
using Microsoft.Z3;
using Spectre.Console;
using Status = Microsoft.Z3.Status;

namespace AoC.Console._2026;

using SolverCoordinate = (RealExpr X, RealExpr Y);

/// <summary>
/// BenchmarkDotNet v0.14.0, Windows 11 (10.0.26300.9974)
/// Unknown processor
/// .NET SDK 11.0.100
///   [Host]     : .NET 11.0.0 (11.0.26.53018), X64 AOT AVX2
///   DefaultJob : .NET 11.0.0 (11.0.26.53018), X64 RyuJIT AVX2
///
///
/// | Method | Mean        | Error     | StdDev    | Allocated  |
/// |------- |------------:|----------:|----------:|-----------:|
/// | Part1  |    249.8 us |   4.61 us |   8.76 us |  782.63 KB |
/// | Part2  | 64,901.6 us | 595.57 us | 557.09 us | 1024.81 KB |
/// </summary>
[Puzzle(2026, 07)]
public class Day07 : IPuzzle<ShovelCoordinate>
{
    public ShovelCoordinate SolvePart1(ReadOnlySpan<char> input)
    {
        // input = """
        //         A is at 10606,13707
        //         B is +17,-161 from A
        //         C is -91,+60 from D
        //         E is at 10379,13888
        //         G is +0,-0 from H
        //         SHOVEL is between F and C
        //         F is at 9960,13817
        //         D is between E and B
        //         """;

        var instructions = Instruction.ParseList(input);

        var instructionsByRelatedLocation = instructions
            .SelectMany(x => x.Locations, (instruction, location) => new { a = instruction, b = location })
            .ToLookup(x => x.b, x => x.a);

        var memo = new Dictionary<string, ShovelCoordinate>();

        return GetCoordinates("SHOVEL", [], memo, instructionsByRelatedLocation)!.Value;
    }

    public ShovelCoordinate SolvePart2(ReadOnlySpan<char> input)
    {
        // input = """
        //         A is at 10606,13707
        //         B is +17,-161 from A
        //         C is -91,+60 from D
        //         E is at 10379,13888
        //         G is +0,-0 from H
        //         SHOVEL is between F and C
        //         F is at 9960,13817
        //         D is between E and B
        //         """;

        var instructions = Instruction.ParseList(input);

        using var context = new Context();

        var solver = context.MkSolver();

        var expressions = new Dictionary<string, SolverCoordinate>();

        foreach (var instruction in instructions)
        {
            switch (instruction)
            {
                case CoordinateInstruction coordinateInstruction:
                {
                    var coord = GetCoord(coordinateInstruction.Location);
                    solver.Assert(context.MkEq(coord.X, context.MkReal(coordinateInstruction.ShovelCoordinate.X)));
                    solver.Assert(context.MkEq(coord.Y, context.MkReal(coordinateInstruction.ShovelCoordinate.Y)));
                    break;
                }
                case RelativeInstruction relativeInstruction:
                {
                    var positionCoord = GetCoord(relativeInstruction.Location);
                    var fromCoord = GetCoord(relativeInstruction.From);
                    solver.Assert(context.MkEq(positionCoord.X, context.MkAdd(fromCoord.X, context.MkReal(relativeInstruction.Offset.X))));
                    solver.Assert(context.MkEq(positionCoord.Y, context.MkAdd(fromCoord.Y, context.MkReal(relativeInstruction.Offset.Y))));
                    break;
                }
                case BetweenInstruction betweenInstruction:
                {
                    var positionCoord = GetCoord(betweenInstruction.Location);
                    var aCoord = GetCoord(betweenInstruction.BetweenA);
                    var bCoord = GetCoord(betweenInstruction.BetweenB);

                    solver.Assert(
                        context.MkEq(
                            positionCoord.X,
                            context.MkDiv(context.MkAdd(aCoord.X, bCoord.X), context.MkReal(2))));

                    solver.Assert(
                        context.MkEq(
                            positionCoord.Y,
                            context.MkDiv(context.MkAdd(aCoord.Y, bCoord.Y), context.MkReal(2))));
                    break;
                }
            }
        }

        // AnsiConsole.WriteLine(solver.ToString());

        var check = solver.Check();
        Assert.Equal(check, Status.SATISFIABLE);

        var model = solver.Model;
        var xCoords = GetCoord("X");

        return new ShovelCoordinate(int.Parse(model.Eval(xCoords.X).ToString()), int.Parse(model.Eval(xCoords.Y).ToString()));

        SolverCoordinate GetCoord(string location)
        {
            ref var solverCoord = ref CollectionsMarshal.GetValueRefOrAddDefault(expressions, location, out var exists);

            if (!exists)
            {
                (solverCoord.X, solverCoord.Y) =
                    (context.MkRealConst($"{location}_X"), context.MkRealConst($"{location}_Y"));
            }

            return solverCoord;
        }
    }

    // public ShovelCoordinate SolvePart2(ReadOnlySpan<char> input)
    // {
    //     // input = """
    //     //         A is at 10606,13707
    //     //         B is +17,-161 from A
    //     //         C is -91,+60 from D
    //     //         E is at 10379,13888
    //     //         G is +0,-0 from H
    //     //         SHOVEL is between F and C
    //     //         F is at 9960,13817
    //     //         D is between E and B
    //     //         """;
    //
    //     var instructions = Instruction.ParseList(input);
    //
    //     var instructionsByRelatedLocation = instructions
    //         .SelectMany(x => x.Locations, (instruction, location) => new { a = instruction, b = location })
    //         .ToLookup(x => x.b, x => x.a);
    //
    //     var memo = new Dictionary<string, ShovelCoordinate>();
    //
    //     var queue = new Queue<string>([.. instructionsByRelatedLocation.Select(x => x.Key)]);
    //
    //     while (queue.TryDequeue(out var item))
    //     {
    //         var location = GetCoordinates(item, [], memo, instructionsByRelatedLocation);
    //
    //         if (!location.HasValue || location.Value == ShovelCoordinate.Forbidden)
    //         {
    //             // Go back into the queue!
    //             skip:
    //             queue.Enqueue(item);
    //         }
    //     }
    //
    //     var allCoordinates = new HashSet<ShovelCoordinate>([.. memo.Select(x => x.Value)]);
    //
    //     var sb = new StringBuilder();
    //
    //     for (var y = memo.Min(loc => loc.Value!.Y); y < memo.Max(loc => loc.Value.Y); y++)
    //     {
    //         for (var x = memo.Min(loc => loc.Value!.X); x < memo.Max(loc => loc.Value.X); x++)
    //         {
    //             sb.Append(allCoordinates.Contains(new ShovelCoordinate(x, y)) ? '#' : ' ');
    //         }
    //
    //         sb.AppendLine();
    //     }
    //
    //     File.WriteAllText("./Map.txt", sb.ToString());
    //
    //     return GetCoordinates("SHOVEL", [], memo, instructionsByRelatedLocation)!.Value;
    // }

    private static ShovelCoordinate? GetCoordinates(
        string requestedLocation,
        HashSet<string> isDependingOn,
        Dictionary<string, ShovelCoordinate> calculated,
        ILookup<string, Instruction> instructionsByRelatedLocation)
    {
        // AnsiConsole.WriteLine($"Reading {requestedLocation} for: {string.Join("->", isDependingOn)}");

        if (isDependingOn.Count > 35)
        {
            // I am evil
            // return ShovelCoordinate.Forbidden;
        }

        if (!isDependingOn.Add(requestedLocation))
        {
            // We are trying to calculate a location which we depend on to calculate aka a loop
            return null;
        }

        // AnsiConsole.WriteLine($"Reading: {requestedLocation}");

        if (calculated.TryGetValue(requestedLocation, out var coordinateOf))
        {
            return coordinateOf;
        }

        var relatedInstructions = instructionsByRelatedLocation[requestedLocation];

        foreach (var relatedInstruction in relatedInstructions)
        {
            var foundCoordinate = relatedInstruction switch
            {
                // Simple ones
                CoordinateInstruction coordinateInstruction
                    => coordinateInstruction.ShovelCoordinate,
                RelativeInstruction relativeInstruction when relativeInstruction.Location == requestedLocation
                    => GetCoordinates(
                            relativeInstruction.From,
                            [.. isDependingOn],
                            calculated,
                            instructionsByRelatedLocation)
                        ?.Offset(relativeInstruction.Offset),

                // this one actually wasn't needed for pt 1
                RelativeInstruction relativeInstruction when relativeInstruction.From == requestedLocation
                    => GetCoordinates(
                            relativeInstruction.Location,
                            [.. isDependingOn],
                            calculated,
                            instructionsByRelatedLocation)
                        ?.Offset(relativeInstruction.Offset.Flip()),

                // Is between is the target
                BetweenInstruction betweenInstruction when betweenInstruction.Location == requestedLocation
                    => ShovelCoordinate.Between(
                        GetCoordinates(betweenInstruction.BetweenA, [.. isDependingOn], calculated,
                            instructionsByRelatedLocation),
                        GetCoordinates(betweenInstruction.BetweenB, [.. isDependingOn], calculated,
                            instructionsByRelatedLocation)
                    ),
                BetweenInstruction betweenInstruction when betweenInstruction.BetweenA == requestedLocation
                    => ShovelCoordinate.Extrapolate(
                        GetCoordinates(betweenInstruction.Location, [.. isDependingOn], calculated,
                            instructionsByRelatedLocation),
                        GetCoordinates(betweenInstruction.BetweenB, [.. isDependingOn], calculated,
                            instructionsByRelatedLocation)
                    ),
                BetweenInstruction betweenInstruction when betweenInstruction.BetweenB == requestedLocation
                    => ShovelCoordinate.Extrapolate(
                        GetCoordinates(betweenInstruction.Location, [.. isDependingOn], calculated,
                            instructionsByRelatedLocation),
                        GetCoordinates(betweenInstruction.BetweenA, [.. isDependingOn], calculated,
                            instructionsByRelatedLocation)
                    ),

                _ => throw new ArgumentOutOfRangeException(nameof(relatedInstruction)),
            };

            if (foundCoordinate.HasValue && foundCoordinate.Value != ShovelCoordinate.Forbidden)
            {
                calculated.Add(requestedLocation, foundCoordinate.Value);
                // AnsiConsole.WriteLine($"Found {requestedLocation}: {foundCoordinate}");
                return foundCoordinate;
            }
        }

        // no instruction found a path
        return null;
    }

    public string PrettyPrint(ShovelCoordinate output) => $"{output.X},{output.Y}";

    public void AssertTests()
    {
    }

    private abstract record Instruction(string[] Locations)
    {
        public static List<Instruction> ParseList(ReadOnlySpan<char> total)
        {
            return [.. total.ToString().Split(Environment.NewLine).Select(Parse)];
        }

        private static Instruction Parse(string source)
        {
            return source.Split(' ') switch
            {
                [var loc, "is", "at", var coords]
                    => new CoordinateInstruction(loc, ShovelCoordinate.Parse(coords)),
                [var loc, "is", var offset, "from", var from]
                    => new RelativeInstruction(loc, from, ShovelCoordinate.Parse(offset)),
                [var loc, "is", "between", var a, "and", var b]
                    => new BetweenInstruction(loc, a, b),
                _ => throw new FormatException($"Unrecognised instruction: {source}")
            };
        }
    }

    record CoordinateInstruction(string Location, ShovelCoordinate ShovelCoordinate) : Instruction([Location]);

    record RelativeInstruction(string Location, string From, ShovelCoordinate Offset) : Instruction([Location, From]);

    record BetweenInstruction(string Location, string BetweenA, string BetweenB)
        : Instruction([Location, BetweenA, BetweenB]);
}

public readonly record struct ShovelCoordinate(int X, int Y)
{
    public static ShovelCoordinate Parse(ReadOnlySpan<char> input)
    {
        var commaIndex = input.IndexOf(',');
        return new ShovelCoordinate(int.Parse(input[..commaIndex]), int.Parse(input[(commaIndex + 1)..]));
    }

    public ShovelCoordinate Flip()
    {
        return new ShovelCoordinate(-X, -Y);
    }

    public ShovelCoordinate Offset(ShovelCoordinate offset)
    {
        return new ShovelCoordinate(X + offset.X, Y + offset.Y);
    }

    public static ShovelCoordinate? Between(ShovelCoordinate? a, ShovelCoordinate? b)
    {
        if (!a.HasValue || !b.HasValue) return null;

        var x = (a.Value.X, b.Value.X) switch
        {
            var (ax, bx) when ax < bx => (bx - ax) / 2 + ax,
            var (ax, bx) when ax > bx => (ax - bx) / 2 + bx,
            var (ax, bx) when ax == bx => ax, // kind of redundant
            _ => throw new ArgumentOutOfRangeException()
        };

        var y = (a.Value.Y, b.Value.Y) switch
        {
            var (ay, by) when ay < by => (by - ay) / 2 + ay,
            var (ay, by) when ay > by => (ay - by) / 2 + by,
            var (ay, by) when ay == by => ay, // kind of redundant
            _ => throw new ArgumentOutOfRangeException()
        };

        return new ShovelCoordinate(x, y);
    }

    public static ShovelCoordinate? Extrapolate(ShovelCoordinate? middle, ShovelCoordinate? other)
    {
        if (!middle.HasValue || !other.HasValue) return null;

        var walkToMiddleX = other.Value.X - middle.Value.X;
        var walkToMiddleY = other.Value.Y - middle.Value.Y;

        return new ShovelCoordinate(middle.Value.X - walkToMiddleX, other.Value.Y - walkToMiddleY);
    }

    public static ShovelCoordinate Forbidden => new(6767, 420);
}
