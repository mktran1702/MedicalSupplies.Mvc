using MedicalSupplies.Mvc.ViewModels;
using System.Globalization;

namespace MedicalSupplies.Mvc.Services;

public class AuditLogService : IAuditLogService
{
    private readonly IWebHostEnvironment _env;

    public AuditLogService(IWebHostEnvironment env)
    {
        _env = env;
    }

    public async Task<SecurityDashboardViewModel> GetDashboardAsync()
    {
        var vm = new SecurityDashboardViewModel();

        var logFolder = Path.Combine(_env.ContentRootPath, "logs");

        if (!Directory.Exists(logFolder))
            return vm;

        var file = Directory
            .GetFiles(logFolder, "log-*.txt")
            .OrderByDescending(File.GetLastWriteTime)
            .FirstOrDefault();

        if (file == null)
            return vm;

        var lines = new List<string>();

        await using var stream = new FileStream(
            file,
            FileMode.Open,
            FileAccess.Read,
            FileShare.ReadWrite);

        using var reader = new StreamReader(stream);

        string? currentLine;

        while ((currentLine = await reader.ReadLineAsync()) != null)
        {
            if (!string.IsNullOrWhiteSpace(currentLine))
            {
                lines.Add(currentLine);
            }
        }

        vm.TotalLogs = lines.Count;

        foreach (var logLine in lines.AsEnumerable().Reverse())
        {
            var level = "Information";

            if (logLine.Contains("[WRN]"))
                level = "Warning";
            else if (logLine.Contains("[ERR]"))
                level = "Error";

            if (level == "Warning")
                vm.TotalWarnings++;

            if (level == "Error")
                vm.TotalErrors++;

            vm.Logs.Add(new AuditLogViewModel
            {
                Time = ExtractTime(logLine),
                Level = level,
                Message = logLine
            });
        }

        vm.Logs = vm.Logs
            .OrderByDescending(x => x.Time)
            .Take(100)
            .ToList();

        return vm;
    }

    private static DateTime ExtractTime(string logLine)
    {
        if (string.IsNullOrWhiteSpace(logLine) || logLine.Length < 19)
            return DateTime.MinValue;

        var text = logLine[..19];

        if (DateTime.TryParseExact(
            text,
            "yyyy-MM-dd HH:mm:ss",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var dt))
        {
            return dt;
        }

        if (DateTime.TryParse(
            text,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out dt))
        {
            return dt;
        }

        return DateTime.MinValue;
    }
}