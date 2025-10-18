using ASI.Basecode.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace ASI.Basecode.Data
{
    public partial class AsiBasecodeDbContext : DbContext
    {
        public AsiBasecodeDbContext()
        {
        }

        public AsiBasecodeDbContext(DbContextOptions<AsiBasecodeDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<User> Users { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("users");

                entity.HasKey(e => e.Id)
                      .HasName("PK_users");

                entity.Property(e => e.Id)
                      .HasColumnName("Id");

                entity.Property(e => e.Username)
                      .HasColumnName("Username")
                      .HasColumnType("varchar(max)")
                      .IsRequired();

                entity.Property(e => e.Password)
                      .HasColumnName("Password")
                      .HasColumnType("varchar(max)")
                      .IsRequired();

                entity.Property(e => e.Role)
                      .HasColumnName("Role")
                      .HasColumnType("varchar(max)")
                      .IsRequired();

                entity.Property(e => e.AccountCreated)
                      .HasColumnName("AccountCreated")
                      .HasColumnType("datetime")
                      .IsRequired();

                entity.Property(e => e.AccountUpdated)
                      .HasColumnName("AccountUpdated")
                      .HasColumnType("datetime")
                      .IsRequired();
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
