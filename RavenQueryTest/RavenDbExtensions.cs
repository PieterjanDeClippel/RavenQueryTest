using Raven.Client.Documents;
using Raven.Client.Documents.Operations;
using Raven.Client.ServerWide;
using Raven.Client.ServerWide.Operations;

public static class RavenDbExtensions
{
    /// <summary>
    /// Ensures the database exists on the RavenDB server.
    /// </summary>
    /// <param name="store">The RavenDB document store.</param>
    /// <param name="replicationFactor">Replication factor for new database (default 1).</param>
    public static void EnsureDatabaseExists(this IDocumentStore store, int replicationFactor = 1)
    {
        if (store == null) throw new ArgumentNullException(nameof(store));
        if (string.IsNullOrWhiteSpace(store.Database))
            throw new InvalidOperationException("The store.Database property must be set.");

        try
        {
            // Will throw if database does not exist
            store.Maintenance.ForDatabase(store.Database).Send(new GetStatisticsOperation());
        }
        catch (Raven.Client.Exceptions.Database.DatabaseDoesNotExistException)
        {
            var record = new DatabaseRecord(store.Database);
            var createDatabaseOperation = new CreateDatabaseOperation(record, replicationFactor);
            store.Maintenance.Server.Send(createDatabaseOperation);
        }
    }
}