using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class BaseEntity<TKey>  // any model must inherit from this class
    {
        public TKey Id { get; set; }  // "TKey" cause "Id" may be "int" or "string"
    }
}
