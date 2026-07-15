using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MedicalSupplies.Mvc.ViewModels;
using System.Globalization;

namespace MedicalSupplies.Mvc.Controllers;

[Authorize(Roles = "Admin")]
public class AuditController : Controller
{
    private readonly IWebHostEnvironment _env;

    public AuditController(IWebHostEnvironment env)
    {
        _env = env;
    }

    //=====================================================
    // Security Dashboard
    //=====================================================

    [HttpGet]
    public IActionResult Index(string? keyword, string? level)
    {
        var logs = ReadLogs();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            logs = logs
                .Where(x => x.Message.Contains(
                    keyword,
                    StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        if (!string.IsNullOrWhiteSpace(level))
        {
            logs = logs
                .Where(x => x.Level.Equals(
                    level,
                    StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        var vm = new SecurityDashboardViewModel
        {
            TotalLogs = logs.Count,

            TotalWarnings =
                logs.Count(x => x.Level == "Warning"),

            TotalErrors =
                logs.Count(x => x.Level == "Error"),

            Logs = logs
        };

        return View(vm);
    }

    //=====================================================
    // Audit Search
    //=====================================================

    [HttpGet]
    public IActionResult Search(string? keyword)
    {
        var logs = ReadLogs();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            logs = logs
                .Where(x =>
                       x.Message.Contains(keyword,
                           StringComparison.OrdinalIgnoreCase)
                    || x.Level.Contains(keyword,
                           StringComparison.OrdinalIgnoreCase)
                    || (x.User ?? "")
                           .Contains(keyword,
                           StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        return View(new AuditLogSearchViewModel
        {
            Keyword = keyword,
            Logs = logs
        });
    }

    //=====================================================
    // Read Logs
    //=====================================================

    private List<AuditLogViewModel> ReadLogs()
    {
        var logs = new List<AuditLogViewModel>();

        var folder = Path.Combine(_env.ContentRootPath, "logs");

        if (!Directory.Exists(folder))
            return logs;

        foreach (var file in Directory.GetFiles(folder, "*.txt"))
        {
            try
            {
                using var stream = new FileStream(
                    file,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.ReadWrite);

                using var reader = new StreamReader(stream);

                string? line;

                while ((line = reader.ReadLine()) != null)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        logs.Add(ParseLine(line));
                    }
                }
            }
            catch (IOException)
            {
                // File đang được Serilog ghi -> bỏ qua
            }
        }

        return logs
            .OrderByDescending(x => x.Time)
            .Take(100)
            .ToList();
    }

    //=====================================================
    // Parse Serilog Line
    //=====================================================

    private AuditLogViewModel ParseLine(string line)
    {
        var log = new AuditLogViewModel
        {
            Message = line,
            Time = DateTime.MinValue
        };

        if (line.Contains("[INF]"))
            log.Level = "Information";
        else if (line.Contains("[WRN]"))
            log.Level = "Warning";
        else if (line.Contains("[ERR]"))
            log.Level = "Error";
        else
            log.Level = "Unknown";

        if (line.Length >= 19)
        {
            var text = line.Substring(0, 19);

            if (DateTime.TryParseExact(
                text,
                "yyyy-MM-dd HH:mm:ss",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var dt))
            {
                log.Time = dt;
            }
        }

        return log;
    }
}