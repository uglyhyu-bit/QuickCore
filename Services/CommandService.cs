using System.Diagnostics;

namespace QuickCore.Services;

public sealed class CommandService
{
    private static readonly Dictionary<string, string> Apps = new(StringComparer.OrdinalIgnoreCase)
    {
        ["notepad"] = "notepad.exe",
        ["блокнот"] = "notepad.exe",
        ["calculator"] = "calc.exe",
        ["калькулятор"] = "calc.exe",
        ["explorer"] = "explorer.exe",
        ["проводник"] = "explorer.exe",
        ["paint"] = "mspaint.exe",
        ["паинт"] = "mspaint.exe"
    };

    public event Action<string>? Message;

    public void Execute(string raw)
    {
        var input = raw.Trim();
        if (input.Length == 0) return;
        var parts = input.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        var command = parts[0].ToLowerInvariant();
        var argument = parts.Length > 1 ? parts[1].Trim() : "";

        try
        {
            switch (command)
            {
                case "help":
                case "помощь":
                    Message?.Invoke("Команды: open notepad | open calculator | open explorer | lock | time | run demo");
                    return;
                case "time":
                case "время":
                    Message?.Invoke($"Сейчас {DateTime.Now:HH:mm:ss} · {DateTime.Now:dd.MM.yyyy}");
                    return;
                case "lock":
                case "заблокировать":
                    Process.Start(new ProcessStartInfo("rundll32.exe", "user32.dll,LockWorkStation") { UseShellExecute = false });
                    Message?.Invoke("Команда блокировки Windows отправлена.");
                    return;
                case "open":
                case "открой":
                    if (Apps.TryGetValue(argument, out var app))
                    {
                        Process.Start(new ProcessStartInfo(app) { UseShellExecute = true });
                        Message?.Invoke($"Запускаю: {argument}");
                    }
                    else Message?.Invoke("Пока доступно: notepad, calculator, explorer и paint. Напиши help для списка.");
                    return;
                default:
                    Message?.Invoke($"Неизвестная команда: {input}. Напиши help.");
                    return;
            }
        }
        catch (Exception ex)
        {
            Message?.Invoke($"Не удалось выполнить команду: {ex.Message}");
        }
    }
}
