using System.Reflection;
using AoC.Console.Framework;
using BenchmarkDotNet.Attributes;
using Spectre.Console;

namespace AoC.Console._2026;

/// <summary>
///
/// </summary>
[Puzzle(2026, 06)]
public class Day06 : IPuzzle<int, string>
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

    public string SolvePart2(ReadOnlySpan<char> input)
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

        PrintMap(map);

        // Muhaha let's do this manually
        var lightOneAt = WhereIs(1); // 36, 27
        var lightTwoAt = WhereIs(2); // 7, 9
        var lightThreeAt = WhereIs(3); // 31, 36
        var lightTwentyTwentySixAt = WhereIs(2026); // 16, 14

        var targetLightOne = (X: 47, Y: 30);
        var targetLightTwo = (X: 29, Y: 59);
        // The light with ID 1 goes at coordinates 47,30.
        // The light with ID 2 goes at coordinates 29,59.
        // The light with ID 3 goes at coordinates 56,35.


        Func<(int,int),(int,int)> FindFlipRotation()
        {
            int xOffsetBetweenOneAndTwo = lightOneAt.X - lightTwoAt.X;
            int yOffsetBetweenOneAndTwo = lightOneAt.Y - lightTwoAt.Y;

            int targetXOffset = targetLightOne.X - targetLightTwo.X;
            int targetYOffset = targetLightOne.Y - targetLightTwo.Y;

            var shouldFlipX = Math.Sign(xOffsetBetweenOneAndTwo) != Math.Sign(targetXOffset);
            var shouldFlipY = Math.Sign(yOffsetBetweenOneAndTwo) != Math.Sign(targetYOffset);

            return (c) => (c.Item1 * (shouldFlipX ? -1 : 1), c.Item2 * (shouldFlipY ? -1 : 1));
        }

        Func<(int, int), (double, double)> FindScaleRotation()
        {
            var sourceVectorX = lightTwoAt.X - lightOneAt.X;
            var sourceVectorY = lightTwoAt.Y - lightOneAt.Y;

            var targetVectorX = targetLightTwo.X - targetLightOne.X;
            var targetVectorY = targetLightTwo.Y - targetLightOne.Y;

            var sourceDist = Math.Sqrt(Math.Pow(sourceVectorX, 2) + Math.Pow(sourceVectorY, 2));
            var targetDist = Math.Sqrt(Math.Pow(targetVectorX, 2) + Math.Pow(targetVectorY, 2));

            // TODO: should be float?
            var scale = targetDist / sourceDist;

            return c => (c.Item1 * scale, c.Item2 * scale);
        }

        Func<(double, double), (int, int)> FindRotateRotation()
        {

        }

        var offsetX = 47 - lightOneAt.X; // 11
        var offsetY = 30 - lightOneAt.Y; // 3

        // 18, 12
        var whereWouldTwoEndUp = (X: lightTwoAt.X + offsetX, Y: lightTwoAt.Y + offsetY);

        var stretchX = 29f / whereWouldTwoEndUp.X;
        var stretchY = 59f / whereWouldTwoEndUp.Y;

        var withThisRuleThreeWouldBeAt =
            (X: (lightThreeAt.X + offsetX) * stretchX, Y: (lightThreeAt.Y + offsetY) * stretchY);
        var orAt =
            (X: (lightThreeAt.X + offsetY) * stretchY, Y: (lightThreeAt.Y + offsetX) * stretchX);
        Assert.Equal(withThisRuleThreeWouldBeAt, (56, 35));


        var isFlipped = whereWouldTwoEndUp switch
        {
            (29, 59) => false,
            (59, 29) => true,
            _ => throw new InvalidOperationException("I have no idea"),
        };

        var str = (isFlipped) switch
        {
            false => $"{lightTwentyTwentySixAt.X + offsetX},{lightTwentyTwentySixAt.Y + offsetY}",
            true => $"{lightTwentyTwentySixAt.Y + offsetX},{lightTwentyTwentySixAt.X + offsetY}",
        };

        return str;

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

    public string PrettyPrint(string output) => output;

    public void AssertTests()
    {
        const string testInput = "7-8\n6-9,8\n1-4,6\n5-7,6,2\n9-2,4\n3-1\n8-3";
        Assert.Equal(testInput, string.Join('\n', Connection.Parse(testInput)));
    }
}
