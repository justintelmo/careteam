using System.Text.Json;
using Azure.Identity;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Options;

namespace CareTeam.Api.Data;

public static class CosmosSetup
{
    public static IServiceCollection AddCosmosRepository(this IServiceCollection services)
    {
        services.AddOptions<CosmosOptions>()
            .BindConfiguration("Cosmos")
            .Validate<IHostEnvironment>(
                (options, env) => options.IsValid(env.IsDevelopment()),
                "Set Cosmos:AccountEndpoint. Cosmos:ConnectionString is only allowed in Development for the local emulator.")
            .ValidateOnStart();

        // The factory runs on first use, so tests that replace the repository never build a client.
        services.AddSingleton(sp => CreateClient(sp.GetRequiredService<IOptions<CosmosOptions>>().Value));
        services.AddSingleton<ICareTeamRepository, CosmosCareTeamRepository>();
        return services;
    }

    // Emulator only. In Azure, Bicep creates these and the app's identity is not allowed to.
    public static async Task EnsureCreatedAsync(CosmosClient client, CosmosOptions options)
    {
        Database database = await client.CreateDatabaseIfNotExistsAsync(options.DatabaseName);
        await database.CreateContainerIfNotExistsAsync(options.ContainerName, "/participantId");
    }

    private static CosmosClient CreateClient(CosmosOptions options)
    {
        var clientOptions = new CosmosClientOptions
        {
            UseSystemTextJsonSerializerWithOptions = CosmosDocument.Json
        };

        // Validation guarantees a connection string means the local emulator.
        if (string.IsNullOrEmpty(options.ConnectionString))
            return new CosmosClient(options.AccountEndpoint, new DefaultAzureCredential(), clientOptions);

        clientOptions.ConnectionMode = ConnectionMode.Gateway;
        clientOptions.LimitToEndpoint = true;
        // The emulator uses a self-signed certificate.
        clientOptions.ServerCertificateCustomValidationCallback = (_, _, _) => true;
        return new CosmosClient(options.ConnectionString, clientOptions);
    }
}
