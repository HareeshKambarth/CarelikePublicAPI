using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Carelike.Models;
using Carelike.Models.AdminModel;
using Carelike.Models.Repository;

namespace Carelike.Controllers
{
    public class CustomerController : SessionController
    {
        private readonly CareLikeDbEntities _db = new CareLikeDbEntities();
        private readonly CarelikeThemeEntities _dbTheme = new CarelikeThemeEntities();
        private readonly CustomerRepository _custRepo = new CustomerRepository();

        #region GET: Customer
        /// <summary>
        /// GET: Customer
        /// </summary>
        /// <param name="customerId"></param>
        /// <returns></returns>
        public ActionResult Customer(int? customerId)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                if (customerId == null || customerId == 0)
                {
                    ViewBag.Edit = "";
                    StateList();
                    CategoryList();
                    AddressTypeList();
                    EmailTypeList();
                    MembershipTypeList();
                    PhoneTypeList();
                    PlanTypeList();
                    return View();
                }
                else
                {
                    ViewBag.Edit = "Edit";
                    var data = _custRepo.GetCustomerById(Convert.ToInt32(customerId));
                    StateList();
                    CategoryList();
                    AddressTypeList();
                    EmailTypeList();
                    MembershipTypeList();
                    PhoneTypeList();
                    PlanTypeList();
                    return PartialView("P_Main", data);
                }
            }
            return RedirectToAction("Login", "Login");
        }
        #endregion

        #region Save Customer
        /// <summary>
        /// Save Customer
        /// </summary>
        /// <param name="customer"></param>
        /// <param name="form"></param>
        /// <returns></returns>
        [ValidateInput(false)]
        [HttpPost]
        public ActionResult Customer(CustomerModel customer, FormCollection form)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                ViewBag.SelectedRole = "User";
                string selectedStates = "", selectedCategories = "", selectedAddresses = "", selectedEmailTypes = "", selectedMembershipTypes = "", selectedPhoneTypes = "", selectedPlanTypes = "";
                try
                {
                    selectedStates = form["RegionDefinitionId"];
                    selectedCategories = form["ProfileDefinitionId"];
                    selectedAddresses = form["AddressTypeId"];
                    selectedEmailTypes = form["EmailTypeId"];
                    selectedMembershipTypes = form["MembershipTypeId"];
                    selectedPhoneTypes = form["PhoneTypeId"];
                    selectedPlanTypes = form["PlanTypeId"];
                }
                catch { }

                var status = _custRepo.SaveCustomer(customer, selectedStates, selectedCategories, selectedAddresses, selectedEmailTypes, selectedMembershipTypes, selectedPhoneTypes, selectedPlanTypes);
                if (status)
                    ViewBag.SuccessMessage = "Customer saved successfully. :)";
                else
                    ViewBag.ErrorMessage = "Please try again. :(";

                StateList();
                CategoryList();
                AddressTypeList();
                EmailTypeList();
                MembershipTypeList();
                PhoneTypeList();
                PlanTypeList();
            }
            return PartialView("P_List");
        }
        #endregion

        #region Delete Customer
        /// <summary>
        /// Delete Customer
        /// </summary>
        /// <param name="customerId"></param>
        /// <returns></returns>
        public ActionResult Delete(int customerId)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var data = _custRepo.DeleteCustomer(customerId);
                if (data)
                    ViewBag.SuccessMessage = "Customer deleted successfully. :)";
                else
                    ViewBag.ErrorMessage = "Please try again. :(";

                StateList();
                CategoryList();
                AddressTypeList();
                EmailTypeList();
                MembershipTypeList();
                PhoneTypeList();
                PlanTypeList();
            }
            return PartialView("P_List");
        }

        public ActionResult DeleteAll(string userIds)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var data = _custRepo.DeleteAllCustomers(userIds.TrimEnd(','));
                if (data)
                    ViewBag.SuccessMessage = "All selected customers deleted successfully. :)";
                else
                    ViewBag.ErrorMessage = "Please try again. :(";

                StateList();
                CategoryList();
                AddressTypeList();
                EmailTypeList();
                MembershipTypeList();
                PhoneTypeList();
                PlanTypeList();
            }
            return PartialView("P_List");
        }
        #endregion

        #region Set Active Deactive
        /// <summary>
        /// Set Active Deactive
        /// </summary>
        /// <param name="customerId"></param>
        /// <returns></returns>
        public ActionResult SetActiveDeactive(int customerId)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var model = _custRepo.SetActiveDeactive(customerId);
                ViewBag.SuccessMessage = "Customer " + model + " successfully. :)";

                StateList();
                CategoryList();
                AddressTypeList();
                EmailTypeList();
                MembershipTypeList();
                PhoneTypeList();
                PlanTypeList();
            }
            return PartialView("P_List");
        }
        #endregion

        #region FnPaging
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

            var model = _custRepo.GetCustomersList(iDisplayStart, iDisplayLength, searchpara, sortablecol, sortorder).ToList();
            var data = model.Skip(iDisplayStart).Take(iDisplayLength).ToList();
            var count = model.Count.ToString(CultureInfo.InvariantCulture);

            var strarr = new string[data.Count][];
            for (var i = 0; i < data.Count; i++)
            {
                var subaray = new string[6];                
                subaray[0] = data[i].CompanyName;
                subaray[1] = data[i].FirstName + " " + data[i].LastName;
                subaray[2] = data[i].Email;
                subaray[3] = data[i].PhoneNumber;

                subaray[4] = "";
                if (data[i].Active)
                    subaray[4] = "<a href='javascript:void(0);' onclick=SetActiveDeactive('" + data[i].CustomerId +
                                 "','Y') class='btn ink-reaction btn-raised btn-sm btn-success'>Yes</a>";
                else
                    subaray[4] = "<a href='javascript:void(0);' onclick=SetActiveDeactive('" + data[i].CustomerId +
                                 "','N') class='btn ink-reaction btn-raised btn-sm btn-danger'>No</a>";

                subaray[5] = "";
                if (ViewBag.RightEdit == "True")
                    subaray[5] =
                        "<a class='btn ink-reaction btn-floating-action btn-sm btn-primary fa fa-edit' data-ajax-complete='showEdit();scrolltop();editcharCount();' data-ajax='true' data-ajax-method='GET' data-ajax-mode='replace' data-ajax-update='#P_Main' href='/Customer/Customer?customerId=" + data[i].CustomerId + "' title='Edit'></a>";
                if (ViewBag.RightDelete == "True")
                    subaray[5] += "   <a href='javascript:void(0);' class='btn ink-reaction btn-floating-action btn-sm btn-danger fa fa-trash' title='Delete' onclick=Ondelete('" + data[i].CustomerId + "')></a>";

                if (data[i].Active)
                {
                    subaray[5] += "  <a href='/Login/DirectLogin?username=" + data[i].Username + "&password=" +
                                  data[i].Password + "' title='Login' class='btn ink-reaction btn-floating-action btn-sm btn-info fa fa-sign-in'></a>";
                }

                strarr[i] = subaray;
            }
            return Json(new { sEcho = Request.Params["sEcho"], recordsTotal = count, recordsFiltered = count, iTotalRecords = count, iTotalDisplayRecords = count, aaData = strarr }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Checkusernamevalidation
        /// <summary>
        /// Check username validation
        /// </summary>
        /// <param name="cUserName"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public JsonResult Checkusernamevalidation(string cUserName, int id = 0)
        {
            var flag = false;
            //var count = (from m in _db.Customers where m.Username == cUserName && m.CustomerId != id && m.IsDeleted == false select new { m.Username }).ToList().Count;
            int count = 0;
            count += (from m in _db.Customers where m.Username == cUserName && m.CustomerId != id && m.IsDeleted == false select new { m.Username }).ToList().Count;
            count += (from m in _dbTheme.Tbl_AdminPanelUserMaster where m.Username == cUserName && m.CustomerId != id && m.IsDeleted == false select new { m.Username }).ToList().Count;
            count += (from m in _dbTheme.Tbl_Client where m.Username == cUserName && m.IsDeleted == false select new { m.Username }).ToList().Count;
            if (count > 0)
                flag = true;
            return Json(new { flag }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Bind All Selection

        #region State List
        /// <summary>
        /// StateList
        /// </summary>
        /// <returns></returns>
        public string StateList()
        {
            var regionDefinidionList = _db.GetStateName().Distinct().ToList();
            ViewBag.StateData = new SelectList(regionDefinidionList, "RegionDefinitionId", "State");
            return "Yes";
        }
        #endregion

        #region Category List
        /// <summary>
        /// CategoryList
        /// </summary>
        /// <returns></returns>
        public string CategoryList()
        {
            var profileDefinidionList = (from rm in _db.ProfileDefinitions
                                         where rm.IsCategory == true && !string.IsNullOrEmpty(rm.ProfileDefinitionName)
                                         select new { rm.ProfileDefinitionId, rm.ProfileDefinitionName }).Distinct().OrderBy(r => r.ProfileDefinitionName).ToList();

            ViewBag.CategoryData = new SelectList(profileDefinidionList, "ProfileDefinitionId", "ProfileDefinitionName");
            return "Yes";
        }
        #endregion

        #region Address Type List
        /// <summary>
        /// Address Type List
        /// </summary>
        /// <returns></returns>
        public string AddressTypeList()
        {
            var addressTypeList = (from rm in _db.AddressTypes
                                   where !string.IsNullOrEmpty(rm.AddressTypeName)
                                   select new { rm.AddressTypeId, rm.AddressTypeName }).Distinct().OrderBy(r => r.AddressTypeName).ToList();

            ViewBag.AddressTypeData = new SelectList(addressTypeList, "AddressTypeId", "AddressTypeName");
            return "Yes";
        }
        #endregion

        #region Email Type List
        /// <summary>
        /// EmailTypeList
        /// </summary>
        /// <returns></returns>
        public string EmailTypeList()
        {
            var emailTypeList = (from rm in _db.EmailTypes
                                   where !string.IsNullOrEmpty(rm.EmailTypeName)
                                 select new { rm.EmailTypeId, rm.EmailTypeName }).Distinct().OrderBy(r => r.EmailTypeName).ToList();

            ViewBag.EmailTypeData = new SelectList(emailTypeList, "EmailTypeId", "EmailTypeName");
            return "Yes";
        }
        #endregion

        #region Membership Type List
        /// <summary>
        /// MembershipTypeList
        /// </summary>
        /// <returns></returns>
        public string MembershipTypeList()
        {
            var membershipTypeList = (from rm in _db.MembershipTypes
                                 where !string.IsNullOrEmpty(rm.MembershipType1)
                                 select new { rm.MembershipTypeId, rm.MembershipType1 }).Distinct().OrderBy(r => r.MembershipType1).ToList();

            ViewBag.MembershipTypeData = new SelectList(membershipTypeList, "MembershipTypeId", "MembershipType1");
            return "Yes";
        }
        #endregion

        #region Phone Type List
        /// <summary>
        /// PhoneTypeList
        /// </summary>
        /// <returns></returns>
        public string PhoneTypeList()
        {
            var phoneTypeList = (from rm in _db.PhoneTypes
                                      where !string.IsNullOrEmpty(rm.PhoneTypeName)
                                 select new { rm.PhoneTypeId, rm.PhoneTypeName }).Distinct().OrderBy(r => r.PhoneTypeName).ToList();

            ViewBag.PhoneTypeData = new SelectList(phoneTypeList, "PhoneTypeId", "PhoneTypeName");
            return "Yes";
        }
        #endregion

        #region Plan Type List
        /// <summary>
        /// Plan Type List
        /// </summary>
        /// <returns></returns>
        public string PlanTypeList()
        {
            var planTypeList = (from rm in _db.PlanTypes
                                 where !string.IsNullOrEmpty(rm.PlanTypeName)
                                 select new { rm.PlanTypeId, rm.PlanTypeName }).Distinct().OrderBy(r => r.PlanTypeName).ToList();

            ViewBag.PlanTypeData = new SelectList(planTypeList, "PlanTypeId", "PlanTypeName");
            return "Yes";
        }
        #endregion

        #endregion
    }
}