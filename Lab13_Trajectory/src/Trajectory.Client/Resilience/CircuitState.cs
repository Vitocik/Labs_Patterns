namespace Trajectory.Client.Resilience;

/// <summary>Состояния автомата Circuit Breaker.</summary>
public enum CircuitState
{
    Closed,
    Open,
    HalfOpen
}
