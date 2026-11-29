using System.Globalization;
using System.Text;
using TrajectoryMovementLab.Application.UseCases;
using TrajectoryMovementLab.Infrastructure.Calculation;
using TrajectoryMovementLab.Presentation.ConsoleApp;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");

Console.WriteLine(new string('=', 78));
Console.WriteLine("ЛАБОРАТОРНАЯ РАБОТА №12 — CLEAN ARCHITECTURE");
Console.WriteLine("ВАРИАНТ 3 — «ТРАЕКТОРИЯ ДВИЖЕНИЯ»");
Console.WriteLine(new string('=', 78));

// Composition Root: внешняя конфигурация связывает порт приложения с адаптером.
var engine = new BallisticTrajectoryEngine();
var useCase = new CalculateTrajectoryUseCase(engine);
var presenter = new ConsoleTrajectoryPresenter();

var scenarios = new[]
{
    new CalculateTrajectoryRequest("Базовый бросок", 0, 0, 20, 45, 9.81, 0.5, 0),
    new CalculateTrajectoryRequest("Попутный ветер +5 м/с", 0, 0, 20, 45, 9.81, 0.5, 5),
    new CalculateTrajectoryRequest("Встречный ветер -3 м/с", 0, 0, 20, 45, 9.81, 0.5, -3)
};

for (int i = 0; i < scenarios.Length; i++)
{
    try
    {
        CalculateTrajectoryResponse response = useCase.Execute(scenarios[i]);
        presenter.Present(response, showPoints: i == 1);
    }
    catch (ArgumentException ex)
    {
        presenter.PresentError(ex.Message);
    }
}

Console.WriteLine("\nРабота приложения завершена.");
