using Carelike.Models;
using Carelike.Models.Repository;
using System;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;

namespace Carelike.Controllers
{
    public class WhitelistController : SessionController
    {
        private readonly CareLikeDbEntities _db = new CareLikeDbEntities();
        private readonly WhitelistRepository _repo = new WhitelistRepository();

        #region Continue
        public ActionResult Continue(string partyId = "")
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                ViewBag.RoleId = Convert.ToInt32(Session["RoleId"].ToString());

                if (!string.IsNullOrEmpty(partyId))
                {
                    ViewBag.PartyId = partyId;
                }
                else
                {
                    ViewBag.PartyId = "";
                }
                return View();
            }
            return RedirectToAction("Login", "Login");
        }

        #region Continue Party Edit FnPaging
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
            string roleId = "";
            if (Session["RoleId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["RoleId"])))
            {
                roleId = Session["RoleId"].ToString();
            }
            var model = _repo.EditedPartyList(searchpara, sortablecol, sortorder, Convert.ToString(Session["UserId"])).ToList();
            var data = model.Skip(iDisplayStart).Take(iDisplayLength).ToList();
            var count = model.Count.ToString(CultureInfo.InvariantCulture);

            var strarr = new string[data.Count][];
            for (var i = 0; i < data.Count; i++)
            {
                var subaray = new string[6];
                subaray[0] = data[i].HasRequest == 1 ? data[i].ProviderId : "<a href='javascript:void(0);' onclick=ContinuePartyEdit('" + data[i].ProviderId + "','" + data[i].EditedBy + "')>" + data[i].ProviderId + "</a>";
                subaray[1] = data[i].PartyName;
                subaray[2] = data[i].EditedBy;
                subaray[3] = data[i].IsExpired == true ? "<span class='btn btn-danger'>Expired</span>" : "";
                subaray[4] = data[i].HasRequest == 1 ? "<a href='javascript:void(0);' onclick=ShowPartyReview('" + data[i].ProviderId + "') class='btn btn-info'>Review</a>" : "";
                subaray[5] = data[i].CreatedDate.ToString();
                strarr[i] = subaray;
            }
            return Json(new { sEcho = Request.Params["sEcho"], recordsTotal = count, recordsFiltered = count, iTotalRecords = count, iTotalDisplayRecords = count, aaData = strarr, roleId }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        public ActionResult ContinuePartyEdit(string partyId, string editedByEmail)
        {
            var model = _repo.ContinueEdit(partyId, editedByEmail);
            return PartialView("P_ContinuePartyEdit", model);
        }

        public JsonResult SaveFeedEdit(string partyId, string acceptstr)
        {
            var saved = _repo.ContinuePartySave(partyId, acceptstr);
            return Json(new { saved }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveFeedEditWithComment(string partyId, string acceptstr, string rejectstr)
        {   
            var saved = _repo.ContinuePartySaveOrReject(partyId, acceptstr, rejectstr);            
            return Json(new { saved }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SendAcceptRejectEmail(string subject, string toEmail, string comment, string additionalComment)
        {
            comment = comment.Replace("-b-", "<b>").Replace("-be-", "</b>").Replace("-spanr-", "<span style='color:red;'>").Replace("-spanre-", "</span>").Replace("-spang-", "<span style='color:green;'>").Replace("-spange-", "</span>").Replace("-br-", "<br/>").ToString();
            var emailBody = System.IO.File.ReadAllText((System.Web.HttpContext.Current.Request.PhysicalApplicationPath + "\\EmailTemplate\\ReviewEmail.html"));
            emailBody = emailBody.Replace("{BodyContent}", comment);
            emailBody = emailBody.Replace("{Commnet}", additionalComment);
            var sent = _repo.IsSentReviewEmail(subject, toEmail, emailBody);
            return Json(new { sent }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult RemoveParty(string partyId)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var flag = _repo.RemoveProvider(partyId);
                if (flag == false)
                    ViewBag.ErrorMessage = "Please try again :(";
                else
                    ViewBag.SuccessMessage = "Provider removed successfully. :)";
            }
            return PartialView("P_ForEditPartyList");
        }

        public ActionResult RejectPartyRemovelRequest(string partyId)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var flag = _repo.RejectProvider(partyId);
                if (flag == false)
                    ViewBag.ErrorMessage = "Please try again :(";
                else
                    ViewBag.SuccessMessage = "Provider removal request rejected successfully. :)";
            }
            return PartialView("P_ForEditPartyList");
        }

        public ActionResult PartyReview(string providerId)
        {
            var model = _repo.PartyReview(providerId);
            return PartialView("P_PartyReview", model);
        }

        //public ActionResult EscalatePartyRequest(string partyId)
        //{
        //    if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
        //    {
        //        var flag = true;
        //        //var flag = _repo.EscalateProvider(partyId);
        //        if (flag == false)
        //            ViewBag.ErrorMessage = "Please try again :(";
        //        else
        //            ViewBag.SuccessMessage = "Provider escalated successfully. :)";
        //    }
        //    return PartialView("P_ForEditPartyList");
        //}

        public JsonResult EscalatePartyRequest(string partyId)
        {
            var saved = false;
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {   
                saved = _repo.EscalateProvider(partyId);
            }
            return Json(new { saved }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SendEscalateEmail(string note)
        {
            note = note.Replace("-b-", "<b>").Replace("-be-", "</b>").Replace("-spanr-", "<span style='color:red;'>").Replace("-spanre-", "</span>").Replace("-spang-", "<span style='color:green;'>").Replace("-spange-", "</span>").Replace("-br-", "<br/>").ToString();
            var emailBody = System.IO.File.ReadAllText((System.Web.HttpContext.Current.Request.PhysicalApplicationPath + "\\EmailTemplate\\EscalateParty.html"));
            emailBody = emailBody.Replace("{BodyContent}", note);
            var sent = _repo.IsSentReviewEmail("Escalate Party from Whitelist", "shollenbaugh@carelike.com", emailBody);
            return Json(new { sent }, JsonRequestBehavior.AllowGet);
        }
        #endregion
    }
}