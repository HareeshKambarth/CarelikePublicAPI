using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Carelike.Models.AdminModel
{
    public class DashboardWidgetModel
    {
        public List<DashboardCountModel> TotalRecord { get; set; }
        public List<DashboardCountModel> DateRangRecord { get; set; }
    }

    public class DashboardCountModel
    {
        public int Id { get; set; }
        public int RecordCount { get; set; }
        public string Title { get; set; }
    }

    public class DashboardWidgetChartModel
    {
        public DateTime Title { get; set; }
        public int FileImportCount { get; set; }
        public int CompletedFileCOunt { get; set; }
    }
}