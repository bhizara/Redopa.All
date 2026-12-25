using System;
using System.Collections.Generic;
using System.Text;

namespace Redopa.DataHub.Database.Models
{
    public class City
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public Guid StateId { get; set; }
        public bool IsActive { get; set; }
        public DateTime AddedDateTime { get; set; }
        public bool IsDeleted { get; set; }

        public virtual State? State { get; set; }
        public virtual ICollection<Area>? Areas { get; set; }
    }
}
