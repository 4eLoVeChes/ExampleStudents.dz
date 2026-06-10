using ExampleStudent.Models;
using Microsoft.EntityFrameworkCore;


public class AppDbContext : DbContext
{
   
    public AppDbContext() : base() { }

    
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Student> Student { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite("Data Source=app.db");
        }
    }
}