using Carelike.Models;
using Carelike.Models.Repository;
using System;
using System.Linq;
using System.Web.Mvc;

namespace Carelike.Controllers
{
    public class LoadTrackerReportController : SessionController
    {
        private readonly CareLikeDbEntities _db = new CareLikeDbEntities();
        private readonly LoadTrackerRepository _repo = new LoadTrackerRepository();
        private readonly UploadRepository _uploadRepo = new UploadRepository();
        // GET: LoadTrackerReport
        public ActionResult Index()
        {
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
            //var fileId = Convert.ToInt32(Request.Params["FileId"]);
            //int ruleFilteredId = Convert.ToInt32(Request.Params["RuleFilteredId"]);
            //int licenseFilterId = Convert.ToInt32(Request.Params["LicenseFilterId"]);

            //var uId = Convert.ToInt32(Convert.ToString(Session["UserId"]));


            var model = _repo.GetLoadTrackerList(iDisplayStart, iDisplayLength, searchpara, sortablecol, sortorder);
            var _Data = model.Datas.ToList();
            var totalCount = model.TotalRecords;
            string[][] strarr = new string[_Data.Count()][];
            for (var i = 0; i < _Data.Count(); i++)
            {
                string[] subaray = new string[5];

                subaray[0] = _Data[i].State;
                subaray[1] = _Data[i].Category;
                subaray[2] = _Data[i].UploadDate.ToString("MM/dd/yyyy hh:mm tt");
                subaray[3] = _Data[i].TotalRecord.ToString();
                subaray[4] = _Data[i].FileName;
                strarr[i] = subaray;
            }

            var jsonResult = Json(new { sEcho = Request.Params["sEcho"], recordsTotal = totalCount.ToString(), recordsFiltered = totalCount.ToString(), iTotalRecords = totalCount.ToString(), iTotalDisplayRecords = totalCount.ToString(), aaData = strarr }, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }


        public ActionResult Tracker()
        {
            return View();
        }
        public JsonResult fnTrackerPagination()
        {
            string searchpara = Request.Params["sSearch"];
            string sortablecol = Request.Params["iSortCol_0"];
            string sortorder = Request.Params["sSortDir_0"];
            string iDisplayStartstr = Request.Params["iDisplayStart"];
            int iDisplayStart = Convert.ToInt16(iDisplayStartstr);
            string iDisplayLengthstr = Request.Params["iDisplayLength"];
            int iDisplayLength = Convert.ToInt16(iDisplayLengthstr);
            //var fileId = Convert.ToInt32(Request.Params["FileId"]);
            //int ruleFilteredId = Convert.ToInt32(Request.Params["RuleFilteredId"]);
            //int licenseFilterId = Convert.ToInt32(Request.Params["LicenseFilterId"]);

            //var uId = Convert.ToInt32(Convert.ToString(Session["UserId"]));


            var model = _repo.GetLoadTrackerListData(iDisplayStart, iDisplayLength, searchpara, sortablecol, sortorder);
            var _Data = model.Datas.ToList();
            var totalCount = model.TotalRecords;
            string[][] strarr = new string[_Data.Count()][];
            for (var i = 0; i < _Data.Count(); i++)
            {
                string[] subaray = new string[5];

                subaray[0] = _Data[i].State;
                subaray[1] = _Data[i].Category;
                subaray[2] = _Data[i].Frequency.ToString();
                subaray[3] = _Data[i].MinRecords.ToString();
                subaray[4] = $"<a href='javascript: void(0);'  onclick='EditTacker({_Data[i].Id})'><i class='fa fa-pencil greed' aria-hidden='true' title='Edit'></i></a>&nbsp;|&nbsp;<a href='javascript: void(0);'  onclick='DeleteTacker({_Data[i].Id})'><i class='fa fa-trash-o red' aria-hidden='true' title='Delete'></i></a>";
                strarr[i] = subaray;
            }

            var jsonResult = Json(new { sEcho = Request.Params["sEcho"], recordsTotal = totalCount.ToString(), recordsFiltered = totalCount.ToString(), iTotalRecords = totalCount.ToString(), iTotalDisplayRecords = totalCount.ToString(), aaData = strarr }, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        [HttpPost]
        public JsonResult SaveTracker(LoadTracker tracker)
        {
            var data = _repo.SaveLoadTracker(tracker);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetById(int Id)
        {
            return Json(_repo.GetLoadTrackerById(Id), JsonRequestBehavior.AllowGet);
        }

        public JsonResult DeleteTracker(int Id)
        {
            return Json(_repo.DeleteLoadTracker(Id), JsonRequestBehavior.AllowGet);
        }

        public JsonResult FillDll()
        {
            return Json(new { StateList = _uploadRepo.GetRegionDefinition(), CategoryList = _uploadRepo.GetProfileDefinationList() }, JsonRequestBehavior.AllowGet);
        }
    }
}