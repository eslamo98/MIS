using System;
using System.Collections.Generic;
using System.Text;

namespace MIS.Domain.Common
{
    public class BaseEntity
    {
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class BaseEntity<TId> : BaseEntity
    {
        public TId Id { get; set; }
    }
}
