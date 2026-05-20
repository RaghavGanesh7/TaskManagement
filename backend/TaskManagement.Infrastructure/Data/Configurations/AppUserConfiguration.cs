using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Infrastructure.Data.Configurations;

public sealed class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
{
    public void Configure(EntityTypeBuilder<AppUser> builder)
    {
        builder.ToTable("AppUsers");
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).ValueGeneratedOnAdd();
        builder.Property(u => u.Email)
            .HasMaxLength(AppUser.MaxEmailLength)
            .IsRequired();
        builder.Property(u => u.DisplayName)
            .HasMaxLength(AppUser.MaxDisplayNameLength)
            .IsRequired();
        builder.Property(u => u.PasswordHash)
            .HasMaxLength(AppUser.MaxPasswordHashLength)
            .IsRequired();
        builder.Property(u => u.CreatedDate);
        builder.Property(u => u.IsActive).IsRequired();
        builder.HasIndex(u => u.Email).IsUnique();
    }
}
