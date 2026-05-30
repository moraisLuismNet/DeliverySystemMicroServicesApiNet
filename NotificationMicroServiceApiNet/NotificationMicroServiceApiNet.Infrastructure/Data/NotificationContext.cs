using Microsoft.EntityFrameworkCore;
using NotificationMicroServiceApiNet.Domain.Entities;

namespace NotificationMicroServiceApiNet.Infrastructure.Data
{
    public class NotificationContext : DbContext
    {
        public NotificationContext(DbContextOptions<NotificationContext> options)
            : base(options)
        {
        }

        public virtual DbSet<EmailQueue> EmailQueues { get; set; }
        public virtual DbSet<NotificationQueue> NotificationQueues { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<EmailQueue>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(50);
                entity.Property(e => e.ToEmail).HasMaxLength(255);
                entity.Property(e => e.Subject).HasMaxLength(255);
                entity.Property(e => e.ErrorMessage).HasMaxLength(1000);
            });

            modelBuilder.Entity<NotificationQueue>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(50);
                entity.Property(e => e.PhoneNumber).HasMaxLength(20);
                entity.Property(e => e.ErrorMessage).HasMaxLength(1000);
            });
        }
    }
}
