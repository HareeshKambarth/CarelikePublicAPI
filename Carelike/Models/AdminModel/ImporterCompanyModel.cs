using System;
using System.Collections.Generic;
using Spire.Pdf.Exporting.XPS.Schema;

namespace Carelike.Models.AdminModel
{
    public class ImporterCompanyModel
    {
        public int CompanyId { get; set; }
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
        public int? CreatedBy { get; set; }
        public int? ModifiedBy { get; set; }
        public int? RoleId { get; set; }
        public List<RoleModel> RoleList { get; set; }
        public string MenuIds { get; set; }
    }
}