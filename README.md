# Лабораторная работа №12 — Clean Architecture

**Вариант 3: «Траектория движения»**. Решение выполнено на C# 12 / .NET 8 и сохраняет предметную модель третьей лабораторной работы.

## Архитектурные слои

- `src/Domain` — доменные сущности и правила проверки параметров. Не зависит от остальных проектов.
- `src/Application` — сценарий `CalculateTrajectoryUseCase`, DTO запроса/ответа и порт `ITrajectoryCalculationEngine`. Зависит только от Domain.
- `src/Infrastructure` — адаптер `BallisticTrajectoryEngine`, реализующий порт Application. Содержит вычисление траектории.
- `src/Presentation.Console` — консольный интерфейс, presenter и Composition Root, связывающий use case с инфраструктурой.

## Направление зависимостей

`Presentation.Console → Application → Domain`

`Presentation.Console → Infrastructure → Application / Domain`

Domain не знает о консоли, инфраструктуре, форматах вывода или способе запуска. Application работает через интерфейс порта и не создаёт физический движок напрямую.

## Запуск

Нужен .NET 8 SDK. Из корня проекта:

```bash
dotnet restore TrajectoryMovementLab.sln
dotnet run --project src/Presentation.Console/Presentation.Console.csproj
```

В Windows можно запустить `START_PROJECT.bat`.

## Сценарий работы

Composition Root создаёт инфраструктурный движок, передаёт его в use case и создаёт presenter. Запрос преобразуется в доменную модель, проходит доменные проверки, передаётся через порт расчётному движку, а результат преобразуется в DTO и выводится консольным адаптером.
