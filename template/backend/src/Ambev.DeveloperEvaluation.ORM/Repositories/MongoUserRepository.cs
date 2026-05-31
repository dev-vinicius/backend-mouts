using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.ORM.MongoDb;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace Ambev.DeveloperEvaluation.ORM.Repositories;

public class MongoUserRepository : IUserRepository
{
    private readonly IMongoCollection<MongoUserDocument> _users;

    public MongoUserRepository(IOptions<MongoDbOptions> options)
    {
        var settings = options.Value;
        var client = new MongoClient(settings.ConnectionString);
        var database = client.GetDatabase(settings.DatabaseName);
        _users = database.GetCollection<MongoUserDocument>(settings.UsersCollectionName);

        _users.Indexes.CreateMany(
        [
            new CreateIndexModel<MongoUserDocument>(
                Builders<MongoUserDocument>.IndexKeys.Ascending(x => x.Email),
                new CreateIndexOptions { Unique = true, Name = "ux_users_email" }),
            new CreateIndexModel<MongoUserDocument>(
                Builders<MongoUserDocument>.IndexKeys.Ascending(x => x.Username),
                new CreateIndexOptions { Name = "ix_users_username" })
        ]);
    }

    public async Task<User> CreateAsync(User user, CancellationToken cancellationToken = default)
    {
        await _users.InsertOneAsync(MongoUserDocument.FromEntity(user), cancellationToken: cancellationToken);
        return user;
    }

    public async Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var document = await _users.Find(x => x.Id == id).FirstOrDefaultAsync(cancellationToken);
        return document?.ToEntity();
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var document = await _users.Find(x => x.Email == email).FirstOrDefaultAsync(cancellationToken);
        return document?.ToEntity();
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var result = await _users.DeleteOneAsync(x => x.Id == id, cancellationToken);
        return result.DeletedCount > 0;
    }
}
