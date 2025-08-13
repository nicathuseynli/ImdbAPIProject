using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Watchlist.API.Data;
using Watchlist.API.Services;
using Watchlist.API.Validation;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<WatchlistDbContext>(o =>
    o.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<AddWatchlistItemRequestValidator>();

builder.Services.AddHttpClient<ITmdbClient, TmdbClient>(client =>
{
    var baseUrl = builder.Configuration["Tmdb:BaseUrl"] ?? "https://api.themoviedb.org/3/";
    client.BaseAddress = new Uri(baseUrl);
});

// Email + Offer services
builder.Services.AddScoped<IEmailService, SmtpEmailService>();
builder.Services.AddScoped<IOfferService, OfferService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<WatchlistDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
