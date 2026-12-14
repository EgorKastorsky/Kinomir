using Kinomir.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Kinomir.API;
[ApiController] public abstract class Crud<T>(IRepository<T> repo):ControllerBase where T:class,IEntity
{
    protected virtual Task<string?> Validate(T item)=>Task.FromResult<string?>(null);
    [HttpGet] public async Task<ActionResult<List<T>>> All()=>await repo.All();
    [HttpGet("{id:int}")] public async Task<ActionResult<T>> Get(int id)
    {
        var x=await repo.Get(id);
        return x is null?NotFound():Ok(x);
    }
    [HttpPost] public async Task<IActionResult> Add(T item)
    {
        var error=await Validate(item);
        if(error!=null)return BadRequest(error);
        try
        {
            var x=await repo.Add(item);
            return CreatedAtAction(nameof(Get),new
            {
                id=x.Id
            },x);
        }
        catch(DbUpdateException)
        {
            return Conflict("Конфликт данных");
        }
    }
    [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id,T item)
    {
        var error=await Validate(item);
        if(error!=null)return BadRequest(error);
        try
        {
            return await repo.Update(id,item)?NoContent():NotFound();
        }
        catch(DbUpdateException)
        {
            return Conflict("Конфликт данных");
        }
    }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id)
    {
        try
        {
            return await repo.Delete(id)?NoContent():NotFound();
        }
        catch(DbUpdateException)
        {
            return Conflict("Сначала удалите связанные записи");
        }
    }
}
[Route("api/movies")] public class MoviesController(IRepository<Movie> repo):Crud<Movie>(repo)
{
    protected override Task<string?> Validate(Movie m)
    {
        m.PosterUrl = string.IsNullOrWhiteSpace(m.PosterUrl) ? null : m.PosterUrl.Trim();
        return Task.FromResult<string?>(m.PosterUrl != null && (!Uri.TryCreate(m.PosterUrl, UriKind.Absolute, out var u) || u.Scheme != Uri.UriSchemeHttps) ? "Укажите HTTPS-ссылку на изображение" : null);
    }
}
[Route("api/sessions")] public class SessionsController(IRepository<Session> repo,IRepository<Movie> movies):Crud<Session>(repo)
{
    protected override async Task<string?> Validate(Session s)=>await movies.Get(s.MovieId)==null?"Фильм не найден":null;
}
[Route("api/bookings")] public class BookingsController(IRepository<Booking> repo,IRepository<Session> sessions):Crud<Booking>(repo)
{
    protected override async Task<string?> Validate(Booking b)
    {
        var s=await sessions.Get(b.SessionId);
        if(s==null)return "Сеанс не найден";
        b.Total=s.Price;
        return null;
    }
}
