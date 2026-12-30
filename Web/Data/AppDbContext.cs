using Microsoft.EntityFrameworkCore;
using Web.Normalization;
namespace Web.Data;

public class HistoryEntry
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public VehicleType VehicleType { get; set; }
    public string Brand { get; set; } = "";
    public string Model { get; set; } = "";
    public string Vin { get; set; } = "";
    public bool VinValid { get; set; }
    public int DisplacementCcm { get; set; }
    public bool DisplacementPlausible { get; set; }
    public int PowerKw { get; set; }
    public bool PowerPlausible { get; set; }
}

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<HistoryEntry> History => Set<HistoryEntry>();
}
