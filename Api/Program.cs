using Api.Interfaces;
using Api.Services;
using Core;
using Core.Classes;
using Core.Interfaces;
using Core.Realisations;
using Core.ServiceData;


var catalog = new List<AchievementDefinition>
            {
                new AchievementDefinition
                {
                    Code = 1,
                    Title = "FIRST_STEPS",
                    Description = "Игрок зарегистрирован",
                    IsSecret = false,
                    XpReward = 10,
                    RuleType = RuleTypes.Registration,
                    RuleParam = "0"
                },
                new AchievementDefinition
                {
                    Code = 2,
                    Title = "LEVEL_2",
                    Description = "Достигнут 2 уровень",
                    IsSecret = false,
                    XpReward = 25,
                    RuleType = RuleTypes.Level,
                    RuleParam = "2"
                },
                new AchievementDefinition
                {
                    Code = 3,
                    Title = "LEVEL_5",
                    Description = "Достигнут 5 уровень",
                    IsSecret = false,
                    XpReward = 100,
                    RuleType = RuleTypes.Level,
                    RuleParam = "5"
                },
                new AchievementDefinition
                {
                    Code = 4,
                    Title = "LEVEL_10",
                    Description = "Достигнут 10 уровень",
                    IsSecret = false,
                    XpReward = 300,
                    RuleType = RuleTypes.Level,
                    RuleParam = "10"
                },
                new AchievementDefinition
                {
                    Code = 5,
                    Title = "COLLECTOR_500",
                    Description = "Набрано 500 XP",
                    IsSecret = false,
                    XpReward = 50,
                    RuleType = RuleTypes.TotalXp,
                    RuleParam = "500"
                },
                new AchievementDefinition
                {
                    Code = 6,
                    Title = "COLLECTOR_5000",
                    Description = "Набрано 5000 XP",
                    IsSecret = false,
                    XpReward = 250,
                    RuleType = RuleTypes.TotalXp,
                    RuleParam = "5000"
                },
                new AchievementDefinition
                {
                    Code = 7,
                    Title = "MARATHON_7",
                    Description = "7 действий с любым источником",
                    IsSecret = false,
                    XpReward = 40,
                    RuleType = RuleTypes.MultipleSources,
                    RuleParam = "7"
                },
                new AchievementDefinition
                {
                    Code = 8,
                    Title = "DEDICATED",
                    Description = "10 действий с источником lesson",
                    IsSecret = false,
                    XpReward = 60,
                    RuleType = RuleTypes.LessonAction,
                    RuleParam = "10"
                },
                new AchievementDefinition
                {
                    Code = 9,
                    Title = "SHOPAHOLIC",
                    Description = "5 действий с источником purchase",
                    IsSecret = false,
                    XpReward = 50,
                    RuleType = RuleTypes.PurchaseAction,
                    RuleParam = "5"
                },
                new AchievementDefinition
                {
                    Code = 10,
                    Title = "SECRET",
                    Description = "Секретное",
                    IsSecret = true,
                    XpReward = 200,
                    RuleType = RuleTypes.Secret,
                    RuleParam = "3"
                }
            };


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IPlayerRepository, Memory>();
builder.Services.AddSingleton<ILevelService, LevelService>();
builder.Services.AddSingleton<XpCalculator>();
builder.Services.AddSingleton<GamificationEngine>();
builder.Services.AddSingleton<IAchievementEvaluator>(sp => new AchievementEvaluator(catalog));
builder.Services.AddSingleton<IGamificationService, GamificationService>();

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
