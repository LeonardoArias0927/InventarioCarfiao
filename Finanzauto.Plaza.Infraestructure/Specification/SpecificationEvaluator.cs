using Finanzauto.Plaza.Application.Specifications;
using Finanzauto.Plaza.Domain.Common;

namespace Finanzauto.Plaza.Infrastructure.Specification
{
    public class SpecificationEvaluator<T> where T : BaseDomainModel
    {
        public static IQueryable<T> GetQuery(IQueryable<T> inputQuery, ISpecification<T> spec)
        {
            //condicion
            if (spec.Criteria != null)
                inputQuery = inputQuery.Where(spec.Criteria);

            if (spec.OrderBy != null)
                inputQuery = inputQuery.OrderByDescending(spec.OrderByDescending);

            if (spec.OrderByDescending != null)
                inputQuery = inputQuery.OrderByDescending(spec.OrderByDescending);

            if (spec.IsPagingEnabled)
                inputQuery = inputQuery.Skip(spec.Skip).Take(spec.Take);   
            
            return inputQuery;
        }
    }
}
