using TrajectoryMovementLab.Domain.Entities;

namespace TrajectoryMovementLab.Domain.Rules;

/// <summary>Доменное правило корректности параметров баллистической задачи.</summary>
public static class TrajectoryParameterRules
{
    public static void Validate(TrajectoryParameters p)
    {
        ArgumentNullException.ThrowIfNull(p);
        if (string.IsNullOrWhiteSpace(p.Name))
            throw new ArgumentException("Не задано название сценария.", nameof(p));
        if (!double.IsFinite(p.StartX) || !double.IsFinite(p.StartY) || p.StartY < 0)
            throw new ArgumentOutOfRangeException(nameof(p), "Координаты должны быть конечными, начальная высота — неотрицательной.");
        if (!double.IsFinite(p.InitialSpeed) || p.InitialSpeed <= 0)
            throw new ArgumentOutOfRangeException(nameof(p), "Начальная скорость должна быть положительной.");
        if (!double.IsFinite(p.LaunchAngleDeg) || p.LaunchAngleDeg <= 0 || p.LaunchAngleDeg >= 90)
            throw new ArgumentOutOfRangeException(nameof(p), "Угол должен находиться строго между 0° и 90°.");
        if (!double.IsFinite(p.Gravity) || p.Gravity <= 0)
            throw new ArgumentOutOfRangeException(nameof(p), "Ускорение свободного падения должно быть положительным.");
        if (!double.IsFinite(p.TimeStep) || p.TimeStep <= 0)
            throw new ArgumentOutOfRangeException(nameof(p), "Шаг дискретизации должен быть положительным.");
        if (!double.IsFinite(p.WindSpeed))
            throw new ArgumentOutOfRangeException(nameof(p), "Скорость ветра должна быть конечным числом.");
    }
}
