using System.Diagnostics;
using AoC.Console.Framework;
using Spectre.Console;

namespace AoC.Console._2026;


/// <summary>
/// </summary>
[Puzzle(2026, 08)]
public class Day08 : IPuzzle<string>
{
    private const string TestInput1 = """
                                      Seed: abcde
                                      Password start: 60
                                      Password length: 8
                                      """;

    public string SolvePart1(ReadOnlySpan<char> input)
    {
        input = TestInput1;

        var parameters = Parameters.Parse(input.ToString());

        var password = parameters.Seed;

        var cursor = 0;
        while (password.Length < parameters.PasswordStart + parameters.PasswordLength)
        {
            // AnsiConsole.WriteLine($"Step: {cursor+1}");
            // AnsiConsole.WriteLine(password);
            // AnsiConsole.Write(new string(' ', cursor));
            // AnsiConsole.WriteLine(new string('^', cursor + 1));

            // var oldLen = password.Length;

            password += string.Join("", password[cursor..(1 + cursor + cursor)].Reverse());
            cursor++;

            // AnsiConsole.Write(new string(' ', oldLen));
            // AnsiConsole.WriteLine(new string('v', cursor));
            //
            // AnsiConsole.WriteLine(password);
            // AnsiConsole.WriteLine();
        }

        return password[(parameters.PasswordStart-1)..(parameters.PasswordStart + parameters.PasswordLength-1)];
    }

