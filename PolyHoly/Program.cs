using Dapper;
using PolyHoly.Collector;
using PolyHoly.DataLayer;
using PolyHoly.Polymarket;
using PolyHoly.WS;

DefaultTypeMap.MatchNamesWithUnderscores = true;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<PolyMessageQueue>();
builder.Services.AddSingleton<PolyListenerManager>();

builder.Services.AddOpenApi();
builder.Services.AddHttpClient<GammaClient>();
builder.Services.AddHostedService<CollectorBackground>();
builder.Services.AddHostedService<PolyMessagesBroadcast>();
builder.Services.AddSingleton<EventRepository>();
builder.Services.AddControllers();
builder.Services.AddSignalR(x =>
{
});

builder.Services.AddCors();

var app = builder.Build();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.UseCors(k =>
{
    k.AllowAnyHeader();
    k.AllowAnyMethod();
    k.AllowAnyOrigin();
});

app.MapControllers();

app.MapHub<PolyHub>("/hubs/poly");

await app.RunAsync();