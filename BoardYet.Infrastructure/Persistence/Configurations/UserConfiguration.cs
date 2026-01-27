
using BoardYet.Domain.User.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BoardYet.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.Property(u => u.Name).HasMaxLength(255);

        builder.HasOne(u => u.CurrentOrganization)
            .WithMany()
            .HasForeignKey(u => u.CurrentOrganizationId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
