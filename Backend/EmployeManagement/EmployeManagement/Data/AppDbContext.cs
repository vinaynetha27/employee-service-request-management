using EmployeManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeManagement.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Users> Users { get; set; }
        public DbSet<ServiceRequest> serviceRequests { get; set; }
        public DbSet<Category> categories { get; set; }

    }
}
