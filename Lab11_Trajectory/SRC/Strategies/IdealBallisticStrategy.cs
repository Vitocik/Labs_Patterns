using TrajectoryMovementLab.Models;
using TrajectoryMovementLab.Validation;

namespace TrajectoryMovementLab.Strategies;

/// <summary>Concrete Strategy: идеальное движение без ветра и сопротивления.</summary>
public sealed class IdealBallisticStrategy : ITrajectoryCalculationStrategy
{
    public string Name => "Идеальная баллистическая модель";

    public TrajectoryResult Calculate(TrajectoryParameters parameters)
    {
        TrajectoryValidator.Validate(parameters);
        return TrajectoryMath.Calculate(parameters, Name, horizontalWind: 0.0, horizontalDrag: 0.0);
    }
}
