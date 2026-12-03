namespace Trajectory.Client.Resilience;

/// <summary>Исключение для запроса, отклонённого разомкнутым автоматом.</summary>
public sealed class CircuitOpenException : Exception
{
    public TimeSpan RetryAfter { get; }

    public CircuitOpenException(TimeSpan retryAfter)
        : base($"Circuit Breaker открыт. Повторите запрос примерно через {Math.Max(0, retryAfter.TotalSeconds):F1} с.")
    {
        RetryAfter = retryAfter;
    }
}
