using Finanzauto.Plaza.Domain.Common;

using Microsoft.EntityFrameworkCore;

namespace Finanzauto.Plaza.Application.Contracts.Persistence
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<TEntity> Repository<TEntity>() where TEntity : BaseDomainModel;
        Task<int> Complete();
        DbSet<T> Set<T>() where T : BaseDomainModel;
    }
}
