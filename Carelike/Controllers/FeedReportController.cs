using System;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;
using Carelike.Enum;
using Carelike.Models;
using Carelike.Models.Repository;

namespace Carelike.Controllers
{
    public class FeedReportController : SessionController
    {
        readonly CareLikeDbEntities _db = new CareLikeDbEntities();
        readonly FeedReportRepository _repo = new FeedReportRepository();

        public ActionResult FeedReport()
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                return View();
            }
            return RedirectToAction("Login", "Login");
        }

        public JsonResult FnPaging()
        {
            var searchpara = Request.Params["sSearch"];
            var sortablecol = Request.Params["iSortCol_0"];
            var sortorder = Request.Params["sSortDir_0"];
            var iDisplayStartstr = Request.Params["iDisplayStart"];
            int iDisplayStart = Convert.ToInt16(iDisplayStartstr);
            var iDisplayLengthstr = Request.Params["iDisplayLength"];
            int iDisplayLength = Convert.ToInt16(iDisplayLengthstr);
            var date = Request.Params["Date"];
            var feedDate = DateTime.Now;
            if (!string.IsNullOrEmpty(date))
            {
                feedDate = Convert.ToDateTime(date);
            }
            var model = _repo.GetFileFeedsList(searchpara, sortablecol, sortorder, feedDate).ToList();
            var count = model.Count.ToString(CultureInfo.InvariantCulture);
            if (iDisplayLength == -1)
            {
                iDisplayLength = model.Count;
            }
            var data = model.Skip(iDisplayStart).Take(iDisplayLength).ToList();

            var strarr = new string[data.Count][];
            for (var i = 0; i < data.Count; i++)
            {
                var fileId = Convert.ToInt32(data[i].FileId);

                var subaray = new string[23];
                subaray[0] = (i + 1).ToString(CultureInfo.InvariantCulture);
                subaray[1] = data[i].State;
                subaray[2] = data[i].FileName;
                subaray[3] = data[i].FileType;
                subaray[4] = !string.IsNullOrEmpty(data[i].DateProcessed.ToString()) ? Convert.ToDateTime(data[i].DateProcessed).ToString("yyyy-MM-dd") : "";
                subaray[5] = !string.IsNullOrEmpty(data[i].CreatedDate.ToString()) ? Convert.ToDateTime(data[i].CreatedDate).ToString("yyyy-MM-dd") : "";
                subaray[6] = "<a href='javascript:void(0);' style='display: block;' onclick=ViewFileData(" + data[i].FileId + "," + (int)FeedRecords.TotalRecords + ");>" + data[i].TotalRecords + "</a>";
                subaray[7] = "<a href='javascript:void(0);' style='display: block;' onclick=ViewFileData(" + data[i].FileId + "," + (int)FeedRecords.TotalSuccess + ");>" + data[i].TotalSuccess + "</a>";
                subaray[8] = "<a href='javascript:void(0);' style='display: block; color: #DA5065;' onclick=ViewFileData(" + data[i].FileId + "," + (int)FeedRecords.TotalFailures + ");>" + data[i].TotalFailures + "</a>";

                const int exceptionTypeId = (int)ExceptionTypeEnum.DuplicateFile;
                var isDuplicateFile = _db.ImportFileExceptions.Count(m => m.FileId == fileId && m.ExceptionTypeId == exceptionTypeId && m.IsResolved != true);
                var manualAdded = _db.ImporterProviders.Count(m => m.FileId == fileId && m.IsManualFeed);
                subaray[9] = isDuplicateFile > 0 ? "<span style='color: #DA5065;'>100% repeat from previous load</span>" : manualAdded.ToString(CultureInfo.InvariantCulture);
                subaray[10] = data[i].ProcessManual.ToString();
                subaray[11] = data[i].ProcessAuto.ToString();
                if (data[i].WorkFlowLink == "100% Done")
                {
                    subaray[12] = "<a href='javascript:void(0);' style='display: block;' onclick=ViewWorkFlow(" + data[i].FileId + ");>" + data[i].WorkFlowLink + "</a>";
                }
                else
                {
                    subaray[12] = data[i].WorkFlowLink;
                }

                var serviceData = "";
                var serviceNames = "";
                var serviceIds = "";
                var serviceCount = 0;
                if (!string.IsNullOrEmpty(data[i].ServiceNameAndId))
                {
                    var providers = data[i].ServiceNameAndId.Split(',');
                    foreach (var item in providers)
                    {
                        var pName = item;
                        var pData = (from pd in _db.ProfileDefinitions
                                     join ip in _db.ImporterProviders on pd.ProfileDefinitionName equals ip.ProfileDefinition
                                     where ip.FileId == fileId && pd.ProfileDefinitionName == pName
                                     select new { pd.ProfileDefinitionId, pd.ProfileDefinitionName, ip.ImporterProviderId }).ToList();
                        if (pData.Any())
                        {
                            var firstData = pData.FirstOrDefault();
                            if (firstData != null)
                            {
                                var link = "<a href='javascript:void(0);' style='display: block;' onclick=ViewProviderData(" + data[i].FileId + ",\"" + firstData.ProfileDefinitionName + "\");>" + pData.Count + "</a>";
                                serviceData += firstData.ProfileDefinitionName + "(" + firstData.ProfileDefinitionId + "):" + link + ",<br />";
                                serviceNames += firstData.ProfileDefinitionName + ",";
                                serviceIds += firstData.ProfileDefinitionId + ",";
                                serviceCount++;
                            }
                        }
                    }
                }

                subaray[13] = serviceData != "" ? serviceData.Substring(0, serviceData.Length - 7) : serviceData;
                subaray[14] = "<a href='javascript:void(0);' style='display: block;' onclick=ViewFileData(" + data[i].FileId + "," + (int)FeedRecords.TotalEscalated + ");>" + data[i].TotalEscalated + "</a>";

                var compareResults = "";
                var compareResultsList = _db.GetFeedReportCompareResults(fileId).ToList();
                if (compareResultsList.Any() || manualAdded > 0)
                {
                    compareResults += "<table class='attrTable'>";
                    if (manualAdded > 0)
                        compareResults += "<tr class='attrTr'><td class='attrName'>Manual Attribute Provider</td><td class='attrValue'>" + manualAdded + "</td></tr>";
                    foreach (var item in compareResultsList)
                    {
                        var attrName = "Manual Attribute " + item.UpdateMerCol.Replace("DBAName", "Provider Name").Replace("PhysicalAddress", "Physical Address").Replace("PhysicalCity", "Physical Address City").Replace("PhysicalState", "Physical Address State").Replace("PhysicalZip", "Physical Address Zip").Replace("Phone", "Contact Info").Replace("MailingAddress", "Mailing Address").Replace("MailingCity", "Mailing Address City").Replace("MailingState", "Mailing Address State").Replace("MailingZip", "Mailing Address Zip").Replace(" ", "&nbsp;");
                        compareResults += "<tr class='attrTr'><td class='attrName'>" + attrName + "</td><td class='attrValue'>" + item.UpdateCount + "</td></tr>";
                    }
                    compareResults += "</table>";
                }
               // subaray[15] = compareResults;
                subaray[15] = !string.IsNullOrEmpty(data[i].VerifiedDates) ? Convert.ToDateTime(data[i].VerifiedDates).ToString("yyyy-MM-dd") : "";
                subaray[16] = data[i].MasterMatch;
                subaray[17] = isDuplicateFile > 0 ? "100%" : "Recurred";
                subaray[18] = serviceCount.ToString(CultureInfo.InvariantCulture);
                subaray[19] = data[i].EnhancedProperty;
                subaray[20] = serviceNames != "" ? serviceNames.TrimEnd(',') : serviceNames;
                subaray[21] = serviceIds != "" ? serviceIds.TrimEnd(',') : serviceIds;
                strarr[i] = subaray;
            }
            return Json(new { sEcho = Request.Params["sEcho"], recordsTotal = count, recordsFiltered = count, iTotalRecords = count, iTotalDisplayRecords = count, aaData = strarr }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult FnFileDataPaging()
        {
            var searchpara = Request.Params["sSearch"];
            var sortablecol = Request.Params["iSortCol_0"];
            var sortorder = Request.Params["sSortDir_0"];
            var iDisplayStartstr = Request.Params["iDisplayStart"];
            int iDisplayStart = Convert.ToInt16(iDisplayStartstr);
            var iDisplayLengthstr = Request.Params["iDisplayLength"];
            int iDisplayLength = Convert.ToInt16(iDisplayLengthstr);
            var fileId = Request.Params["FileId"];
            var type = Convert.ToInt32(Request.Params["Type"]);

            var model = _repo.GetFileDataList(searchpara, sortablecol, sortorder, fileId, type).ToList();
            var data = model.Skip(iDisplayStart).Take(iDisplayLength).ToList();
            var count = model.Count.ToString(CultureInfo.InvariantCulture);
            var strarr = new string[data.Count][];
            for (var i = 0; i < data.Count; i++)
            {
                var subaray = new string[20];
                subaray[0] = data[i].FaciltyName;
                subaray[1] = data[i].FkaName;
                subaray[2] = data[i].LaName;
                subaray[3] = data[i].FacilityId;
                subaray[4] = data[i].County;
                subaray[5] = data[i].StateLicensedBeds;
                subaray[6] = data[i].ProfileDefinition;
                subaray[7] = data[i].MedicareLicensedBeds;
                subaray[8] = data[i].LicenseNumber;
                subaray[9] = data[i].PAddress;
                subaray[10] = data[i].PCity;
                subaray[11] = data[i].PState;
                subaray[12] = data[i].PZip;
                subaray[13] = data[i].MAddress;
                subaray[14] = data[i].MCity;
                subaray[15] = data[i].MState;
                subaray[16] = data[i].MZip;
                subaray[17] = data[i].Phone;
                subaray[18] = data[i].Fax;
                subaray[19] = data[i].Email;
                strarr[i] = subaray;
            }
            return Json(new
            {
                sEcho = Request.Params["sEcho"],
                recordsTotal = count,
                recordsFiltered = count,
                iTotalRecords = count,
                iTotalDisplayRecords = count,
                aaData = strarr
            }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult FnProviderDataPaging()
        {
            var searchpara = Request.Params["sSearch"];
            var sortablecol = Request.Params["iSortCol_0"];
            var sortorder = Request.Params["sSortDir_0"];
            var iDisplayStartstr = Request.Params["iDisplayStart"];
            int iDisplayStart = Convert.ToInt16(iDisplayStartstr);
            var iDisplayLengthstr = Request.Params["iDisplayLength"];
            int iDisplayLength = Convert.ToInt16(iDisplayLengthstr);
            var fileId = Request.Params["FileId"];
            var providerName = Request.Params["ProviderName"];

            var model = _repo.GetProviderDataList(searchpara, sortablecol, sortorder, fileId, providerName).ToList();
            var data = model.Skip(iDisplayStart).Take(iDisplayLength).ToList();
            var count = model.Count.ToString(CultureInfo.InvariantCulture);
            var strarr = new string[data.Count][];
            for (var i = 0; i < data.Count; i++)
            {
                var subaray = new string[20];
                subaray[0] = data[i].FaciltyName;
                subaray[1] = data[i].FkaName;
                subaray[2] = data[i].LaName;
                subaray[3] = data[i].FacilityId;
                subaray[4] = data[i].County;
                subaray[5] = data[i].StateLicensedBeds;
                subaray[6] = data[i].ProfileDefinition;
                subaray[7] = data[i].MedicareLicensedBeds;
                subaray[8] = data[i].LicenseNumber;
                subaray[9] = data[i].PAddress;
                subaray[10] = data[i].PCity;
                subaray[11] = data[i].PState;
                subaray[12] = data[i].PZip;
                subaray[13] = data[i].MAddress;
                subaray[14] = data[i].MCity;
                subaray[15] = data[i].MState;
                subaray[16] = data[i].MZip;
                subaray[17] = data[i].Phone;
                subaray[18] = data[i].Fax;
                subaray[19] = data[i].Email;
                strarr[i] = subaray;
            }
            return Json(new
            {
                sEcho = Request.Params["sEcho"],
                recordsTotal = count,
                recordsFiltered = count,
                iTotalRecords = count,
                iTotalDisplayRecords = count,
                aaData = strarr
            }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult WorkFlowSummary(int fileId)
        {
            var added = 0;
            var edited = 0;
            var noChange = 0;
            var rejected = 0;
            var workFlowSummaryData = _db.GetFileWorkFlowSummary(fileId).FirstOrDefault();
            if (workFlowSummaryData != null)
            {
                added = Convert.ToInt32(workFlowSummaryData.Added);
                edited = Convert.ToInt32(workFlowSummaryData.Edited);
                noChange = Convert.ToInt32(workFlowSummaryData.NoChange);
                rejected = Convert.ToInt32(workFlowSummaryData.Rejected);
            }
            return Json(new { added, edited, noChange, rejected }, JsonRequestBehavior.AllowGet);
        }
    }
}