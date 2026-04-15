using Microsoft.EntityFrameworkCore;
using RainfallPredictionApp.Models;

namespace RainfallPredictionApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<RainfallPrediction> RainfallPredictions { get; set; }
    }
}
