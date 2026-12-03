using TrajectoryRepositoryLab.Models;
using TrajectoryRepositoryLab.Validation;

namespace TrajectoryRepositoryLab.Services;

/// <summary>Расчётная часть предметной области; не зависит от способа хранения сценариев.</summary>
public sealed class TrajectoryCalculator
{
    public TrajectoryResult Calculate(TrajectoryParameters p)
    {
        TrajectoryValidator.Validate(p);

        double angle = p.LaunchAngleDeg * Math.PI / 180.0;
        double vx = p.InitialSpeed * Math.Cos(angle);
        double vy = p.InitialSpeed * Math.Sin(angle);
        double flightTime = (vy + Math.Sqrt(vy * vy + 2.0 * p.Gravity * p.StartY)) / p.Gravity;
        double maximumHeight = p.StartY + vy * vy / (2.0 * p.Gravity);
        double range = p.StartX + (vx + p.WindSpeed) * flightTime;

        var points = new List<TrajectoryPoint>();
        for (double time = 0.0; time < flightTime; time += p.TimeStep)
        {
            double x = p.StartX + (vx + p.WindSpeed) * time;
            double y = p.StartY + vy * time - p.Gravity * time * time / 2.0;
            points.Add(new TrajectoryPoint(time, x, Math.Max(0.0, y)));
        }
        points.Add(new TrajectoryPoint(flightTime, range, 0.0));

        return new TrajectoryResult("Баллистическая модель", flightTime, maximumHeight, range, points);
    }
}
