using System;
using System.Collections.Generic;
using System.Text;

namespace Redopa.DataHub.Database.Models
{
    public class Image
    {
        public Guid Id { get; set; }
        public Guid EntityId { get; set; }
        public Guid ImageType { get; set; } //Restaurant, User, FoodItem, Complain etc
        public Guid UploadedByUserId { get; set;}
        public string ImageUrl { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Size { get; set; }
        public DateTime AddedDateTime { get; set; }
        public bool IsDeleted { get; set; }
    }
}
