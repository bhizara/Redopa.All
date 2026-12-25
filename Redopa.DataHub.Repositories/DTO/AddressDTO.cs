using System;
using System.Collections.Generic;
using System.Text;

namespace Redopa.DataHub.Repositories.DTO
{
    public class StateDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public bool IsActive { get; set; }

    }

    public class CityDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public Guid StateId { get; set; }
        public string StateName { get; set; } = string.Empty;
        public bool IsActive { get; set; }

    }

    public class AreaDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public Guid StateId { get; set; }
        public string StateName { get; set; } = string.Empty;
        public Guid CityId { get; set; }
        public string CityName { get; set; } = string.Empty;
        public bool IsActive { get; set; }

    }

    public class AddressDTO
    {
        public Guid Id { get; set; }
        public Guid? RestaurantId { get; set; }
        public string RestaurantName { get; set; } = string.Empty;
        public Guid? UserId { get; set; }
        public Guid AreaId { get; set; }
        public string StateName { get; set; } = string.Empty;
        public string CityName { get; set; } = string.Empty;
        public string AreaName { get; set; } = string.Empty;

        public string AddressLine1 { get; set; } = string.Empty;
        public string AddressLine2 { get; set; } = string.Empty;
        public string AddressLine3 { get; set; } = string.Empty;
        public string Landmark { get; set; } = string.Empty;
        public string Pincode { get; set; } = string.Empty;
        public bool IsPrimary { get; set; }
    }
}
