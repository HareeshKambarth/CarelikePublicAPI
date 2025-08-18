namespace Carelike.Models.AdminModel
{
    public class AdminPanelUserModel
    {
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }
        public string RoleName { get; set; }
        public int? RoleId { get; set; }
        public string Image { get; set; }
        public int? TotalRows { get; set; }
        public int? CustomerId { get; set; }
        public string ResetId { get; set; }
        public int? ImporterCompanyId { get; set; }
        public int? ImporterUserId { get; set; }
    }
}