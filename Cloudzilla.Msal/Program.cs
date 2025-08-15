using System.Security.Cryptography.X509Certificates;
using Microsoft.Identity.Client;

Console.WriteLine("Welcome to Cloudzilla.MSAL!");

var clientId = Environment.GetEnvironmentVariable("CLIENT_ID") ?? throw new InvalidOperationException("CLIENT_ID environment variable is not set.");
var tenantId = Environment.GetEnvironmentVariable("TENANT_ID") ?? throw new InvalidOperationException("TENANT_ID environment variable is not set.");

var app = PublicClientApplicationBuilder.Create(clientId)
    // .WithAuthority(AzureCloudInstance.AzurePublic, tenantId)
    .WithTenantId(tenantId)
    .WithDefaultRedirectUri()
    .Build();

var scopes = new[]
{
    "User.Read",
    "Calendars.Read"
};

var result = await app.AcquireTokenInteractive(scopes)
    .ExecuteAsync();

var account = result.Account;
var idToken = result.IdToken;
var accessToken = result.AccessToken;

Console.WriteLine($"ID Token: {idToken.Substring(0, idToken.Length - 30)}...");
Console.WriteLine($"Access Token: {accessToken.Substring(0, accessToken.Length - 30)}...");

Console.WriteLine($"Account Username: {account.Username}");

Console.WriteLine("Claims:");

foreach (var claim in result.ClaimsPrincipal.Claims)
{
    Console.WriteLine($"  {claim.Type}: {claim.Value}");
}

Console.WriteLine("Scopes:");

foreach (var scope in result.Scopes)
{
    Console.WriteLine($"  {scope}");
}

Console.WriteLine("Done!");