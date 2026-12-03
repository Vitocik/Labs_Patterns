using System.Globalization;
using TrajectoryRepositoryLab.Models;
using TrajectoryRepositoryLab.Repository;
using TrajectoryRepositoryLab.Services;

Console.OutputEncoding = System.Text.Encoding.UTF8;
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");

string filePath = args.Length > 0
    ? args[0]
    : Path.Combine(Environment.CurrentDirectory, "data", "trajectory-scenarios.json");

ITrajectoryRepository repository = new JsonTrajectoryRepository(filePath);
var catalog = new TrajectoryCatalogService(repository, new TrajectoryCalculator());

var baseParameters = new TrajectoryParameters("Базовая траектория", 0, 0, 20, 45, 9.81, 0.5, 0);
var scenarios = new[]
{
    new TrajectoryScenario(Guid.Parse("11111111-1111-1111-1111-111111111111"),
        "Базовая траектория", baseParameters, DateTimeOffset.UtcNow),
    new TrajectoryScenario(Guid.Parse("22222222-2222-2222-2222-222222222222"),
        "Попутный ветер +5 м/с", baseParameters with { Name = "Попутный ветер", WindSpeed = 5 }, DateTimeOffset.UtcNow),
    new TrajectoryScenario(Guid.Parse("33333333-3333-3333-3333-333333333333"),
        "Встречный ветер -3 м/с", baseParameters with { Name = "Встречный ветер", WindSpeed = -3 }, DateTimeOffset.UtcNow)
};

Console.WriteLine("ЛАБОРАТОРНАЯ РАБОТА №14 — ПАТТЕРН REPOSITORY");
Console.WriteLine("ВАРИАНТ 3 — «ТРАЕКТОРИЯ ДВИЖЕНИЯ»");
Console.WriteLine(new string('=', 72));

Console.WriteLine("\n[1] Сохранение трёх сценариев в JSON-хранилище");
foreach (var scenario in scenarios)
{
    await catalog.SaveScenarioAsync(scenario);
    Console.WriteLine($"Сохранён: {scenario.Name}");
}

Console.WriteLine("\n[2] Чтение коллекции через GetAllAsync()");
var allScenarios = await catalog.GetAllScenariosAsync();
foreach (var scenario in allScenarios)
    Console.WriteLine($"{scenario.Id.ToString()[..8]} | {scenario.Name} | ветер {scenario.Parameters.WindSpeed:+0.0;-0.0;0.0} м/с");

Console.WriteLine("\n[3] Получение сценария по идентификатору и расчёт");
var selectedId = Guid.Parse("11111111-1111-1111-1111-111111111111");
var saved = await catalog.GetScenarioAsync(selectedId);
if (saved is not null)
{
    var result = await catalog.CalculateSavedScenarioAsync(selectedId);
    if (result is not null)
    {
        Console.WriteLine($"Сценарий: {saved.Name}");
        Console.WriteLine($"Время полёта: {result.FlightTime:F3} с");
        Console.WriteLine($"Максимальная высота: {result.MaximumHeight:F3} м");
        Console.WriteLine($"Дальность: {result.Range:F3} м");
        Console.WriteLine($"Точек траектории: {result.Points.Count}");
    }
}

Console.WriteLine("\n[4] Проверка удаления временного сценария");
var temporary = new TrajectoryScenario(
    Guid.Parse("44444444-4444-4444-4444-444444444444"),
    "Временный сценарий", baseParameters with { Name = "Временный сценарий", WindSpeed = 1 },
    DateTimeOffset.UtcNow);
await catalog.SaveScenarioAsync(temporary);
bool deleted = await catalog.DeleteScenarioAsync(temporary.Id);
Console.WriteLine($"Удаление выполнено: {deleted}");
Console.WriteLine($"Сценариев осталось: {(await catalog.GetAllScenariosAsync()).Count}");
Console.WriteLine($"Файл данных: {Path.GetFullPath(filePath)}");
Console.WriteLine("Демонстрация Repository завершена.");
