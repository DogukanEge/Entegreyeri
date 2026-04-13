using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Application.Models;
using MarketplaceFusion.Infrastructure.Persistence.Sql.Mapping;
using Microsoft.EntityFrameworkCore;

namespace MarketplaceFusion.Infrastructure.Persistence.Sql;

public sealed class EfAuthUserRepository : IAuthUserRepository
{
    private readonly MarketplaceFusionDbContext _dbContext;

    public EfAuthUserRepository(MarketplaceFusionDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<AuthUserRecord?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        var user = await _dbContext.AuthUsers
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Username == username, cancellationToken);

        return user?.ToModel();
    }

    public Task<bool> UsernameExistsAsync(string username, CancellationToken cancellationToken = default)
    {
        return _dbContext.AuthUsers.AnyAsync(x => x.Username == username, cancellationToken);
    }

    public async Task CreateAsync(AuthUserRecord user, CancellationToken cancellationToken = default)
    {
        await _dbContext.AuthUsers.AddAsync(user.ToDb(), cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
