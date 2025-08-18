using System;
using System.Linq;
using System.Web.Mvc;
using Carelike.Models;
using Carelike.Models.AdminModel;
using Carelike.Models.Repository;


namespace Carelike.Controllers
{
    public class ContentTagMasterController : SessionController
    {
        private readonly ContentTagRepository _repository = new ContentTagRepository();
        public ActionResult ContentTag(int? contentTagId)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                if (string.IsNullOrEmpty(contentTagId.ToString()))
                {
                    ViewBag.FormType = "";
                    //var modeldata = new ContentTagModel();
                    //modeldata.LstContentTagModels = _repository.GetContentTagList();
                    return View();
                }
                else
                {
                    ViewBag.FormType = "Edit";
                    var roleData = _repository.GetDataById(Convert.ToInt32(contentTagId));
                    return PartialView("P_Main", roleData);
                }
            }
            return RedirectToAction("Login", "Login");
        }

        #region Content Tag Post Data
        /// <summary>
        /// Content Tag Post Data
        /// </summary>
        /// <param name="modelObj"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult ContentTag(ContentTagModel modelObj)
        {
            var modeldata = new ContentTagModel();
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var flag = _repository.AddEditContentTag(modelObj);
                if (flag == false)
                    ViewBag.ErrorMessage = "Please try again :(";
                else
                    ViewBag.SuccessMessage = "Record saved successfully. :)";
                ViewBag.FormType = "";
            }
            return PartialView("P_List");
        }
        #endregion

        #region Set Active Deactive Content Tag
        /// <summary>
        /// Set Active Deactive Content Tag
        /// </summary>
        /// <param name="contentTagId"></param>
        /// <returns></returns>
        public ActionResult SetActiveDeactive(int? contentTagId)
        {
            var modeldata = new ContentTagModel();
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                ViewBag.SuccessMessage = _repository.SetActiveDeactive(Convert.ToInt32(contentTagId));
                //modeldata.LstContentTagModels = _repository.GetContentTagList();
            }
            return PartialView("P_List");
        }
        #endregion

        #region Delete Content Tag
        /// <summary>
        ///  Delete Content Tag
        /// </summary>
        /// <param name="contentTagId"></param>
        /// <returns></returns>
        public ActionResult DeleteContentTag(int? contentTagId)
        {
            var modeldata = new ContentTagModel();
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {

                var flag = _repository.DeleteContentTag(Convert.ToInt32(contentTagId));
                if (flag == false)
                    ViewBag.ErrorMessage = "Please try again :(";
                else
                    ViewBag.SuccessMessage = "Record deleted successfully. :)";
                ViewBag.FormType = "";
                //modeldata.LstContentTagModels = _repository.GetContentTagList();
            }
            return PartialView("P_List");
        }

        #endregion

        #region Delete All
        public ActionResult DeleteAllContentTag(string contentTagId)
        {
            if (!string.IsNullOrEmpty(contentTagId))
            {
                var data = _repository.DeleteAllContentTag(contentTagId.TrimEnd(','));
                if (data)
                    ViewBag.SuccessMessage = "All selected users deleted successfully. :)";
                else
                    ViewBag.ErrorMessage = "Please try again. :(";
            }
            return PartialView("P_List");
        }
        #endregion

        #region User Pagination
        /// <summary>
        /// FnPaging
        /// </summary>
        /// <returns></returns>

        public JsonResult FnPaging()
        {
            var searchpara = Request.Params["sSearch"];
            var sortablecol = Request.Params["iSortCol_0"];
            var sortorder = Request.Params["sSortDir_0"];
            var iDisplayStartstr = Request.Params["iDisplayStart"];
            int iDisplayStart = Convert.ToInt32(iDisplayStartstr);
            var iDisplayLengthstr = Request.Params["iDisplayLength"];
            int iDisplayLength = Convert.ToInt32(iDisplayLengthstr);

            var model = _repository.GetContentTagList(iDisplayStart, iDisplayLength, searchpara, sortablecol, sortorder).ToList();
            var data = model.ToList();
            var count = data.Count;

            var strarr = new string[data.Count][];
            for (var i = 0; i < data.Count; i++)
            {
                var subaray = new string[5];


                subaray[0] =
                    "<div class='checkbox checkbox-inline checkbox-styled'><label><input type='checkbox' id='chk_" + data[i].ContentTagId +
                    "' name='chk_" + data[i].ContentTagId + "' value='' class='chk_checkbox'> <span>&nbsp;</span></label> </div>";


                subaray[1] = data[i].ContentTagName;
                subaray[2] = data[i].ContentTagDesc;


                if (Convert.ToBoolean(data[i].IsActive))
                    subaray[3] = "<a href='javascript:void(0);' onclick=SetActiveDeactive('" + data[i].ContentTagId +
                                 "','Y') class='btn ink-reaction btn-raised btn-sm btn-success'>Yes</a>";
                else
                    subaray[3] = "<a href='javascript:void(0);' onclick=SetActiveDeactive('" + data[i].ContentTagId +
                                 "','N') class='btn ink-reaction btn-raised btn-sm btn-danger'>No</a>";

                subaray[4] =
                    "<a class='btn ink-reaction btn-floating-action btn-sm btn-primary fa fa-edit' data-ajax-complete='showEdit();scrolltop();' data-ajax='true' data-ajax-method='GET' data-ajax-mode='replace' data-ajax-update='#P_Main' href='/ContentTagMaster/ContentTag?contentTagId=" +
                    data[i].ContentTagId + "' title='Edit'></a>";

                subaray[4] +=
                    "   <a href='javascript:void(0);' class='btn ink-reaction btn-floating-action btn-sm btn-danger fa fa-trash' title='Delete' onclick=Ondelete('" +
                    data[i].ContentTagId + "')></a>";



                strarr[i] = subaray;
            }
            return Json(new { sEcho = Request.Params["sEcho"], recordsTotal = count, recordsFiltered = count, iTotalRecords = count, iTotalDisplayRecords = count, aaData = strarr }, JsonRequestBehavior.AllowGet);
        }
        #endregion
    }
}