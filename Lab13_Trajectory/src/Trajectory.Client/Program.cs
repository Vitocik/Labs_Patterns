using System.Globalization;
using System.Net.Http.Json;
using Trajectory.Client.Resilience;
using Trajectory.Contracts;

Console.OutputEncoding = System.Text.Encoding.UTF8;
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");

const string serviceAddress = "http://localhost:5087/";
var breaker = new CircuitBreakerHandler(
    new HttpClientHandler(),
    failureThreshold: 2,
    openDuration: TimeSpan.FromSeconds(3));
using var client = new HttpClient(breaker)
{
    BaseAddress = new Uri(serviceAddress),
    Timeout = TimeSpan.FromSeconds(5)
};

var parameters = new TrajectoryRequest(
    "Базовый бросок", 0, 0, 20, 45, 9.81, 0.5, 0);

Console.WriteLine("ЛАБОРАТОРНАЯ РАБОТА №13 — CIRCUIT BREAKER");
Console.WriteLine("ВАРИАНТ 3 — «ТРАЕКТОРИЯ ДВИЖЕНИЯ»");
Console.WriteLine(new string('=', 68));
Console.WriteLine("Запустите Trajectory.Service перед запуском клиента.");

await SendScenarioAsync("[1] Штатный запрос", simulateFailure: false);
await SendScenarioAsync("[2] Демонстрационный отказ №1", simulateFailure: true);
await SendScenarioAsync("[3] Демонстрационный отказ №2", simulateFailure: true);
await SendScenarioAsync("[4] Запрос при разомкнутом автомате", simulateFailure: false);

Console.WriteLine("\nОжидание окончания периода блокировки (3 секунды)...");
await Task.Delay(TimeSpan.FromMilliseconds(3200));
await SendScenarioAsync("[5] Пробный запрос в состоянии HalfOpen", simulateFailure: false);

Console.WriteLine("\nИтоговое состояние Circuit Breaker: " + breaker.State);
Console.WriteLine("Демонстрация завершена.");

async Task SendScenarioAsync(string title, bool simulateFailure)
{
    Console.WriteLine($"\n{title}");
    using var request = new HttpRequestMessage(HttpMethod.Post, "api/trajectory/calculate")
    {
        Content = JsonContent.Create(parameters)
    };

    if (simulateFailure)
        request.Headers.Add("X-Demo-Fail", "true");

    try
    {
        using var response = await client.SendAsync(request);
        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<TrajectoryResponse>();
            if (result is not null)
            {
                Console.WriteLine($"HTTP: {(int)response.StatusCode}");
                Console.WriteLine($"Время полёта: {result.FlightTime:F3} с");
                Console.WriteLine($"Максимальная высота: {result.MaximumHeight:F3} м");
                Console.WriteLine($"Дальность: {result.Range:F3} м");
            }
        }
        else
        {
            Console.WriteLine($"Удалённый сервис вернул HTTP {(int)response.StatusCode}.");
        }
    }
    catch (CircuitOpenException exception)
    {
        Console.WriteLine("Запрос не отправлен: " + exception.Message);
    }
    catch (HttpRequestException exception)
    {
        Console.WriteLine("Сетевая ошибка: " + exception.Message);
    }

    Console.WriteLine($"Состояние автомата: {breaker.State}; ошибок подряд: {breaker.ConsecutiveFailures}");
}
