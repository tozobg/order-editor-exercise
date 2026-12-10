using Microsoft.EntityFrameworkCore;
using OrderEditor.Api.ExceptionHandling;
using OrderEditor.Api.Services;
using OrderEditor.Core.Interfaces;
using OrderEditor.Core.Interfaces.Services;
using OrderEditor.Core.Services;
using OrderEditor.Data.Context;
using OrderEditor.Data.UnitOfWork;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ISaveFailureSimulator, HttpSaveFailureSimulator>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IUnitOfWork, SqliteUnitOfWork>();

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

// CORS Policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});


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


app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseCors("Frontend");

app.UseAuthorization();

app.MapControllers();

app.Run();