namespace LinqPractice.Common;

public record ExerciseTestResult(
    bool Passed,
    bool NotImplemented,
    string Message,
    string? ActualOutput = null,
    string? ExpectedOutput = null
)
{
    public static ExerciseTestResult Success(string message, string? actual = null, string? expected = null)
        => new(true, false, message, actual, expected);

    public static ExerciseTestResult Failure(string message, string? actual = null, string? expected = null)
        => new(false, false, message, actual, expected);

    public static ExerciseTestResult Pending(string message = "Not implemented yet.")
        => new(false, true, message);
}

public interface ILinqExercise
{
    int Number { get; }
    string Title { get; }
    string Category { get; }
    string Problem { get; }
    string Purpose { get; }
    string GivenInput { get; }
    string ExpectedOutput { get; }
    IReadOnlyList<string> Hints { get; }
    IReadOnlyList<string> Explanations { get; }
    string SolutionCode { get; }

    ExerciseTestResult RunTest();
    void RunSample();
}

public abstract class LinqExerciseBase : ILinqExercise
{
    public abstract int Number { get; }
    public abstract string Title { get; }
    public abstract string Category { get; }
    public abstract string Problem { get; }
    public abstract string Purpose { get; }
    public abstract string GivenInput { get; }
    public abstract string ExpectedOutput { get; }
    public abstract IReadOnlyList<string> Hints { get; }
    public abstract IReadOnlyList<string> Explanations { get; }
    public abstract string SolutionCode { get; }

    public abstract ExerciseTestResult RunTest();
    public abstract void RunSample();

    protected static bool SequencesEqual<T>(IEnumerable<T>? a, IEnumerable<T>? b)
    {
        if (a is null && b is null) return true;
        if (a is null || b is null) return false;
        return a.SequenceEqual(b);
    }

    protected static bool DictionariesEqual<TKey, TValue>(
        IDictionary<TKey, TValue>? a,
        IDictionary<TKey, TValue>? b,
        IEqualityComparer<TValue>? valueComparer = null) where TKey : notnull
    {
        if (a is null && b is null) return true;
        if (a is null || b is null) return false;
        if (a.Count != b.Count) return false;

        valueComparer ??= EqualityComparer<TValue>.Default;
        foreach (var kvp in a)
        {
            if (!b.TryGetValue(kvp.Key, out var bVal) || !valueComparer.Equals(kvp.Value, bVal))
                return false;
        }
        return true;
    }
}
