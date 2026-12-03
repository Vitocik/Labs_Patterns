using Trajectory.Contracts;
using Trajectory.Service;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new
{
    Service = "Trajectory.RemoteService",
    Status = "Healthy"
}));

app.MapPost("/api/trajectory/calculate", (TrajectoryRequest request, HttpContext context) =>
{
    // Заголовок используется только для воспроизводимой демонстрации отказов.
    // В обычном запросе он отсутствует, и сервис выполняет реальный расчёт.
    if (context.Request.Headers.TryGetValue("X-Demo-Fail", out var marker)
        && string.Equals(marker.ToString(), "true", StringComparison.OrdinalIgnoreCase))
    {
        return (IResult)Results.Problem(
            title: "Временная недоступность расчётного сервиса",
            detail: "Демонстрационный отказ для проверки Circuit Breaker.",
            statusCode: StatusCodes.Status503ServiceUnavailable);
    }

    try
    {
        return (IResult)Results.Ok(TrajectoryCalculator.Calculate(request));
    }
    catch (ArgumentException exception)
    {
        return (IResult)Results.BadRequest(new { Error = exception.Message });
    }
});

app.Run("http://localhost:5087");
