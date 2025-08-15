namespace BackgroundWorkersSamle;

public class SimpleWorker : BackgroundService
{
    private readonly ILogger<SimpleWorker> _logger;

    public SimpleWorker(ILogger<SimpleWorker> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Аналогія: як нічний сторож, який обходить будівлю кожну годину
        while (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("Патрулювання о {Time}", DateTime.Now);

            // Чекаємо годину до наступного обходу
            //await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            await Task.Delay(TimeSpan.FromMilliseconds(1000), stoppingToken);
        }

        if (stoppingToken.IsCancellationRequested)
        {
            _logger.LogWarning("Bye Bye ^_^");
        }
    }
}