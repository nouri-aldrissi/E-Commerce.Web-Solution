using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Persistence
{
    public static class specificationsEvaluater
    {
        // 
        public static IQueryable<TEntity> CreateQuery<TEntity, TKey>(IQueryable<TEntity> EntryPoint,
            ISpecifications<TEntity, TKey> specifications) where TEntity : BaseEntity<TKey>
        {
            // _dbContext.Set<TEntity>();
            var Query = EntryPoint;
            // _dbContext.Set<TEntity>().Include()
            // _dbContext.Set<TEntity>().Include().

            if (specifications is not null )
            {
                if (specifications.Criteria is not null)
                {
                    Query = Query.Where(specifications.Criteria);
                }

                if (specifications.IncludeExpressions is not null && specifications.IncludeExpressions.Any())
                {
                    Query = specifications.IncludeExpressions
                    .Aggregate(Query, 
                    (currentQuery, includeExpression) => currentQuery.Include(includeExpression));
                }
                if( specifications.OrderBy is not null)
                {
                    Query = Query.OrderBy(specifications.OrderBy);
                }
                if (specifications.OrderByDescending is not null)
                {
                    Query = Query.OrderByDescending(specifications.OrderByDescending);
                }

                if(specifications.IsPaginated)
                {
                    if(specifications.Skip.HasValue)
                    {
                        Query = Query.Skip(specifications.Skip.Value);
                    }
                    if(specifications.Take.HasValue)
                    {
                        Query = Query.Take(specifications.Take.Value);
                    }
                }
            }

            // Ahmed , Omar , Ali ,Emad
            // Ahmed Omar
            // Ahmed Omar Ali Emad

            return Query;

        }
       
    }
}
