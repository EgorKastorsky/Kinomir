using Microsoft.EntityFrameworkCore;
using Kinomir.Domain;
namespace Kinomir.Infrastructure;
public class CinemaDb(DbContextOptions<CinemaDb> options):DbContext(options)
{
    public DbSet<Movie> Movies=>Set<Movie>();
    public DbSet<Session> Sessions=>Set<Session>();
    public DbSet<Booking> Bookings=>Set<Booking>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Session>().HasOne<Movie>().WithMany().HasForeignKey(x=>x.MovieId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Booking>().HasOne<Session>().WithMany().HasForeignKey(x=>x.SessionId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Booking>().HasIndex(x=>new
        {
            x.SessionId,x.Seat
        }).IsUnique();
    }
}
public class Repository<T>(CinemaDb db):IRepository<T> where T:class,IEntity
{
    public Task<List<T>> All()=>db.Set<T>().AsNoTracking().ToListAsync();
    public Task<T?> Get(int id)=>db.Set<T>().AsNoTracking().FirstOrDefaultAsync(x=>x.Id==id);
    public async Task<T> Add(T item)
    {
        item.Id=0;
        db.Add(item);
        await db.SaveChangesAsync();
        return item;
    }
    public async Task<bool> Update(int id,T item)
    {
        if(await Get(id)==null)return false;
        item.Id=id;
        db.Update(item);
        await db.SaveChangesAsync();
        return true;
    }
    public async Task<bool> Delete(int id)
    {
        var item=await db.Set<T>().FindAsync(id);
        if(item==null)return false;
        db.Remove(item);
        await db.SaveChangesAsync();
        return true;
    }
}
