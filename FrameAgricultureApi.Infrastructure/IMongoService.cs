using MongoDB.Driver;

namespace FrameAgricultureApi.Infrastructure;

public interface IMongoService<TDocument> where TDocument : IMongoDocument
{
    TDocument FindOne(FilterDefinition<TDocument> filterExpression);
    IReadOnlyList<TDocument> Find(FilterDefinition<TDocument> filterExpression);
}