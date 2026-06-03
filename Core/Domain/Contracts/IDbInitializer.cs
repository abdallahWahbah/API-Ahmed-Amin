using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Contracts
{
    public interface IDbInitializer // implemented in "Infrastructure/Persistance/DbInitializer" for seeding data
    {
        Task InitializeAsync();
    }
}
