using MLAPI.Services;
using MLAPI.Storage;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Налаштування локальної бази даних SQLite
builder.Services.AddDbContext<MessengerDbContext>(options =>
    options.UseSqlite("Data Source=messenger.db"));

// Реєстрація нашого сервісу
builder.Services.AddScoped<MessageService>();

var app = builder.Build();

// Автоматичне створення бази даних при старті
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MessengerDbContext>();
    db.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();
app.Run();

// Робимо Program публічним для доступу з тестового проєкту
public partial class Program { }