using AoC.Console.Framework;
using Spectre.Console;

namespace AoC.Console._2026;

/// <summary>
// BenchmarkDotNet v0.14.0, Windows 11 (10.0.26300.9974)
// Unknown processor
// .NET SDK 11.0.100
//   [Host]     : .NET 11.0.0 (11.0.26.53018), X64 AOT AVX2
//   DefaultJob : .NET 11.0.0 (11.0.26.53018), X64 RyuJIT AVX2
//
//
// | Method | Mean     | Error     | StdDev    | Median   | Allocated |
// |------- |---------:|----------:|----------:|---------:|----------:|
// | Part1  | 2.091 ms | 0.0474 ms | 0.1382 ms | 2.076 ms |  32.46 MB |
// | Part2  | 2.057 ms | 0.0591 ms | 0.1706 ms | 1.987 ms |  32.46 MB |
/// </summary>
[Puzzle(2026, 06)]
public class Day06 : IPuzzle<int, (int X, int Y)>
{
    record struct Connection(int From, int[] To)
    {
        public static List<Connection> Parse(ReadOnlySpan<char> input)
        {
            var collection = new List<Connection>();
            foreach (var line in input.EnumerateLines())
            {
                var dash = line.IndexOf('-');
                var from = int.Parse(line[..dash]);
                // I know Span<>.Split is much more efficient.. but I don't care at this point
                var commaSplits = line[(dash + 1)..].ToString().Split(',').Select(int.Parse).ToArray();
                collection.Add(new Connection(from, commaSplits));
            }

            return collection;
        }

        public override string ToString()
        {
            return $"{From}-{string.Join(',', To)}";
        }
    }

    public int SolvePart1(ReadOnlySpan<char> input)
    {
        // input = "7-8\n6-9,8\n1-4,6\n5-7,6,2\n9-2,4\n3-1\n8-3";

        // 4--9--2--10
        // |  |  |  |
        // 1--6--5--11
        // |  |  |  |
        // 3--8--7--12
        // |  |  |  |
        // 13-14-15-16
        // input = "7-8\n6-9,8\n1-4,6\n5-7,6,2\n9-2,4\n3-1\n8-3\n10-2\n12-7\n11-5,10,12\n13-3,14\n14-8,15\n15-7,16\n16-12";

        var connections = Connection.Parse(input);

        var allConnectionsByLight = BuildCompleteConnectionView(connections);

        var firstCorner = allConnectionsByLight.First(x => x.Value.Count is 2);

        // Instructions say map is a square
        var mapWidth = (int)Math.Sqrt(allConnectionsByLight.Count);
        var map = new int[mapWidth, mapWidth];

        var used = new HashSet<int>();

        Put(firstCorner.Key, (0, 0), map, used);
        Put(firstCorner.Value[0], (1, 0), map, used);
        Put(firstCorner.Value[1], (0, 1), map, used);

        var queue = new Queue<(int X, int Y)>([(0, 0)]);

        while (queue.TryDequeue(out var parentToVisit))
        {
            FindIntersectionAndWriteNumbers(queue, mapWidth, used, allConnectionsByLight, map, parentToVisit);
        }

        var middle = map[mapWidth / 2, mapWidth / 2];
        return middle;
    }

    public (int X, int Y) SolvePart2(ReadOnlySpan<char> input)
    {
        // input = "7-8\n6-9,8\n1-4,6\n5-7,6,2\n9-2,4\n3-1\n8-3";

        // 4--9--2--10
        // |  |  |  |
        // 1--6--5--11
        // |  |  |  |
        // 3--8--7--12
        // |  |  |  |
        // 13-14-15-16
        // input = "7-8\n6-9,8\n1-4,6\n5-7,6,2\n9-2,4\n3-1\n8-3\n10-2\n12-7\n11-5,10,12\n13-3,14\n14-8,15\n15-7,16\n16-12";

        var connections = Connection.Parse(input);

        var allConnectionsByLight = BuildCompleteConnectionView(connections);

        var firstCorner = allConnectionsByLight.First(x => x.Value.Count is 2);

        // Instructions say map is a square
        var mapWidth = (int)Math.Sqrt(allConnectionsByLight.Count);
        var map = new int[mapWidth, mapWidth];

        var used = new HashSet<int>();

        Put(firstCorner.Key, (0, 0), map, used);
        Put(firstCorner.Value[0], (1, 0), map, used);
        Put(firstCorner.Value[1], (0, 1), map, used);

        var queue = new Queue<(int X, int Y)>([(0, 0)]);

        while (queue.TryDequeue(out var parentToVisit))
        {
            FindIntersectionAndWriteNumbers(queue, mapWidth, used, allConnectionsByLight, map, parentToVisit);
        }

        // ok, we have the map again (except bottom right corner.. bug)

        // PrintMap(map);

        // Muhaha let's do this manually
        var lightOneAt = WhereIs(1); // 36, 27
        var lightTwoAt = WhereIs(2); // 7, 9
        var lightThreeAt = WhereIs(3); // 31, 36
        var lightTwentyTwentySixAt = WhereIs(2026); // 16, 14

        var targetLightOne = (X: 47, Y: 30);
        var targetLightTwo = (X: 29, Y: 59);
        var targetLightThree = (X: 56, Y: 35);


        IEnumerable<Func<(int X, int Y), (int X, int Y)>> Rotations()
        {
            yield return x => x;
            yield return x => (x.X, -x.Y);
            yield return x => (-x.X, x.Y);
            yield return x => (-x.X, -x.Y);

            yield return x => (x.Y, x.X);
            yield return x => (-x.Y, x.X);
            yield return x => (x.Y, -x.X);
            yield return x => (-x.Y, -x.X);
        }

        foreach (var rotation in Rotations())
        {
            var rotatedLightOne = rotation(lightOneAt);

            // AnsiConsole.WriteLine($"Trying rotation: {rotation.ToString()}");

            var offsetToTarget = (targetLightOne.X - rotatedLightOne.X, targetLightOne.Y - rotatedLightOne.Y);

            Assert.Equal(AddOffset(rotatedLightOne, offsetToTarget), targetLightOne);

            // let's check
            var possibleTargetLightTwo = AddOffset(rotation(lightTwoAt), offsetToTarget);
            var matchesTwo = (possibleTargetLightTwo == targetLightTwo);
            // AnsiConsole.WriteLine("Matches?: " + matchesTwo);

            var possibleTargetLightThree = AddOffset(rotation(lightThreeAt), offsetToTarget);
            var matchesThree = (possibleTargetLightThree == targetLightThree);
            // AnsiConsole.WriteLine("Matches?: " + matchesThree);

            if (matchesTwo && matchesThree)
            {
                return AddOffset(rotation(lightTwentyTwentySixAt), offsetToTarget);
            }
        }

        return (-1, -1);

        static (int X, int Y) AddOffset((int X, int Y) coordinate, (int X, int Y) offset)
        {
            return (coordinate.X + offset.X, coordinate.Y + offset.Y);
        }

        (int X, int Y) WhereIs(int target)
        {
            for (var y = 0; y < mapWidth; y++)
            {
                for (var x = 0; x < mapWidth; x++)
                {
                    if (map[x, y] == target)
                    {
                        return (x, y);
                    }
                }
            }

            throw new InvalidOperationException("Light not present");
        }
    }

