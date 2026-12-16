using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Services.Utilities;

public static class Guard
{
    public static void NotNull([NotNull] string? value,
        [CallerArgumentExpression("value")] string? parameterName = null)
    {
        if (value == null) throw new ArgumentNullException(parameterName);
    }

    public static void NotNull([NotNull] Uri? value, [CallerArgumentExpression("value")] string? parameterName = null)
    {
        if (value == null) throw new ArgumentNullException(parameterName);
    }

    public static string NotNullOrWhiteSpace([NotNull] string? value,
        [CallerArgumentExpression("value")] string? parameterName = null) =>
        string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Value cannot be null, empty, or white space.", parameterName)
            : value;

    public static int Positive(int value, [CallerArgumentExpression("value")] string? parameterName = null) =>
        value <= 0 ? throw new ArgumentException("Value must be positive (greater than zero).", parameterName) : value;

    public static int NotNegative(int value, [CallerArgumentExpression("value")] string? parameterName = null) =>
        value < 0 ? throw new ArgumentException("Value cannot be negative.", parameterName) : value;
}
