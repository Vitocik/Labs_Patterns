namespace Trajectory.Client.Resilience;

/// <summary>
/// HTTP-обработчик, реализующий Circuit Breaker.
/// Закрывает канал после серии ошибок 5xx/сетевых сбоев,
/// выдерживает паузу и допускает один проверочный запрос.
/// </summary>
public sealed class CircuitBreakerHandler : DelegatingHandler
{
    private readonly object _sync = new();
    private readonly int _failureThreshold;
    private readonly TimeSpan _openDuration;

    private CircuitState _state = CircuitState.Closed;
    private int _consecutiveFailures;
    private DateTimeOffset _openedAt;
    private bool _probeInProgress;

    public CircuitBreakerHandler(
        HttpMessageHandler innerHandler,
        int failureThreshold = 2,
        TimeSpan? openDuration = null) : base(innerHandler)
    {
        if (failureThreshold < 1)
            throw new ArgumentOutOfRangeException(nameof(failureThreshold));

        _failureThreshold = failureThreshold;
        _openDuration = openDuration ?? TimeSpan.FromSeconds(3);
        if (_openDuration <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(openDuration));
    }

    public CircuitState State
    {
        get { lock (_sync) return _state; }
    }

    public int ConsecutiveFailures
    {
        get { lock (_sync) return _consecutiveFailures; }
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        EnsureRequestAllowed();

        try
        {
            var response = await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
            // HTTP 5xx трактуется как отказ удалённого сервиса.
            // Ответы 4xx означают, что сервис доступен и запрос дошёл до него.
            if ((int)response.StatusCode >= 500)
                RegisterFailure();
            else
                RegisterSuccess();

            return response;
        }
        catch (HttpRequestException)
        {
            RegisterFailure();
            throw;
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            RegisterFailure();
            throw;
        }
        catch
        {
            // Отмена вызывающей стороной или непредвиденная ошибка не считается
            // отказом сервиса, но должна освободить HalfOpen-пробу.
            ReleaseProbe();
            throw;
        }
    }

    private void ReleaseProbe()
    {
        lock (_sync)
        {
            _probeInProgress = false;
        }
    }

    private void EnsureRequestAllowed()
    {
        lock (_sync)
        {
            if (_state == CircuitState.Open)
            {
                var elapsed = DateTimeOffset.UtcNow - _openedAt;
                if (elapsed < _openDuration)
                    throw new CircuitOpenException(_openDuration - elapsed);

                _state = CircuitState.HalfOpen;
            }

            if (_state == CircuitState.HalfOpen)
            {
                if (_probeInProgress)
                    throw new CircuitOpenException(_openDuration);

                // В HalfOpen допускается только один пробный запрос.
                _probeInProgress = true;
            }
        }
    }

    private void RegisterFailure()
    {
        lock (_sync)
        {
            if (_state == CircuitState.HalfOpen || ++_consecutiveFailures >= _failureThreshold)
            {
                _state = CircuitState.Open;
                _openedAt = DateTimeOffset.UtcNow;
                _probeInProgress = false;
            }
        }
    }

    private void RegisterSuccess()
    {
        lock (_sync)
        {
            _state = CircuitState.Closed;
            _consecutiveFailures = 0;
            _probeInProgress = false;
        }
    }
}
