using TrajectoryMovementLab.Models;
using TrajectoryMovementLab.Validation;

namespace TrajectoryMovementLab.Strategies;

/// <summary>Concrete Strategy: постоянный ветер меняет горизонтальную скорость.</summary>
public sealed class ConstantWindStrategy : ITrajectoryCalculationStrategy
{
    public string Name => "Модель с постоянным ветром";

    public TrajectoryResult Calculate(TrajectoryParameters parameters)
    {
        TrajectoryValidator.Validate(parameters);
        return TrajectoryMath.Calculate(parameters, Name, parameters.WindSpeed, horizontalDrag: 0.0);
    }
}
