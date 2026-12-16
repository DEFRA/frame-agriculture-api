using System;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;

namespace FrameAgricultureApi.Infrastructure;

public class MongoService<TDocument> : IMongoService<TDocument>
    where TDocument : IMongoDocument
{

    private readonly IMongoDatabase database;
    private readonly IMongoCollection<TDocument> collection;
    private readonly ILogger<TDocument> logger;

    public MongoService(IMongoDatabase database, ILogger<TDocument> logger)
    {
        this.database = database ?? throw new ArgumentNullException(nameof(database));
        collection = this.database.GetCollection<TDocument>(GetCollectionName(typeof(TDocument)));
        this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }
    private protected string? GetCollectionName(Type documentType)
    {
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
        return ((BsonCollectionAttribute)documentType.GetCustomAttributes(
                typeof(BsonCollectionAttribute),
                true)
        .FirstOrDefault())?.CollectionName;
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.
    }

    public virtual TDocument FindOne(FilterDefinition<TDocument> filterExpression)
    {
        return collection.Find(filterExpression).FirstOrDefault();
    }

    public virtual IReadOnlyList<TDocument> Find(FilterDefinition<TDocument> filterExpression)
    {
        return collection.Find(filterExpression).ToList();
    }
}