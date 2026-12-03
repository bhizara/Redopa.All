using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Redopa.DataHub.Database.Models
{
    public class User
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string UserCode { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Mobile { get; set; } = string.Empty;
        public string AlternateMobile { get; set; } = string.Empty;
        public Guid StatusId { get; set; }
        public DateTime AddedDateTime { get; set; }
        public bool IsDeleted { get; set; }
        
        public bool IsGlobalAdmin { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsRestaurantAdmin { get; set; }
        public bool IsDelivery { get; set; }



        
    }
}
