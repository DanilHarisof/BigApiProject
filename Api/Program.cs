using Api.Interfaces;
using Api.MiddleWares;
using Api.Services;
using Core;
using Core.Classes;
using Core.DatabaseContext;
using Core.Interfaces;
using Core.Realisations;
using Core.ServiceData;
using Core.WorkWithMemory;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();




builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        In = ParameterLocation.Header
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});


builder.Services.AddDbContext<ContextDB>();
builder.Services.AddScoped<IPlayerRepository, PlayersFromDB>();
builder.Services.AddScoped<ILevelService, LevelService>();
builder.Services.AddScoped<XpCalculator>();
builder.Services.AddScoped<GamificationEngine>();
builder.Services.AddScoped<IGamificationService, GamificationService>();
builder.Services.AddSingleton<JwtTokenService>();


builder.Services.AddScoped<IAchievementEvaluator>(sp =>
{
    var db = sp.GetRequiredService<ContextDB>();
    var catalog = db.AchievementDefinitions.ToList();
    return new AchievementEvaluator(catalog);
});

var jwtKey = builder.Configuration["Jwt:Key"]!;
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,                  // проверять издателя
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,                // проверять получателя
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateLifetime = true,                // проверять срок жизни токена
            ValidateIssuerSigningKey = true,        // проверять подпись
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();


var app = builder.Build();

app.UseExceptionHandling();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRequestLogging();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
