using BeautyManager.Domain.Entities;
using BeautyManager.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using BeautyManager.Infrastructure.Persistence.Configurations;
namespace BeautyManager.Infrastructure.Persistence;

public class ApplicationDbContext
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<Service> Services => Set<Service>();

    public DbSet<Appointment> Appointments => Set<Appointment>();

    public DbSet<ReminderLog> ReminderLogs => Set<ReminderLog>();
    public DbSet<AppointmentServiceItem> AppointmentServiceItems
    => Set<AppointmentServiceItem>();
    public DbSet<BusinessSettings> BusinessSettings
        => Set<BusinessSettings>();

    protected override void OnModelCreating(
        ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(
            typeof(ApplicationDbContext).Assembly);
        builder.ApplyConfiguration(
        new AppointmentServiceItemConfiguration());
        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(x => x.FirstName)
                .HasMaxLength(100);

            entity.Property(x => x.LastName)
                .HasMaxLength(100);

            entity.Ignore(x => x.FullName);
        });
    }
}