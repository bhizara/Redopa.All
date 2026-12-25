using System;
using System.Collections.Generic;
using System.Text;

namespace Redopa.DataHub.Database.Models
{
    public class Address
    {
        public Guid Id { get; set; }
        public Guid? RestaurantId { get; set; }
        public Guid? UserId { get; set; }
        public Guid AreaId { get; set; }

        public string AddressLine1 { get; set; } = string.Empty;
        public string AddressLine2 { get; set; } = string.Empty;
        public string AddressLine3 { get; set; } = string.Empty;
        public string Landmark { get; set; } = string.Empty;
        public string Pincode { get; set; } = string.Empty;
        public bool IsPrimary { get; set; }
        
        public DateTime AddedDateTime { get; set; }
        public bool IsDeleted { get; set; }

        public Restaurant? Restaurant { get; set; }
        public User? User { get; set; }
        public virtual Area? Area { get; set; }
        
    }
}
