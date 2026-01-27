using BoardYet.Domain.Column.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BoardYet.Infrastructure.Persistence.Configurations;

public class BoardColumnConfiguration: IEntityTypeConfiguration<BoardColumn>
{
    public void Configure(EntityTypeBuilder<BoardColumn> builder)
    {
        builder.HasKey(bc => bc.Id);
        builder.Property(bc => bc.Name)
            .IsRequired()
            .HasMaxLength(255);
        builder.Property(bc => bc.Order)
            .IsRequired();
        builder.Property(bc => bc.CreatedAt).IsRequired();
        builder.Property(bc => bc.UpdatedAt).IsRequired();

        builder.HasOne(bc => bc.Board)
            .WithMany(b => b.Columns)
            .HasForeignKey(bc => bc.BoardId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(c => new { c.BoardId, c.Order });
    }
}
