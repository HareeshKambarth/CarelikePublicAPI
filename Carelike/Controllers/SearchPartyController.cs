using Carelike.Enum;
using Carelike.Helper;
using Carelike.Models;
using Carelike.Models.AdminModel;
using Carelike.Models.Repository;
using System;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;

namespace Carelike.Controllers
{
    public class SearchPartyController : WhitelistSessionController
    {
        private readonly CareLikeDbEntities _db = new CareLikeDbEntities();
        private readonly SearchPartyRepository _repo = new SearchPartyRepository();
        private readonly UploadRepository _uploadRepo = new UploadRepository();

        #region Search Party
        public ActionResult SearchParty()
        {
            try
            {
                if (Session["WhitelistUserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["WhitelistUserId"])) && Session["WhitelistName"] != null)
                {
                    ViewBag.StateList = _uploadRepo.GetRegionDefinition();
                    var editedBy = Session["WhitelistName"].ToString();
                    ViewBag.RequestCount = (from ed in _db.Tbl_EditedPartyDetails
                                            join p in _db.Providers on ed.ProviderId equals p.ProviderId
                                            where ed.IsCommitted == false && ed.IsRejected == false && ed.EditedBy == editedBy && ed.NewValue != null
                                            select new { p.ProviderId }).Distinct().ToList().Count();
                    return View();
                }
            }
            catch(Exception ex)
            {
                LogFile.AddException("SearchParty SearchParty", ex.Message + "    " + ex.StackTrace + " ,   InnerException" + ex.InnerException);
            }
            return RedirectToAction("Login", "SearchLogin");
        }

        public ActionResult Search(string searchType, string searchText, string searchState)
        {
            var searchData = new SearchPartyModel
            {
                SearchType = !string.IsNullOrEmpty(searchType) ? searchType : "",
                SearchText = !string.IsNullOrEmpty(searchText) ? searchText : "",
                SearchState = !string.IsNullOrEmpty(searchState) ? searchState : ""
            };
            var searchedList = _repo.GetSearchedList(searchData);
            return PartialView("P_PartyList", searchedList);
        }

        public ActionResult Party(string partyId)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["WhitelistUserId"])))
            {
                //_db.Database.ExecuteSqlCommand("Delete From Tbl_EditedPartyDetails Where ProviderId = '" + partyId + "' AND IsCommitted = 0 AND IsRejected = 0 ");
                //_db.SaveChanges();                
                var partyDetails = _repo.GetPartyDetails(partyId);
                return View(partyDetails);
            }
            Session["partyId"] = partyId;
            return RedirectToAction("Login", "SearchLogin");
        }

        #region Delete
        public JsonResult DeletePhone(string partyId, string phoneId, string phoneNumber, bool isStaged)
        {
            var removed = false;
            removed = _repo.DeletePhone(partyId, phoneId, phoneNumber, isStaged);
            return Json(new { removed }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult DeleteEmail(string partyId, string emailId, string emailAddress, bool isStaged)
        {
            var removed = false;
            removed = _repo.DeleteEmail(partyId, emailId, emailAddress, isStaged);
            return Json(new { removed }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult DeleteWebsite(string partyId, string websiteId, string webUrl, bool isStaged)
        {
            var removed = false;
            removed = _repo.DeleteWebsite(partyId, websiteId, webUrl, isStaged);
            return Json(new { removed }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult DeletePhysicalAddress(string partyId, string addressId, bool isStaged)
        {
            var removed = false;
            removed = _repo.DeletePhysicalAddress(partyId, addressId, isStaged);
            return Json(new { removed }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult DeleteMailingAddress(string partyId, string addressId, bool isStaged)
        {
            var removed = false;
            removed = _repo.DeleteMailingAddress(partyId, addressId, isStaged);
            return Json(new { removed }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Save
        public ActionResult SavePhone(string partyId, int type, string phoneNumber, string extension)
        {
            var model = _repo.SavePhone(partyId, type, phoneNumber, extension);
            return PartialView("P_SavedPhoneNumber", model);
        }

        public ActionResult SaveEmail(string partyId, string email)
        {
            var model = _repo.SaveEmail(partyId, email);
            return PartialView("P_SavedEmail", model);
        }

        public ActionResult SaveWebsite(string partyId, string website)
        {
            var model = _repo.SaveWebsite(partyId, website);
            return PartialView("P_SavedWebsite", model);
        }
        #endregion

        #region Edit Party Details
        public ActionResult EditParty(EditedPartyData partyData)
        {
            var saved = _repo.EditParty(partyData);
            return Json(new { saved }, JsonRequestBehavior.AllowGet);
            //var model = _repo.ContinueEdit(partyData.ProviderId);
            //return PartialView("P_ContinuePartyEdit", model);
        }
        #endregion

        #region Save Tabs
        public JsonResult SaveDbaName(string partyId, string dbaName)
        {
            var saved = false;
            saved = _repo.SaveDbaName(partyId, dbaName);
            return Json(new { saved }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SavePartyAddress(EditedProviderAddressData providerData)
        {
            var saved = false;
            saved = _repo.SavePartyAddress(providerData);
            return Json(new { saved }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SavePhoneEmail(EditedProviderPhoneEmailData providerData)
        {
            var saved = false;
            saved = _repo.SavePhoneEmail(providerData);
            return Json(new { saved }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveProviderProfile(EditedProvideProfileData providerData)
        {
            var saved = false;
            saved = _repo.SaveProfile(providerData);
            return Json(new { saved }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Send Request to Remove
        public JsonResult SendRemovealRequest(string providerId, int reason, string description)
        {
            var saved = false;
            saved = _repo.SendRemovealRequest(providerId, reason, description);
            return Json(new { saved }, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #endregion

        #region Continue
        public ActionResult Continue(string partyId = "")
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["WhitelistUserId"])))
            {
                ViewBag.RoleId = Convert.ToInt32(Session["WhitelistRoleId"].ToString());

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
            return RedirectToAction("Login", "SearchLogin");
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

            var model = _repo.EditedPartyList(searchpara, sortablecol, sortorder).ToList();
            var data = model.Skip(iDisplayStart).Take(iDisplayLength).ToList();
            var count = model.Count.ToString(CultureInfo.InvariantCulture);

            var strarr = new string[data.Count][];
            for (var i = 0; i < data.Count; i++)
            {
                var subaray = new string[5];
                subaray[0] = "<a href='javascript:void(0);' onclick=ContinuePartyEdit('" + data[i].ProviderId + "')>" + data[i].ProviderId + "</a>";
                subaray[1] = data[i].PartyName;
                subaray[2] = data[i].EditedBy;
                subaray[3] = Convert.ToDateTime(data[i].CreatedDate).ToString("MM/dd/yyyy hh:mm:ss tt");
                subaray[4] = "Under Review";
                strarr[i] = subaray;
            }
            return Json(new { sEcho = Request.Params["sEcho"], recordsTotal = count, recordsFiltered = count, iTotalRecords = count, iTotalDisplayRecords = count, aaData = strarr }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        public ActionResult ContinuePartyEdit(string partyId)
        {
            var model = _repo.ContinueEdit(partyId);
            return PartialView("P_ContinuePartyEdit", model);
        }
        #endregion
    }
}