using System;

namespace Carelike.Models.AdminModel
{
    public class FeedReportModel
    {
        public int FileId { get; set; }
        public string State { get; set; }
        public string FileName { get; set; }
        public string FileType { get; set; }
        public DateTime? DateProcessed { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? TotalRecords { get; set; }
        public int? TotalSuccess { get; set; }
        public int? TotalFailures { get; set; }
        public string ProcessNew { get; set; }
        public int? ProcessManual { get; set; }
        public int? ProcessAuto { get; set; }
        public string WorkFlowLink { get; set; }
        public string ServiceNameAndId { get; set; }
        public int? TotalEscalated { get; set; }
        public string CompareResults { get; set; }
        public string VerifiedDates { get; set; }
        public string MasterMatch { get; set; }
        public string Reccurence { get; set; }
        public int? ServiceCount { get; set; }
        public string EnhancedProperty { get; set; }
        public string SvTypes { get; set; }
    }

    public class FileDataModel
    {
        public string FaciltyName { get; set; }
        public string FkaName { get; set; }
        public string LaName { get; set; }
        public string FacilityId { get; set; }
        public string County { get; set; }
        public string StateLicensedBeds { get; set; }
        public string ProfileDefinition { get; set; }
        public string MedicareLicensedBeds { get; set; }
        public string LicenseNumber { get; set; }
        public string PAddress { get; set; }
        public string PCity { get; set; }
        public string PState { get; set; }
        public string PZip { get; set; }
        public string MAddress { get; set; }
        public string MCity { get; set; }
        public string MState { get; set; }
        public string MZip { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
        public string Email { get; set; }
    }
}