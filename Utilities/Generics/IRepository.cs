using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Utilities.Generics
{
    public interface IRepository<TEntity> where TEntity : class
    {
        Task CreateAsync(TEntity entity);
        Task CreatManyAsync(IEnumerable<TEntity> entities);
        Task<TEntity?> FindByIdAsync(Object entityKey);
        Task<TEntity?> FindFirstAsync(Expression<Func<TEntity, bool>>? expression = null);
        Task<IQueryable<TEntity?>> FindManyAsync(Expression<Func<TEntity, bool>>? expression = null, params string[] includes);

        Task UpdateAsync(TEntity entity);
        Task UpdateManyAsync(IEnumerable<TEntity> entities);

        Task DeleteAsync(TEntity entity);
        Task DeleteManyAsync(IEnumerable<TEntity> entities);

        Task<bool> AnyAsync(Expression<Func<TEntity, bool>>? expression = null);
        Task<int> CountAsync(Expression<Func<TEntity, bool>>? expression = null);
    }
}
