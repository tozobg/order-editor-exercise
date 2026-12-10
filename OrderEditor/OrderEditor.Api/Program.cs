using Microsoft.EntityFrameworkCore;
using OrderEditor.Data.Context;

var builder = WebApplication.CreateBuilder(args);

// Storage provider
var storageProvider = builder.Configuration["StorageProvider"];

if (storageProvider != "Sqlite")
{
    throw new InvalidOperationException(
        $"Unsupported storage provider: {storageProvider}");
}

// SQLite database
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Database connection string is not configured.");

builder.Services.AddDbContext<OrderEditorDbContext>(options =>
    options.UseSqlite(connectionString));

// Controllers
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// Apply database migrations automatically
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider
        .GetRequiredService<OrderEditorDbContext>();

    dbContext.Database.Migrate();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();