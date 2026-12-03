using Trajectory.Contracts;

namespace Trajectory.Service;

/// <summary>Физический расчёт на стороне удалённого сервиса.</summary>
internal static class TrajectoryCalculator
{
    public static TrajectoryResponse Calculate(TrajectoryRequest p)
    {
        ArgumentNullException.ThrowIfNull(p);
        if (string.IsNullOrWhiteSpace(p.Name))
            throw new ArgumentException("Не задано название сценария.");
        if (!double.IsFinite(p.StartX) || !double.IsFinite(p.StartY) || p.StartY < 0)
            throw new ArgumentException("Координаты должны быть конечными, высота — неотрицательной.");
        if (!double.IsFinite(p.InitialSpeed) || p.InitialSpeed <= 0)
            throw new ArgumentException("Начальная скорость должна быть положительной.");
        if (!double.IsFinite(p.LaunchAngleDeg) || p.LaunchAngleDeg <= 0 || p.LaunchAngleDeg >= 90)
            throw new ArgumentException("Угол запуска должен находиться между 0° и 90°.");
        if (!double.IsFinite(p.Gravity) || p.Gravity <= 0)
            throw new ArgumentException("Ускорение свободного падения должно быть положительным.");
        if (!double.IsFinite(p.TimeStep) || p.TimeStep <= 0)
            throw new ArgumentException("Шаг расчёта должен быть положительным.");
        if (!double.IsFinite(p.WindSpeed))
            throw new ArgumentException("Скорость ветра должна быть конечным числом.");

        double angle = p.LaunchAngleDeg * Math.PI / 180.0;
        double vx = p.InitialSpeed * Math.Cos(angle);
        double vy = p.InitialSpeed * Math.Sin(angle);
        double flightTime = (vy + Math.Sqrt(vy * vy + 2.0 * p.Gravity * p.StartY)) / p.Gravity;
        double maximumHeight = p.StartY + vy * vy / (2.0 * p.Gravity);
        double range = p.StartX + (vx + p.WindSpeed) * flightTime;

        var points = new List<TrajectoryPointDto>();
        for (double time = 0.0; time < flightTime; time += p.TimeStep)
        {
            double x = p.StartX + (vx + p.WindSpeed) * time;
            double y = p.StartY + vy * time - p.Gravity * time * time / 2.0;
            points.Add(new TrajectoryPointDto(time, x, Math.Max(0.0, y)));
        }
        points.Add(new TrajectoryPointDto(flightTime, range, 0.0));

        return new TrajectoryResponse(
            "Удалённая баллистическая модель",
            flightTime,
            maximumHeight,
            range,
            points);
    }
}
