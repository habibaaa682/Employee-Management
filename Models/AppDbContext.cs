using Microsoft.EntityFrameworkCore;

namespace Employee_Management.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<CustomProperty> CustomProperties { get; set; }
        public DbSet<DropdownOption> DropdownOptions { get; set; }
        public DbSet<EmployeePropertyValue> EmployeePropertyValues { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<DropdownOption>()
                .HasOne(d => d.CustomProperty)
                .WithMany(c => c.DropdownOptions)
                .HasForeignKey(d => d.CustomPropertyId);

            modelBuilder.Entity<EmployeePropertyValue>()
                .HasOne(pv => pv.Employee)
                .WithMany(e => e.PropertyValues)
                .HasForeignKey(pv => pv.EmployeeId);

            modelBuilder.Entity<EmployeePropertyValue>()
                .HasOne(pv => pv.CustomProperty)
                .WithMany(cp => cp.EmployeeValues)
                .HasForeignKey(pv => pv.CustomPropertyId);
        }
    }
}
