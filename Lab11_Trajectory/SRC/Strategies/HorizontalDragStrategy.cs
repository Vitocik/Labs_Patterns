using TrajectoryMovementLab.Models;
using TrajectoryMovementLab.Validation;

namespace TrajectoryMovementLab.Strategies;

/// <summary>
/// Concrete Strategy: упрощённая модель с линейным сопротивлением по горизонтали.
/// Вертикальная составляющая остаётся баллистической, как в учебной модели.
/// </summary>
public sealed class HorizontalDragStrategy : ITrajectoryCalculationStrategy
{
    private readonly double _dragCoefficient;

    public HorizontalDragStrategy(double dragCoefficient = 0.08)
    {
        if (!double.IsFinite(dragCoefficient) || dragCoefficient <= 0)
            throw new ArgumentOutOfRangeException(nameof(dragCoefficient), "Коэффициент сопротивления должен быть положительным.");
        _dragCoefficient = dragCoefficient;
    }

    public string Name => $"Линейное горизонтальное сопротивление (k={_dragCoefficient:F2} с⁻¹)";

    public TrajectoryResult Calculate(TrajectoryParameters parameters)
    {
        TrajectoryValidator.Validate(parameters);
        return TrajectoryMath.Calculate(parameters, Name, parameters.WindSpeed, _dragCoefficient);
    }
}