    public string SolvePart2(ReadOnlySpan<char> input)
    {
        input = TestInput1;

        var parameters = LongParameters.Parse(input.ToString(), 0);//, 100000000000000);

        // abcde
        // a c
        //  b  e
        //    d

        // abcde
        // a c
        //  b  e
        //    d
        //   c
        //   c
        // a   e
        //    d
        //     e
        //  bc
        // a   e
        //   cde
        //  bc
        // a
        // a c
        //   cde
        //  bcde
        // a c
        //   cde
        //  b

        // Try 2
        IEnumerable<IEnumerable<int>> Iter()
        {
            for (var iteration = 0;; iteration++)
            {
                yield return IterateReverse(iteration);
            }
        }

        IEnumerable<int> IterateReverse(int iteration)
        {
            for (var reverseIteration = iteration; reverseIteration >= 0; reverseIteration--)
            {
                yield return iteration + reverseIteration;
            }
        }
        //
        // foreach (var tryit in Iter().Take(4))
        // {
        //     AnsiConsole.Write(string.Join(string.Empty, tryit));
        //     AnsiConsole.Write(' ');
        // }
        //
        // var newPassword = Iter()
        //     .SelectMany(x => x)
        //     .Skip((int) parameters.PasswordStart)
        //     .Take(parameters.PasswordLength)
        //     .Select(x => parameters.Seed[x % parameters.Seed.Length]);
        //
        // return string.Join(string.Empty, newPassword);


        //
        //
        // // Try 3
        //
        // char BadPasswordCharAt(long index)
        // {
        //     // Spot 6 (Iteration 1), password has length 5 (seed), at the 6th spot we take the first item
        //     // Spot 7 (Iteration 2), password has length 6, at 7th spot we take the third item because (iteration 2 = skip itr1 + take 2, right to left)
        //     // Spot 8 (Iteration 2), ...................... at 8th spot we take the second item because (iteration 2 = skip itr + take 2, then left)
        //     // Spot 9 (Itr       3),                        at 9th spot         take fifth item
        //     // hmm, this nears the iterator we made earlier
        //
        //     if (index < parameters.Seed.Length)
        //     {
        //         return parameters.Seed[(int) index];
        //     }
        //
        //     var indexThisIsBuiltOn = Iter()
        //         .SelectMany(x => x)
        //         .Skip((int) (index - parameters.Seed.Length))
        //         .First();
        //
        //     return PasswordCharAt(indexThisIsBuiltOn);
        // }
        //
        //
        //
        //
        // // 1 32 543 7654 98765 11109876
        //
        // // index:  0 1 2 3 4 | 5 | 6 7 | 8 9 10 | 11 12 13 14
        // // char:   a b c d e | a | c b | e d c  | c  a  e  d
        // // ref:                0 | 2 1 | 4 3 2  | 6  5  4  3 -> there is a pattern of group * 2 - index in group
        // // group:   (seed)   | 0 |  1  |   2    |     3
        // //                                                   -> group starts at index = seed + (g+1)*(g/2)
        //
        // index - seedLen = (g + 1) * (g / 2);
        //
        //
        // int FindCharInGroup(int group, int groupIndex)
        // {
        //     return (group * 2) - groupIndex;
        // }
        //
        // int FindGroupAndCharIndex(int index)
        // {
        //     var seedLen = 5;
        //
        //     // n(n + 1)/2
        //
        //     (index - seedLen) = g * (g + 1) / 2;
        //
        //     (index - seedLen) * 2 = g * (g + 1);
        //
        //
        //     (index - seedLen) * 2 = g * (g + 1);
        //                           = g^2 + g;
        //
        //
        //     g^2 + g - ((index - seedLen) * 2) = 0;
        //
        //
        //
        //
        //
        // }
        //
        //
        //
        // char GoodPasswordCharAt(long index)
        // {
        //     if (index < parameters.Seed.Length)
        //     {
        //         return parameters.Seed[(int) index];
        //     }
        //
        //
        // }
        //
        //
        //
        // Assert.Equal(PasswordCharAt(5), 'a');
        //
        // Assert.Equal(PasswordCharAt(6), 'c');
        // Assert.Equal(PasswordCharAt(7), 'b');
        //
        // Assert.Equal(PasswordCharAt(8), 'e');
        // Assert.Equal(PasswordCharAt(9), 'd');
        // Assert.Equal(PasswordCharAt(10), 'c');
        //
        // Assert.Equal(PasswordCharAt(11), 'c');
        // Assert.Equal(PasswordCharAt(12), 'a');
        // Assert.Equal(PasswordCharAt(13), 'e');
        // Assert.Equal(PasswordCharAt(14), 'd');
        //
        //
        //
        // return string.Join(string.Empty, Enumerable.Range((int)parameters.PasswordStart -1, parameters.PasswordLength)
        //     .Select(PasswordCharAt));

        return "0";

        var password = parameters.Seed;

        var iteration = 1;

        long cutOff = 0;

        while ((password.Length + cutOff) < (parameters.PasswordStart + parameters.PasswordLength))
        {
            // AnsiConsole.WriteLine($"Step: {cursor+1}");
            // AnsiConsole.WriteLine(password);
            // AnsiConsole.Write(new string(' ', cursor));
            // AnsiConsole.WriteLine(new string('^', cursor + 1));


            password += string.Join("", password[..iteration].Reverse());

            // AnsiConsole.Write(new string(' ', oldLen));
            // AnsiConsole.WriteLine(new string('v', cursor));
            //
            // AnsiConsole.WriteLine(password);
            // AnsiConsole.WriteLine();

            password = password[1..];
            cutOff += 1;

            iteration++;
        }

        var start = (int)(parameters.PasswordStart - 1 - cutOff);
        var end = start + parameters.PasswordLength;

        return password[start..end];
    }

    public string PrettyPrint(string output) => output;

    public void AssertTests()
    {
        var testParameters1 = Parameters.Parse(TestInput1);
        Assert.Equal((testParameters1.Seed, testParameters1.PasswordStart, testParameters1.PasswordLength), ("abcde", 60, 8));
    }

    private record Parameters(string Seed, int PasswordStart, int PasswordLength)
    {
        public static Parameters Parse(string input)
        {
            var lines = input.Split(Environment.NewLine);
            var seed = lines[0]["Seed: ".Length..];
            var passwordStart = int.Parse(lines[1]["Password start: ".Length..]);
            var passwordEnd = int.Parse(lines[2]["Password length: ".Length..]);

            return new Parameters(seed, passwordStart, passwordEnd);
        }
    }

    private record LongParameters(string Seed, long PasswordStart, int PasswordLength)
    {
        public static LongParameters Parse(string input, long toAdd)
        {
            var lines = input.Split(Environment.NewLine);
            var seed = lines[0]["Seed: ".Length..];
            var passwordStart = int.Parse(lines[1]["Password start: ".Length..]);
            var passwordEnd = int.Parse(lines[2]["Password length: ".Length..]);

            return new LongParameters(seed, passwordStart + toAdd, passwordEnd);
        }
    }
}
