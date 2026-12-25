using GymManagement.Domain;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace GymManagement.Infrastructure;

public class MongoContext
{
    private readonly MongoSettings _settings;

    public MongoContext(IOptions<MongoSettings> settings)
    {
        _settings = settings.Value;
        var clientSettings = MongoClientSettings.FromConnectionString(_settings.ConnectionString);
        clientSettings.ServerSelectionTimeout = TimeSpan.FromSeconds(2);
        clientSettings.ConnectTimeout = TimeSpan.FromSeconds(2);
        Database = new MongoClient(clientSettings).GetDatabase(_settings.Database);
    }

    public IMongoDatabase Database { get; }

    public IMongoCollection<AppLog> Logs => Database.GetCollection<AppLog>(_settings.LogsCollection);
}
