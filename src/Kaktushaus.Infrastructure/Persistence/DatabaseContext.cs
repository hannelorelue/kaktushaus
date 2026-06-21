using SQLite;

namespace Kaktushaus.Infrastructure.Persistence;

public class DatabaseContext
{
    private readonly string _dbPath;
    private SQLiteAsyncConnection? _connection;

    public DatabaseContext(string dbPath)
    {
        _dbPath = dbPath;
    }

    public async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (_connection is not null) return _connection;

        _connection = new SQLiteAsyncConnection(_dbPath);
        await _connection.CreateTableAsync<PlantEntity>();
        await _connection.CreateTableAsync<PlantPhotoEntity>();
        await _connection.CreateTableAsync<CareEventEntity>();
        await _connection.CreateTableAsync<LocationEntity>();
        await AddMissingColumnsAsync();
        return _connection;
    }

    // sqlite-net-pcl CreateTableAsync won't add columns to an existing table.
    // We check PRAGMA table_info and ALTER TABLE for any column not yet present.
    private async Task AddMissingColumnsAsync()
    {
        var plantCols = (await _connection!.QueryAsync<PragmaColumn>("PRAGMA table_info(Plants)"))
            .Select(c => c.Name)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        if (!plantCols.Contains("CanOverwinterOutdoors"))
            await _connection.ExecuteAsync(
                "ALTER TABLE Plants ADD COLUMN CanOverwinterOutdoors INTEGER NOT NULL DEFAULT 0");
        if (!plantCols.Contains("MinTemperatureCelsius"))
            await _connection.ExecuteAsync(
                "ALTER TABLE Plants ADD COLUMN MinTemperatureCelsius INTEGER");
        if (!plantCols.Contains("WinterCareNotes"))
            await _connection.ExecuteAsync(
                "ALTER TABLE Plants ADD COLUMN WinterCareNotes TEXT");
        if (!plantCols.Contains("LocationId"))
            await _connection.ExecuteAsync(
                "ALTER TABLE Plants ADD COLUMN LocationId TEXT");
    }

    private class PragmaColumn
    {
        [Column("name")]
        public string Name { get; set; } = string.Empty;
    }
}
