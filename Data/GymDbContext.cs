using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_S2.Models;

namespace MVC_S2.Data;

public class GymDbContext(DbContextOptions<GymDbContext> options) : DbContext(options)
{
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Trainer> Trainers => Set<Trainer>();
    public DbSet<Plan> Plans => Set<Plan>();
    public DbSet<TrainingSession> Sessions => Set<TrainingSession>();
    public DbSet<Membership> Memberships => Set<Membership>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Member>(entity =>
        {
            entity.ToTable("Members", table => table.HasCheckConstraint(
                "CK_Members_EgyptianPhone",
                "LEN([Phone]) = 11 AND [Phone] LIKE '01[0125]%'"));
            entity.Property(member => member.Name).HasMaxLength(50).IsRequired();
            entity.Property(member => member.Email).HasMaxLength(100).IsRequired();
            entity.Property(member => member.Phone).HasMaxLength(11).IsRequired();
            entity.Property(member => member.JoinDate).HasDefaultValueSql("GETUTCDATE()");
            entity.HasIndex(member => member.Email).IsUnique();
            entity.HasIndex(member => member.Phone).IsUnique();
            entity.OwnsOne(member => member.Address, ConfigureAddress);
        });

        modelBuilder.Entity<Trainer>(entity =>
        {
            entity.ToTable("Trainers", table => table.HasCheckConstraint(
                "CK_Trainers_EgyptianPhone",
                "LEN([Phone]) = 11 AND [Phone] LIKE '01[0125]%'"));
            entity.Property(trainer => trainer.Name).HasMaxLength(50).IsRequired();
            entity.Property(trainer => trainer.Email).HasMaxLength(100).IsRequired();
            entity.Property(trainer => trainer.Phone).HasMaxLength(11).IsRequired();
            entity.Property(trainer => trainer.Specialty)
                .HasConversion<string>()
                .HasMaxLength(50)
                .IsRequired();
            entity.Property(trainer => trainer.HireDate).HasDefaultValueSql("GETUTCDATE()");
            entity.HasIndex(trainer => trainer.Email).IsUnique();
            entity.HasIndex(trainer => trainer.Phone).IsUnique();
            entity.OwnsOne(trainer => trainer.Address, ConfigureAddress);
        });

        modelBuilder.Entity<Plan>(entity =>
        {
            entity.ToTable("Plans", table => table.HasCheckConstraint(
                "CK_Plans_DurationDays",
                "[DurationDays] BETWEEN 1 AND 365"));
            entity.Property(plan => plan.Name).HasMaxLength(100).IsRequired();
            entity.Property(plan => plan.Description).HasMaxLength(500).IsRequired();
            entity.Property(plan => plan.Price).HasColumnType("decimal(10,2)");
            entity.HasIndex(plan => plan.Name).IsUnique();
        });

        modelBuilder.Entity<TrainingSession>(entity =>
        {
            entity.ToTable("Sessions", table =>
            {
                table.HasCheckConstraint("CK_Sessions_Capacity", "[Capacity] BETWEEN 1 AND 25");
                table.HasCheckConstraint("CK_Sessions_EndAfterStart", "[EndDate] > [StartDate]");
            });
            entity.Property(session => session.Description).HasMaxLength(500).IsRequired();
            entity.HasOne(session => session.Trainer)
                .WithMany(trainer => trainer.Sessions)
                .HasForeignKey(session => session.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Membership>(entity =>
        {
            entity.ToTable("Memberships", table => table.HasCheckConstraint(
                "CK_Memberships_EndAfterStart",
                "[EndDate] > [StartDate]"));
            entity.Property(membership => membership.StartDate).HasDefaultValueSql("GETUTCDATE()");
            entity.HasOne(membership => membership.Member)
                .WithMany(member => member.Memberships)
                .HasForeignKey(membership => membership.MemberId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(membership => membership.Plan)
                .WithMany(plan => plan.Memberships)
                .HasForeignKey(membership => membership.PlanId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureAddress<TEntity>(OwnedNavigationBuilder<TEntity, Address> entity)
        where TEntity : class
    {
        entity.Property(address => address.BuildingNumber).HasMaxLength(20).IsRequired();
        entity.Property(address => address.Street).HasMaxLength(100).IsRequired();
        entity.Property(address => address.City).HasMaxLength(50).IsRequired();
    }
}
