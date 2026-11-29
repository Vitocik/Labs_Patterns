using TrajectoryMovementLab.Application.Ports;
using TrajectoryMovementLab.Domain.Entities;
using TrajectoryMovementLab.Domain.Rules;

namespace TrajectoryMovementLab.Application.UseCases;

/// <summary>
/// Application Interactor: координирует проверку, вызов порта и преобразование DTO.
/// Не знает о консоли и конкретной реализации физического движка.
/// </summary>
public sealed class CalculateTrajectoryUseCase
{
    private readonly ITrajectoryCalculationEngine _engine;

    public CalculateTrajectoryUseCase(ITrajectoryCalculationEngine engine)
    {
        _engine = engine ?? throw new ArgumentNullException(nameof(engine));
    }

    public CalculateTrajectoryResponse Execute(CalculateTrajectoryRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        var parameters = new TrajectoryParameters(
            request.Name, request.StartX, request.StartY, request.InitialSpeed,
            request.LaunchAngleDeg, request.Gravity, request.TimeStep, request.WindSpeed);

        TrajectoryParameterRules.Validate(parameters);
        TrajectoryResult result = _engine.Calculate(parameters);

        return new CalculateTrajectoryResponse(
            request.Name,
            result.ModelName,
            result.FlightTime,
            result.MaximumHeight,
            result.Range,
            result.Points.Select(p => new TrajectoryPointResponse(p.Time, p.X, p.Y)).ToArray());
    }
}
