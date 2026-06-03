namespace WebApplication2.Models;

public abstract class BaseEntity
{
    public int Id { get; set; }
    public bool IsDeleded { get; set; }
    public DateTime CreatedAt { get; set; }= DateTime.Now;
}
