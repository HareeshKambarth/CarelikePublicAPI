using System;
using System.ComponentModel.DataAnnotations;

namespace Carelike.Models.AdminModel
{
    public class SearchModel
    {
        [Key]
        public long SearchId { get; set; }

        public string PortalURL { get; set; }

        public string IPAddress { get; set; }

        public DateTime CreatedDate { get; set; }

        public int ProfileDefinitionId { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string Zip { get; set; }

        public int Radius { get; set; }

        public string NameFilter { get; set; }

        public string SortOrder { get; set; }
    }

    public class SearchModelLog
    {
        public string CreatedDate { get; set; }
        public int LogCount { get; set; }
    }
}
