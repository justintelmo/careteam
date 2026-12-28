using CareTeam.Api.Data;
using CareTeam.Api.Seed;
using CareTeam.Api.Services;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// DI registration. Singleton = one per app, scoped = one per HTTP request.
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddCosmosRepository();
// CORS: which other web origins a browser may call this API from. None are configured locally,
// where the Vite proxy keeps everything on one origin. This is not authentication.
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy
    .WithOrigins(allowedOrigins)
    .WithMethods("GET", "POST", "PATCH")
    .WithHeaders("Content-Type")));
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<ParticipantService>();
builder.Services.AddScoped<TaskService>();
builder.Services.AddScoped<NoteService>();

var app = builder.Build();

// "dotnet run -- --seed" loads demo data into the local emulator and exits.
if (args.Contains("--seed"))
{
    var cosmos = app.Services.GetRequiredService<IOptions<CosmosOptions>>().Value;
    if (!app.Environment.IsDevelopment() || string.IsNullOrEmpty(cosmos.ConnectionString))
        throw new InvalidOperationException("Seeding only runs in Development against the local emulator.");

    await CosmosSetup.EnsureCreatedAsync(app.Services.GetRequiredService<CosmosClient>(), cosmos);
    await SeedData.SeedAsync(app.Services.GetRequiredService<ICareTeamRepository>(), CancellationToken.None);
    app.Logger.LogInformation("Seed complete");
    return;
}

// Middleware runs top to bottom on the way in, and bottom to top on the way out.
app.UseExceptionHandler();    // first, so it catches everything below
app.UseStatusCodePages();     // ProblemDetails body for bare 404/405
app.UseHttpsRedirection();
app.UseCors();                // answers preflights and adds the CORS headers

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();

app.Run();
