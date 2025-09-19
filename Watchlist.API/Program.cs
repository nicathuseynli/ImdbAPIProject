using AutoMapper;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Watchlist.API.Data;
using Watchlist.API.Middleware;
using Watchlist.Application.Mapping;
using Watchlist.Application.Validation;
using Watchlist.Domain.Abstractions;
using Watchlist.Infrastructure.External;
using Watchlist.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// 🔹 Serilog konfiqurasiyası
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

// 🔹 DbContext
builder.Services.AddDbContext<WatchlistDbContext>(o =>
    o.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// 🔹 Repository pattern
builder.Services.AddScoped<IWatchlistRepository, WatchlistRepository>();

// 🔹 HttpClientFactory (TMDb üçün)
builder.Services.AddHttpClient<ITmdbClient, TmdbClient>(client =>
{
    var baseUrl = builder.Configuration["Tmdb:BaseUrl"] ?? "https://api.themoviedb.org/3/";
    client.BaseAddress = new Uri(baseUrl);
});

// 🔹 Controllers + Validation
builder.Services.AddControllers()
    .AddJsonOptions(opt =>
    {
        opt.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    })
    .AddFluentValidation(fv =>
    {
        fv.RegisterValidatorsFromAssemblyContaining<AddWatchlistItemRequestValidator>();
    });

// 🔹 Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Watchlist.API",
        Version = "v1"
    });
});

// 🔹 AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

var app = builder.Build();

// 🔹 Migration auto-apply
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<WatchlistDbContext>();
    db.Database.Migrate();
}

// 🔹 Middleware
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Watchlist.API v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseSerilogRequestLogging();
app.UseMiddleware<ErrorHandlingMiddleware>();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
