using Microsoft.AspNetCore.Mvc.RazorPages;
using MySqlConnector;

namespace TinyBookshopPlanner.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    private readonly MySqlConnection _connection;

    public string DatabaseStatus { get; set; } = "Nog niet getest";

    public List<WeeklyPlanItem> WeeklyPlanning { get; set; } = new();

    public IndexModel(
        ILogger<IndexModel> logger,
        MySqlConnection connection)
    {
        _logger = logger;
        _connection = connection;
    }

    public async Task OnGetAsync()
    {
        try
        {
            await _connection.OpenAsync();

            // Controleer de databaseverbinding
            await using var versionCommand = new MySqlCommand(
                "SELECT VERSION()", _connection);

            var version = await versionCommand.ExecuteScalarAsync();

            DatabaseStatus = $"Verbonden met MySQL versie {version}";

            // Haal de weekplanning uit MySQL
            const string sql = """
                SELECT day_name, location, genres
                FROM WeeklyPlanning
                ORDER BY FIELD(day_name,
                    'Monday', 'Tuesday', 'Wednesday',
                    'Thursday', 'Friday', 'Saturday', 'Sunday')
                """;

            await using var command = new MySqlCommand(sql, _connection);
            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                WeeklyPlanning.Add(new WeeklyPlanItem
                {
                    DayName = reader.GetString("day_name"),
                    Location = reader.GetString("location"),
                    Genres = reader.GetString("genres")
                });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Databaseverbinding of ophalen planning mislukt.");
            DatabaseStatus = "Er is een probleem met de database. Controleer de logs.";
        }
    }
}

public class WeeklyPlanItem
{
    public string DayName { get; set; } = "";
    public string Location { get; set; } = "";
    public string Genres { get; set; } = "";
}