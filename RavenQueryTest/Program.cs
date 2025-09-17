// See https://aka.ms/new-console-template for more information
using Raven.Client.Documents;
using Raven.Client.Documents.Indexes;

Console.WriteLine("Hello, World!");

var store = new DocumentStore
{
    Urls = ["http://localhost:8080"],
    Database = "TestDatabase"
};
store.Conventions.AsyncDocumentIdGenerator = (dbName, entity) =>
{
    if (entity is User user && string.IsNullOrEmpty(user.Id))
    {
        return Task.FromResult($"users/{Guid.NewGuid()}");
    }
    return Task.FromResult<string>(null);
};
store.Initialize();
store.EnsureDatabaseExists();
await IndexCreation.CreateIndexesAsync(typeof(Program).Assembly, store);

using (var session = store.OpenSession())
{
    var user = new User
    {
        Name = "John Doe",
        Password = "Password123",
    };
    session.Store(user);
    session.SaveChanges();
    Console.WriteLine("User stored with ID: " + user.Id);
}

using (var session = store.OpenSession())
{
    var users = session.Query<User>()
        .Select(user => new VUser
        {
            Name = user.Name,
            CanLogin = !new[] { "Unregistered", "Pending", "WaitingEmailConfirmation" }.Contains(user.Status),
            HasPassword = !string.IsNullOrEmpty(user.Password)
        })
        .ToList();

    foreach (var user in users)
    {
        Console.WriteLine($"User ID: {user.Id}, Name: {user.Name}, Password: {user.HasPassword}");
    }
}