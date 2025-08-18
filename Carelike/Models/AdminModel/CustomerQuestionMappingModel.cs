using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Carelike.Models.AdminModel
{
    public class CustomerQuestionMappingModel
    {
        public int CustomerQuestionMapId { get; set; }
        public int CustomerStateMapId { get; set; }
        public int QuestionId { get; set; }
        public System.DateTime CreatedDate { get; set; }
    }
}