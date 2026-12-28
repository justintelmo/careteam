using CareTeam.Api.Data;
using CareTeam.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// DI registration. Singleton = one per app, scoped = one per HTTP request.
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddCosmosRepository();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<ParticipantService>();
builder.Services.AddScoped<TaskService>();
builder.Services.AddScoped<NoteService>();

var app = builder.Build();

// Middleware runs top to bottom on the way in, and bottom to top on the way out.
app.UseExceptionHandler();    // first, so it catches everything below
app.UseStatusCodePages();     // ProblemDetails body for bare 404/405
app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();

app.Run();
