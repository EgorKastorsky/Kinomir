using System.ComponentModel.DataAnnotations;
namespace Kinomir.Domain;
public interface IEntity
{
    int Id {get;set;}
}
public class Movie : IEntity
{
    public int Id {get;set;} [Required] public string Title {get;set;}="";
    [Required] public string Genre {get;set;}="";
    [Range(1,600)] public int Duration {get;set;}=100;
    [MaxLength(2048)] public string? PosterUrl {get;set;}
}
public class Session : IEntity
{
    public int Id {get;set;} public int MovieId {get;set;} public DateTime StartsAt {get;set;}=DateTime.Today.AddHours(18);
    [Range(1,100000)] public int Price {get;set;}=350;
}
public class Booking : IEntity
{
    public int Id {get;set;} public int SessionId {get;set;} [Range(1,40)] public int Seat {get;set;} public int Total {get;set;}
}
public interface IRepository<T> where T:class,IEntity
{
    Task<List<T>> All();
    Task<T?> Get(int id);
    Task<T> Add(T item);
    Task<bool> Update(int id,T item);
    Task<bool> Delete(int id);
}
