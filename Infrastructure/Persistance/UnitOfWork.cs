using Domain.Contracts;
using Domain.Models;
using Persistance.Data;
using Persistance.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistance
{
    // used in "Core/Services/ProductService.cs"
    public class UnitOfWork : IUnitOfWork
    {
        private StoreDbContext context;
        private Dictionary<string, object> repositories;
        public UnitOfWork(StoreDbContext _context)
        {
            context = _context;
            repositories = new Dictionary<string, object>();
        }

        public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        {
            var type = typeof(TEntity).Name;
            if (!repositories.ContainsKey(type))
            {
                var repository = new GenericRepository<TEntity, TKey>(context);
                repositories.Add(type, repository);
            }
            return (IGenericRepository<TEntity, TKey>) repositories[type];
        }

        public async Task<int> SaveChangesAsync()
        {
            return await context.SaveChangesAsync();
        }
    }
}
