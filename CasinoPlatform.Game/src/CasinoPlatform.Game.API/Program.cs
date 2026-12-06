using CasinoPlatform.Game.API.Middleware;
using CasinoPlatform.Game.Application;
using CasinoPlatform.Game.Infrastructure;
using CasinoPlatform.Game.Infrastructure.Persistance.Initializers.Interfaces;
using FluentValidation.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.RegisterApplicationServices(builder.Configuration);
builder.Services.RegisterInfrastructureServices(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddFluentValidationAutoValidation();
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

app.UseMiddleware<ExceptionHandlingMiddleware>();

// Configure the HTTP request pipeline.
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
