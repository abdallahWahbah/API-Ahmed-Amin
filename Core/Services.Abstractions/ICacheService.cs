using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Abstractions
{
    public interface ICacheService
    {
        Task SetCacheAsync(string key, object value, TimeSpan duration);
        Task<string?> GetCacheValueAsync(string key);
    }
}
