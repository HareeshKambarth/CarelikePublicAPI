using System;

namespace Carelike.Models.AdminModel
{
    public class RightsMasterModel
    {
        public int? RoleId { get; set; }
        public int? MenuId { get; set; }
        public string MenuName { get; set; }
        public string MenuType { get; set; }

        public bool? Add { get; set; }
        public bool? Edit { get; set; }
        public bool? Delete { get; set; }
        public bool? Display { get; set; }

        public string UserId { get; set; }
        public string ClientId { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}