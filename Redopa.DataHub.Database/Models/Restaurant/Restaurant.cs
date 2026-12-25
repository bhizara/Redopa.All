using System;
using System.Collections.Generic;
using System.Text;

namespace Redopa.DataHub.Database.Models
{
    public class Restaurant
    {
        public Guid Id { get; set; }
        public Guid? LinkedRestaurantId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Alias { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Guid RestaurantType { get; set; }    //Veg, Non-Veg, Both


        public bool IsActive { get; set; }
        public DateTime AddedDateTime { get; set; }
        public bool IsDeleted { get; set; }
    }
}
