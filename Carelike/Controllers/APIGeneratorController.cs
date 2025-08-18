using Carelike.Helper;
using Carelike.Models;
using Carelike.Models.AdminModel;
using Carelike.Models.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace Carelike.Controllers
{
    public class APIGeneratorController : SessionController
    {
        private readonly CareLikeDbEntities _cdb = DbContext.DbEntities();
        private readonly APIRepository _apiRepo = new APIRepository();
        private readonly EpicRepository _epicRepo = new EpicRepository();
        private readonly BannerReportRepository _bannerRepo = new BannerReportRepository();
        // GET: APIGenerator
        /// <summary>
        /// Index for APIGenerator
        /// </summary>
        /// <param name="apiId">APIId from CustomerAPI Table null will retun blank form</param>
        /// <returns>Edit or Create Form</returns>
        public ActionResult Index(int? apiId)
        {
            var timezone = TimeZoneInfo.GetSystemTimeZones();
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])) && !string.IsNullOrEmpty(Convert.ToString(Session["CustomerID"])))
            {
                int CustomerID = Convert.ToInt16(Session["CustomerID"]);
                Customer _customer = _apiRepo.GetCustomer(CustomerID);
                ViewBag.FromDate = _customer.FromDate.ToShortDateString();
                ViewBag.ToDate = _customer.ToDate.ToShortDateString();

                if (string.IsNullOrEmpty(apiId.ToString()))
                {
                    ViewBag.FormType = "";

                    var licenceTypeList = _apiRepo.GetLicenceType(0);
                    ViewBag.LicenceTypeList = new SelectList(licenceTypeList, "ID", "Name");

                    var regionDefinidionList = _apiRepo.GetRegionList(CustomerID);
                    ViewBag.StateData = new SelectList(regionDefinidionList, "ID", "Name");

                    var profileDefinidionList = _apiRepo.GetProfileList(CustomerID);
                    ViewBag.CategoryData = new SelectList(profileDefinidionList, "ID", "Name");

                    var phoneTypeList = _apiRepo.GetPhoneTypeList(CustomerID);
                    ViewBag.PhoneTypeData = new SelectList(phoneTypeList, "ID", "Name");

                    var memberTypeList = _apiRepo.GetMembershipTypeList(CustomerID);
                    ViewBag.MemberTypeData = new SelectList(memberTypeList, "ID", "Name");

                    var addressTypeList = _apiRepo.GetAddressTypeList(CustomerID);
                    ViewBag.AddressTypeData = new SelectList(addressTypeList, "ID", "Name");

                    var epicMembershipTypeList = _apiRepo.GetEpicMembershipeType(0);
                    ViewBag.EpicMembershipTypeList = new SelectList(epicMembershipTypeList, "ID", "Name");

                    ViewBag.PrimaryColor = "#ff0000";
                    ViewBag.SecondaryColor = "#ff0000";
                    ViewBag.SupportingColor = "#ff0000";
                    ViewBag.CategoryGroupColor = "#ff0000";
                    ViewBag.CategoryColor = "#ff0000";

                    //ViewBag.CategoryGroupList = new SelectList("Select", "ReferralCategoryId", "ReferralCategoryName");
                    ViewBag.CategoryGroupList = null;
                    BindFontFamily("");
                    BindDefaultSortType("");
                    BindProviderIdType("");
                    BindTimeZone();
                    //BindPortalDefaultSortDirection("");
                    return View();
                }
                else
                {
                    ViewBag.FormType = "Edit";

                    //var licenceTypeList = _apiRepo.GetLicenceTypeByApiId(apiId);
                    var licenceTypeList = _apiRepo.GetLicenceType(apiId);
                    ViewBag.LicenceTypeList = new SelectList(licenceTypeList, "ID", "Name");

                    var apiData = _apiRepo.GetAPIDataById(Convert.ToInt32(apiId));

                    var regionDefinidionList = _apiRepo.GetRegionList(CustomerID);

                    ViewBag.StateData = new SelectList(regionDefinidionList, "ID", "Name");

                    var profileDefinidionList = _apiRepo.GetProfileList(CustomerID);
                    apiData.CustomerCategoryList = profileDefinidionList;
                    ViewBag.CategoryData = new SelectList(profileDefinidionList, "ID", "Name");

                    var phoneTypeList = _apiRepo.GetPhoneTypeList(CustomerID);
                    ViewBag.PhoneTypeData = new SelectList(phoneTypeList, "ID", "Name");

                    var memberTypeList = _apiRepo.GetMembershipTypeList(CustomerID);
                    ViewBag.MemberTypeData = new SelectList(memberTypeList, "ID", "Name");

                    var addressTypeList = _apiRepo.GetAddressTypeList(CustomerID);
                    ViewBag.AddressTypeData = new SelectList(addressTypeList, "ID", "Name");

                    var epicMembershipTypeList = _apiRepo.GetEpicMembershipeType(apiId);
                    ViewBag.EpicMembershipTypeList = new SelectList(epicMembershipTypeList, "ID", "Name");

                    if (apiData.APICategoryList != null && apiData.APIStateList != null)
                    {
                        apiData.QuestionList = GetQueList(string.Join(",", apiData.APICategoryList), string.Join(",", apiData.APIStateList));
                    }

                    string[] Colorstr = _apiRepo.GetColorCode(Convert.ToInt32(apiId));
                    ViewBag.PrimaryColor = Colorstr[0];
                    ViewBag.SecondaryColor = Colorstr[1];
                    ViewBag.SupportingColor = Colorstr[2];
                    ViewBag.CategoryGroupColor = Colorstr[3];
                    ViewBag.CategoryColor = Colorstr[4];
                    BindFontFamily(apiData.FontFamily);
                    BindDefaultSortType(apiData.DefaultSortType);
                    BindProviderIdType(apiData.ProviderIdType);
                    BindTimeZone();
                    //BindPortalDefaultSortDirection(apiData.DefaultSortDirection);
                    //var catGrpLst = _cdb.ReferralCategories.Where(r => r.ApiId == apiId).ToList();
                    //ViewBag.CategoryGroupList = new SelectList(catGrpLst, "ReferralCategoryId", "ReferralCategoryName");

                    return PartialView("P_Main", apiData);
                }
            }
            return RedirectToAction("Login", "Login");
        }

        /// <summary>
        /// Post Method for API Generator
        /// </summary>
        /// <param name="apiData">Form Data</param>
        /// <returns>List View</returns>
        #region API Post Data
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult API(APIModel apiData, string[] TermsOfServiceValue, string[] PrivacyPolicyValue)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])) && !string.IsNullOrEmpty(Convert.ToString(Session["CustomerID"])))
            {
                int CustomerID = Convert.ToInt16(Session["CustomerID"]);

                if (apiData.TermsOfServiceType == "Link")
                {
                    apiData.TermsOfServiceValue = TermsOfServiceValue[0];
                }
                else if (apiData.TermsOfServiceType == "Custom")
                {
                    apiData.TermsOfServiceValue = TermsOfServiceValue[1];
                }
                else
                {
                    apiData.TermsOfServiceValue = "https://www.carelike.com/page/terms-and-conditions#privacy-policy";
                }

                if (apiData.PrivacyPolicyType == "Link")
                {
                    apiData.PrivacyPolicyValue = PrivacyPolicyValue[0];
                }
                else if (apiData.PrivacyPolicyType == "Custom")
                {
                    apiData.PrivacyPolicyValue = PrivacyPolicyValue[1];
                }
                else
                {
                    apiData.PrivacyPolicyValue = "https://www.carelike.com/page/terms-and-conditions#privacy-policy";
                }

                apiData.CustomerId = CustomerID;
                string apidb = Request.Form["apidb"] ?? "";
                string apicustom = Request.Form["apicustom"] ?? "";
                string apiactivechk = Request.Form["apiactivechk"] ?? "";
                string apitype = Request.Form["apitype"] ?? "";
                string apiSeq = Request.Form["apiSeq"] ?? "";
                var flag = _apiRepo.SaveAPI(apiData, apidb, apicustom, apiactivechk, apitype, apiSeq);
                ViewBag.APIId = apiData.APIId;
                ViewBag.APIKey = apiData.APIKey;
                if (flag == false)
                {
                    ViewBag.ErrorMessage = "Please try again :(";
                }
                else
                {
                    ViewBag.SuccessMessage = "API saved successfully. :)";
                }

                ViewBag.FormType = "";
            }
            return PartialView("P_List");
        }
        #endregion

        #region SaveColorCode
        public JsonResult SaveColorCode(int apiID, string Primary, string Secondary, string Supporting, string CategoryGroupColor, string CategoryColor)
        {
            bool _result = false;
            try { _result = _apiRepo.SaveColorCode(apiID, Primary, Secondary, Supporting, CategoryGroupColor, CategoryColor); }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator SaveColorCode", ex.Message);
                _result = false;
            }
            return Json(_result, JsonRequestBehavior.AllowGet);
        }
        #endregion

        /// <summary>
        /// DeleteAPI
        /// </summary>
        /// <param name="apiId">APIId from CustomerAPI Table</param>
        /// <returns>List View</returns>
        #region Delete API
        public ActionResult DeleteAPI(int? apiId)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var flag = _apiRepo.DeleteAPI(Convert.ToInt32(apiId));
                if (flag == false)
                {
                    ViewBag.ErrorMessage = "Please try again :(";
                }
                else
                {
                    ViewBag.SuccessMessage = "Record deleted successfully. :)";
                }

                ViewBag.FormType = "";
            }
            return PartialView("P_List");
        }

        public ActionResult DeleteAll(string apiIds)
        {
            var data = _apiRepo.DeleteAllAPI(apiIds.TrimEnd(','));
            if (data)
            {
                ViewBag.SuccessMessage = "All selected apis deleted successfully. :)";
            }
            else
            {
                ViewBag.ErrorMessage = "Please try again. :(";
            }

            return PartialView("P_List");
        }
        #endregion

        /// <summary>
        /// SetActiveDeactive
        /// </summary>
        /// <param name="apiId">APIId from CustomerAPI Table</param>
        /// <returns>List View</returns>
        #region SetActiveDeactive
        public ActionResult SetActiveDeactive(int? apiId)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                ViewBag.SuccessMessage = _apiRepo.SetActiveDeactive(Convert.ToInt32(apiId));
            }

            return PartialView("P_List");
        }
        #endregion

        /// <summary>
        /// GetQuestion
        /// </summary>
        /// <param name="ProfileDefinitionID">selected Category ids</param>
        /// <param name="RegionDefinitions">selected State ids</param>
        /// <returns>Question List based on selected Category and state</returns>
        #region Get Questions
        public JsonResult GetQuestion(string ProfileDefinitionID, string RegionDefinitions)
        {
            List<CategoryQiseQues> que = new List<CategoryQiseQues>();
            try
            {
                //string RegionDefinitionsstr = Request.Params["RegionDefinitions[]"];
                que = GetQueList(ProfileDefinitionID, RegionDefinitions);
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator GetQuestion", ex.Message);
            }
            return Json(que, JsonRequestBehavior.AllowGet);
        }

        public List<CategoryQiseQues> GetQueList(string ProfileDefinitionIDstr, string RegionDefinitionsstr)
        {
            List<CategoryQiseQues> que = new List<CategoryQiseQues>();
            try
            {
                //var RegionDefinitionsarray = RegionDefinitionsstr.Split(',');
                //int[] idList = new int[RegionDefinitionsarray.Count()];
                //for (int i = 0; i < RegionDefinitionsarray.Count(); i++)
                //{
                //    idList[i] = Convert.ToInt32(RegionDefinitionsarray[i]);
                //}

                //var ProfileDefinitionsarray = ProfileDefinitionIDstr.Split(',');
                //int[] idListc = new int[ProfileDefinitionsarray.Count()];
                //for (int i = 0; i < ProfileDefinitionsarray.Count(); i++)
                //{
                //    idListc[i] = Convert.ToInt32(ProfileDefinitionsarray[i]);
                //}

                //que = _apiRepo.GetQuestionList(idList, idListc);
                que = _apiRepo.GetQuestionListForApiGenerator(ProfileDefinitionIDstr);
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator GetQueList", ex.Message);
            }
            return que;
        }
        #endregion

        /// <summary>
        /// GetColumns
        /// </summary>
        /// <param name="apiId">APIId from CustomerAPI Table</param>
        /// <returns>List of Columns of Question Table</returns>
        public JsonResult GetColumns(int apiId = 0)
        {
            List<DynamicQueryFields> _result = new List<DynamicQueryFields>();
            try
            {

                if (apiId == 0)
                {
                    _result = GetDynamiColumnList();


                }
                else
                {

                    List<DynamicQueryFields> dbdata = _apiRepo.GetCustomColumns(apiId);

                    List<DynamicQueryFields> sqldata = new List<DynamicQueryFields>();
                    //sqldata.Add(new APICustomColumns { CustomColumn = "ProfileDefinitionID", DBColumn = "ProfileDefinitionID(Response)", IsActive = true });
                    //sqldata.Add(new APICustomColumns { CustomColumn = "ProfileDefinitionName", DBColumn = "ProfileDefinitionName(Response)", IsActive = true });
                    //sqldata.Add(new APICustomColumns { CustomColumn = "Questions", DBColumn = "Questions(Response)", IsActive = true });
                    //sqldata.Add(new APICustomColumns { CustomColumn = "RowNum", DBColumn = "RowNum(Res)", IsActive = true });
                    //foreach (DataTable tables in Ds.Tables)
                    //{

                    //    foreach (DataRow rows in tables.Rows)
                    //    {
                    //        APICustomColumns result = new APICustomColumns();
                    //        result.DBColumn = rows.ItemArray[0].ToString();
                    //        result.CustomColumn = rows.ItemArray[0].ToString();
                    //        result.IsActive = true;
                    //        sqldata.Add(result);
                    //    }
                    //}
                    sqldata = GetDynamiColumnList();

                    if (dbdata.Count() > 0)
                    {
                        _result = dbdata;

                        List<DynamicQueryFields> newColumns = sqldata.Where(e => !dbdata.Any(a => a.DBName == e.DBName)).ToList();
                        if (newColumns.Count() > 0)
                        {
                            _result = _result.Union(newColumns).ToList();
                        }

                        List<DynamicQueryFields> oldColumns = dbdata.Where(e => sqldata.Any(a => a.DBName == e.DBName)).ToList();

                        if (oldColumns.Count() > 0)
                        {
                            _result = _result.Where(e => sqldata.Any(a => a.DBName == e.DBName)).ToList();
                        }
                    }
                    else
                    {
                        _result = sqldata;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator GetColumns", ex.Message);
            }
            return Json(_result, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// FnPaging
        /// </summary>
        /// <returns>List with paging</returns>
        #region Custome Paging
        public JsonResult FnPaging()
        {
            var searchpara = Request.Params["sSearch"];
            var sortablecol = Request.Params["iSortCol_0"];
            var sortorder = Request.Params["sSortDir_0"];
            var iDisplayStartstr = Request.Params["iDisplayStart"];
            int iDisplayStart = Convert.ToInt16(iDisplayStartstr);
            var iDisplayLengthstr = Request.Params["iDisplayLength"];
            int iDisplayLength = Convert.ToInt16(iDisplayLengthstr);

            int CustomerId = Convert.ToInt16(Convert.ToString(Session["CustomerID"]));
            var count = "0";
            var model = _apiRepo.GetAPIList(iDisplayStart, iDisplayLength, searchpara, sortablecol, sortorder, CustomerId).ToList();
            count = model.Count().ToString();
            model = model.Skip(iDisplayStart).Take(iDisplayLength).ToList();

            if (!string.IsNullOrEmpty(searchpara))
            {
                model = model.Where(e => e.Name.ToLower().Contains(searchpara.ToLower()) || e.Description.ToLower().Contains(searchpara.ToLower())).ToList();
            }

            switch (sortorder)
            {
                case "asc":
                    switch (sortablecol)
                    {
                        case "1":
                            model = model.OrderBy(e => e.Name).ToList();
                            break;
                        case "2":
                            model = model.OrderBy(e => e.Description).ToList();
                            break;
                        case "3":
                            model = model.OrderBy(e => e.IsActive).ToList();
                            break;
                    }
                    break;

                case "desc":
                    switch (sortablecol)
                    {
                        case "1":
                            model = model.OrderByDescending(e => e.Name).ToList();
                            break;
                        case "2":
                            model = model.OrderByDescending(e => e.Description).ToList();
                            break;
                        case "3":
                            model = model.OrderByDescending(e => e.IsActive).ToList();
                            break;
                    }
                    break;
            }


            var data = model.ToList();


            var strarr = new string[data.Count][];
            for (var i = 0; i < data.Count; i++)
            {

                var subaray = new string[5];
                subaray[0] = "<div class='checkbox checkbox-inline checkbox-styled'><label><input type='checkbox' id='chk_" + data[i].APIId + "' name='chk_" + data[i].APIId + "' value='' class='chk_checkbox'> <span>&nbsp;</span></label> </div>";
                subaray[1] = data[i].Name;
                subaray[2] = data[i].Description;

                if (data[i].IsActive)
                {
                    subaray[3] = "<a href='javascript:void(0);' onclick=SetActiveDeactive('" + data[i].APIId +
                                 "','Y') class='btn ink-reaction btn-raised btn-sm btn-success'>Yes</a>";
                }
                else
                {
                    subaray[3] = "<a href='javascript:void(0);' onclick=SetActiveDeactive('" + data[i].APIId +
                                 "','N') class='btn ink-reaction btn-raised btn-sm btn-danger'>No</a>";
                }

                subaray[4] = "";
                if (ViewBag.RightEdit == "True")
                {
                    subaray[4] += "<a class='btn ink-reaction btn-floating-action btn-sm btn-primary fa fa-edit' data-ajax-complete='showEdit();scrolltop();' data-ajax='true' data-ajax-method='GET' data-ajax-mode='replace' data-ajax-update='#P_Main' href='/APIGenerator/Index?apiId=" + data[i].APIId + "' title='Edit'></a>";
                }

                if (ViewBag.RightDelete == "True")
                {
                    subaray[4] += "   <a href='javascript:void(0);' class='btn ink-reaction btn-floating-action btn-sm btn-danger fa fa-trash' title='Delete' onclick=DeleteAPI('" + data[i].APIId + "')></a>";
                }

                strarr[i] = subaray;
            }

            return Json(new { sEcho = Request.Params["sEcho"], recordsTotal = count, recordsFiltered = count, iTotalRecords = count, iTotalDisplayRecords = count, aaData = strarr }, JsonRequestBehavior.AllowGet);

        }
        #endregion

        /// <summary>
        /// GetDynamiColumnList
        /// </summary>
        /// <returns>List of columns for dynamic API</returns>
        public List<DynamicQueryFields> GetDynamiColumnList()
        {
            List<DynamicQueryFields> _result = new List<DynamicQueryFields>();
            try
            {

                _result.Add(new DynamicQueryFields { ColumnType = "List", CustomName = "Provider", DBName = "Provider", IsActive = true, Seq = 3 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Provider_ProviderId", DBName = "Provider_ProviderId", IsActive = true, Seq = 31 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Provider_DBAName", DBName = "Provider_DBAName", IsActive = true, Seq = 32 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Provider_CreatedDate", DBName = "Provider_CreatedDate", IsActive = true, Seq = 33 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Provider_ModifiedDate", DBName = "Provider_ModifiedDate", IsActive = true, Seq = 34 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Provider_UntilDate", DBName = "Provider_UntilDate", IsActive = true, Seq = 35 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Provider_FKAName", DBName = "Provider_FKAName", IsActive = true, Seq = 39 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Provider_LAName", DBName = "Provider_LAName", IsActive = true, Seq = 310 });
                _result.Add(new DynamicQueryFields { ColumnType = "List", CustomName = "Addresses", DBName = "Addresses", IsActive = true, Seq = 313 });
                _result.Add(new DynamicQueryFields { ColumnType = "List", CustomName = "Memberships", DBName = "Memberships", IsActive = true, Seq = 315 });
                _result.Add(new DynamicQueryFields { ColumnType = "List", CustomName = "Phones", DBName = "Phones", IsActive = true, Seq = 316 });
                _result.Add(new DynamicQueryFields { ColumnType = "List", CustomName = "Questions", DBName = "Questions", IsActive = true, Seq = 318 });
                _result.Add(new DynamicQueryFields { ColumnType = "List", CustomName = "ProfileDefinitions", DBName = "ProfileDefinitions", IsActive = true, Seq = 319 });

                //AddressList
                #region AddressList
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Addresses_AddressId", DBName = "Addresses_AddressId", IsActive = true, Seq = 313.1 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Addresses_AddressTypeId", DBName = "Addresses_AddressTypeId", IsActive = true, Seq = 313.2 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Addresses_AddressType", DBName = "Addresses_AddressType", IsActive = true, Seq = 313.3 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Addresses_Attention", DBName = "Addresses_Attention", IsActive = true, Seq = 313.4 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Addresses_Address", DBName = "Addresses_Address", IsActive = true, Seq = 313.5 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Addresses_AptOrSuite", DBName = "Addresses_AptOrSuite", IsActive = true, Seq = 313.6 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Addresses_PostalCode", DBName = "Addresses_PostalCode", IsActive = true, Seq = 313.7 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Addresses_City", DBName = "Addresses_City", IsActive = true, Seq = 313.8 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Addresses_State", DBName = "Addresses_State", IsActive = true, Seq = 313.9 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Addresses_CreatedDate", DBName = "Addresses_CreatedDate", IsActive = true, Seq = 313.13 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Addresses_ModifiedDate", DBName = "Addresses_ModifiedDate", IsActive = true, Seq = 313.14 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Addresses_UntilDate", DBName = "Addresses_UntilDate", IsActive = true, Seq = 313.15 });
                #endregion


                //Memberships
                #region Memberships
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Memberships_ProviderMembershipId", DBName = "Memberships_ProviderMembershipId", IsActive = true, Seq = 315.1 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Memberships_MembershipId", DBName = "Memberships_MembershipId", IsActive = true, Seq = 315.2 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Memberships_MembershipType", DBName = "Memberships_MembershipType", IsActive = true, Seq = 315.3 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Memberships_MembershipNumber", DBName = "Memberships_MembershipNumber", IsActive = true, Seq = 315.4 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Memberships_CreatedDate", DBName = "Memberships_CreatedDate", IsActive = true, Seq = 315.5 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Memberships_ModifiedDate", DBName = "Memberships_ModifiedDate", IsActive = true, Seq = 315.6 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Memberships_UntilDate", DBName = "Memberships_UntilDate", IsActive = true, Seq = 315.7 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Memberships_Issuer", DBName = "Memberships_Issuer", IsActive = true, Seq = 315.8 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Memberships_FullName", DBName = "Memberships_FullName", IsActive = true, Seq = 315.9 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Memberships_Abbreviation", DBName = "Memberships_Abbreviation", IsActive = true, Seq = 315.10 });
                #endregion


                //Phones
                #region Phones
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Phones_PhoneId", DBName = "Phones_PhoneId", IsActive = true, Seq = 316.1 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Phones_PhoneTypeId", DBName = "Phones_PhoneTypeId", IsActive = true, Seq = 316.2 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Phones_PhoneType", DBName = "Phones_PhoneType", IsActive = true, Seq = 316.3 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Phones_PhoneNumber", DBName = "Phones_PhoneNumber", IsActive = true, Seq = 316.4 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Phones_Extension", DBName = "Phones_Extension", IsActive = true, Seq = 316.5 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Phones_UntilDate", DBName = "Phones_UntilDate", IsActive = true, Seq = 316.6 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Phones_CreatedDate", DBName = "Phones_CreatedDate", IsActive = true, Seq = 316.7 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Phones_ModifiedDate", DBName = "Phones_ModifiedDate", IsActive = true, Seq = 316.8 });
                #endregion


                //Questions
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Questions_QuestionId", DBName = "Questions_QuestionId", IsActive = true, Seq = 318.1 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Questions_ProfileDefinitionId", DBName = "Questions_ProfileDefinitionId", IsActive = true, Seq = 318.2 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Questions_QuestionText", DBName = "Questions_QuestionText", IsActive = true, Seq = 318.5 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Questions_QuestionDescription", DBName = "Questions_QuestionDescription", IsActive = true, Seq = 318.6 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Questions_QuestionTypeId", DBName = "Questions_QuestionTypeId", IsActive = true, Seq = 318.7 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Questions_AllowsMultiSelect", DBName = "Questions_AllowsMultiSelect", IsActive = true, Seq = 318.8 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Questions_TextMaxLength", DBName = "Questions_TextMaxLength", IsActive = true, Seq = 318.9 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Questions_Required", DBName = "Questions_Required", IsActive = true, Seq = 318.10 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Questions_Active", DBName = "Questions_Active", IsActive = true, Seq = 318.11 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Questions_CreatedDate", DBName = "Questions_CreatedDate", IsActive = true, Seq = 318.12 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Questions_ModifiedDate", DBName = "Questions_ModifiedDate", IsActive = true, Seq = 318.13 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Questions_MinValue", DBName = "Questions_MinValue", IsActive = true, Seq = 318.14 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Questions_MaxValue", DBName = "Questions_MaxValue", IsActive = true, Seq = 318.15 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Questions_QuestionDisplayText", DBName = "Questions_QuestionDisplayText", IsActive = true, Seq = 318.16 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Questions_DisplayOrder", DBName = "Questions_DisplayOrder", IsActive = true, Seq = 318.17 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Questions_QuestionKey", DBName = "Questions_QuestionKey", IsActive = true, Seq = 318.18 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Questions_IsReadOnly", DBName = "Questions_IsReadOnly", IsActive = true, Seq = 318.19 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Questions_SNAP_PropertyName", DBName = "Questions_SNAP_PropertyName", IsActive = true, Seq = 318.20 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Questions_CareseekerDisplayText", DBName = "Questions_CareseekerDisplayText", IsActive = true, Seq = 318.21 });
                _result.Add(new DynamicQueryFields { ColumnType = "List", CustomName = "Questions_Answers", DBName = "Questions_Answers", IsActive = true, Seq = 318.91 });

                //Answers
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Answers_ProviderProfilePropertyId", DBName = "Answers_ProviderProfilePropertyId", IsActive = true, Seq = 318.911 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Answers_ProviderProfileId", DBName = "Answers_ProviderProfileId", IsActive = true, Seq = 318.912 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Answers_QuestionId", DBName = "Answers_QuestionId", IsActive = true, Seq = 318.913 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Answers_PropertyBool", DBName = "Answers_PropertyBool", IsActive = true, Seq = 318.914 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Answers_PropertyInt", DBName = "Answers_PropertyInt", IsActive = true, Seq = 318.915 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Answers_PropertyDateTime", DBName = "Answers_PropertyDateTime", IsActive = true, Seq = 318.916 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Answers_PropertyDecimal", DBName = "Answers_PropertyDecimal", IsActive = true, Seq = 318.917 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Answers_PropertyShortText", DBName = "Answers_PropertyShortText", IsActive = true, Seq = 318.918 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Answers_PropertyLongText", DBName = "Answers_PropertyLongText", IsActive = true, Seq = 318.919 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Answers_PropertyMultiOption", DBName = "Answers_PropertyMultiOption", IsActive = true, Seq = 318.9110 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Answers_CreatedDate", DBName = "Answers_CreatedDate", IsActive = true, Seq = 318.9111 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Answers_ModifiedDate", DBName = "Answers_ModifiedDate", IsActive = true, Seq = 318.9112 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "Answers_UntilDate", DBName = "Answers_UntilDate", IsActive = true, Seq = 318.9113 });

                //ProfileDefinition
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "ProfileDefinitions_ProfileDefinitionID", DBName = "ProfileDefinitions_ProfileDefinitionID", IsActive = true, Seq = 319.1 });
                _result.Add(new DynamicQueryFields { ColumnType = "Field", CustomName = "ProfileDefinitions_ProfileDefinitionName", DBName = "ProfileDefinitions_ProfileDefinitionName", IsActive = true, Seq = 319.2 });
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator GetDynamiColumnList", ex.Message);
            }
            // return Json(_result.OrderBy(e => e.Seq).ToList(), JsonRequestBehavior.AllowGet);
            return _result.OrderBy(e => e.Seq).ToList();
        }

        public JsonResult PrintTxt(string APIId)
        {
            string _result = string.Empty;
            try
            {
                _result += "hi \n This is My Code";
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator PrintTxt", ex.Message);
            }
            return Json(_result, JsonRequestBehavior.AllowGet);
        }

        #region Upload Logo
        /// <summary>
        /// Upload Logo
        /// </summary>
        [HttpPost]
        public JsonResult Upload()
        {
            string ImagePath = "";
            string Message = "";
            bool IsSuccess = false;
            try
            {
                for (var i = 0; i < Request.Files.Count; i++)
                {
                    var file = Request.Files[i];
                    if (file != null)
                    {
                        //Bitmap img = new Bitmap(file.InputStream);
                        //if (img.Width == 300 && img.Height == 200)
                        //{
                        if (!Directory.Exists(Server.MapPath("~/Upload/APILogo/")))
                        {
                            Directory.CreateDirectory(Server.MapPath("~/Upload/APILogo/"));
                        }
                        string FileSubPart = DateTime.Now.Ticks.ToString();
                        var path = Path.Combine(Server.MapPath("~/Upload/APILogo/"), FileSubPart + Path.GetExtension(file.FileName));
                        file.SaveAs(path);
                        ImagePath = "/Upload/APILogo/" + FileSubPart + Path.GetExtension(file.FileName);
                        IsSuccess = true;
                        Message = "Image uploaded successfully";
                        //}
                        //else
                        //{
                        //    ImagePath = "";
                        //    IsSuccess = false;
                        //    Message = "Required logo size is 300 x 200.";
                        //}
                    }
                }
            }
            catch (Exception ex)
            {
                ImagePath = "";
                IsSuccess = false;
                Message = ex.InnerException.Message;
            }
            return Json(new { ImagePath, IsSuccess, Message }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Custom Category
        public ActionResult GetCustomCategoryGroups(int apiId)
        {
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    var customCatGrpList = (from s in _cdb.ReferralCategories
                                            where s.ApiId == apiId
                                            select new APIReferralCategory
                                            {
                                                ReferralCategoryName = s.ReferralCategoryName,
                                                ReferralCategoryDescription = s.ReferralCategoryDescription,
                                                ReferralCategoryId = s.ReferralCategoryId,
                                                DisplayOrder = s.DisplayOrder,
                                                ColumnNumber = s.ColumnNumber
                                            }).ToList();

                    ViewBag.ApiCustomCategoryGroupList = customCatGrpList;

                    return PartialView("P_CustomCategoryGroup");
                }
                else
                {
                    return RedirectToAction("Login", "Login");
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator GetCustomCategoryGroups", ex.Message);
            }
            return View();
        }
        public JsonResult GetCategoryGroupById(int refCatId)
        {
            var catGroupData = new APIReferralCategory();
            try
            {
                catGroupData = _apiRepo.GetCategoryGroupById(refCatId);
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator GetCategoryGroupById", ex.Message);
            }
            return Json(new { catGroupData }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult SaveCategoryGroup(string groupName, string groupDescription, int displayOrder, int referralCategoryId, int apiId, int? columnNo)
        {
            bool saved = false;
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])) && !string.IsNullOrEmpty(groupName))
                {
                    saved = _apiRepo.SaveReferralCategory(groupName, groupDescription, displayOrder, referralCategoryId, apiId, columnNo);
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator SaveCategoryGroup", ex.Message);
            }
            return Json(new { saved }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult DeleteReferralCategory(int refcatId)
        {
            bool isDeleted = false;
            try
            {
                isDeleted = _apiRepo.DeleteReferralCategory(refcatId);
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator DeleteReferralCategory", ex.Message);
            }
            return Json(new { isDeleted }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetCustomCategories(int apiId)
        {
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    var apiCustomCategoryList = (from s in _cdb.ReferralTypes
                                                 join c in _cdb.ReferralCategories on s.ReferralCategoryId equals c.ReferralCategoryId
                                                 where s.ApiId == apiId
                                                 select new APIReferralType
                                                 {
                                                     ReferralTypeId = s.ReferralTypeId,
                                                     ReferralTypeName = s.ReferralTypeName,
                                                     ReferralCategoryName = c.ReferralCategoryName,
                                                     ReferralDescription = s.ReferralDescription,
                                                     ReferralCategoryId = s.ReferralCategoryId,
                                                     IsNSP = s.IsNSP,
                                                     DisplayOrder = s.DisplayOrder,
                                                     IsDisplay = s.IsDisplay
                                                 }).ToList();

                    ViewBag.APICustomCategoryList = apiCustomCategoryList;

                    var catGrpLst = _cdb.ReferralCategories.Where(r => r.ApiId == apiId).ToList();
                    ViewBag.CategoryGroupList = new SelectList(catGrpLst, "ReferralCategoryId", "ReferralCategoryName");

                    return PartialView("P_CustomCategory");
                }
                else
                {
                    return RedirectToAction("Login", "Login");
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator GetCustomCategories", ex.Message);
            }
            return View();
        }
        public JsonResult GetCustomCategoryById(int catId)
        {
            var catData = new APIReferralType();
            try
            {
                catData = _apiRepo.GetCustomCategoryById(catId);
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator GetCustomCategoryById", ex.Message);
            }
            return Json(new { catData }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult SaveCustomCategory(string name, string description, int displayOrder, int refCatId, int referralTypeId, int apiId, bool isNsp, bool isDisplay)
        {
            bool saved = false;
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])) && !string.IsNullOrEmpty(name))
                {
                    //var uId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                    saved = _apiRepo.SaveCustomCategory(name, description, displayOrder, refCatId, referralTypeId, apiId, isNsp, isDisplay);

                    //manulaRule = "<tr><td><input type=\"checkbox\" name=\"cmpRule\" id=\"chkRule_" + ruleGroup.GroupId + "\" title=\"" + ruleGroup.Name + "\" alt=\"" + ruleGroup.RuleIds + "\"></td><td>" + ruleGroup.Name + "</td><td>" + ruleGroup.Description + "</td><td style='text-align: center !important;'><a href='javascript:void(0);' onclick=DeleteRuleGroup('" + ruleGroup.GroupId + "')><i class='fa fa-trash-o red' aria-hidden='true' title='Delete'></i></a></td></tr>";
                    //manulaRule = "<tr id='rtId_" + data.ReferralTypeId + "'>";
                    //manulaRule += "<td>" + data.ReferralTypeName + "</td><td>" + data.ReferralCategoryName + "</td><td>" + data.ReferralDescription + "</td><td>" + data.DisplayOrder + "</td>";
                    //manulaRule += "<td style='text-align: center !important; '>";
                    //manulaRule += "<a href='javascript: void(0);' onclick=EditCategory('" + data.ReferralTypeId + "','" + data.ReferralCategoryId + "', '" + data.ReferralTypeName + "', '" + data.ReferralDescription.Replace(",", "-") + "', '" + data.IsNSP + "', '" + data.DisplayOrder + "')><i class='fa fa-edit green' aria-hidden='true' title='Edit'></i></a>";
                    //manulaRule += "<a href='javascript: void(0);' onclick=DeleteCategory('" + data.ReferralTypeId + "')><i class='fa fa-trash - o red' aria-hidden='true' title='Delete'></i></a>";
                    //manulaRule += "</td>";
                    //manulaRule += "</tr>";
                }
            }
            catch { }
            return Json(new { saved }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult DeleteCustomCategory(int catId)
        {
            bool isDeleted = false;
            try
            {
                isDeleted = _apiRepo.DeleteCustomCategory(catId);
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator DeleteCustomCategory", ex.Message);
            }
            return Json(new { isDeleted }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult CustomCategoryMapping(int apiId)
        {
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    int CustomerID = Convert.ToInt16(Session["CustomerID"]);
                    //var apiData = _apiRepo.GetAPIDataById(Convert.ToInt32(apiId));
                    var profileDefinidionList = _apiRepo.GetProfileList(CustomerID);
                    ViewBag.CatData = new SelectList(profileDefinidionList, "ID", "Name");

                    var catLst = _cdb.ReferralTypes.Where(r => r.ApiId == apiId).ToList();
                    ViewBag.CustomCategoryList = new SelectList(catLst, "ReferralTypeId", "ReferralTypeName", null);

                    return PartialView("P_CustomMapping");
                }
                else
                {
                    return RedirectToAction("Login", "Login");
                }
            }
            catch { }
            return View();
        }
        public JsonResult SaveCustomCategoryMapping(int apiId, int custCatId, List<int?> catIds)
        {
            bool isSaved = false;
            try
            {
                isSaved = _apiRepo.SaveCustomCategoryMapping(apiId, custCatId, catIds);
                if (isSaved)
                {
                    var mappedData = _cdb.ProfileMappings.Where(p => p.ApiId == apiId).Select(p => p.ProfileDefinitionId).ToList();
                    if (mappedData.Any())
                    {
                        catIds = mappedData;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator SaveCustomCategoryMapping", ex.Message);
            }
            return Json(new { isSaved, catIds }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetSelectedMapping(int apiId, int custCatId)
        {
            List<int?> catIds = null;
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    var mappedData = _cdb.ProfileMappings.Where(p => p.ApiId == apiId && p.ReferralTypeId == custCatId).Select(p => p.ProfileDefinitionId).ToList();
                    if (mappedData.Any())
                    {
                        catIds = mappedData;
                    }
                }
            }
            catch { }
            return Json(new { catIds }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetMappedApiCategory(int apiId)
        {
            List<int?> catIds = null;
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    var mappedData = _cdb.ProfileMappings.Where(p => p.ApiId == apiId).Select(p => p.ProfileDefinitionId).ToList();
                    if (mappedData.Any())
                    {
                        catIds = mappedData;
                    }
                }
            }
            catch { }
            return Json(new { catIds }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Portal CMS
        #region Upload Banner
        /// <summary>
        /// Upload Banner
        /// </summary>
        [HttpPost]
        public JsonResult UploadBanner()
        {
            string ImagePath = "";
            string Message = "";
            bool IsSuccess = false;
            try
            {
                for (var i = 0; i < Request.Files.Count; i++)
                {
                    var file = Request.Files[i];
                    if (file != null)
                    {
                        if (!Directory.Exists(Server.MapPath("~/Upload/PatientPortal/Banner/")))
                        {
                            Directory.CreateDirectory(Server.MapPath("~/Upload/PatientPortal/Banner/"));
                        }
                        string FileSubPart = DateTime.Now.Ticks.ToString();
                        var path = Path.Combine(Server.MapPath("~/Upload/PatientPortal/Banner/"), "PortalBanner_" + FileSubPart + Path.GetExtension(file.FileName));
                        file.SaveAs(path);
                        ImagePath = "/Upload/PatientPortal/Banner/" + "PortalBanner_" + FileSubPart + Path.GetExtension(file.FileName);
                        IsSuccess = true;
                        Message = "Image uploaded successfully";
                    }
                }
            }
            catch (Exception ex)
            {
                ImagePath = "";
                IsSuccess = false;
                Message = ex.InnerException.Message;
            }
            return Json(new { ImagePath, IsSuccess, Message }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Get Portal Bottom Images
        public ActionResult GetPortalBottomImages(int apiId, string type)
        {
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    var customCatGrpList = _cdb.WebPortalContents.Where(p => p.APIID == apiId && p.Content_Type == type && p.IsDelete == false).ToList();

                    ViewBag.PortalBottomImages = customCatGrpList;
                    ViewBag.ContentType = type;
                    return PartialView("P_PortalBottom");
                }
                else
                {
                    return RedirectToAction("Login", "Login");
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator GetCustomCategoryGroups", ex.Message);
            }
            return View();
        }
        #endregion

        #region Upload Portal Bottom
        /// <summary>
        /// Upload Banner
        /// </summary>
        [HttpPost]
        public JsonResult UploadPortalBottom()
        {
            string ImagePath = "";
            string Message = "";
            bool IsSuccess = false;
            try
            {
                string type = Request.Form["type"];
                for (var i = 0; i < Request.Files.Count; i++)
                {
                    var file = Request.Files[i];
                    if (file != null)
                    {
                        if (!Directory.Exists(Server.MapPath("~/Upload/PatientPortal/")))
                        {
                            Directory.CreateDirectory(Server.MapPath("~/Upload/PatientPortal/"));
                        }
                        string FileSubPart = DateTime.Now.Ticks.ToString();
                        var path = Path.Combine(Server.MapPath("~/Upload/PatientPortal/"), type + "_" + FileSubPart + Path.GetExtension(file.FileName));
                        file.SaveAs(path);
                        ImagePath = "/Upload/PatientPortal/" + type + "_" + FileSubPart + Path.GetExtension(file.FileName);
                        IsSuccess = true;
                        Message = "Image uploaded successfully";
                    }
                }
            }
            catch (Exception ex)
            {
                ImagePath = "";
                IsSuccess = false;
                Message = ex.InnerException.Message;
            }
            return Json(new { ImagePath, IsSuccess, Message }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        public JsonResult GetPortalBottomById(int contentId)
        {
            var portalContent = new WebPortalContent();
            try
            {
                portalContent = _apiRepo.GetPortalBottomById(contentId);
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator GetPortalBottomById", ex.Message);
            }
            return Json(new { portalContent }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SavePortalBottom(int contentId, int apiId, string title, string targetUrl, int sequence, string contentImage, string contentType)
        {
            bool saved = false;
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])) && !string.IsNullOrEmpty(title))
                {
                    saved = _apiRepo.SavePortalBottom(contentId, apiId, title, targetUrl, sequence, contentImage, contentType);
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator SavePortalBottom", ex.Message);
            }
            return Json(new { saved }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult DeletePortalBottom(int contentId)
        {
            bool isDeleted = false;
            try
            {
                isDeleted = _apiRepo.DeletePortalBottom(contentId);
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator DeletePortalBottom", ex.Message);
            }
            return Json(new { isDeleted }, JsonRequestBehavior.AllowGet);
        }

        public void BindFontFamily(string name)
        {
            var fontData = _cdb.FontFamilies.ToList().Select(e => new SelectListItem { Text = e.Name, Value = e.Name.ToString() }).ToList();
            if (string.IsNullOrEmpty(name))
            {
                ViewBag.FontFamilies = fontData;
            }
            else
            {
                ViewBag.FontFamilies = new SelectList(fontData, "Value", "Text", name.Trim());
            }
        }
        public void BindTimeZone()
        {
            var fontData = TimeZoneInfo.GetSystemTimeZones().Select(e => new SelectListItem { Text = e.Id, Value = e.Id }).ToList();

            ViewBag.TimeZoneList = fontData;

        }

        public void BindDefaultSortType(string sortType = "")
        {
            List<SelectListItem> defaultSortTypes = new List<SelectListItem>() {
                                            new SelectListItem {
                                                Text = "Best Match", Value = "Relevant-ASC"
                                            },
                                            new SelectListItem {
                                                Text = "Distance (closest first)", Value = "Distance-ASC"
                                            },
                                            new SelectListItem {
                                                Text = "Distance (farthest first)", Value = "Distance-DESC"
                                            },
                                            new SelectListItem {
                                                Text = "Name (a-z)", Value = "Name-ASC"
                                            },
                                            new SelectListItem {
                                                Text = "Name (z-a)", Value = "Name-DESC"
                                            }
                                        };
            if (!string.IsNullOrEmpty(sortType))
            {
                ViewBag.SortTypes = new SelectList(defaultSortTypes, "Value", "Text", sortType);
            }
            else
            {
                ViewBag.SortTypes = new SelectList(defaultSortTypes, "Value", "Text", "Distance-ASC");
            }
        }

        public void BindProviderIdType(string providerType = "")
        {
            List<SelectListItem> defaultProviderTypes = new List<SelectListItem>() {
                                            new SelectListItem {
                                                Text = "Default", Value = "Default"
                                            },
                                            new SelectListItem {
                                                Text = "Existing", Value = "Existing"
                                            },
                                            new SelectListItem {
                                                Text = "Series", Value = "Series"
                                            },
                                            new SelectListItem {
                                                Text = "Carelike Provider Id", Value = "Carelike"
                                            }
                                        };
            if (!string.IsNullOrEmpty(providerType))
            {
                ViewBag.ProviderTypes = new SelectList(defaultProviderTypes, "Value", "Text", providerType);
            }
            else
            {
                ViewBag.ProviderTypes = defaultProviderTypes;
            }
        }

        public void BindPortalDefaultSortDirection(string sortDirection = "")
        {
            List<SelectListItem> defaultSortDirections = new List<SelectListItem>() {
                                            new SelectListItem {
                                                Text = "Best Match", Value = "Relevant-ASC"
                                            },
                                            new SelectListItem {
                                                Text = "Distance (closest first)", Value = "Distance-ASC"
                                            },
                                            new SelectListItem {
                                                Text = "Distance (farthest first)", Value = "Distance-DESC"
                                            },
                                            new SelectListItem {
                                                Text = "Name (a-z)", Value = "Name-ASC"
                                            },
                                            new SelectListItem {
                                                Text = "Name (z-a)", Value = "Name-DESC"
                                            }
                                        };
            if (!string.IsNullOrEmpty(sortDirection))
            {
                ViewBag.SortDirections = new SelectList(defaultSortDirections, "Value", "Text", sortDirection);
            }
            else
            {
                ViewBag.SortDirections = new SelectList(defaultSortDirections, "Value", "Text", "Distance-ASC");
            }
        }
        #endregion

        #region Epic Filter
        public ActionResult EpicFilter(int? filterId, int apiId)
        {
            APIProviderLabel model = new APIProviderLabel();
            bool hasQuestions = false;
            ViewBag.HasQuestions = false;
            try
            {
                if (filterId == null)
                {
                    model.APIId = apiId;
                    BindQuestionList(0, apiId, 0);
                    BindQuestionRespponseList(0, 0);
                    BindColorName(apiId, "");
                    BindCategoryList(0, apiId);

                    hasQuestions = _apiRepo.HasMappedQuestionForApi(apiId);
                    ViewBag.HasQuestions = hasQuestions;
                }
                else
                {
                    var data = _cdb.APIProviderLabels.FirstOrDefault(m => m.APIId == apiId && m.ProviderLableID == filterId);
                    if (data != null)
                    {
                        BindQuestionList(data.QuestionId, apiId, data.CategoryId);
                        BindQuestionRespponseList(data.QuestionId, data.ResponseOptionId);
                        BindColorName(apiId, data.BackgroundColorName);
                        BindCategoryList(Convert.ToInt32(data.CategoryId), apiId);
                        hasQuestions = _apiRepo.HasMappedQuestionForApi(apiId);
                        ViewBag.HasQuestions = hasQuestions;
                        return PartialView("P_FilterForm", data);
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator EpicFilter", ex.Message);
            }
            return PartialView("P_FilterForm", model);
        }

        [HttpPost]
        public ActionResult EpicFilter(APIProviderLabel model)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var status = _apiRepo.SaveEpicFilter(model);
                if (status)
                {
                    ViewBag.SuccessMessage = "Epic Filter saved successfully. :)";
                }
                else
                {
                    ViewBag.ErrorMessage = "Please try again. :(";
                }
            }
            return PartialView("P_FilterList");
        }

        public void BindQuestionList(int? questionId, int apiId, int categoryId)
        {
            List<CategoryQiseQues> que = new List<CategoryQiseQues>();
            var questionList = _apiRepo.GetQuestionListByApiId(apiId, categoryId);

            //var questionList = (from q in _cdb.Questions
            //                             join ac in _cdb.APIQuestionMappings on q.QuestionId equals ac.QuestionId
            //                             where ac.APIId == apiId && !string.IsNullOrEmpty(q.QuestionText)
            //                             select new { q.QuestionId, q.QuestionText }).OrderBy(r => r.QuestionText).Distinct().ToList();

            if (questionId > 0)
            {
                ViewBag.QuestionId = new SelectList(questionList, "QuestionId", "QuestionText", questionId);
            }
            else
            {
                ViewBag.QuestionId = new SelectList(questionList, "QuestionId", "QuestionText");
            }
        }

        public void BindQuestionRespponseList(int? questionId, int? responseId)
        {
            var questionList = (from q in _cdb.Questions
                                join ro in _cdb.ResponseOptions on q.QuestionId equals ro.QuestionId
                                where q.QuestionId == questionId && !string.IsNullOrEmpty(ro.ResponseOptionText)
                                select new { ro.ResponseOptionId, ro.ResponseOptionText }).OrderBy(r => r.ResponseOptionText).Distinct().ToList();

            if (questionId > 0)
            {
                ViewBag.ResponseData = new SelectList(questionList, "ResponseOptionId", "ResponseOptionText", responseId);
            }
            else
            {
                ViewBag.ResponseData = new SelectList(questionList, "ResponseOptionId", "ResponseOptionText");
            }
        }

        public void BindColorName(int apiId, string name)
        {
            var colorData = _cdb.APIColorCodes.Where(c => c.APIID == apiId).ToList().Select(e => new SelectListItem { Text = e.ColorName, Value = e.ColorCode.ToString() }).ToList();
            if (string.IsNullOrEmpty(name))
            {
                ViewBag.BgColorName = colorData;
            }
            else
            {
                ViewBag.BgColorName = new SelectList(colorData, "Value", "Text", name.Trim());
            }
        }

        public ActionResult GetResponseList(int questionId)
        {
            var questionList = (from q in _cdb.Questions
                                join ro in _cdb.ResponseOptions on q.QuestionId equals ro.QuestionId
                                where q.QuestionId == questionId && !string.IsNullOrEmpty(ro.ResponseOptionText)
                                select new { ro.ResponseOptionId, ro.ResponseOptionText }).OrderBy(r => r.ResponseOptionText).Distinct().ToList();

            JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
            string result = javaScriptSerializer.Serialize(questionList);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult fnEpicFilterPaging()
        {
            string searchpara = Request.Params["sSearch"];
            string sortablecol = Request.Params["iSortCol_0"];
            string sortorder = Request.Params["sSortDir_0"];
            string iDisplayStartstr = Request.Params["iDisplayStart"];
            int iDisplayStart = Convert.ToInt16(iDisplayStartstr);
            string iDisplayLengthstr = Request.Params["iDisplayLength"];
            int iDisplayLength = Convert.ToInt16(iDisplayLengthstr);
            int apiId = 0;
            string id = Request.Params["apiId"].ToString();
            if (!string.IsNullOrEmpty(id))
            {
                apiId = Convert.ToInt32(id);
            }

            var model = _apiRepo.GetEpicFilterList(searchpara, sortablecol, sortorder, apiId).ToList();
            var _Data = model.Skip(iDisplayStart).Take(iDisplayLength).ToList();
            string[][] strarr = new string[_Data.Count()][];
            for (var i = 0; i < _Data.Count(); i++)
            {
                string[] subaray = new string[4];
                subaray[0] = _Data[i].Category;
                subaray[1] = _Data[i].QuestionText;
                subaray[2] = _Data[i].DisplayText;
                subaray[3] = "";
                subaray[3] += "<a class='btn ink-reaction btn-floating-action btn-sm btn-primary fa fa-edit' onclick=EditEpicFilter(" + _Data[i].ProviderLableID + "); title='Edit'></a>";
                subaray[3] += "   <a href='javascript:void(0);' class='btn ink-reaction btn-floating-action btn-sm btn-danger fa fa-trash' title='Delete' onclick=DeleteEpicFilter('" + _Data[i].ProviderLableID + "')></a>";

                strarr[i] = subaray;
            }
            return Json(new { sEcho = Request.Params["sEcho"], recordsTotal = model.Count().ToString(), recordsFiltered = model.Count().ToString(), iTotalRecords = model.Count().ToString(), iTotalDisplayRecords = model.Count().ToString(), aaData = strarr }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult UploadEpicFilterIcon()
        {
            string ImagePath = "";
            string Message = "";
            bool IsSuccess = false;
            try
            {
                for (var i = 0; i < Request.Files.Count; i++)
                {
                    var file = Request.Files[i];
                    if (file != null)
                    {
                        if (!Directory.Exists(Server.MapPath("~/Upload/EpicFilterIcon/")))
                        {
                            Directory.CreateDirectory(Server.MapPath("~/Upload/EpicFilterIcon/"));
                        }
                        string FileSubPart = DateTime.Now.Ticks.ToString();
                        var path = Path.Combine(Server.MapPath("~/Upload/EpicFilterIcon/"), FileSubPart + Path.GetExtension(file.FileName));
                        file.SaveAs(path);
                        ImagePath = "/Upload/EpicFilterIcon/" + FileSubPart + Path.GetExtension(file.FileName);
                        IsSuccess = true;
                        Message = "Image uploaded successfully";
                    }
                }
            }
            catch (Exception ex)
            {
                ImagePath = "";
                IsSuccess = false;
                Message = ex.InnerException.Message;
            }
            return Json(new { ImagePath, IsSuccess, Message }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult DeleteEpicFilter(int filterId)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var data = _apiRepo.DeleteEpicFilter(filterId);
                if (data)
                {
                    ViewBag.SuccessMessage = "Epic filter deleted successfully. :)";
                }
                else
                {
                    ViewBag.ErrorMessage = "Please try again. :(";
                }
            }
            return PartialView("P_FilterList");
        }

        public void BindCategoryList(int? categoryId, int apiId)
        {
            var profileDefinidionList = (from rm in _cdb.ProfileDefinitions
                                         join ac in _cdb.APICategories on rm.ProfileDefinitionId equals ac.ProfileDefinitionId
                                         where rm.IsCategory == true && !string.IsNullOrEmpty(rm.ProfileDefinitionName) && ac.APIId == apiId
                                         select new { rm.ProfileDefinitionId, rm.ProfileDefinitionName }).OrderBy(r => r.ProfileDefinitionName).Distinct().ToList();

            if (categoryId > 0)
            {
                ViewBag.CategoryData = new SelectList(profileDefinidionList, "ProfileDefinitionId", "ProfileDefinitionName", categoryId);
            }
            else
            {
                ViewBag.CategoryData = new SelectList(profileDefinidionList, "ProfileDefinitionId", "ProfileDefinitionName");
            }
        }

        public ActionResult GetQuestionList(int categoryId)
        {
            List<CategoryQiseQues> que = new List<CategoryQiseQues>();
            var questionList = _epicRepo.GetQuestionListByCategoryId(categoryId);

            JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
            string result = javaScriptSerializer.Serialize(questionList);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region PDF Section
        #region Upload Pdf Logos
        /// <summary>
        /// Upload Banner
        /// </summary>
        [HttpPost]
        public JsonResult UploadPdfImages()
        {
            string ImagePath = "";
            string Message = "";
            bool IsSuccess = false;
            try
            {
                for (var i = 0; i < Request.Files.Count; i++)
                {
                    var file = Request.Files[i];
                    var imageFor = Request.Params["imageFor"].ToString();
                    if (file != null)
                    {
                        if (!Directory.Exists(Server.MapPath("~/Upload/PatientPortal/PDF/")))
                        {
                            Directory.CreateDirectory(Server.MapPath("~/Upload/PatientPortal/PDF/"));
                        }
                        string FileSubPart = DateTime.Now.Ticks.ToString();
                        var path = Path.Combine(Server.MapPath("~/Upload/PatientPortal/PDF/"), "PDF_" + imageFor + "_" + FileSubPart + Path.GetExtension(file.FileName));
                        file.SaveAs(path);
                        ImagePath = "/Upload/PatientPortal/PDF/" + "PDF_" + imageFor + "_" + FileSubPart + Path.GetExtension(file.FileName);
                        IsSuccess = true;
                        Message = "Image uploaded successfully";
                    }
                }
            }
            catch (Exception ex)
            {
                ImagePath = "";
                IsSuccess = false;
                Message = ex.InnerException.Message;
            }
            return Json(new { ImagePath, IsSuccess, Message }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region PDF Question Mapping
        public ActionResult PdfQuestion(int? filterId, int apiId)
        {
            APIPDFQuestionMapping model = new APIPDFQuestionMapping();
            try
            {
                if (filterId == null)
                {
                    model.APIId = apiId;
                    BindQuestionList(0, apiId, 0);
                    BindCategoryList(0, apiId);
                }
                else
                {
                    var data = _cdb.APIPDFQuestionMappings.FirstOrDefault(m => m.APIId == apiId && m.APIPDFQuestionMapId == filterId);
                    if (data != null)
                    {
                        BindQuestionList(data.QuestionId, apiId, data.CategoryId);
                        BindCategoryList(Convert.ToInt32(data.CategoryId), apiId);
                        return PartialView("P_PdfQuesitonForm", data);
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator PdfQuestion", ex.Message);
            }
            return PartialView("P_PdfQuesitonForm", model);
        }

        [HttpPost]
        public ActionResult PdfQuestion(APIPDFQuestionMapping model)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var status = _apiRepo.SavePdfQuestion(model);
                if (status)
                {
                    ViewBag.SuccessMessage = "Question saved successfully. :)";
                }
                else
                {
                    ViewBag.ErrorMessage = "Please try again. :(";
                }
            }
            return PartialView("P_PdfQuesitonList");
        }

        public ActionResult DeletePdfQuestion(int filterId)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var data = _apiRepo.DeletePdfQuestion(filterId);
                if (data)
                {
                    ViewBag.SuccessMessage = "Question deleted successfully. :)";
                }
                else
                {
                    ViewBag.ErrorMessage = "Please try again. :(";
                }
            }
            return PartialView("P_PdfQuesitonList");
        }

        public JsonResult fnPdfQuestionPaging()
        {
            string searchpara = Request.Params["sSearch"];
            string sortablecol = Request.Params["iSortCol_0"];
            string sortorder = Request.Params["sSortDir_0"];
            string iDisplayStartstr = Request.Params["iDisplayStart"];
            int iDisplayStart = Convert.ToInt16(iDisplayStartstr);
            string iDisplayLengthstr = Request.Params["iDisplayLength"];
            int iDisplayLength = Convert.ToInt16(iDisplayLengthstr);
            int apiId = 0;
            string id = Request.Params["apiId"].ToString();
            if (!string.IsNullOrEmpty(id))
            {
                apiId = Convert.ToInt32(id);
            }

            var model = _apiRepo.GetPefQuestionList(searchpara, sortablecol, sortorder, apiId).ToList();
            var _Data = model.Skip(iDisplayStart).Take(iDisplayLength).ToList();
            string[][] strarr = new string[_Data.Count()][];
            for (var i = 0; i < _Data.Count(); i++)
            {
                string[] subaray = new string[4];
                subaray[0] = _Data[i].Category;
                subaray[1] = _Data[i].QuestionText;
                subaray[2] = Convert.ToString(_Data[i].DisplayOrder);
                subaray[3] = "";
                subaray[3] += "<a class='btn ink-reaction btn-floating-action btn-sm btn-primary fa fa-edit' onclick=EditPdfQuestion(" + _Data[i].APIPDFQuestionMapId + "); title='Edit'></a>";
                subaray[3] += "   <a href='javascript:void(0);' class='btn ink-reaction btn-floating-action btn-sm btn-danger fa fa-trash' title='Delete' onclick=DeletePdfQuestion('" + _Data[i].APIPDFQuestionMapId + "')></a>";

                strarr[i] = subaray;
            }
            return Json(new { sEcho = Request.Params["sEcho"], recordsTotal = model.Count().ToString(), recordsFiltered = model.Count().ToString(), iTotalRecords = model.Count().ToString(), iTotalDisplayRecords = model.Count().ToString(), aaData = strarr }, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #endregion

        #region Upload Registration Page Logo
        /// <summary>
        /// UploadRegistrationPageLogo
        /// </summary>
        [HttpPost]
        public JsonResult UploadRegistrationPageLogo()
        {
            string ImagePath = "";
            string Message = "";
            bool IsSuccess = false;
            try
            {
                for (var i = 0; i < Request.Files.Count; i++)
                {
                    var file = Request.Files[i];
                    if (file != null)
                    {
                        //Bitmap img = new Bitmap(file.InputStream);
                        //if (img.Width == 300 && img.Height == 200)
                        //{
                        if (!Directory.Exists(Server.MapPath("~/Upload/APILogo/")))
                        {
                            Directory.CreateDirectory(Server.MapPath("~/Upload/APILogo/"));
                        }
                        string FileSubPart = DateTime.Now.Ticks.ToString();
                        var path = Path.Combine(Server.MapPath("~/Upload/APILogo/"), FileSubPart + Path.GetExtension(file.FileName));
                        file.SaveAs(path);
                        ImagePath = "/Upload/APILogo/" + FileSubPart + Path.GetExtension(file.FileName);
                        IsSuccess = true;
                        Message = "Image uploaded successfully";
                        //}
                        //else
                        //{
                        //    ImagePath = "";
                        //    IsSuccess = false;
                        //    Message = "Required logo size is 300 x 200.";
                        //}
                    }
                }
            }
            catch (Exception ex)
            {
                ImagePath = "";
                IsSuccess = false;
                Message = ex.InnerException.Message;
            }
            return Json(new { ImagePath, IsSuccess, Message }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Portal Menu
        public ActionResult GetPortalMenus(int apiId)
        {
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    var apiMenuList = _cdb.APIMenus.Where(s => s.APIId == apiId).ToList();
                    ViewBag.ApiPortalMenuList = apiMenuList;
                    return PartialView("P_PortalMenu");
                }
                else
                {
                    return RedirectToAction("Login", "Login");
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator GetPortalMenus", ex.Message);
            }
            return View();
        }
        public JsonResult GetPortalMenuById(int menuId)
        {
            var portalMenuData = new APIMenu();
            try
            {
                portalMenuData = _apiRepo.GetPortalMenuById(menuId);
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator GetPortalMenuById", ex.Message);
            }
            return Json(new { portalMenuData }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult SavePortalMenu(string menuName, int displayOrder, int menuId, int apiId)
        {
            bool saved = false;
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])) && !string.IsNullOrEmpty(menuName))
                {
                    saved = _apiRepo.SavePortalMenu(menuName, displayOrder, menuId, apiId);
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator SavePortalMenu", ex.Message);
            }
            return Json(new { saved }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult DeletePortalMenu(int menuId)
        {
            bool isDeleted = false;
            try
            {
                isDeleted = _apiRepo.DeletePortalMenu(menuId);
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator DeletePortalMenu", ex.Message);
            }
            return Json(new { isDeleted }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetPortalMenuList(int apiId)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var apiMenuList = _cdb.APIMenus.Where(s => s.APIId == apiId).ToList();
                ViewBag.ApiPortalMenuList = apiMenuList;
                return PartialView("P_MenuList");
            }
            else
            {
                return RedirectToAction("Login", "Login");
            }
        }
        #endregion

        #region Portal SubMenu
        public ActionResult GetPortalSubMenus(int apiId)
        {
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    var apiMenuList = (from s in _cdb.APISubMenus
                                       join c in _cdb.APIMenus on s.MenuID equals c.MenuID
                                       where c.APIId == apiId
                                       select new APISubMenuModel
                                       {
                                           SubMenuID = s.SubMenuID,
                                           SubMenuName = s.SubMenuName,
                                           MenuName = c.MenuName,
                                           SubMenuUrl = s.SubMenuUrl,
                                           DisplayOrder = s.DisplayOrder,
                                           VisibleInMenu = s.VisibleInMenu
                                       }).ToList();

                    ViewBag.ApiPortalSubMenuList = apiMenuList;

                    var subMenuList = _cdb.APIMenus.Where(r => r.APIId == apiId).ToList();
                    ViewBag.PortalMenuList = new SelectList(subMenuList, "MenuID", "MenuName");

                    return PartialView("P_PortalSubMenu");
                }
                else
                {
                    return RedirectToAction("Login", "Login");
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator GetPortalSubMenus", ex.Message);
            }
            return View();
        }
        public JsonResult GetPortalSubMenuById(int menuId, int apiId)
        {
            var portalMenuData = new APISubMenu();
            try
            {
                portalMenuData = _apiRepo.GetPortalSubMenuById(menuId);

                var subMenuList = _cdb.APIMenus.Where(r => r.APIId == apiId).ToList();
                if (portalMenuData != null)
                {
                    ViewBag.PortalMenuList = new SelectList(subMenuList, "MenuID", "MenuName", portalMenuData.MenuID);
                }
                else
                {
                    ViewBag.PortalMenuList = new SelectList(subMenuList, "MenuID", "MenuName");
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator GetPortalSubMenuById", ex.Message);
            }
            return Json(new { portalMenuData }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult SavePortalSubMenu(string menuName, string menuUrl, int displayOrder, int menuId, int subMenuId, bool isDisplay)
        {
            bool saved = false;
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])) && !string.IsNullOrEmpty(menuName))
                {
                    saved = _apiRepo.SavePortalSubMenu(menuName, menuUrl, displayOrder, menuId, subMenuId, isDisplay);
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator SavePortalSubMenu", ex.Message);
            }
            return Json(new { saved }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult DeletePortalSubMenu(int menuId)
        {
            bool isDeleted = false;
            try
            {
                isDeleted = _apiRepo.DeletePortalSubMenu(menuId);
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator DeletePortalSubMenu", ex.Message);
            }
            return Json(new { isDeleted }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetPortalSubMenuList(int apiId)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var apiMenuList = (from s in _cdb.APISubMenus
                                   join c in _cdb.APIMenus on s.MenuID equals c.MenuID
                                   where c.APIId == apiId
                                   select new APISubMenuModel
                                   {
                                       SubMenuID = s.SubMenuID,
                                       SubMenuName = s.SubMenuName,
                                       MenuName = c.MenuName,
                                       SubMenuUrl = s.SubMenuUrl,
                                       DisplayOrder = s.DisplayOrder,
                                       VisibleInMenu = s.VisibleInMenu
                                   }).ToList();

                ViewBag.ApiPortalSubMenuList = apiMenuList;
                return PartialView("P_SubMenuList");
            }
            else
            {
                return RedirectToAction("Login", "Login");
            }
        }
        #endregion

        #region Portal Distance
        public ActionResult GetDistances(int apiId)
        {
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    var apiDistanceList = _cdb.APIDistances.Where(s => s.APIId == apiId).ToList();
                    ViewBag.ApiDistanceList = apiDistanceList;
                    return PartialView("P_ApiDistances");
                }
                else
                {
                    return RedirectToAction("Login", "Login");
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator GetDistances", ex.Message);
            }
            return View();
        }
        public JsonResult GetDistanceById(int distanceId)
        {
            var portalDistanceData = new APIDistance();
            try
            {
                portalDistanceData = _apiRepo.GetDistanceById(distanceId);
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator GetDistanceById", ex.Message);
            }
            return Json(new { portalDistanceData }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult SaveDistance(int distance, bool isActive, int distanceId, int apiId, bool isDefault)
        {
            bool saved = false;
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                try
                {
                    if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])) && distance > 0)
                    {
                        saved = _apiRepo.SaveDistance(distance, isActive, distanceId, apiId, isDefault);
                    }
                }
                catch (Exception ex)
                {
                    LogFile.AddException("APIGenerator SaveDistance", ex.Message);
                }
            }
            return Json(new { saved }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult DeleteDistance(int distanceId)
        {
            bool isDeleted = false;
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                try
                {
                    isDeleted = _apiRepo.DeleteDistance(distanceId);
                }
                catch (Exception ex)
                {
                    LogFile.AddException("APIGenerator DeleteDistance", ex.Message);
                }
            }
            return Json(new { isDeleted }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetDistanceList(int apiId)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var apiDistanceList = _cdb.APIDistances.Where(s => s.APIId == apiId).ToList();
                ViewBag.ApiDistanceList = apiDistanceList;
                return PartialView("P_DistanceList");
            }
            else
            {
                return RedirectToAction("Login", "Login");
            }
        }
        public JsonResult SetDefaultDistance(int distanceId)
        {
            bool isUpdated = false;
            try
            {
                isUpdated = _apiRepo.SetDefaultDistance(Convert.ToInt32(distanceId));
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator SetDefaultDistance", ex.Message);
            }
            return Json(new { isUpdated }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Portal Email
        public ActionResult GetPortalEmails(int apiId)
        {
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    var apiEmailList = _cdb.APIEmails.Where(s => s.APIId == apiId).ToList();
                    ViewBag.ApiPortalEmailList = apiEmailList;
                    return PartialView("P_PortalEmail");
                }
                else
                {
                    return RedirectToAction("Login", "Login");
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator GetPortalEmails", ex.Message);
            }
            return View();
        }
        public JsonResult GetPortalEmailById(int emailId)
        {
            var portalEmailData = new APIEmail();
            try
            {
                portalEmailData = _apiRepo.GetPortalEmailById(emailId);
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator GetPortalEmailById", ex.Message);
            }
            return Json(new { portalEmailData }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [ValidateInput(false)]
        public JsonResult SavePortalEmail(APIEmail emailModel)
        {
            bool saved = false;
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])) && !string.IsNullOrEmpty(emailModel.Subject))
                {
                    saved = _apiRepo.SavePortalEmail(emailModel);
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator SavePortalEmail", ex.Message);
            }
            return Json(new { saved }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult DeletePortalEmail(int emailId)
        {
            bool isDeleted = false;
            try
            {
                isDeleted = _apiRepo.DeletePortalEmail(emailId);
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator DeletePortalEmail", ex.Message);
            }
            return Json(new { isDeleted }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetPortalEmailList(int apiId)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var apiEmailList = _cdb.APIEmails.Where(s => s.APIId == apiId).ToList();
                ViewBag.ApiPortalEmailList = apiEmailList;
                return PartialView("P_EmailList");
            }
            else
            {
                return RedirectToAction("Login", "Login");
            }
        }
        #endregion

        #region Portal Restricted Providers
        public ActionResult GetPortalRestrictedProviders(int apiId)
        {
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    List<APIRestrictedProviderModel> providerList = new List<APIRestrictedProviderModel>();
                    providerList = (from s in _cdb.APIRestrictedProviders
                                    join pd in _cdb.ProfileDefinitions on s.ProfileDefinitionId equals pd.ProfileDefinitionId
                                    where s.APIId == apiId && s.IsActive
                                    select new APIRestrictedProviderModel
                                    {
                                        APIRestrictedProviderId = s.APIRestrictedProviderId,
                                        DBAName = s.DBAName,
                                        ProfileDefinitionName = pd.ProfileDefinitionName,
                                        IsActive = s.IsActive
                                    }).ToList();
                    ViewBag.ApiPortalRestrictedProviderList = providerList.ToList();

                    var categoryList = _apiRepo.GetCategoryList(apiId);
                    ViewBag.CategoryList = new SelectList(categoryList, "Id", "Name");
                    return PartialView("P_PortalRestrictedProvider");
                }
                else
                {
                    return RedirectToAction("Login", "Login");
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator GetPortalRestrictedProviders", ex.Message);
            }
            return View();
        }
        public JsonResult GetPortalRestrictedProviderById(int porviderId, int apiId)
        {
            var portalRestrictedProviderData = new APIRestrictedProvider();
            try
            {
                portalRestrictedProviderData = _apiRepo.GetPortalRestrictedProviderById(porviderId);

                var providerList = _apiRepo.GetCategoryList(apiId);
                if (portalRestrictedProviderData != null)
                {
                    ViewBag.CategoryList = new SelectList(providerList, "Id", "Name", portalRestrictedProviderData.ProfileDefinitionId);
                }
                else
                {
                    ViewBag.CategoryList = new SelectList(providerList, "Id", "Name");
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator GetPortalRestrictedProviderById", ex.Message);
            }
            return Json(new { portalRestrictedProviderData }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult SavePortalRestrictedProvider(string providerName, int categoryId, bool isActive, int porviderId, int apiId)
        {
            bool saved = false;
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])) && !string.IsNullOrEmpty(providerName))
                {
                    saved = _apiRepo.SavePortalRestrictedProviders(providerName, categoryId, isActive, porviderId, apiId);
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator SavePortalRestrictedProvider", ex.Message);
            }
            return Json(new { saved }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult DeletePortalRestrictedProvider(int porviderId)
        {
            bool isDeleted = false;
            try
            {
                isDeleted = _apiRepo.DeletePortalRestrictedProvider(porviderId);
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator DeletePortalRestrictedProvider", ex.Message);
            }
            return Json(new { isDeleted }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetPortalRestrictedProviderList(int apiId)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                //var providerList = _cdb.APIRestrictedProviders.Where(s => s.APIId == apiId).ToList();
                List<APIRestrictedProviderModel> providerList = new List<APIRestrictedProviderModel>();
                providerList = (from s in _cdb.APIRestrictedProviders
                                join pd in _cdb.ProfileDefinitions on s.ProfileDefinitionId equals pd.ProfileDefinitionId
                                where s.APIId == apiId && s.IsActive
                                select new APIRestrictedProviderModel
                                {
                                    APIRestrictedProviderId = s.APIRestrictedProviderId,
                                    DBAName = s.DBAName,
                                    ProfileDefinitionName = pd.ProfileDefinitionName,
                                    IsActive = s.IsActive
                                }).ToList();
                ViewBag.ApiPortalRestrictedProviderList = providerList.ToList();
                return PartialView("P_RestrictedProviderList");
            }
            else
            {
                return RedirectToAction("Login", "Login");
            }
        }
        #endregion

        #region Filter Question
        public ActionResult GetFilterQuestions(int apiId)
        {
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    var apiFilterList = (from s in _cdb.APIFilterMappings
                                         join q in _cdb.Questions on s.QuestionId equals q.QuestionId
                                         join p in _cdb.ProfileDefinitions on q.ProfileDefinitionId equals p.ProfileDefinitionId
                                         where s.APIId == apiId
                                         select new APIFilterQuestionModel
                                         {
                                             FilterMappingID = s.FilterMappingID,
                                             APIId = s.APIId,
                                             QuestionId = q.QuestionId,
                                             QuestionText = p.ProfileDefinitionName + " - " + q.QuestionText
                                         }).ToList();

                    ViewBag.ApiFilterQuestionList = apiFilterList;

                    var questionList = (from q in _cdb.Questions
                                        join p in _cdb.ProfileDefinitions on q.ProfileDefinitionId equals p.ProfileDefinitionId
                                        where q.IsFilterQuestion
                                        select new APIFilterQuestionModel
                                        {
                                            QuestionId = q.QuestionId,
                                            QuestionText = p.ProfileDefinitionName + " - " + q.QuestionText
                                        }).ToList();

                    ViewBag.FilterQuestionList = new SelectList(questionList, "QuestionId", "QuestionText");

                    return PartialView("P_FilterQuestion");
                }
                else
                {
                    return RedirectToAction("Login", "Login");
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator GetFilterQuestions", ex.Message);
            }
            return View();
        }
        public JsonResult GetFilterQuestionById(int mappingId)
        {
            var mappingData = new APIFilterMapping();
            try
            {
                mappingData = _apiRepo.GetFilterQuestionById(mappingId);

                var questionList = (from q in _cdb.Questions
                                    join p in _cdb.ProfileDefinitions on q.ProfileDefinitionId equals p.ProfileDefinitionId
                                    where q.IsFilterQuestion
                                    select new APIFilterQuestionModel
                                    {
                                        QuestionId = q.QuestionId,
                                        QuestionText = p.ProfileDefinitionName + " - " + q.QuestionText
                                    }).ToList();
                if (mappingData != null)
                {
                    ViewBag.FilterQuestionList = new SelectList(questionList, "QuestionId", "QuestionText", mappingData.QuestionId);
                }
                else
                {
                    ViewBag.FilterQuestionList = new SelectList(questionList, "QuestionId", "QuestionText");
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator GetFilterQuestionById", ex.Message);
            }
            return Json(new { mappingData }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult SaveFilterQuestion(int apiId, int questionId, int mappingId)
        {
            bool saved = false;
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])) && questionId > 0)
                {
                    saved = _apiRepo.SaveFilterQuestion(apiId, questionId, mappingId);
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator SaveFilterQuestion", ex.Message);
            }
            return Json(new { saved }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult DeleteFilterQuestion(int mappingId)
        {
            bool isDeleted = false;
            try
            {
                isDeleted = _apiRepo.DeleteFilterQuestion(mappingId);
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator DeleteFilterQuestion", ex.Message);
            }
            return Json(new { isDeleted }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetFilterQuestionList(int apiId)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var mappingList = (from s in _cdb.APIFilterMappings
                                   join q in _cdb.Questions on s.QuestionId equals q.QuestionId
                                   join p in _cdb.ProfileDefinitions on q.ProfileDefinitionId equals p.ProfileDefinitionId
                                   where s.APIId == apiId
                                   select new APIFilterQuestionModel
                                   {
                                       FilterMappingID = s.FilterMappingID,
                                       APIId = s.APIId,
                                       QuestionId = q.QuestionId,
                                       QuestionText = p.ProfileDefinitionName + " - " + q.QuestionText
                                   }).ToList();

                ViewBag.ApiFilterQuestionList = mappingList;

                return PartialView("P_FilterQuestionList");
            }
            else
            {
                return RedirectToAction("Login", "Login");
            }
        }
        #endregion

        public JsonResult MappedQuestionForApi(int apiId)
        {
            bool hasQuestions = false;
            try
            {
                hasQuestions = _apiRepo.HasMappedQuestionForApi(apiId);
            }
            catch (Exception ex)
            {
                LogFile.AddException("APIGenerator MappedQuestionForApi", ex.Message);
            }
            return Json(new { hasQuestions }, JsonRequestBehavior.AllowGet);
        }

        #region Advertise Section
        #region Upload Banner Images
        /// <summary>
        /// Upload Banner
        /// </summary>
        [HttpPost]
        public JsonResult UploadBannerImages()
        {
            string ImagePath = "";
            string Message = "";
            bool IsSuccess = false;
            try
            {
                for (var i = 0; i < Request.Files.Count; i++)
                {
                    var file = Request.Files[i];
                    var imageFor = Request.Params["imageFor"].ToString();
                    if (file != null)
                    {
                        if (!Directory.Exists(Server.MapPath("~/Content/Banner/")))
                        {
                            Directory.CreateDirectory(Server.MapPath("~/Content/Banner/"));
                        }
                        string FileSubPart = DateTime.Now.Ticks.ToString();
                        var path = Path.Combine(Server.MapPath("~/Content/Banner/"), "Banner_" + imageFor + "_" + FileSubPart + Path.GetExtension(file.FileName));
                        file.SaveAs(path);
                        ImagePath = "/Content/Banner/" + "Banner_" + imageFor + "_" + FileSubPart + Path.GetExtension(file.FileName);
                        IsSuccess = true;
                        Message = "Image uploaded successfully";
                    }
                }
            }
            catch (Exception ex)
            {
                ImagePath = "";
                IsSuccess = false;
                Message = ex.InnerException.Message;
            }
            return Json(new { ImagePath, IsSuccess, Message }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult SaveBanner()
        {
            //Request.Form["FirstPageBannerName"].ToString()
            //Request.Files["FirstPageBanner"]
            var file = Request.Files["FirstPageBanner"];
            string ImagePath = "";
            var fileSecond = Request.Files["SecondPageBanner"];
            string ImagePathSecond = "";
            if (file != null)
            {
                if (!Directory.Exists(Server.MapPath("~/Upload/PatientPortal/Banner/")))
                {
                    Directory.CreateDirectory(Server.MapPath("~/Upload/PatientPortal/Banner/"));
                }
                string FileSubPart = DateTime.Now.Ticks.ToString();
                var path = Path.Combine(Server.MapPath("~/Upload/PatientPortal/Banner/"), "PortalBanner_" + FileSubPart + Path.GetExtension(file.FileName));
                file.SaveAs(path);
                ImagePath = "/Upload/PatientPortal/Banner/" + "PortalBanner_" + FileSubPart + Path.GetExtension(file.FileName);

            }
            if (fileSecond != null)
            {
                if (!Directory.Exists(Server.MapPath("~/Upload/PatientPortal/Banner/")))
                {
                    Directory.CreateDirectory(Server.MapPath("~/Upload/PatientPortal/Banner/"));
                }
                string FileSubPart = DateTime.Now.Ticks.ToString();
                var path = Path.Combine(Server.MapPath("~/Upload/PatientPortal/Banner/"), "PortalBanner_" + FileSubPart + Path.GetExtension(fileSecond.FileName));
                fileSecond.SaveAs(path);
                ImagePathSecond = "/Upload/PatientPortal/Banner/" + "PortalBanner_" + FileSubPart + Path.GetExtension(fileSecond.FileName);

            }
            var dt = DateTime.ParseExact(Request.Form["ExpiryDate"].ToString(), "MM/dd/yyyy HH:mm", new System.Globalization.CultureInfo("en-US"), System.Globalization.DateTimeStyles.None);
            var sdt = DateTime.ParseExact(Request.Form["StartDate"].ToString(), "MM/dd/yyyy HH:mm", new System.Globalization.CultureInfo("en-US"), System.Globalization.DateTimeStyles.None);

            BannerAd bannerAd = new BannerAd()
            {
                APIId = Convert.ToInt32(Request.Form["APIId"].ToString()),
                ExpiryDate = dt,
                StartDate = sdt,
                FirstPageBanner = !string.IsNullOrEmpty(ImagePath) ? Request.Url.AbsoluteUri.Replace(Request.Url.AbsolutePath, "") + ImagePath : Request.Form["FirstPageBannerUrlstr"].ToString(),
                FirstPageBannerName = Request.Form["FirstPageBannerName"].ToString(),
                FirstPageBannerURL = Request.Form["FirstPageBannerURL"].ToString(),
                IsActive = true,
                SecondPageBanner = !string.IsNullOrEmpty(ImagePathSecond) ?Request.Url.AbsoluteUri.Replace(Request.Url.AbsolutePath, "") + ImagePathSecond : Request.Form["SecondPageBannerUrlstr"].ToString(),
                SecondPageBannerName = Request.Form["SecondPageBannerName"].ToString(),
                SecondPageBannerURL = Request.Form["SecondPageBannerURL"].ToString(),
                Type = Request.Form["Type"].ToString(),
                Name = Request.Form["BannerName"].ToString(),
                TimeZone = Request.Form["TimeZone"].ToString(),
                Id = Convert.ToInt32(Request.Form["BannerId"].ToString())
            };
            int Id = _bannerRepo.SaveBanner(bannerAd);
            _bannerRepo.SaveBannerState(Convert.ToString(Request.Form["StateList"]), Id);
            return Json(new { });
        }

        public JsonResult FnPagingBanner()
        {
            var searchpara = Request.Params["sSearch"];
            var sortablecol = Request.Params["iSortCol_0"];
            var sortorder = Request.Params["sSortDir_0"];
            var iDisplayStartstr = Request.Params["iDisplayStart"];
            int iDisplayStart = Convert.ToInt16(iDisplayStartstr);
            var iDisplayLengthstr = Request.Params["iDisplayLength"];
            int iDisplayLength = Convert.ToInt16(iDisplayLengthstr);

            int APIId = Convert.ToInt32(Request.Params["APIId"]);
            var count = "0";
            var model = _cdb.BannerAds.Where(e => e.APIId == APIId ).ToList();
            count = model.Count().ToString();
            model = model.Skip(iDisplayStart).Take(iDisplayLength).ToList();

            //if (!string.IsNullOrEmpty(searchpara))
            //{
            //    model = model.Where(e => e.Name.ToLower().Contains(searchpara.ToLower()) || e.Description.ToLower().Contains(searchpara.ToLower())).ToList();
            //}

            switch (sortorder)
            {
                case "asc":
                    switch (sortablecol)
                    {
                        case "0":
                            model = model.OrderBy(e => e.Name).ToList();
                            break;
                        case "1":
                            model = model.OrderBy(e => e.StartDate).ToList();
                            break;
                        case "2":
                            model = model.OrderBy(e => e.TimeZone).ToList();
                            break;
                    }
                    break;

                case "desc":
                    switch (sortablecol)
                    {
                        case "0":
                            model = model.OrderByDescending(e => e.Name).ToList();
                            break;
                        case "1":
                            model = model.OrderByDescending(e => e.StartDate).ToList();
                            break;
                        case "2":
                            model = model.OrderByDescending(e => e.TimeZone).ToList();
                            break;
                    }
                    break;
            }


            var data = model.ToList();
            var BannerClick = _cdb.BannerClickCounts.ToList();

            var strarr = new string[data.Count][];
            for (var i = 0; i < data.Count; i++)
            {

                var subaray = new string[6];
                //subaray[0] = "<div class='checkbox checkbox-inline checkbox-styled'><label><input type='checkbox' id='chk_" + data[i].APIId + "' name='chk_" + data[i].APIId + "' value='' class='chk_checkbox'> <span>&nbsp;</span></label> </div>";
                subaray[0] = data[i].Name;
                subaray[1] = data[i].StartDate != null ? Convert.ToDateTime(data[i].StartDate).ToString("MM/dd/yyyy") : "";
                subaray[2] = data[i].TimeZone;
                subaray[3] = "<a href='javascript:void(0);' onclick=BannerClick('" + data[i].Id +
                             "') class='btn ink-reaction btn-raised btn-sm btn-info'>" + BannerClick.Where(e => e.BannerAdsId == data[i].Id).Count() + "</a>";
                if (data[i].IsActive)
                {
                    subaray[4] = "<a href='javascript:void(0);' onclick=SetActiveDeactive('" + data[i].Id +
                                 "','Y') class='btn ink-reaction btn-raised btn-sm btn-success'>Yes</a>";
                }
                else
                {
                    subaray[4] = "<a href='javascript:void(0);' onclick=SetActiveDeactive('" + data[i].Id +
                                 "','N') class='btn ink-reaction btn-raised btn-sm btn-danger'>No</a>";
                }

                subaray[5] = "<a href='javascript:void(0);' onclick=EditBanner('" + data[i].Id +
                             "') class='btn ink-reaction btn-raised btn-sm btn-success'><i class=\"fa fa-edit\"></i></a>";
                subaray[5] += "&nbsp; | &nbsp; <a href='javascript:void(0);' onclick=DeleteBanner('" + data[i].Id +
                             "') class='btn ink-reaction btn-raised btn-sm btn-success'><i class=\"fa fa-trash\"></i></a>";
                //if (data[i].IsActive)
                //{
                //    subaray[2] = "<a href='javascript:void(0);' onclick=SetActiveDeactive('" + data[i].APIId +
                //                 "','Y') class='btn ink-reaction btn-raised btn-sm btn-success'>Yes</a>";
                //}
                //else
                //{
                //    subaray[2] = "<a href='javascript:void(0);' onclick=SetActiveDeactive('" + data[i].APIId +
                //                 "','N') class='btn ink-reaction btn-raised btn-sm btn-danger'>No</a>";
                //}

                //subaray[4] = "";
                //if (ViewBag.RightEdit == "True")
                //{
                //    subaray[4] += "<a class='btn ink-reaction btn-floating-action btn-sm btn-primary fa fa-edit' data-ajax-complete='showEdit();scrolltop();' data-ajax='true' data-ajax-method='GET' data-ajax-mode='replace' data-ajax-update='#P_Main' href='/APIGenerator/Index?apiId=" + data[i].APIId + "' title='Edit'></a>";
                //}

                //if (ViewBag.RightDelete == "True")
                //{
                //    subaray[4] += "   <a href='javascript:void(0);' class='btn ink-reaction btn-floating-action btn-sm btn-danger fa fa-trash' title='Delete' onclick=DeleteAPI('" + data[i].APIId + "')></a>";
                //}

                strarr[i] = subaray;
            }

            return Json(new { sEcho = Request.Params["sEcho"], recordsTotal = count, recordsFiltered = count, iTotalRecords = count, iTotalDisplayRecords = count, aaData = strarr }, JsonRequestBehavior.AllowGet);

        }

        public JsonResult GetBannerById(int Id)
        {
            var data = _cdb.BannerAds.Find(Id);
            string ExpiryDatestr = data.ExpiryDate != null ? data.ExpiryDate.ToString("MM/dd/yyyy HH:mm") : "";
            string StartDateStr = data.StartDate != null ? data.StartDate.Value.ToString("MM/dd/yyyy HH:mm") : "";
            return Json(new { data, ExpiryDatestr, StartDateStr }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetStateList(int? Id = 0)
        {
            var selected = _cdb.BannerStateMappings.Where(e => e.BannerId == Id).Select(e => e.State).Distinct().ToList();
            return Json(new
            {
                StateList = _cdb.StateCityInfoes.Select(e => e.State).Distinct(),
                SelectedState = selected
            }, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #endregion
    }
    public class CategoryList
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class StateList
    {
        public string State { get; set; }
        public bool Selcted { get; set; }
    }

    public class DynamicQueryFields
    {
        public string DBName { get; set; }
        public string ColumnType { get; set; }
        public string CustomName { get; set; }
        public bool IsActive { get; set; }
        public double Seq { get; set; }
    }
}