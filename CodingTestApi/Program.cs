using Asp.Versioning;
using CodingTestApi.IRepository;
using CodingTestApi.IServices;
using CodingTestApi.Models;
using CodingTestApi.Repository;
using CodingTestApi.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// ===================================================================
// 1. CONFIGURATION & DATABASE
// ===================================================================
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<WeatherContext>(options =>
    options.UseNpgsql(connectionString));

// ===================================================================
// 2. DEPENDENCY INJECTION - Registering Services
// ===================================================================
builder.Services.AddScoped<IWeatherRepository, WeatherRepository>();
builder.Services.AddScoped<IWeatherService, WeatherService>();
builder.Services.AddScoped<IExternalWeatherService, ExternalWeatherService>();
builder.Services.AddHttpClient();

// ===================================================================
// 3. CORS Configuration
// ===================================================================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

// ===================================================================
// 4. CONTROLLERS
// ===================================================================
builder.Services.AddControllers();

// ===================================================================
// 5. API VERSIONING - Configure API Versioning
// ===================================================================
builder.Services.AddApiVersioning(options =>
{
    options.ReportApiVersions = true;
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ApiVersionReader = new UrlSegmentApiVersionReader();
})
.AddMvc()
.AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});

// ===================================================================
// 6. SWAGGER/OPENAPI Configuration
// ===================================================================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "CodingTest API",
        Version = "v1",
        Description = "Weather API with versioning support",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "Your Name",
            Email = "your.email@example.com"
        }
    });
});

var app = builder.Build();

// ===================================================================
// HTTP Request Pipeline Configuration
// ===================================================================
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "CodingTest API v1");
        options.RoutePrefix = string.Empty; // Swagger UI at root: https://localhost:xxxx/
    });
}

app.UseCors("AllowAll");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();