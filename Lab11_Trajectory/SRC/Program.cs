using System.Globalization;
using System.Text;
using TrajectoryMovementLab.Models;
using TrajectoryMovementLab.Reports;
using TrajectoryMovementLab.Strategies;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");

Console.WriteLine(new string('=', 78));
Console.WriteLine("ЛАБОРАТОРНАЯ РАБОТА №11 — СТРАТЕГИЯ И ШАБЛОННЫЙ МЕТОД");
Console.WriteLine("ВАРИАНТ 3 — «ТРАЕКТОРИЯ ДВИЖЕНИЯ»");
Console.WriteLine(new string('=', 78));

var baseParameters = new TrajectoryParameters(
    "Базовый бросок", 0.0, 0.0, 20.0, 45.0, 9.81, 0.5, 0.0);

Console.WriteLine("\n[1] ИДЕАЛЬНАЯ СТРАТЕГИЯ + КРАТКИЙ ШАБЛОН ОТЧЁТА");
var idealReport = new SummaryTrajectoryReport(new IdealBallisticStrategy());
idealReport.Run(baseParameters);

Console.WriteLine("\n[2] СТРАТЕГИЯ ПОСТОЯННОГО ВЕТРА + ПОДРОБНЫЙ ШАБЛОН ОТЧЁТА");
var tailwind = baseParameters with { Name = "Попутный ветер +5 м/с", WindSpeed = 5.0 };
var windReport = new DetailedTrajectoryReport(new ConstantWindStrategy());
windReport.Run(tailwind);

Console.WriteLine("\n[3] ЗАМЕНА СТРАТЕГИИ: ВСТРЕЧНЫЙ ВЕТЕР -3 м/с");
var headwind = baseParameters with { Name = "Встречный ветер -3 м/с", WindSpeed = -3.0 };
new SummaryTrajectoryReport(new ConstantWindStrategy()).Run(headwind);

Console.WriteLine("\n[4] АЛЬТЕРНАТИВНАЯ СТРАТЕГИЯ: ГОРИЗОНТАЛЬНОЕ СОПРОТИВЛЕНИЕ");
new SummaryTrajectoryReport(new HorizontalDragStrategy(0.08)).Run(baseParameters);

Console.WriteLine("\nПроверка завершена: стратегия и формат отчёта выбираются независимо.");
