using Itmo.ObjectOrientedProgramming.Lab5.Infrastructure.DependencyInjection;
using Itmo.ObjectOrientedProgramming.Lab5.Mappers;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddInfrastructure();
builder.Services.AddTransient<OperationMapper>();

WebApplication app = builder.Build();

app.MapControllers();
app.Run();
