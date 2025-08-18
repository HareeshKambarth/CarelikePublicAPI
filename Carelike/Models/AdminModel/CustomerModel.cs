using System;
using System.Collections.Generic;
namespace Carelike.Models.AdminModel
{
    public class CustomerModel
    {
        public int CustomerId { get; set; }
        public string CompanyName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public bool Active { get; set; }
        public string Email { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime RegistrationDate { get; set; }
        public DateTime LastLoginDate { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime ModifiedDate { get; set; }

        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public bool ShowEAFNumber { get; set; }
        public List<int> RegionDefinitionId { get; set; }
        public List<int> ProfileDefinitionId { get; set; }
        public List<int> AddressTypeId { get; set; }
        public List<int> MembershipTypeId { get; set; }
        public List<int> PhoneTypeId { get; set; }

        public List<int> RegionList { get; set; }
        public List<int> ProfileList { get; set; }
    }
}