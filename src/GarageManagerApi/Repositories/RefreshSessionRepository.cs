using GarageManagerApi.Data;
using GarageManagerApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GarageManagerApi.Repositories;

public class RefreshSessionRepository : IRefreshSessionRepository
{
    private readonly ApplicationDbContext _context;
    public RefreshSessionRepository(ApplicationDbContext context) => _context = context;

    public async Task CreateAsync(RefreshSession session, RefreshToken token, CancellationToken cancellationToken)
    {
        _context.RefreshSessions.Add(session);
        _context.RefreshTokens.Add(token);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public Task<RefreshSession?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        _context.RefreshSessions.AsNoTracking().SingleOrDefaultAsync(
            session => session.RefreshSessionId == id, cancellationToken);

    public async Task<RefreshSession?> RotateAsync(string tokenHash, RefreshToken replacement,
        DateTimeOffset now, CancellationToken cancellationToken)
    {
        var sessionId = await FindSessionIdAsync(tokenHash, cancellationToken);
        if (sessionId is null) return null;

        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        // The UPDATE takes a database write lock until commit, serializing rotation and
        // revocation for this session across requests and API instances (not a process lock).
        var found = await _context.RefreshSessions.Where(session => session.RefreshSessionId == sessionId)
            .ExecuteUpdateAsync(update => update.SetProperty(session => session.LastUsedAtUtc, now), cancellationToken);
        if (found == 0) return null;

        var session = await _context.RefreshSessions.AsNoTracking()
            .SingleAsync(item => item.RefreshSessionId == sessionId, cancellationToken);
        if (session.RevokedAtUtc is not null || session.ExpiresAtUtc <= now) return null;

        var token = await _context.RefreshTokens.AsNoTracking()
            .SingleAsync(item => item.TokenHash == tokenHash, cancellationToken);
        if (token.ConsumedAtUtc is not null)
        {
            // Replay: invalidate the entire family, including the latest replacement.
            await RevokeSessionAsync(session.RefreshSessionId, now, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return null;
        }

        await _context.RefreshTokens.Where(item => item.RefreshTokenId == token.RefreshTokenId)
            .ExecuteUpdateAsync(update => update.SetProperty(item => item.ConsumedAtUtc, now), cancellationToken);
        replacement.RefreshSessionId = session.RefreshSessionId;
        _context.RefreshTokens.Add(replacement);
        await _context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return session;
    }

    public async Task RevokeAsync(string tokenHash, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var sessionId = await FindSessionIdAsync(tokenHash, cancellationToken);
        if (sessionId is not null)
            await RevokeSessionAsync(sessionId.Value, now, cancellationToken);
    }

    private Task<Guid?> FindSessionIdAsync(string hash, CancellationToken cancellationToken) =>
        _context.RefreshTokens.AsNoTracking().Where(token => token.TokenHash == hash)
            .Select(token => (Guid?)token.RefreshSessionId).SingleOrDefaultAsync(cancellationToken);

    private Task<int> RevokeSessionAsync(Guid id, DateTimeOffset now, CancellationToken cancellationToken) =>
        _context.RefreshSessions.Where(session => session.RefreshSessionId == id && session.RevokedAtUtc == null)
            .ExecuteUpdateAsync(update => update.SetProperty(session => session.RevokedAtUtc, now), cancellationToken);
}
