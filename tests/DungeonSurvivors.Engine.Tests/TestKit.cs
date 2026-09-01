namespace DungeonSurvivors.Engine.Tests;

/// <summary>Minimal, dependency-free test runner. Each test is a name + body; a body that throws fails.</summary>
internal static class Test
{
    public static int Passed;
    public static int Failed;

    public static void Run(string name, Action body)
    {
        try
        {
            body();
            Passed++;
            Console.WriteLine($"PASS  {name}");
        }
        catch (Exception ex)
        {
            Failed++;
            Console.WriteLine($"FAIL  {name}");
            Console.WriteLine($"      {ex.Message}");
        }
    }

    public static int Summarize()
    {
        Console.WriteLine();
        Console.WriteLine(Failed == 0
            ? $"ALL PASS ({Passed} tests)"
            : $"{Failed} FAILED, {Passed} passed");
        return Failed == 0 ? 0 : 1;
    }
}

/// <summary>Assertion helpers that throw on failure.</summary>
internal static class Check
{
    public static void True(bool condition, string message = "")
    {
        if (!condition) throw new Exception($"Expected true. {message}");
    }

    public static void False(bool condition, string message = "")
    {
        if (condition) throw new Exception($"Expected false. {message}");
    }

    public static void Equal<T>(T expected, T actual, string message = "")
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
            throw new Exception($"Expected '{expected}', got '{actual}'. {message}");
    }

    public static void Throws<TException>(Action body, string message = "")
        where TException : Exception
    {
        try
        {
            body();
        }
        catch (TException)
        {
            return;
        }
        catch (Exception ex)
        {
            throw new Exception($"Expected {typeof(TException).Name}, got {ex.GetType().Name}. {message}");
        }

        throw new Exception($"Expected {typeof(TException).Name}, nothing thrown. {message}");
    }

    /// <summary>
    /// Float comparison with a tolerance. Exact equality is meaningless once a
    /// square root or a division has been involved.
    /// </summary>
    public static void Approximately(float expected, float actual, float tolerance = 1e-4f, string message = "")
    {
        if (float.IsNaN(actual))
            throw new Exception($"Expected '{expected}', got NaN. {message}");

        if (MathF.Abs(expected - actual) > tolerance)
            throw new Exception($"Expected '{expected}' +/- {tolerance}, got '{actual}'. {message}");
    }
}
