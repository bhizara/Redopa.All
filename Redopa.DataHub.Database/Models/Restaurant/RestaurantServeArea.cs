using System;
using System.Collections.Generic;
using System.Text;

namespace Redopa.DataHub.Database.Models
{
    public class RestaurantServeArea
    {
        public Guid Id { get; set; }
        public Guid RestaurantId { get; set; }
        public Guid AreaId { get; set; }
        public decimal DeliveryCharge { get; set; }
        public bool IsActive { get; set; }
        public DateTime AddedDateTime { get; set; }
        public bool IsDeleted { get; set; }
        public virtual Restaurant? Restaurant { get; set; }
        public virtual Area? Area { get; set; }
    }
}
