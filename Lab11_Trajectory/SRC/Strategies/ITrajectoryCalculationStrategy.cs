using TrajectoryMovementLab.Models;

namespace TrajectoryMovementLab.Strategies;

/// <summary>Strategy: взаимозаменяемый алгоритм расчёта траектории.</summary>
public interface ITrajectoryCalculationStrategy
{
    string Name { get; }
    TrajectoryResult Calculate(TrajectoryParameters parameters);
}
