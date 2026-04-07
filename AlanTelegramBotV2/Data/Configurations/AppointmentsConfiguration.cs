using AlanTelegramBotV2.Infrastructure.Domain.Appointments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlanTelegramBotV2.Data.Configurations;

public sealed class AppointmentsConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Date)
            .IsRequired();

        builder.Property(x => x.Location)
            .IsRequired();

        builder.Property(x => x.PatientId)
            .IsRequired();

        builder.HasOne(x => x.Patient)
            .WithMany(x => x!.Appointments)
            .HasForeignKey(x => x.PatientId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}