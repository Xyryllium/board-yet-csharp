using BoardYet.Domain.PasswordReset.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BoardYet.Infrastructure.Persistence.Configurations;

public class PasswordResetConfiguration : IEntityTypeConfiguration<PasswordReset>
{
    public void Configure(EntityTypeBuilder<PasswordReset> builder)
    {
        builder.HasKey(pr => pr.Id);
        builder.Property(pr => pr.Token)
            .IsRequired()
            .HasMaxLength(255);
        builder.Property(pr => pr.Email)
            .IsRequired()
            .HasMaxLength(255);
        builder.Property(pr => pr.CreatedAt)
            .IsRequired();

        builder.HasIndex(pr => pr.Email);
        builder.HasIndex(pr => pr.Token).IsUnique();

        builder.HasIndex(pr => new { pr.Email, pr.Token });
    }
}
