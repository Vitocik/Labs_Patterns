using TrajectoryMovementLab.Models;
using TrajectoryMovementLab.Strategies;
using TrajectoryMovementLab.Validation;

namespace TrajectoryMovementLab.Reports;

/// <summary>
/// Template Method: Run фиксирует общий порядок действий, а наследники определяют
/// конкретное представление результатов и необязательные этапы.
/// </summary>
public abstract class TrajectoryReportTemplate
{
    private readonly ITrajectoryCalculationStrategy _strategy;

    protected TrajectoryReportTemplate(ITrajectoryCalculationStrategy strategy)
    {
        _strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
    }

    // Шаблонный метод — последовательность шагов не переопределяется наследниками.
    public TrajectoryResult Run(TrajectoryParameters parameters)
    {
        TrajectoryValidator.Validate(parameters);
        BeforeCalculation(parameters);
        TrajectoryResult result = _strategy.Calculate(parameters);
        PrintHeader(parameters, result);
        PrintSummary(result);
        PrintAdditionalInformation(result);
        AfterCalculation(parameters, result);
        return result;
    }

    protected virtual void BeforeCalculation(TrajectoryParameters parameters) { }

    protected abstract void PrintHeader(TrajectoryParameters parameters, TrajectoryResult result);

    protected abstract void PrintSummary(TrajectoryResult result);

    protected virtual void PrintAdditionalInformation(TrajectoryResult result) { }

    protected virtual void AfterCalculation(TrajectoryParameters parameters, TrajectoryResult result) { }
}
