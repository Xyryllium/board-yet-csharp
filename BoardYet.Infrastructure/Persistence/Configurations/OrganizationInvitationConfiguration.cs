using BoardYet.Domain.Organization.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BoardYet.Infrastructure.Persistence.Configurations;

public class OrganizationInvitationConfiguration : IEntityTypeConfiguration<OrganizationInvitation>
{
    public void Configure(EntityTypeBuilder<OrganizationInvitation> builder)
    {
        builder.HasKey(oi => oi.Id);
        builder.Property(oi => oi.Email)
            .IsRequired()
            .HasMaxLength(255);
        builder.Property(oi => oi.Token)
            .IsRequired()
            .HasMaxLength(255);
        builder.Property(oi => oi.Status)
            .HasDefaultValue("Pending");
        builder.Property(oi => oi.CreatedAt).IsRequired();

        builder.HasOne(oi => oi.Organization)
            .WithMany()
            .HasForeignKey(oi => oi.OrganizationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(oi => oi.Token).IsUnique();
        builder.HasIndex(oi => new { oi.OrganizationId, oi.Email }).IsUnique();
    }
}
