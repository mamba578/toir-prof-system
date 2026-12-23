using System.Text;
using System.Text.Json.Serialization;
using ApiClient.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using QuestPDF.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


// Какая-то штука для JWT-токена
var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("SSuperPuperGreatKey2027_32Charts"));
builder.Services.AddAuthentication().AddJwtBearer(o =>
{
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        IssuerSigningKey = key
    };
});



builder.Services.AddControllers().AddJsonOptions(x => 
    x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

string conStr = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(x =>
    x.UseMySql(conStr, new MySqlServerVersion(new Version(8,0,33))));
    
builder.Services.AddSwaggerGen();
builder.Services.AddEndpointsApiExplorer();


// Для ПДФ-файлов
QuestPDF.Settings.License = LicenseType.Community; // Бесплатная лицензия
builder.Services.AddMemoryCache(); // Кэш в памяти для 15-секундных ссылок

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

//ТОЖЕ ДЛЯ ТОКЕНА НУЖНО ДОБАВИТЬ
app.UseAuthorization();

app.MapControllers();

app.Run();
