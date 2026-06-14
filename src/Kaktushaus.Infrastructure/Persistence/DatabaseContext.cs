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
        return _connection;
    }
}
