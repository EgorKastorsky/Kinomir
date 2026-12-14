using Kinomir.Domain;
using Kinomir.Infrastructure;
using Microsoft.EntityFrameworkCore;
var b=WebApplication.CreateBuilder(args);
b.Services.AddControllers();
b.Services.AddDbContext<CinemaDb>(o=>o.UseSqlite("Data Source=kinomir.db"));
b.Services.AddScoped(typeof(IRepository<>),typeof(Repository<>));
var app=b.Build();
using(var scope=app.Services.CreateScope())
{
    var db=scope.ServiceProvider.GetRequiredService<CinemaDb>();
    db.Database.EnsureCreated();
    // Upgrade the original SQLite schema without deleting existing records.
    var connection = db.Database.GetDbConnection();
    connection.Open();
    try
    {
        using var check = connection.CreateCommand();
        check.CommandText = "PRAGMA table_info(Movies)";
        bool hasPoster = false;
        using (var reader = check.ExecuteReader())
        {
            while(reader.Read()) if(reader.GetString(1)=="PosterUrl") hasPoster=true;
        }
        if(!hasPoster)
        {
            using var alter=connection.CreateCommand();
            alter.CommandText="ALTER TABLE Movies ADD COLUMN PosterUrl TEXT NULL";
            alter.ExecuteNonQuery();
        }
    }
    finally
    {
        connection.Close();
    }
    if(!db.Movies.Any())
    {
        var m=new Movie
        {
            Title="Космическое путешествие",Genre="Фантастика",Duration=120
        };
        db.Movies.Add(m);
        db.SaveChanges();
        db.Sessions.Add(new Session
        {
            MovieId=m.Id,StartsAt=DateTime.Today.AddDays(1).AddHours(18),Price=350
        });
        db.SaveChanges();
    }
}
app.MapControllers();
app.Run("http://localhost:5080");
