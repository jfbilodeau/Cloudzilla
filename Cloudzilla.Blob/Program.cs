using System.Text;
using Azure.Identity;
using Azure.Storage.Blobs;

Console.WriteLine("Starting Cloudzilla.Blob demo");

var endpoint = Environment.GetEnvironmentVariable("AZURE_STORAGE_ENDPOINT");

Console.WriteLine($"Using Azure Storage endpoint: {endpoint}");

var client = new BlobServiceClient(
    new Uri(endpoint),
    new AzureCliCredential()
);

var containerName = "private";

var containerClient = client.GetBlobContainerClient(containerName);

Console.WriteLine($"Using container: {containerName}");

await containerClient.CreateIfNotExistsAsync();

var content = "Hello from C#!";

var blobClient = containerClient.GetBlobClient("hello.txt");

using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(content)))
{
    Console.WriteLine($"Uploading blob: {blobClient.Name}");

    await blobClient.UploadAsync(stream, overwrite: true);
}

Console.WriteLine("Done!");