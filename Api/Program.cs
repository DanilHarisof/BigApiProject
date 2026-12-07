using Api.Interfaces;
using Api.Services;
using Core;
using Core.Classes;
using Core.DatabaseContext;
using Core.Interfaces;
using Core.Realisations;
using Core.ServiceData;
using Core.WorkWithMemory;




var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddDbContext<ContextDB>();
builder.Services.AddScoped<IPlayerRepository, PlayersFromDB>();
builder.Services.AddScoped<ILevelService, LevelService>();
builder.Services.AddScoped<XpCalculator>();
builder.Services.AddScoped<GamificationEngine>();
builder.Services.AddScoped<IGamificationService, GamificationService>();

builder.Services.AddScoped<IAchievementEvaluator>(sp =>
{
    var db = sp.GetRequiredService<ContextDB>();
    var catalog = db.AchievementDefinitions.ToList();
    return new AchievementEvaluator(catalog);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
