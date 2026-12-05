using Microsoft.EntityFrameworkCore;
using SkyReservation.UserManagment.Entities;

namespace SkyReservation.UserManagemntInfra.Persistence.Contextes;
public class AppDbContext : DbContext
{
    
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }
    public DbSet<User> Products { get; set; }
    public DbSet<Airport> Airports { get; set; }
    public DbSet<Aircraft> Aircraft { get; set; }
    public DbSet<Airline> Airlines { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<AircraftManufacturer> AircraftManufacturers { get; set; }
}
