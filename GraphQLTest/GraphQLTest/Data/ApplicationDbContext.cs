using Microsoft.EntityFrameworkCore;
using GraphQLTest.Models;

namespace GraphQLTest.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Student> Students { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Student entity
        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Address).IsRequired().HasMaxLength(200);
            entity.Property(e => e.PhoneNo).IsRequired().HasMaxLength(20);
        });

        // Seed initial data
        modelBuilder.Entity<Student>().HasData(
            new Student { Id = 1, Name = "John Doe", Address = "123 Main St", Age = 20, PhoneNo = "555-0100" },
            new Student { Id = 2, Name = "Jane Smith", Address = "456 Oak Ave", Age = 22, PhoneNo = "555-0101" },
            new Student { Id = 3, Name = "Bob Johnson", Address = "789 Pine Rd", Age = 21, PhoneNo = "555-0102" }
        );
    }
}
