using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Carelike.Models.AdminModel
{
    public class RatingFileModel
    {
        public int FileId { get; set; }
        public string FileName { get; set; }
        public string Category { get; set; }
        public DateTime UploadDate { get; set; }
        public int TotalRecords { get; set; }
        public int UpdatedRecords { get; set; }
        public int RemainingRecords { get; set; }
        public bool InProcess { get; set; }
    }

    public class FileCount
    {
        public int UpdatedCount { get; set; }
        public int RemainingCount { get; set; }
    }

    public class RatingRecord
    {
        public string ProviderId { get; set; }
        public string ProviderName { get; set; }
        public string Category { get; set; }
        public string MembershipNumber { get; set; }
        public int EPMT { get; set; }
        public string Ratings { get; set; }
        public bool IsUpdated { get; set; }
        public int TotalRecords { get; set; }
    }

    public class RatingQuestionMappingModel
    {
        public int RatingQuestionMappingId { get; set; }
        public string RatingName { get; set; }
        public int? QuestionId { get; set; }
        public int? CategoryId { get; set; }
        public string QuestionText { get; set; }
        public string CategoryName { get; set; }
    }
}