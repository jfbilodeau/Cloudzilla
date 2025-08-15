using Azure;
using Microsoft.Azure.Cosmos;   

Console.WriteLine("Starting Cloudzilla.CosmosDB demo");

var endpoint = Environment.GetEnvironmentVariable("COSMOSDB_ENDPOINT");
// YUK!
var key = Environment.GetEnvironmentVariable("COSMOSDB_KEY");

var client = new CosmosClient(
    endpoint,
    new AzureKeyCredential(key),
    new CosmosClientOptions
    {
        SerializerOptions = new CosmosSerializationOptions
        {
            PropertyNamingPolicy = CosmosPropertyNamingPolicy.CamelCase
        }
    });

Console.WriteLine("Creating database...");

var database = (await client.CreateDatabaseIfNotExistsAsync("hr")).Database;

Console.WriteLine("Creating container...");

var container = (await database.CreateContainerIfNotExistsAsync(new ContainerProperties
{
    Id = "Employees",
    PartitionKeyPath = "/department",

})).Container;

var employee = new Employee
{
    Id = "EMP-1008",
    FirstName = "John",
    LastName = "Doe",
    Salary = 60000,
    Department = "HR"
};

Console.WriteLine("Upserting employee...");

var response = await container.UpsertItemAsync(employee, new PartitionKey(employee.Department));

var query = "SELECT * FROM c WHERE c.department = 'IT'";

var iterator = container.GetItemQueryIterator<Employee>(query);

while (iterator.HasMoreResults)
{
    var batch = await iterator.ReadNextAsync();
    foreach (var emp in batch)
    {
        Console.WriteLine($"Found employee: {emp}");
    }
}

Console.WriteLine("Done!");