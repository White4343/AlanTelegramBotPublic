using AlanTelegramBotV2.Infrastructure.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlanTelegramBotV2.Data.Configurations;

public sealed class UsersConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Fullname)
            .IsRequired();

        builder.Property(x => x.PhoneNumber)
            .IsRequired();

        builder.HasMany(x => x.Patients)
            .WithOne(x => x!.User)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}