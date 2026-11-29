using TrajectoryMovementLab.Application.UseCases;

namespace TrajectoryMovementLab.Presentation.ConsoleApp;

/// <summary>Внешний адаптер представления: отображает DTO в консоль.</summary>
public sealed class ConsoleTrajectoryPresenter
{
    public void Present(CalculateTrajectoryResponse response, bool showPoints)
    {
        Console.WriteLine($"\n--- {response.ScenarioName} ---");
        Console.WriteLine($"Модель: {response.ModelName}");
        Console.WriteLine($"Время полёта: {response.FlightTime:F3} с");
        Console.WriteLine($"Максимальная высота: {response.MaximumHeight:F3} м");
        Console.WriteLine($"Дальность: {response.Range:F3} м");
        Console.WriteLine($"Количество точек: {response.Points.Count}");

        if (!showPoints)
            return;

        Console.WriteLine("   t, с |      x, м |      y, м");
        Console.WriteLine("--------+-----------+----------");
        foreach (TrajectoryPointResponse point in response.Points)
            Console.WriteLine($"{point.Time,7:F2} | {point.X,9:F3} | {point.Y,8:F3}");
    }

    public void PresentError(string message) => Console.WriteLine($"ОШИБКА: {message}");
}
