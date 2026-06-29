namespace HeartbeatService;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;

    public Worker(ILogger<Worker> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {   //encapsulate try/catch
            try
            {
                WriteHeartbeat();
            }
            catch (Exception ex)
            {   //log temp file prob and continue running
                _logger.LogError(ex, "Failed to write heartbeat.");
            }

            _logger.LogInformation(
                "Heartbeat written at {time}",
                DateTimeOffset.Now);
                await Task.Delay(5000, stoppingToken);
        }
    }
    private static string GetLogDirectory()
    {
        return Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            "HeartbeatService");
    }
    private static string GetLogFile()
    {
        return Path.Combine(GetLogDirectory(), "heartbeat.log");
    }
    private static void EnsureLogDirectoryExists()
    {
        Directory.CreateDirectory(GetLogDirectory());
    }
    private void WriteHeartbeat()
    {
        EnsureLogDirectoryExists();

        string line =
            $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - Heartbeat{Environment.NewLine}";

        File.AppendAllText(GetLogFile(), line);
    }
}
