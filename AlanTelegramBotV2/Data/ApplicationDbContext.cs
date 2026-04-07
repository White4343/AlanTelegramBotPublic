using AlanTelegramBotV2.Infrastructure.Domain.Appointments;
using AlanTelegramBotV2.Infrastructure.Domain.Patients;
using AlanTelegramBotV2.Infrastructure.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace AlanTelegramBotV2.Data;

public class ApplicationDbContext : DbContext, IUnitOfWork
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {

    }

    public DbSet<User>? Users { get; set; }

    public DbSet<Patient>? Patients { get; set; }

    public DbSet<Appointment>? Appointments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder!.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
    {
        var result = await base.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return result;
    }
}