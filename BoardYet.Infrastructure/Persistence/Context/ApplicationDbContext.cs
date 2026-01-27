using BoardYet.Domain.Board.Entities;
using BoardYet.Domain.Card.Entities;
using BoardYet.Domain.Column.Entities;
using BoardYet.Domain.Organization.Entities;
using BoardYet.Domain.PasswordReset.Entities;
using BoardYet.Domain.User.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace BoardYet.Infrastructure.Persistence.Context;

public class ApplicationDbContext : IdentityDbContext<User, IdentityRole<int>, int>
{
    public DbSet<Organization> Organizations { get; set; }
    public DbSet<Board> Boards { get; set; }
    public DbSet<BoardColumn> BoardColumns { get; set; }
    public DbSet<Card> Cards { get; set; }
    public DbSet<OrganizationUser> OrganizationUsers { get; set; }
    public DbSet<PasswordReset> PasswordResets { get; set; }
    public DbSet<OrganizationInvitation> OrganizationInvitations { get; set; }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        builder.Entity<Organization>()
            .Property(o => o.Settings)
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<Dictionary<string, object>>(v, (JsonSerializerOptions?)null));
    }

}
