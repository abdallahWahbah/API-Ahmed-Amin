using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Contracts
{
    // Implemented in "Core/Services/Specifications/BaseSpecifications.cs",
    //                "Core/Domain/Contracts/IGenericRepository.cs",
    //                "Infrastructure/Persistance/Repositories/GenericRepository.cs"
    public interface ISpecifications<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        Expression<Func<TEntity, bool>>? Criteria { get; set; } // instead of LINQ conditions (Where, OrderBy...)
        List<Expression<Func<TEntity, object>>> IncludeExpressions { get; set; }
        Expression<Func<TEntity, object>>? OrderBy { get; set; }
        Expression<Func<TEntity, object>>? OrderByDescending { get; set; }
        int Skip { get; set; }
        int Take { get; set; }
        bool IsPagination { get; set; }
    }
}
