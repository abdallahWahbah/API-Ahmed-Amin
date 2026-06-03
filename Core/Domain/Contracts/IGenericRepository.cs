using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Contracts
{
    // implemented in "Infrastructure/Persistance/Repository/GenericInterface.cs"
    public interface IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey> // "TEntity" must be a class implementing "BaseEntity"
    {
        Task<int> CountAsync(ISpecifications<TEntity, TKey> spec);
        Task<IEnumerable<TEntity>> GetAllAsync(bool trackChanges = false);
        Task<IEnumerable<TEntity>> GetAllAsync(ISpecifications<TEntity, TKey> spec, bool trackChanges = false);
        Task<TEntity?> GetAsync(TKey id);
        Task<TEntity?> GetAsync(ISpecifications<TEntity, TKey> spec);
        Task AddAsync(TEntity entity); // return void but in async/await
        void Update(TEntity entity);
        // return void in "Update" & "Delete" and "not" in async/await
        // >>> cause they don't affect DB instantly, they changes Entity State in Change Tracker only
        void Delete(TEntity entity);
    }
}
