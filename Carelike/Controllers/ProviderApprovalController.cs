using Carelike.Models.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace Carelike.Controllers
{
    public class ProviderApprovalController : SessionController
    {
        // GET: ProviderApproval
        //private readonly CareLikeDbEntities _db = DbContext.DbEntities();
        private readonly ImporterRepository repository = new ImporterRepository();
        private readonly UploadRepository _uploadRepo = new UploadRepository();
        public ActionResult Index()
        {
            ViewBag.FacilityTypeList = _uploadRepo.GetProfileDefinationList();
            return View();
        }

        public JsonResult fnPagination()
        {
            string searchpara = Request.Params["sSearch"];
            string sortablecol = Request.Params["iSortCol_0"];
            string sortorder = Request.Params["sSortDir_0"];
            string iDisplayStartstr = Request.Params["iDisplayStart"];
            int iDisplayStart = Convert.ToInt16(iDisplayStartstr);
            string iDisplayLengthstr = Request.Params["iDisplayLength"];
            int iDisplayLength = Convert.ToInt16(iDisplayLengthstr);
            var profileIds = Convert.ToString(Request.Params["profileDefinationId"]);
            int Ids = !string.IsNullOrEmpty(profileIds) ? Convert.ToInt32(profileIds) : 0;

            var profileStatus = Request.Params["profileStatus"];
            var fromDate = Request.Params["fromDate"];
            var toDate = Request.Params["toDate"];

            



            var model = repository.GetProviderProfileApprove(iDisplayStart, iDisplayLength, profileIds, searchpara, sortablecol, sortorder, profileStatus, fromDate, toDate);
            var _Data = model.Datas.ToList();
            var totalCount = model.TotalRecords;
            string[][] strarr = new string[_Data.Count()][];
            for (var i = 0; i < _Data.Count(); i++)
            {
                string[] subaray = new string[6];

                subaray[0] = $"<input type='checkbox' name='approvedflag' id='{_Data[i].Id}' >";
                subaray[1] = _Data[i].ProviderId;
                subaray[2] = _Data[i].DBAName;
                subaray[3] = _Data[i].ProfileDefinitionName;
                subaray[4] = _Data[i].IsApproved == true ? "Approved" : (_Data[i].IsApproved == false ? "Rejected" : "Pending");
                subaray[5] = _Data[i].IsApproved == false? $@"<button class='btn btn-success' type='button' onclick='saveApproveFlag([{_Data[i].Id}], true)'> Approve</button>"
                    : (_Data[i].IsApproved == true?$@"<button class='btn btn-danger' type='button' onclick='saveApproveFlag([{_Data[i].Id}], false)'> Reject</button>":
                    $@"<button class='btn btn-success' type='button' onclick='saveApproveFlag([{_Data[i].Id}], true)'> Approve</button>|
                        <button class='btn btn-danger' type='button' onclick='saveApproveFlag([{_Data[i].Id}], false)'> Reject</button>");

                strarr[i] = subaray;
            }

            var jsonResult = Json(new { sEcho = Request.Params["sEcho"], recordsTotal = totalCount.ToString(), recordsFiltered = totalCount.ToString(), iTotalRecords = totalCount.ToString(), iTotalDisplayRecords = totalCount.ToString(), aaData = strarr }, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        [HttpPost]
        public JsonResult saveApproval(List<int> Ids, bool isApproved)
        {
            var updatedRecords = repository.SaveApproval(Ids, isApproved);
            return Json(new { updatedRecords }, JsonRequestBehavior.AllowGet);
        }

    }
}