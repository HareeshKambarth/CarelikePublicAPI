using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Carelike.Models.AdminModel
{
    public class EmailTemplateModel
    {
        public int TemplateId { get; set; }
        public string EmailName { get; set; }
        public string Subject { get; set; }
        public int EmailType { get; set; }
        public string TemplateDescription { get; set; }
        public DateTime? CreatedDate { get; set; }
        public bool? IsDeleted { get; set; }
    }
}