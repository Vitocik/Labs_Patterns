using System.Text.Json;
using TrajectoryRepositoryLab.Models;

namespace TrajectoryRepositoryLab.Repository;

/// <summary>
/// Реализация Repository для JSON-файла. Вся сериализация и файловый ввод-вывод
/// изолированы от прикладного сервиса и предметной модели.
/// </summary>
public sealed class JsonTrajectoryRepository : ITrajectoryRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    private readonly string _filePath;
    private readonly SemaphoreSlim _gate = new(1, 1);

    public JsonTrajectoryRepository(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        _filePath = Path.GetFullPath(filePath);
    }

    public async Task SaveAsync(TrajectoryScenario scenario, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(scenario);
        await _gate.WaitAsync(cancellationToken);
        try
        {
            var items = await ReadUnsafeAsync(cancellationToken);
            int index = items.FindIndex(item => item.Id == scenario.Id);
            if (index >= 0)
                items[index] = scenario; // Повторное сохранение того же ID обновляет запись.
            else
                items.Add(scenario);

            await WriteUnsafeAsync(items, cancellationToken);
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<TrajectoryScenario?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            var items = await ReadUnsafeAsync(cancellationToken);
            return items.FirstOrDefault(item => item.Id == id);
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<IReadOnlyList<TrajectoryScenario>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            var items = await ReadUnsafeAsync(cancellationToken);
            return items.OrderBy(item => item.CreatedAtUtc).ToArray();
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            var items = await ReadUnsafeAsync(cancellationToken);
            int removed = items.RemoveAll(item => item.Id == id);
            if (removed > 0)
                await WriteUnsafeAsync(items, cancellationToken);
            return removed > 0;
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task<List<TrajectoryScenario>> ReadUnsafeAsync(CancellationToken cancellationToken)
    {
        if (!File.Exists(_filePath))
            return new List<TrajectoryScenario>();

        await using var stream = new FileStream(
            _filePath, FileMode.Open, FileAccess.Read, FileShare.Read,
            bufferSize: 4096, useAsync: true);
        return await JsonSerializer.DeserializeAsync<List<TrajectoryScenario>>(
                   stream, JsonOptions, cancellationToken)
               ?? new List<TrajectoryScenario>();
    }

    private async Task WriteUnsafeAsync(
        List<TrajectoryScenario> items,
        CancellationToken cancellationToken)
    {
        var directory = Path.GetDirectoryName(_filePath)
            ?? throw new InvalidOperationException("Не удалось определить каталог хранилища.");
        Directory.CreateDirectory(directory);
        string temporaryPath = _filePath + "." + Guid.NewGuid().ToString("N") + ".tmp";

        try
        {
            await using (var stream = new FileStream(
                temporaryPath, FileMode.CreateNew, FileAccess.Write, FileShare.None,
                bufferSize: 4096, useAsync: true))
            {
                await JsonSerializer.SerializeAsync(stream, items, JsonOptions, cancellationToken);
                await stream.FlushAsync(cancellationToken);
            }

            // Сначала полностью записывается временный файл, затем заменяется основной.
            File.Move(temporaryPath, _filePath, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporaryPath))
                File.Delete(temporaryPath);
        }
    }
}
