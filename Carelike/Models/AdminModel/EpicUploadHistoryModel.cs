using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Carelike.Models.AdminModel
{
    public class EpicUploadHistoryModel
    {
        public int HistoryId { get; set; }
        public string ApiKey { get; set; }
        public string EpicId { get; set; }
        public string EpicFormats { get; set; }
        public string AlphabetFilters { get; set; }
        public string Categories { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string Without5005 { get; set; }
        public string CreatedDate { get; set; }
        public int RecordsTransfer { get; set; }
    }
}