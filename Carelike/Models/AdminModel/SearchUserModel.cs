using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Carelike.Models.AdminModel
{
    public class SearchUserModel
    {
        public int Id { get; set; }
        public string Domain { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }
        public string ResetId { get; set; }
        public int RoleId { get; set; }
    }
}