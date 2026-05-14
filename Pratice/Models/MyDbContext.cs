using Microsoft.EntityFrameworkCore;
using System.Diagnostics.Metrics;
using System.Net.NetworkInformation;
using System.Numerics;

namespace Pratice.Models
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions options) : base(options)
        {

        }

        #region DbSet
        public DbSet<Appointments> Appointments{ get; set; }
        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(MyDbContext).Assembly);
        }
    }
}
