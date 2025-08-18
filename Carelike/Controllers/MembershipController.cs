using System;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;
using Carelike.Models.AdminModel;
using Carelike.Models.Repository;
using Carelike.Models;

namespace Carelike.Controllers
{
    public class MembershipController : SessionController
    {
        private readonly MembershipRepository _objRepo = new MembershipRepository();
        private readonly CareLikeDbEntities _db = new CareLikeDbEntities();
        /// <summary>
        /// Get Membership
        /// </summary>
        /// <param name="membershipId"></param>
        /// <returns></returns>
        public ActionResult Membership(int? membershipId)
        {
             var roleList = (from rm in _db.MembershipTypes
                                    select new { rm.MembershipTypeId, rm.MembershipType1 }).ToList();
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                if (string.IsNullOrEmpty(membershipId.ToString()))
                {
                    ViewBag.FormType = "";
                    ViewBag.MembershipTypeList = new SelectList(roleList, "MembershipTypeId", "MembershipType1", "");
                }
                else
                {
                    ViewBag.FormType = "Edit";
                    var membershipData = _objRepo.GetMembershipDataById(Convert.ToInt32(membershipId));

                    ViewBag.MembershipTypeList = new SelectList(roleList, "MembershipTypeId", "MembershipType1",
                        membershipData.MembershipTypeId);
                    return PartialView("P_Main", membershipData);
                }
                return View();
            }
            return RedirectToAction("Login", "Login");
        }

        #region Membership Post Data
        /// <summary>
        /// Save Membership
        /// </summary>
        /// <param name="membershipData"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult Membership(MembershipModel membershipData)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var flag = _objRepo.SaveMembership(membershipData);
                if (flag == false)
                    ViewBag.ErrorMessage = "Please try again :(";
                else
                    ViewBag.SuccessMessage = "Membership saved successfully. :)";
                ViewBag.FormType = "";
            }
            return PartialView("P_List");
        }
        #endregion

        #region Delete Membership
        /// <summary>
        /// Delete Membership
        /// </summary>
        /// <param name="membershipId"></param>
        /// <returns></returns>
        public ActionResult DeleteMembership(int? membershipId)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var flag = _objRepo.DeleteMembership(Convert.ToInt32(membershipId));
                if (flag == false)
                    ViewBag.ErrorMessage = "Please try again :(";
                else
                    ViewBag.SuccessMessage = "Record deleted successfully. :)";
                ViewBag.FormType = "";
            }
            return PartialView("P_List");
        }

        //public ActionResult DeleteAll(string roleIds)
        //{
        //    var data = _roleRepo.DeleteAllRole(roleIds.TrimEnd(','));
        //    if (data)
        //        ViewBag.SuccessMessage = "All selected roles deleted successfully. :)";
        //    else
        //        ViewBag.ErrorMessage = "Please try again. :(";
        //    return PartialView("P_List");
        //}
        #endregion

        #region SetActiveDeactive
        /// <summary>
        /// Set Active Deactive Membership
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        public ActionResult SetActiveDeactive(int? membershipId)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                ViewBag.SuccessMessage = _objRepo.SetActiveDeactive(Convert.ToInt32(membershipId));
            return PartialView("P_List");
        }
        #endregion

        #region Custome Paging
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
            int iDisplayStart = Convert.ToInt16(iDisplayStartstr);
            var iDisplayLengthstr = Request.Params["iDisplayLength"];
            int iDisplayLength = Convert.ToInt16(iDisplayLengthstr);

            var model = _objRepo.GetmembershipList(iDisplayStart, iDisplayLength, searchpara, sortablecol, sortorder).ToList();
            var data = model.Skip(iDisplayStart).Take(iDisplayLength).ToList();
            var count = model.Count.ToString(CultureInfo.InvariantCulture);
           
            var roleId = Convert.ToInt32(System.Web.HttpContext.Current.Session["RoleId"].ToString());
            var strarr = new string[data.Count][];
            for (var i = 0; i < data.Count; i++)
            {
               // count = data[i].TotalRows.ToString();
                var subaray = new string[10];
                subaray[0] = "<div class='checkbox checkbox-inline checkbox-styled'><label><input type='checkbox' id='chk_" + data[i].MembershipId + "' name='chk_" + data[i].MembershipId + "' value='' class='chk_checkbox'> <span>&nbsp;</span></label> </div>";
                subaray[1] = data[i].MembershipType;
                subaray[2] = data[i].Issuer;
                subaray[3] = data[i].FullName;
                subaray[4] = data[i].Abbreviation;
                subaray[5] = data[i].LogoPath;
                subaray[6] = data[i].MoreInfoURL;
                subaray[7] = data[i].Description;
                if (roleId == 1)
                {
                    if (data[i].IsActive)
                        subaray[8] = "Yes";
                    else
                        subaray[8] = "No";
                }
                else
                {
                    if (data[i].IsActive)
                        subaray[8] = "<a href='javascript:void(0);' onclick=SetActiveDeactive('" + data[i].MembershipId +
                                     "','Y') class='btn ink-reaction btn-raised btn-sm btn-success'>Yes</a>";
                    else
                        subaray[8] = "<a href='javascript:void(0);' onclick=SetActiveDeactive('" + data[i].MembershipId +
                                     "','N') class='btn ink-reaction btn-raised btn-sm btn-danger'>No</a>";
                }

                subaray[9] = "";
                if (ViewBag.RightEdit == "True")
                    subaray[9] += "<a class='btn ink-reaction btn-floating-action btn-sm btn-primary fa fa-edit' data-ajax-complete='showEdit();scrolltop();' data-ajax='true' data-ajax-method='GET' data-ajax-mode='replace' data-ajax-update='#P_Main' href='/Membership/Membership?membershipId=" + data[i].MembershipId + "' title='Edit'></a>";
                if (ViewBag.RightDelete == "True")
                    subaray[9] += "   <a href='javascript:void(0);' class='btn ink-reaction btn-floating-action btn-sm btn-danger fa fa-trash' title='Delete' onclick=DeleteMembership('" + data[i].MembershipId + "')></a>";
                strarr[i] = subaray;
            }

            return Json(new { sEcho = Request.Params["sEcho"], recordsTotal = count, recordsFiltered = count, iTotalRecords = count, iTotalDisplayRecords = count, aaData = strarr }, JsonRequestBehavior.AllowGet);

        }
        #endregion
	}
}