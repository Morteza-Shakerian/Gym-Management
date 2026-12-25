namespace GymManagement.Infrastructure;

public class MongoSettings
{
    public const string SectionName = "Mongo";

    public string ConnectionString { get; set; } = "mongodb://localhost:27017";
    public string Database { get; set; } = "GymManagementLogs";
    public string LogsCollection { get; set; } = "logs";
}
