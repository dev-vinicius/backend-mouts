namespace Ambev.DeveloperEvaluation.ORM.MongoDb;

public class MongoDbOptions
{
    public const string SectionName = "MongoDb";

    public string ConnectionString { get; set; } = string.Empty;
    public string DatabaseName { get; set; } = string.Empty;
    public string SalesCollectionName { get; set; } = "sales";
    public string UsersCollectionName { get; set; } = "users";
}
