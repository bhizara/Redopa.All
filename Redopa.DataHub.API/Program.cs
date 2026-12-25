using Microsoft.EntityFrameworkCore;
using Redopa.DataHub.Database.Models;
using Redopa.DataHub.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<DataHubContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DataHubConnection")));

builder.Services.Scan(scan => scan
        .FromAssemblyOf<IStateRepository>()
        .AddClasses()
        .AsImplementedInterfaces()
        .WithScopedLifetime());
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "My API v1");
    });


}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DataHubContext>();
    db.Database.Migrate();
}

app.Run();
