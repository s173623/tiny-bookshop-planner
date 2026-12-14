using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySqlConnector;

namespace TinyBookshopPlanner.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    private readonly MySqlConnection _connection;

    public string DatabaseStatus { get; set; } = "Nog niet getest";
    public string? Message { get; set; }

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
        await LoadPlanningAsync();
    }

    public async Task<IActionResult> OnPostSaveAsync(
        int id, string location, string genres)
    {
        try
        {
            await _connection.OpenAsync();

            const string sql = """
                UPDATE WeeklyPlanning
                SET location = @location, genres = @genres
                WHERE id = @id
                """;

            await using var command = new MySqlCommand(sql, _connection);
            command.Parameters.AddWithValue("@location", location);
            command.Parameters.AddWithValue("@genres", genres);
            command.Parameters.AddWithValue("@id", id);

            await command.ExecuteNonQueryAsync();

            Message = "Je weekplanning is opgeslagen!";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Opslaan van de planning mislukt.");
            Message = "Opslaan mislukt. Controleer de logs.";
        }

        await LoadPlanningAsync();

        return Page();
    }

    private async Task LoadPlanningAsync()
    {
        WeeklyPlanning.Clear();

        try
        {
            if (_connection.State != System.Data.ConnectionState.Open)
                await _connection.OpenAsync();

            await using var versionCommand = new MySqlCommand(
                "SELECT VERSION()", _connection);

            var version = await versionCommand.ExecuteScalarAsync();
            DatabaseStatus = $"Verbonden met MySQL versie {version}";

            const string sql = """
                SELECT id, day_name, location, genres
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
                    Id = reader.GetInt32("id"),
                    DayName = reader.GetString("day_name"),
                    Location = reader.GetString("location"),
                    Genres = reader.GetString("genres")
                });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ophalen van de weekplanning mislukt.");
            DatabaseStatus = "Databaseverbinding mislukt.";
        }
        finally
        {
            if (_connection.State == System.Data.ConnectionState.Open)
                await _connection.CloseAsync();
        }
    }
}

public class WeeklyPlanItem
{
    public int Id { get; set; }
    public string DayName { get; set; } = "";
    public string Location { get; set; } = "";
    public string Genres { get; set; } = "";
}
