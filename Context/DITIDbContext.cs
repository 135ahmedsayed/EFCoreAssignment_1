using EFCoreAssignment_01.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
namespace EFCoreAssignment_01.Context
{
    internal class DITIDbContext : DbContext
    {
        public DbSet<Students> Student {  get; set; }
        public DbSet<Courses> Course { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server = . ; database = DITIDb ; Trusted_Connection = true; TrustServerCertificate = true");
        }
    }
}
