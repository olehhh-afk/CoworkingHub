using CoworkingHub.Application.Common;
using Microsoft.Extensions.Logging;

namespace CoworkingHub.Infrastructure.Persistence;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly CoworkingDbContext _dbContext;
    private readonly ILogger<UnitOfWork> _logger;

    public UnitOfWork(CoworkingDbContext dbContext, ILogger<UnitOfWork> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        int affected = _dbContext.CommitChanges();
        _logger.LogInformation("[UnitOfWork] Атомарно зафіксовано змін у сховищі: {AffectedCount}.", affected);
        return Task.FromResult(affected);
    }
}
