using Carelike.Models;
using Carelike.Models.AdminModel;
using Carelike.Models.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace Carelike.Controllers
{
    public class ProfileDefinationController : SessionController
    {
        private readonly CareLikeDbEntities _db = new CareLikeDbEntities();
        private readonly ProfileDefinationRepository _repo = new ProfileDefinationRepository();
        // GET: ProfileDefination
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


            var model = _repo.GetParofileDefinationListData(iDisplayStart, iDisplayLength, searchpara, sortablecol, sortorder);
            var _Data = model.Datas.ToList();
            var totalCount = model.TotalRecords;
            string[][] strarr = new string[_Data.Count()][];
            for (var i = 0; i < _Data.Count(); i++)
            {
                string[] subaray = new string[2];

                subaray[0] = _Data[i].Name;
                subaray[1] = $"<input id='{_Data[i].Id}' name='MinRecords' class='form-control' value='{_Data[i].Priority}'  />";

                strarr[i] = subaray;
            }

            var jsonResult = Json(new { sEcho = Request.Params["sEcho"], recordsTotal = totalCount.ToString(), recordsFiltered = totalCount.ToString(), iTotalRecords = totalCount.ToString(), iTotalDisplayRecords = totalCount.ToString(), aaData = strarr }, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        [HttpPost]
        public JsonResult SaveProfileDefination(List<ProviderDefinationList> definationLists)
        {
            var data = _repo.SaveProfileDefination(definationLists);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

    }
}