using System.Diagnostics;
using AoC.Console.Generated;
using Spectre.Console;

const int year = 2026;

var text = new FigletText($"Advent of Code {year}")
    .Centered()
    .Color(Color.Green);
AnsiConsole.Write(text);

var todaysStrategies = DiscoverPuzzle();

var c = new Calendar(todaysStrategies.First().Year, 12)
    .Culture("en-GB")
    .HighlightStyle(Style.Parse("yellow"))
    .AddCalendarEvent("Today", todaysStrategies.First().Year, 12, todaysStrategies.First().Day);

AnsiConsole.Write(c);

AnsiConsole.MarkupLine($"[bold]Selected:[/] [u]{todaysStrategies.First().Year}[/] Day [u]{todaysStrategies.First().Day}[/]");

var puzzle = DiscoverStrategy(todaysStrategies, AnsiConsole.Console);

var runSelection = new SelectionPrompt<string>()
    .Title("Operation")
    .AddChoices("Run", "Benchmark");

var runAnswer = runSelection.Show(AnsiConsole.Console);

if (runAnswer == "Run")
{
    var table = new Table()
        .AddColumns(new TableColumn("Part 1"), new TableColumn("Part 2"))
        .AddEmptyRow()
        .AddEmptyRow();

    puzzle.RunTests();

    await AnsiConsole.Live(table)
        .StartAsync(async ctx =>
        {
            var t1 = Task.Run(() =>
            {
                var timestamp = Stopwatch.GetTimestamp();
                var part1 = puzzle.RunPart1();
                var elapsed = Stopwatch.GetElapsedTime(timestamp);
                table.UpdateCell(0, 0, part1);
                table.UpdateCell(1, 0, new Markup($"Took {elapsed}"));
                ctx.Refresh();
            });

            var t2 = Task.Run(() =>
            {
                var timestamp = Stopwatch.GetTimestamp();
                var part2 = puzzle.RunPart2();
                var elapsed = Stopwatch.GetElapsedTime(timestamp);
                table.UpdateCell(0, 1, part2);
                table.UpdateCell(1, 1, new Markup($"Took {elapsed}"));
                ctx.Refresh();
            });

            await Task.WhenAll(t1, t2);
        });
}
else if (runAnswer == "Benchmark")
{
    puzzle.RunBenchmark();
}

return;

static List<IGeneratedPuzzle> DiscoverPuzzle(int? dayOverride = null)
{
    return PuzzleCollection.Puzzles.GroupBy(x => (x.Year, x.Day))
        .OrderByDescending(x => x.Key.Year * 100 + x.Key.Day)
        .First(x => dayOverride is null || dayOverride == x.Key.Day)
        .ToList();
}

static IGeneratedPuzzle DiscoverStrategy(List<IGeneratedPuzzle> candidates, IAnsiConsole console)
{
    if (candidates.Count == 1)
    {
        return candidates[0];
    }

    var runSelection = new SelectionPrompt<string>()
        .Title("Strategy")
        .AddChoices(candidates.Select(x => x.Strategy ?? "Default").ToList());

    var runAnswer = runSelection.Show(console);

    console.WriteLine($"Strategy: {runAnswer}");

    return candidates.FirstOrDefault(x => x.Strategy == runAnswer)
           ?? candidates.Single(x => x.Strategy is null);
}