    private static void FindIntersectionAndWriteNumbers(
        Queue<(int X, int Y)> queue,
        int mapWidth,
        HashSet<int> used,
        Dictionary<int, List<int>> dictionary,
        int[,] map,
        (int X, int Y) parent)
    {
        // PrintMap(map);
        // AnsiConsole.WriteLine($"Looking at {parent}");
        // always look one right and one down

        var a = map[parent.X + 1, parent.Y];
        var b = map[parent.X, parent.Y + 1];
        // AnsiConsole.WriteLine($"Comparing {a} and {b}");

        var aConnections = dictionary[a];
        var bConnections = dictionary[b];

        // might be already set by the down movement
        if (map[parent.X + 1, parent.Y + 1] is 0)
        {
            var intersecting = aConnections.Intersect(bConnections)
                .Except(used) // not the parent they already share
                .SingleOrDefault();

            Put(intersecting, (parent.X + 1, parent.Y + 1), map, used);
        }

        // Can we go one more to the right?
        if (parent.X + 2 < mapWidth)
        {
            if (map[parent.X + 2, parent.Y] == 0)
            {
                var nextToA = aConnections.Except(used).Single();
                Put(nextToA, (parent.X + 2, parent.Y), map, used);

                // Then repeat from A
                queue.Enqueue((parent.X + 1, parent.Y));
            }
        }

        // Can we also go one more down?
        if (parent.Y + 2 < mapWidth)
        {
            var nextToB = bConnections.Except(used).Single();
            Put(nextToB, (parent.X, parent.Y + 2), map, used);


            // Then repeat from B
            queue.Enqueue((parent.X, parent.Y + 1));
        }
    }

    private static void Put(int val, (int X, int Y) coordinate, int[,] map, HashSet<int> used)
    {
        map[coordinate.X, coordinate.Y] = val;
        used.Add(val);
    }

    private static void PrintMap(int[,] map)
    {
        AnsiConsole.WriteLine();
        for (var y = 0; y < map.GetLength(0); y++)
        {
            for (var x = 0; x < map.GetLength(0); x++) // square
            {
                AnsiConsole.Write(map[x, y].ToString("0000" + " "));
            }

            AnsiConsole.WriteLine();
        }
    }

    private static Dictionary<int, List<int>> BuildCompleteConnectionView(List<Connection> connections)
    {
        var allConnectionsByLight = new Dictionary<int, List<int>>();

        foreach (var connection in connections)
        {
            if (allConnectionsByLight.TryGetValue(connection.From, out var fromList))
            {
                fromList.AddRange(connection.To);
            }
            else
            {
                allConnectionsByLight.Add(connection.From, [.. connection.To]);
            }

            foreach (var to in connection.To)
            {
                if (allConnectionsByLight.TryGetValue(to, out var tos))
                {
                    tos.Add(connection.From);
                }
                else
                {
                    allConnectionsByLight.Add(to, [connection.From]);
                }
            }
        }

        return allConnectionsByLight;
    }

    public string PrettyPrint(int output) => output.ToString();

    public string PrettyPrint((int X,int Y) output) => $"{output.X},{output.Y}";

    public void AssertTests()
    {
        const string testInput = "7-8\n6-9,8\n1-4,6\n5-7,6,2\n9-2,4\n3-1\n8-3";
        Assert.Equal(testInput, string.Join('\n', Connection.Parse(testInput)));
    }
}
