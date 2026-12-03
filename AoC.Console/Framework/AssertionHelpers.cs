using System.Diagnostics;

namespace AoC.Console.Framework;

public class Assert
{
    public static void Equal<T>(T shouldBe, T expected)
        where T : IEquatable<T>
    {
#if DEBUG

        Debug.Assert(shouldBe.Equals(expected), $"Expected: {expected}, Actual: {shouldBe}");

#endif
    }

    public static void Equal<T>(T? shouldBe, T expected)
        where T : struct
    {
#if DEBUG

        Debug.Assert(shouldBe.Equals(expected), $"Expected: {expected}, Actual: {shouldBe}");

#endif
    }
}
