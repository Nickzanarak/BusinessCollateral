using BusinessCollateral.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using BusinessCollateral.Api.Domain.Interfaces;
using BusinessCollateral.Api.Infrastructure.Repositories;
using BusinessCollateral.Api.Application.UseCases;
using BusinessCollateral.Api.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// === register DbContext อ่าน connection string จาก appsettings.json ===
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// === register Repository + UseCase ===
builder.Services.AddScoped<IMasterRepository, MasterRepository>();
builder.Services.AddScoped<MasterUseCases>();

builder.Services.AddScoped<IAuthRepository, AuthRepository>();
builder.Services.AddScoped<AuthUseCases>();
builder.Services.AddScoped<ITokenService, TokenService>();

builder.Services.AddScoped<IContractRepository, ContractRepository>();
builder.Services.AddScoped<ContractUseCases>();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<UserUseCases>();

// === JWT Authentication ===
var jwtKey = builder.Configuration["Jwt:Key"]!;
var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

// === เปิด CORS อนุญาตให้ Angular (localhost:4200) เรียก API ได้ ===
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors("AllowAngular");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();