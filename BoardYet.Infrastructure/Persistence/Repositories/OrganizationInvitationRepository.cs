using BoardYet.Domain.Organization.Entities;
using BoardYet.Domain.Organization.Exceptions;
using BoardYet.Domain.Organization.Repositories;
using BoardYet.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace BoardYet.Infrastructure.Persistence.Repositories;

public class OrganizationInvitationRepository : IInvitationRepository
{
    private readonly ApplicationDbContext _context;

    public OrganizationInvitationRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<OrganizationInvitation?> GetByTokenAsync(string token)
    {
        return await _context.OrganizationInvitations
            .FirstOrDefaultAsync(inv => inv.Token == token);
    }

    public async Task<OrganizationInvitation> CreateAsync(OrganizationInvitation invitation)
    {
        _context.OrganizationInvitations.Add(invitation);
        await _context.SaveChangesAsync();
        return invitation;
    }

    public async Task<OrganizationInvitation> UpdateStatusAsync(string token, string status)
    {
        var invitation = await _context.OrganizationInvitations
            .FirstOrDefaultAsync(inv => inv.Token == token);

        if (invitation == null)
        {
            throw new InvalidInvitationException();
        }

        invitation.Status = status;
        _context.OrganizationInvitations.Update(invitation);
        await _context.SaveChangesAsync();
        return invitation;
    }

    public async Task<Organization> GetOrganizationByInvitationAsync(string token)
    {
        var invitation = await _context.OrganizationInvitations
            .Include(inv => inv.Organization)
            .FirstOrDefaultAsync(inv => inv.Token == token);

        if (invitation == null)
        {
            throw new InvalidInvitationException();
        }

        return invitation.Organization;
    }
}
