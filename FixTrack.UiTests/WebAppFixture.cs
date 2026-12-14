using System.Diagnostics;
using Xunit;

namespace FixTrack.UiTests;

[CollectionDefinition("UiTests", DisableParallelization = true)]
public class UiTestsCollection : ICollectionFixture<WebAppFixture> { }

public class WebAppFixture : IAsyncLifetime
{
    public const string BaseUrl = "http://localhost:5099";

    private Process? _server;
    private string _tempDbPath = string.Empty;

    public async Task InitializeAsync()
    {
        _tempDbPath = Path.Combine(Path.GetTempPath(), $"fixtrack_test_{Guid.NewGuid():N}.db");
        var webDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "FixTrack.Web"));

        var startInfo = new ProcessStartInfo
        {
            FileName = "dotnet",
            Arguments = $"run --project \"{webDir}\" --urls {BaseUrl}",
            WorkingDirectory = webDir,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        startInfo.Environment["ASPNETCORE_ENVIRONMENT"] = "Development";
        startInfo.Environment["ConnectionStrings__DefaultConnection"] = $"Data Source={_tempDbPath}";

        _server = Process.Start(startInfo)
            ?? throw new InvalidOperationException("Не вдалося запустити FixTrack.Web.");

        using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
        for (var i = 0; i < 60; i++)
        {
            if (_server.HasExited)
                throw new InvalidOperationException("Сервер FixTrack.Web завершився з помилкою.");

            try
            {
                var response = await http.GetAsync($"{BaseUrl}/health");
                if (response.IsSuccessStatusCode) return;
            }
            catch { }

            await Task.Delay(500);
        }

        throw new TimeoutException("Сервер FixTrack.Web не відповів за 30 секунд.");
    }

    public Task DisposeAsync()
    {
        if (_server is { HasExited: false })
        {
            _server.Kill(entireProcessTree: true);
            _server.WaitForExit(3000);
        }
        _server?.Dispose();

        foreach (var suffix in new[] { "", "-shm", "-wal" })
        {
            try { File.Delete(_tempDbPath + suffix); } catch { }
        }

        return Task.CompletedTask;
    }
}