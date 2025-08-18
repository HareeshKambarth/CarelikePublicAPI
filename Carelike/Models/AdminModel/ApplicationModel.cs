using System;

namespace Carelike.Models.AdminModel
{
    public class ApplicationModel
    {
        public int AppId { get; set; }
        public string AppName { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public string Url { get; set; }
        public string DirectLoginUrl { get; set; }
        public string Logo { get; set; }

    }
}