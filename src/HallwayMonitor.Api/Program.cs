using HallwayMonitor.Api.Features.Entur;
using HallwayMonitor.Api.Features.Monitor;
using HallwayMonitor.Entur;

var builder = WebApplication.CreateSlimBuilder(args);

builder.Services.AddCors();
builder.Services.AddScoped<EnturClient>();
builder.Services.AddHttpClient("entur", client =>
{
    client.DefaultRequestHeaders.Add("ET-Client-Name", "lucasdellisola-hallwaymonitor");
    client.BaseAddress = new Uri("https://api.entur.io");
});

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.TypeInfoResolverChain.Insert(0, EnturEndpointsSerializerContext.Default);
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseCors(policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());

app.MapOpenApi();

app.MapEnturEndpoints();
app.MapMonitorEndpoints();

app.Run();


