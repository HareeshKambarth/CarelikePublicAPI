using System;
using System.Collections.Generic;

namespace Carelike.Models.AdminModel
{
    public class LoadTrackerReportData
    {
        public string State { get; set; }
        public string Category { get; set; }
        public DateTime UploadDate { get; set; }
        public int TotalRecord { get; set; }
        public string FileName { get; set; }
    }

    public class LoadTrackerPaginated
    {
        public int TotalRecords { get; set; }
        public List<LoadTrackerReportData> Datas { get; set; }
    }

    public class ProviderDefinationList
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Priority { get; set; }
    }


    public class LoadTrackerListData
    {
        public int Id { get; set; }
        public string State { get; set; }
        public string Category { get; set; }
        public int MinRecords { get; set; }
        public int Frequency { get; set; }

    }

    public class LoadTrackerPaginatedList
    {
        public int TotalRecords { get; set; }
        public List<LoadTrackerListData> Datas { get; set; }
    }

    public class ProviderDefinationPaginatedList
    {
        public int TotalRecords { get; set; }
        public List<ProviderDefinationList> Datas { get; set; }
    }
}