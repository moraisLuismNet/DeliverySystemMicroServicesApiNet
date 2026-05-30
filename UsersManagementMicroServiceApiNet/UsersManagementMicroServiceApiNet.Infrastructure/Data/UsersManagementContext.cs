using Microsoft.EntityFrameworkCore;
using UsersManagementMicroServiceApiNet.Domain;

namespace UsersManagementMicroServiceApiNet.Infrastructure;

public class UsersManagementContext : DbContext
{
    public UsersManagementContext(DbContextOptions<UsersManagementContext> options)
        : base(options)
    {
    }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Email).HasName("PK_Users");

            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.PasswordHash).HasMaxLength(500).HasColumnName("PasswordHash");
            entity.Property(e => e.Role)
                .HasMaxLength(50)
                .HasConversion<string>();
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });
    }
}
