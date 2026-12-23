using System.Linq.Expressions;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Bson.Serialization.IdGenerators;
using MongoDB.Bson.Serialization.Serializers;
using SmartCampus.Core.Entities;

namespace SmartCampus.Infrastructure.Persistence;

/// <summary>
/// Explique à MongoDB comment stocker les entités de Core
/// (Core reste ainsi indépendant de MongoDB).
/// </summary>
public static class MongoMappings
{
    private static readonly object Lock = new();
    private static bool _registered;

    public static void Register()
    {
        lock (Lock)
        {
            if (_registered) return;

            var conventions = new ConventionPack
            {
                new CamelCaseElementNameConvention(),
                new EnumRepresentationConvention(BsonType.String),
                new IgnoreExtraElementsConvention(true)
            };
            ConventionRegistry.Register("SmartCampusConventions", conventions, _ => true);

            Map<User>(cm => { });
            Map<Building>(cm => { });
            Map<Space>(cm => ObjectIds(cm, x => x.BuildingId));
            Map<OccupancyRecord>(cm => ObjectIds(cm, x => x.SpaceId, x => x.ReportId, x => x.SourceUserId));
            Map<CrowdReport>(cm => ObjectIds(cm, x => x.SpaceId, x => x.UserId, x => x.ReviewedBy));
            Map<AuditLog>(cm => ObjectIds(cm, x => x.ActorUserId, x => x.EntityId));

            _registered = true;
        }
    }

    private static void Map<T>(Action<BsonClassMap<T>> configure) where T : class
    {
        BsonClassMap.RegisterClassMap<T>(cm =>
        {
            cm.AutoMap();
            cm.MapIdMember(GetIdExpression<T>())
              .SetIdGenerator(StringObjectIdGenerator.Instance)
              .SetSerializer(new StringSerializer(BsonType.ObjectId));
            configure(cm);
        });
    }

    private static Expression<Func<T, string>> GetIdExpression<T>()
    {
        var parameter = Expression.Parameter(typeof(T), "x");
        var body = Expression.Property(parameter, "Id");
        return Expression.Lambda<Func<T, string>>(body, parameter);
    }

    private static void ObjectIds<T>(BsonClassMap<T> cm, params Expression<Func<T, string?>>[] members)
    {
        foreach (var member in members)
        {
            cm.GetMemberMap(member).SetSerializer(new StringSerializer(BsonType.ObjectId));
        }
    }
}
