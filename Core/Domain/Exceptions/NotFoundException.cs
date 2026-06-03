using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptions
{
    // used in "Store.Api/Middlewares/GlobalErrorHandlingMiddleware.cs"
    public class NotFoundException(string message) : Exception(message)
    {
    }
}
