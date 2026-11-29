using TrajectoryMovementLab.Models;

namespace TrajectoryMovementLab.Strategies;

/// <summary>Общая баллистическая математика для разных расчётных стратегий.</summary>
internal static class TrajectoryMath
{
    public static TrajectoryResult Calculate(
        TrajectoryParameters p,
        string strategyName,
        double horizontalWind,
        double horizontalDrag)
    {
        double angle = p.LaunchAngleDeg * Math.PI / 180.0;
        double vx = p.InitialSpeed * Math.Cos(angle);
        double vy = p.InitialSpeed * Math.Sin(angle);
        double flightTime = (vy + Math.Sqrt(vy * vy + 2.0 * p.Gravity * p.StartY)) / p.Gravity;
        double maximumHeight = p.StartY + vy * vy / (2.0 * p.Gravity);

        double RangeAt(double time) => HorizontalPosition(p, vx, horizontalWind, horizontalDrag, time);
        double range = RangeAt(flightTime);
        var points = new List<TrajectoryPoint>();
        for (double time = 0.0; time < flightTime; time += p.TimeStep)
        {
            double x = RangeAt(time);
            double y = p.StartY + vy * time - p.Gravity * time * time / 2.0;
            points.Add(new TrajectoryPoint(time, x, Math.Max(0.0, y)));
        }
        points.Add(new TrajectoryPoint(flightTime, range, 0.0));

        return new TrajectoryResult(strategyName, flightTime, maximumHeight, range, points);
    }

    private static double HorizontalPosition(
        TrajectoryParameters p,
        double initialHorizontalSpeed,
        double wind,
        double drag,
        double time)
    {
        double speed = initialHorizontalSpeed + wind;
        if (drag <= 0.0)
            return p.StartX + speed * time;

        // При линейном сопротивлении v_x(t) = v_x(0) * exp(-k*t).
        // Интеграл скорости даёт перемещение speed * (1 - exp(-k*t)) / k.
        return p.StartX + speed * (1.0 - Math.Exp(-drag * time)) / drag;
    }
}
