using GymManagement.Domain;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.IdGenerators;
using MongoDB.Bson.Serialization.Serializers;

namespace GymManagement.Infrastructure;

public static class MongoMappingConfig
{
    private static bool _registered;
    private static readonly Lock Lock = new();

    public static void Register()
    {
        lock (Lock)
        {
            if (_registered) return;
            RegisterAppLog();
            _registered = true;
        }
    }

    private static void RegisterAppLog()
    {
        if (BsonClassMap.IsClassMapRegistered(typeof(AppLog))) return;

        BsonClassMap.RegisterClassMap<AppLog>(map =>
        {
            map.AutoMap();
            map.MapIdMember(x => x.Id)
                .SetIdGenerator(StringObjectIdGenerator.Instance)
                .SetSerializer(new StringSerializer(BsonType.ObjectId));
            map.SetIgnoreExtraElements(true);
        });
    }
}
