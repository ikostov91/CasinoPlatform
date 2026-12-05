using CasinoPlatform.Wallet.API.Middleware;
using CasinoPlatform.Wallet.Application;
using CasinoPlatform.Wallet.Infrastructure;
using CasinoPlatform.Wallet.Infrastructure.Persistance.Initializers.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.RegisterApplicationServices();
builder.Services.RegisterInfrastructureServices(builder.Configuration);

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dataInitializers = scope.ServiceProvider.GetServices<IDataInitializer>()
        .OrderBy(x => x.Order)
        .ToList();

    foreach (var initializer in dataInitializers.OrderBy(x => x.Order))
    {
        await initializer.InitializeAsync(app.Environment.EnvironmentName);
    }
}

// Configure the HTTP request pipeline.
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "v1");
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
