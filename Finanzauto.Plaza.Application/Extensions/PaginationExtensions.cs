using Finanzauto.Plaza.Application.Features.Shared.Queries;

using Microsoft.EntityFrameworkCore;

namespace Finanzauto.Plaza.Application.Extensions
{
    public static class PaginationExtensions
    {
        public static async Task<PaginationVM<T>> ToPaginatedCollection<T>(this IQueryable<T> query, int pageIndex, int pageSize, CancellationToken cancellationToken) where T : class
        {
            var data = await query.Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var count = await query.CountAsync(cancellationToken);

            var pageCount = (decimal)count / (decimal)pageSize;

            return new PaginationVM<T>()
            {
                Count = count,
                PageSize = pageSize,
                PageIndex = pageIndex,
                PageCount = (int)Math.Ceiling(pageCount),
                Data = data
            };
        }
    }
}
