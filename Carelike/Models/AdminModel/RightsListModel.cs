namespace Carelike.Models.AdminModel
{
    public class RightsListModel
    {
        public int? ParentId { get; set; }
        public string ControllerName { get; set; }
        public int? MenuId { get; set; }
        public string MenuIcon { get; set; }
        public string MenuName { get; set; }
        public string ActionName { get; set; }
        public int DisplayOrder { get; set; }
    }
}