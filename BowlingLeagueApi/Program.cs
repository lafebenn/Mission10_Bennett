using BowlingLeagueApi.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Add controllers
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // This tells ASP.NET to stop serializing when it sees a loop!
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

// 2. Configure CORS so React can consume the API safely
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy",
        builder => builder
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});

// 3. Register the DbContext
builder.Services.AddDbContext<BowlingLeagueContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("BowlingConnection") ?? "Data Source=BowlingLeague.sqlite"));

var app = builder.Build();

// 4. Tell the app to actually use the CORS policy we just built
app.UseCors("CorsPolicy");

app.UseAuthorization();
app.MapControllers();
app.Run();