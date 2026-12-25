using System;
using System.Collections.Generic;
using System.Text;

namespace Redopa.DataHub.Database.Models
{
    public class State
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime AddedDateTime { get; set; }
        public bool IsDeleted { get; set; }

        public virtual ICollection<City>? Cities { get; set; }
    }
}
