using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.ORM.MongoDb;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Text.RegularExpressions;

namespace Ambev.DeveloperEvaluation.ORM.Repositories;

public class MongoSaleRepository : ISaleRepository
{
    private readonly IMongoCollection<MongoSaleDocument> _sales;

    public MongoSaleRepository(IOptions<MongoDbOptions> options)
    {
        var settings = options.Value;
        var client = new MongoClient(settings.ConnectionString);
        var database = client.GetDatabase(settings.DatabaseName);
        _sales = database.GetCollection<MongoSaleDocument>(settings.SalesCollectionName);

        _sales.Indexes.CreateMany(
        [
            new CreateIndexModel<MongoSaleDocument>(
                Builders<MongoSaleDocument>.IndexKeys.Ascending(x => x.SaleNumber),
                new CreateIndexOptions { Unique = true, Name = "ux_sales_sale_number" }),
            new CreateIndexModel<MongoSaleDocument>(
                Builders<MongoSaleDocument>.IndexKeys.Descending(x => x.SaleDate),
                new CreateIndexOptions { Name = "ix_sales_sale_date" }),
            new CreateIndexModel<MongoSaleDocument>(
                Builders<MongoSaleDocument>.IndexKeys.Ascending(x => x.CustomerName),
                new CreateIndexOptions { Name = "ix_sales_customer_name" }),
            new CreateIndexModel<MongoSaleDocument>(
                Builders<MongoSaleDocument>.IndexKeys.Ascending(x => x.BranchName),
                new CreateIndexOptions { Name = "ix_sales_branch_name" })
        ]);
    }

    public async Task<Sale> CreateAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        await _sales.InsertOneAsync(MongoSaleDocument.FromEntity(sale), cancellationToken: cancellationToken);
        return sale;
    }

    public async Task<Sale?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var document = await _sales.Find(x => x.Id == id).FirstOrDefaultAsync(cancellationToken);
        return document?.ToEntity();
    }

    public async Task<Sale?> GetBySaleNumberAsync(string saleNumber, CancellationToken cancellationToken = default)
    {
        var document = await _sales.Find(x => x.SaleNumber == saleNumber).FirstOrDefaultAsync(cancellationToken);
        return document?.ToEntity();
    }

    public async Task<IEnumerable<Sale>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var documents = await _sales.Find(Builders<MongoSaleDocument>.Filter.Empty)
            .SortByDescending(x => x.SaleDate)
            .ToListAsync(cancellationToken);

        return documents.Select(document => document.ToEntity());
    }

    public async Task<(IEnumerable<Sale> Sales, int TotalCount)> SearchAsync(
        int pageNumber,
        int pageSize,
        string? saleNumber,
        string? customerName,
        string? branchName,
        bool? isCancelled,
        string? sortBy,
        bool descending,
        CancellationToken cancellationToken = default)
    {
        var filter = BuildFilter(saleNumber, customerName, branchName, isCancelled);
        var sort = BuildSort(sortBy, descending);
        var totalCount = (int)await _sales.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
        var documents = await _sales.Find(filter)
            .Sort(sort)
            .Skip((pageNumber - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync(cancellationToken);

        return (documents.Select(document => document.ToEntity()), totalCount);
    }

    public async Task<Sale> UpdateAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        await _sales.ReplaceOneAsync(
            x => x.Id == sale.Id,
            MongoSaleDocument.FromEntity(sale),
            new ReplaceOptions { IsUpsert = false },
            cancellationToken);

        return sale;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var result = await _sales.DeleteOneAsync(x => x.Id == id, cancellationToken);
        return result.DeletedCount > 0;
    }

    private static FilterDefinition<MongoSaleDocument> BuildFilter(
        string? saleNumber,
        string? customerName,
        string? branchName,
        bool? isCancelled)
    {
        var builder = Builders<MongoSaleDocument>.Filter;
        var filters = new List<FilterDefinition<MongoSaleDocument>>();

        if (!string.IsNullOrWhiteSpace(saleNumber))
        {
            filters.Add(builder.Regex(x => x.SaleNumber, new BsonRegularExpression(Regex.Escape(saleNumber), "i")));
        }

        if (!string.IsNullOrWhiteSpace(customerName))
        {
            filters.Add(builder.Regex(x => x.CustomerName, new BsonRegularExpression(Regex.Escape(customerName), "i")));
        }

        if (!string.IsNullOrWhiteSpace(branchName))
        {
            filters.Add(builder.Regex(x => x.BranchName, new BsonRegularExpression(Regex.Escape(branchName), "i")));
        }

        if (isCancelled.HasValue)
        {
            filters.Add(builder.Eq(x => x.IsCancelled, isCancelled.Value));
        }

        return filters.Count == 0 ? builder.Empty : builder.And(filters);
    }

    private static SortDefinition<MongoSaleDocument> BuildSort(string? sortBy, bool descending)
    {
        var builder = Builders<MongoSaleDocument>.Sort;
        return (sortBy ?? "date").Trim().ToLowerInvariant() switch
        {
            "number" => descending ? builder.Descending(x => x.SaleNumber) : builder.Ascending(x => x.SaleNumber),
            "customer" => descending ? builder.Descending(x => x.CustomerName) : builder.Ascending(x => x.CustomerName),
            "branch" => descending ? builder.Descending(x => x.BranchName) : builder.Ascending(x => x.BranchName),
            "total" => descending ? builder.Descending(x => x.TotalAmount) : builder.Ascending(x => x.TotalAmount),
            _ => descending ? builder.Descending(x => x.SaleDate) : builder.Ascending(x => x.SaleDate)
        };
    }
}
