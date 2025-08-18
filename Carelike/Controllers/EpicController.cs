using Carelike.Helper;
using Carelike.Models;
using Carelike.Models.AdminModel;
using Carelike.Models.Helper;
using Carelike.Models.Repository;
using OfficeOpenXml.FormulaParsing.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace Carelike.Controllers
{
    public class EpicController : SessionController
    {
        private readonly CareLikeDbEntities _cdb = DbContext.DbEntities();
        private readonly EpicRepository _epicRepo = new EpicRepository();
        private readonly UploadRepository _uploadRepo = new UploadRepository();

        // GET: Epic
        public ActionResult Epic(string apiKey = "")
        {
            CustomerAPI customerAPI = new CustomerAPI();
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    int? apiId = 0;
                    string providerIdType = "";
                    if (!string.IsNullOrEmpty(apiKey))
                    {
                        customerAPI = _cdb.CustomerAPIs.FirstOrDefault(a => a.APIKey == apiKey);
                        if (customerAPI != null)
                        {
                            apiId = customerAPI.APIId;
                            ViewBag.EpicId = customerAPI.EpicId;
                            ViewBag.Epic2017 = customerAPI.EpicFormat2017;
                            ViewBag.Epic2018 = customerAPI.EpicFormat2018;
                            ViewBag.Epic2018Plus = customerAPI.EpicFormat2018Plus;
                            providerIdType = customerAPI.ProviderIdType;
                        }
                    }

                    if (apiId != null && apiId > 0)
                    {
                        var catLst = _epicRepo.GetCustomCategory(apiId);
                        ViewBag.CustomCategoryList = new SelectList(catLst, "ReferralTypeId", "ReferralTypeName", null);
                        //var apidata = _cdb.CustomerAPIs.FirstOrDefault(p => p.APIId == apiId);
                        //if (apidata != null)
                        //{
                        //    ViewBag.Epic2017 = apidata.EpicFormat2017;
                        //    ViewBag.Epic2018 = apidata.EpicFormat2018;
                        //}
                        //BindEpicSpecialty();

                        var stateList = _epicRepo.GetApiStates(apiId);
                        ViewBag.StateList = new SelectList(stateList, "State", "StateName", null);
                    }
                    else
                    {
                        ViewBag.CustomCategoryList = null;
                        //ViewBag.Epic2017 = null;
                        //ViewBag.Epic2018 = null;
                        //BindEpicSpecialty(0, 2017);
                        ViewBag.StateList = null;
                    }
                    BindProviderIdType(providerIdType);
                }
                else
                {
                    return RedirectToAction("Login", "Login");
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("EpicController Epic", ex.Message);
            }
            return View(customerAPI);
        }

        //public JsonResult DownloadEpicFile(bool format2017, bool format2018, DateTime? sDate, DateTime? eDate, string selectedCats, string apikey, bool format2018Plus, string alphabetFilters, bool without5005, bool without27, string country)
        public JsonResult DownloadEpicFile(EpicDownloadModel model)
        {
            List<DownloadEpic> downloadEpics = new List<DownloadEpic>();
            List<EpicDataContract> epicDataContractLst = new List<EpicDataContract>();
            var currentDate = DateTime.UtcNow;
            int totalData = 0;
            model.StartDate = DateTime.ParseExact(model.StartDateStr, "MM/dd/yyyy", System.Globalization.CultureInfo.InvariantCulture);
            model.EndDate = DateTime.ParseExact(model.EndDateStr, "MM/dd/yyyy", System.Globalization.CultureInfo.InvariantCulture);
            if (model.StartDate == null)
            {
                model.StartDate = currentDate;
            }
            if (model.EndDate == null)
            {
                model.EndDate = currentDate;
            }

            int apiId = 0;
            bool suppressQuotes = false;
            if (!string.IsNullOrEmpty(model.ApiKey))
            {
                //apiId = _cdb.CustomerAPIs.FirstOrDefault(a => a.APIKey == apikey).APIId;
                using (CareLikeDbEntities _db = DbContext.DbEntities())
                {
                    var customerApiData = _db.CustomerAPIs.FirstOrDefault(a => a.APIKey == model.ApiKey);
                    if (customerApiData != null)
                    {
                        apiId = customerApiData.APIId;
                        suppressQuotes = customerApiData.SuppressQuotes;
                        bool hasChanged = false;
                        if (customerApiData.Without5005 != model.Without5005)
                        {
                            customerApiData.Without5005 = model.Without5005;
                            hasChanged = true;
                        }
                        if (customerApiData.Without27 != model.Without27)
                        {
                            customerApiData.Without27 = model.Without27;
                            hasChanged = true;
                        }
                        if (customerApiData.Country != model.Country)
                        {
                            customerApiData.Country = model.Country;
                            hasChanged = true;
                        }
                        //if (customerApiData.ProviderIdType != providerIdType)
                        //{
                        //    customerApiData.ProviderIdType = providerIdType;
                        //    hasChanged = true;
                        //}

                        //30062023 HL-699 [CRND] Trinity has requested 3 changes to their EPIC Download [Start] [Modification]
                        if (customerApiData.UsEqualsOne != model.UsEqualsOne)
                        {
                            customerApiData.UsEqualsOne = model.UsEqualsOne;
                            hasChanged = true;
                        }
                        if (customerApiData.Hide77031 != model.Hide77031)
                        {
                            customerApiData.Hide77031 = model.Hide77031;
                            hasChanged = true;
                        }
                        if (customerApiData.HidePreferred != model.HidePreferred)
                        {
                            customerApiData.HidePreferred = model.HidePreferred;
                            hasChanged = true;
                        }
                        //30062023 HL-699 [CRND] Trinity has requested 3 changes to their EPIC Download [End] [Modification]

                        if (hasChanged)
                        {
                            _db.Entry(customerApiData).State = EntityState.Modified;
                            _db.SaveChanges();
                        }
                    }
                }
            }

            try
            {
                string epicId = _epicRepo.GetEpicId(apiId);
                if (!string.IsNullOrEmpty(model.SelectedCats))
                {
                    model.SelectedCats = model.SelectedCats.TrimEnd(',');
                }
                if (!string.IsNullOrEmpty(model.AlphabetFilters))
                {
                    model.AlphabetFilters = model.AlphabetFilters.TrimEnd(',');
                }
                if (!string.IsNullOrEmpty(model.SelectedStates))
                {
                    model.SelectedStates = model.SelectedStates.TrimEnd(',');
                }
                WriteToFile writeToFile = new WriteToFile();
                #region Format2017
                if (model.Format2017)
                {
                    string fname = "Epic2017.txt";
                    if (model.Expired)
                    {
                        fname = "ExpiredData_Epic2017.txt";
                    }

                    epicDataContractLst = _epicRepo.Epic2017(model.StartDate, model.EndDate, model.SelectedCats, model.ApiKey, model.AlphabetFilters, model.SelectedStates, model.Expired);
                    writeToFile.WriteToFileTextFileEpic2017(epicDataContractLst, epicId, model.Without5005, suppressQuotes, model.Without27, model.Country, fname, model.Expired);
                    
                    var epics = new DownloadEpic()
                    {
                        FileName = fname,
                        DownloadUrl = "/Download/" + fname
                    };
                    downloadEpics.Add(epics);
                }
                #endregion

                #region Format2018
                if (model.Format2018 || model.Format2018Plus)
                {
                    string fname = "Epic2018.txt";
                    if (model.Expired)
                    {
                        fname = "ExpiredData_Epic2018.txt";
                    }
                    epicDataContractLst = _epicRepo.Epic2018(model.StartDate, model.EndDate, model.SelectedCats, model.ApiKey, model.AlphabetFilters, model.SelectedStates, model.Expired);

                    //30062023 HL-699 [CRND] Trinity has requested 3 changes to their EPIC Download [Start] [Modification]
                    //writeToFile.WriteToFileTextFileEpic2018(epicDataContractLst, epicId, model.Without5005, suppressQuotes, model.Without27, model.Country, fname, model.Expired);
                    writeToFile.WriteToFileTextFileEpic2018(epicDataContractLst, epicId, model.Without5005, suppressQuotes, model.Without27, model.Country, fname, model.UsEqualsOne, model.Hide77031, model.HidePreferred, model.Expired); //Added USequalsOne,Hide77031,HidePreferred checkboxes to the write text file model parameter.
                    //30062023 HL-699 [CRND] Trinity has requested 3 changes to their EPIC Download [End] [Modification]

                    string formats = model.Format2018 ? "Epic 2018" : "Epic 2018+";
                    
                    var epics = new DownloadEpic()
                    {
                        FileName = fname,
                        DownloadUrl = "/Download/" + fname
                    };
                    downloadEpics.Add(epics);
                }
                #endregion
            }
            catch (Exception ex)
            {
                LogFile.AddException("EpicController DownloadEpicFile", ex.Message);
            }
            return Json(new { downloadEpics, totalData }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult DownloadExcelEpicFile(EpicDownloadModel model)
        {
            List<DownloadEpic> downloadEpics = new List<DownloadEpic>();
            List<EpicDataContract> epicDataContractLst = new List<EpicDataContract>();
            var currentDate = DateTime.UtcNow;
            int totalData = 0;
            model.StartDate = DateTime.ParseExact(model.StartDateStr, "MM/dd/yyyy", System.Globalization.CultureInfo.InvariantCulture);
            model.EndDate = DateTime.ParseExact(model.EndDateStr, "MM/dd/yyyy", System.Globalization.CultureInfo.InvariantCulture);
            if (model.StartDate == null)
            {
                model.StartDate = currentDate;
            }
            if (model.EndDate == null)
            {
                model.EndDate = currentDate;
            }

            int apiId = 0;
            bool suppressQuotes = false;
            if (!string.IsNullOrEmpty(model.ApiKey))
            {
                //apiId = _cdb.CustomerAPIs.FirstOrDefault(a => a.APIKey == apikey).APIId;
                using (CareLikeDbEntities _db = DbContext.DbEntities())
                {
                    var customerApiData = _db.CustomerAPIs.FirstOrDefault(a => a.APIKey == model.ApiKey);
                    if (customerApiData != null)
                    {
                        apiId = customerApiData.APIId;
                        suppressQuotes = customerApiData.SuppressQuotes;
                        bool hasChanged = false;
                        if (customerApiData.Without5005 != model.Without5005)
                        {
                            customerApiData.Without5005 = model.Without5005;
                            hasChanged = true;
                        }
                        if (customerApiData.Without27 != model.Without27)
                        {
                            customerApiData.Without27 = model.Without27;
                            hasChanged = true;
                        }
                        if (customerApiData.Country != model.Country)
                        {
                            customerApiData.Country = model.Country;
                            hasChanged = true;
                        }
                        //if (customerApiData.ProviderIdType != providerIdType)
                        //{
                        //    customerApiData.ProviderIdType = providerIdType;
                        //    hasChanged = true;
                        //}
                        
                        if (hasChanged)
                        {
                            _db.Entry(customerApiData).State = EntityState.Modified;
                            _db.SaveChanges();
                        }
                    }
                }
            }

            try
            {
                string epicId = _epicRepo.GetEpicId(apiId);
                if (!string.IsNullOrEmpty(model.SelectedCats))
                {
                    model.SelectedCats = model.SelectedCats.TrimEnd(',');
                }
                if (!string.IsNullOrEmpty(model.AlphabetFilters))
                {
                    model.AlphabetFilters = model.AlphabetFilters.TrimEnd(',');
                }
                if (!string.IsNullOrEmpty(model.SelectedStates))
                {
                    model.SelectedStates = model.SelectedStates.TrimEnd(',');
                }
                WriteToFile writeToFile = new WriteToFile();
                #region Format2017
                if (model.Format2017)
                {
                    string fname = "Epic2017.xlsx";
                    if (model.Expired)
                    {
                        fname = "ExpiredData_Epic2017.xlsx";
                    }

                    epicDataContractLst = _epicRepo.Epic2017(model.StartDate, model.EndDate, model.SelectedCats, model.ApiKey, model.AlphabetFilters, model.SelectedStates, model.Expired);
                    writeToFile.WriteToFileExcelFileEpic2017(epicDataContractLst, epicId, model.Without5005, suppressQuotes, model.Without27, model.Country, fname, model.Expired);
                    
                    var epics = new DownloadEpic()
                    {
                        FileName = fname,
                        DownloadUrl = "/Download/" + fname
                    };
                    downloadEpics.Add(epics);
                }
                #endregion

                #region Format2018
                if (model.Format2018 || model.Format2018Plus)
                {
                    string fname = "Epic2018.xlsx";
                    if (model.Expired)
                    {
                        fname = "ExpiredData_Epic2018.xlsx";
                    }
                    epicDataContractLst = _epicRepo.Epic2018(model.StartDate, model.EndDate, model.SelectedCats, model.ApiKey, model.AlphabetFilters, model.SelectedStates, model.Expired);
                    writeToFile.WriteToFileExcelFileEpic2018(epicDataContractLst, epicId, model.Without5005, suppressQuotes, model.Without27, model.Country, fname, model.Expired);
                    string formats = model.Format2018 ? "Epic 2018" : "Epic 2018+";
                    
                    var epics = new DownloadEpic()
                    {
                        FileName = fname,
                        DownloadUrl = "/Download/" + fname
                    };
                    downloadEpics.Add(epics);
                }
                #endregion
            }
            catch (Exception ex)
            {
                LogFile.AddException("EpicController DownloadEpicFile", ex.Message);
            }
            return Json(new { downloadEpics, totalData }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult DownloadExcelColumnEpicFile(EpicDownloadModel model)
        {
            List<DownloadEpic> downloadEpics = new List<DownloadEpic>();
            List<EpicDataContract> epicDataContractLst = new List<EpicDataContract>();
            var currentDate = DateTime.UtcNow;
            int totalData = 0;
            model.StartDate = DateTime.ParseExact(model.StartDateStr, "MM/dd/yyyy", System.Globalization.CultureInfo.InvariantCulture);
            model.EndDate = DateTime.ParseExact(model.EndDateStr, "MM/dd/yyyy", System.Globalization.CultureInfo.InvariantCulture);
            if (model.StartDate == null)
            {
                model.StartDate = currentDate;
            }
            if (model.EndDate == null)
            {
                model.EndDate = currentDate;
            }

            int apiId = 0;
            bool suppressQuotes = false;
            if (!string.IsNullOrEmpty(model.ApiKey))
            {
                //apiId = _cdb.CustomerAPIs.FirstOrDefault(a => a.APIKey == apikey).APIId;
                using (CareLikeDbEntities _db = DbContext.DbEntities())
                {
                    var customerApiData = _db.CustomerAPIs.FirstOrDefault(a => a.APIKey == model.ApiKey);
                    if (customerApiData != null)
                    {
                        apiId = customerApiData.APIId;
                        suppressQuotes = customerApiData.SuppressQuotes;
                        bool hasChanged = false;
                        if (customerApiData.Without5005 != model.Without5005)
                        {
                            customerApiData.Without5005 = model.Without5005;
                            hasChanged = true;
                        }
                        if (customerApiData.Without27 != model.Without27)
                        {
                            customerApiData.Without27 = model.Without27;
                            hasChanged = true;
                        }
                        if (customerApiData.Country != model.Country)
                        {
                            customerApiData.Country = model.Country;
                            hasChanged = true;
                        }
                        //if (customerApiData.ProviderIdType != providerIdType)
                        //{
                        //    customerApiData.ProviderIdType = providerIdType;
                        //    hasChanged = true;
                        //}

                        if (hasChanged)
                        {
                            _db.Entry(customerApiData).State = EntityState.Modified;
                            _db.SaveChanges();
                        }
                    }
                }
            }

            try
            {
                string epicId = _epicRepo.GetEpicId(apiId);
                if (!string.IsNullOrEmpty(model.SelectedCats))
                {
                    model.SelectedCats = model.SelectedCats.TrimEnd(',');
                }
                if (!string.IsNullOrEmpty(model.AlphabetFilters))
                {
                    model.AlphabetFilters = model.AlphabetFilters.TrimEnd(',');
                }
                if (!string.IsNullOrEmpty(model.SelectedStates))
                {
                    model.SelectedStates = model.SelectedStates.TrimEnd(',');
                }
                WriteToFile writeToFile = new WriteToFile();
                #region Format2017
                if (model.Format2017)
                {
                    string fname = "Epic2017.xlsx";
                    if (model.Expired)
                    {
                        fname = "ExpiredData_Epic2017.xlsx";
                    }

                    epicDataContractLst = _epicRepo.Epic2017(model.StartDate, model.EndDate, model.SelectedCats, model.ApiKey, model.AlphabetFilters, model.SelectedStates, model.Expired);
                    writeToFile.WriteToFileExcelColumnFileEpic2017(epicDataContractLst, epicId, model.Without5005, suppressQuotes, model.Without27, model.Country, fname);

                    var epics = new DownloadEpic()
                    {
                        FileName = fname,
                        DownloadUrl = "/Download/" + fname
                    };
                    downloadEpics.Add(epics);
                }
                #endregion

                #region Format2018
                if (model.Format2018 || model.Format2018Plus)
                {
                    string fname = "Epic2018.xlsx";
                    if (model.Expired)
                    {
                        fname = "ExpiredData_Epic2018.xlsx";
                    }
                    epicDataContractLst = _epicRepo.Epic2018(model.StartDate, model.EndDate, model.SelectedCats, model.ApiKey, model.AlphabetFilters, model.SelectedStates, model.Expired);
                    writeToFile.WriteToFileExcelColumnFileEpic2018(epicDataContractLst, epicId, model.Without5005, suppressQuotes, model.Without27, model.Country, fname);
                    string formats = model.Format2018 ? "Epic 2018" : "Epic 2018+";

                    var epics = new DownloadEpic()
                    {
                        FileName = fname,
                        DownloadUrl = "/Download/" + fname
                    };
                    downloadEpics.Add(epics);
                }
                #endregion
            }
            catch (Exception ex)
            {
                LogFile.AddException("EpicController DownloadEpicFile", ex.Message);
            }
            return Json(new { downloadEpics, totalData }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult UploadEpicFile(bool format2017, bool format2018, DateTime? sDate, DateTime? eDate, string selectedCats, string apikey, bool format2018Plus, string alphabetFilters, bool without5005, bool without27, string country)
        {
            List<DownloadEpic> downloadEpics = new List<DownloadEpic>();
            List<EpicDataContract> epicDataContractLst = new List<EpicDataContract>();
            string responseLog = "";
            var currentDate = DateTime.UtcNow;
            int totalData = 0;
            if (sDate == null)
            {
                sDate = currentDate;
            }
            if (eDate == null)
            {
                eDate = currentDate;
            }

            int apiId = 0;
            if (!string.IsNullOrEmpty(apikey))
            {
                //apiId = _cdb.CustomerAPIs.FirstOrDefault(a => a.APIKey == apikey).APIId;
                using (CareLikeDbEntities _db = DbContext.DbEntities())
                {
                    var customerApiData = _db.CustomerAPIs.FirstOrDefault(a => a.APIKey == apikey);
                    if (customerApiData != null)
                    {
                        apiId = customerApiData.APIId;
                        bool hasChanged = false;
                        if (customerApiData.Without5005 != without5005)
                        {
                            customerApiData.Without5005 = without5005;
                            hasChanged = true;
                        }
                        if (customerApiData.Without27 != without27)
                        {
                            customerApiData.Without27 = without27;
                            hasChanged = true;
                        }
                        if (customerApiData.Country != country)
                        {
                            customerApiData.Country = country;
                            hasChanged = true;
                        }
                        //if (customerApiData.ProviderIdType != providerIdType)
                        //{
                        //    customerApiData.ProviderIdType = providerIdType;
                        //    hasChanged = true;
                        //}

                        if (hasChanged)
                        {
                            _db.Entry(customerApiData).State = EntityState.Modified;
                            _db.SaveChanges();
                        }
                    }
                }
            }

            try
            {
                string epicId = _epicRepo.GetEpicId(apiId);
                if (!string.IsNullOrEmpty(selectedCats))
                {
                    selectedCats = selectedCats.TrimEnd(',');
                }
                if (!string.IsNullOrEmpty(alphabetFilters))
                {
                    alphabetFilters = alphabetFilters.TrimEnd(',');
                }
                WriteToFile writeToFile = new WriteToFile();
                #region Format2017
                if (format2017)
                {
                    string fname = "";
                    epicDataContractLst = _epicRepo.Epic2017(sDate, eDate, selectedCats, apikey, alphabetFilters,"", false);
                    //writeToFile.WriteToFileTextFileEpic2017(epicDataContractLst, epicId, without5005, out fname);
                    string postData = writeToFile.WriteJsonPostDataEpic2017(epicDataContractLst, epicId, without5005, without27, country, out totalData);
                    _epicRepo.SaveEpicUploadHistory(apikey, epicId, "Epic 2017", alphabetFilters, selectedCats, sDate, eDate, without5005, totalData);
                    
                    responseLog = Api.PostDataToAppOrchard(postData, sDate, eDate);
                    var epics = new DownloadEpic()
                    {
                        FileName = fname,
                        DownloadUrl = "/Download/" + fname
                    };
                    downloadEpics.Add(epics);
                }
                #endregion

                #region Format2018
                if (format2018 || format2018Plus)
                {
                    string fname = "";
                    epicDataContractLst = _epicRepo.Epic2018(sDate, eDate, selectedCats, apikey, alphabetFilters,"", false);
                    //writeToFile.WriteToFileTextFileEpic2018(epicDataContractLst, epicId, without5005, out fname);

                    string postData = writeToFile.WriteJsonPostDataEpic2018(epicDataContractLst, epicId, without5005, without27, country, out totalData);
                    string formats = format2018 ? "Epic 2018" : "Epic 2018+";
                    _epicRepo.SaveEpicUploadHistory(apikey, epicId, formats, alphabetFilters, selectedCats, sDate, eDate, without5005, totalData);
                    //responseLog = Api.PostDataToAppOrchard(postData, sDate, eDate);
                    responseLog = Api.PostEpicData(postData, sDate, eDate);
                    
                    var epics = new DownloadEpic()
                    {
                        FileName = fname,
                        DownloadUrl = "/Download/" + fname
                    };
                    downloadEpics.Add(epics);
                }
                #endregion
            }
            catch (Exception ex)
            {
                LogFile.AddException("EpicController DownloadEpicFile", ex.Message);
            }
            return Json(new { downloadEpics, totalData, responseLog }, JsonRequestBehavior.AllowGet);
        }

        public class DownloadEpic
        {
            public string FileName { get; set; }
            public string DownloadUrl { get; set; }
        }

        #region Epic Customer Mapping
        public ActionResult EpicCustomerMapping(int? mappingId, string apikey, int version)
        {
            int apiId = 0;

            if (!string.IsNullOrEmpty(apikey))
            {
                apiId = _cdb.CustomerAPIs.FirstOrDefault(a => a.APIKey == apikey).APIId;
            }
            EpicPortalMappingModel model = new EpicPortalMappingModel();
            //ViewBag.CL_QuestionId = null;
            //ViewBag.CL_RO_Id = null;
            if (mappingId == null)
            {
                model.APIKey = apikey;
                model.EpicVersion = version;
                BindEpicSpecialty(0, version);
                BindCategoryList(0, apiId);
                BindQuestionList(0, apiId, 0);
                BindQuestionRespponseList(0, 0);
            }
            else
            {
                var data = _cdb.EpicPortalMappings.FirstOrDefault(m => m.MappingID == mappingId);
                if (data != null)
                {
                    //var tempVersion = data.EpicCode.ToString().Substring(data.EpicCode.ToString().Length - 4);
                    //var specialtyId = tempVersion.Length > 0 ? Convert.ToInt32(tempVersion) : 0;
                    model.MappingID = data.MappingID;
                    model.APIKey = data.APIKey;
                    model.EpicVersion = data.EpicVersion;
                    model.EpicCode = data.EpicCode;
                    //model.SpecialtyId = specialtyId;
                    model.CL_Category = data.CL_Category;
                    model.CL_QuestionId = data.CL_QuestionId;
                    model.CL_RO_Id = data.CL_RO_Id;
                    model.IsFilter = data.IsFilter;
                    BindEpicSpecialty(0, version);
                    BindCategoryList(data.CL_Category, apiId);
                    BindQuestionList(data.CL_QuestionId, apiId, data.CL_Category);
                    BindQuestionRespponseList(data.CL_QuestionId, 0);
                }
            }
            return PartialView("P_MappingForm", model);
        }

        [HttpPost]
        public ActionResult EpicCustomerMapping(EpicPortalMappingModel model)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var status = _epicRepo.SaveEpicPortalMapping(model);
                if (status)
                    ViewBag.SuccessMessage = "Epic Category saved successfully. :)";
                else
                    ViewBag.ErrorMessage = "Please try again. :(";

            }
            return PartialView("P_MappingList");
        }

        #region Epic Portal Mapping Listing
        /// <summary>
        /// Paging
        /// </summary>
        /// <returns></returns>
        public JsonResult fnPaging()
        {
            string searchpara = Request.Params["sSearch"];
            string sortablecol = Request.Params["iSortCol_0"];
            string sortorder = Request.Params["sSortDir_0"];
            string iDisplayStartstr = Request.Params["iDisplayStart"];
            int iDisplayStart = Convert.ToInt16(iDisplayStartstr);
            string iDisplayLengthstr = Request.Params["iDisplayLength"];
            int iDisplayLength = Convert.ToInt16(iDisplayLengthstr);

            int version = 2017;
            string apiKey = Request.Params["apikey"].ToString();

            var year = Request.Params["version"];
            if (!string.IsNullOrEmpty(year))
                version = Convert.ToInt32(year);

            var model = _epicRepo.GetEpicMappingList(searchpara, sortablecol, sortorder, apiKey, version).ToList();
            var _Data = model.Skip(iDisplayStart).Take(iDisplayLength).ToList();
            string[][] strarr = new string[_Data.Count()][];
            for (var i = 0; i < _Data.Count(); i++)
            {
                string[] subaray = new string[6];
                subaray[0] = _Data[i].EpicCategory;
                subaray[1] = _Data[i].Category;
                subaray[2] = _Data[i].Question;
                subaray[3] = _Data[i].Responses;
                subaray[4] = _Data[i].IsFilter == true ? "Yes" : "No";
                subaray[5] = "";
                subaray[5] += "<a class='btn ink-reaction btn-floating-action btn-sm btn-primary fa fa-edit' onclick=EditEpicPortalMapping(" + _Data[i].MappingID + "); title='Edit'></a>";
                subaray[5] += "   <a href='javascript:void(0);' class='btn ink-reaction btn-floating-action btn-sm btn-danger fa fa-trash' title='Delete' onclick=Ondelete('" + _Data[i].MappingID + "')></a>";

                strarr[i] = subaray;
            }
            return Json(new { sEcho = Request.Params["sEcho"], recordsTotal = model.Count().ToString(), recordsFiltered = model.Count().ToString(), iTotalRecords = model.Count().ToString(), iTotalDisplayRecords = model.Count().ToString(), aaData = strarr }, JsonRequestBehavior.AllowGet);
        }
        #endregion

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

        public ActionResult GetQuestionList(int categoryId)
        {
            List<CategoryQiseQues> que = new List<CategoryQiseQues>();
            var questionList = _epicRepo.GetQuestionListByCategoryId(categoryId);

            JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
            string result = javaScriptSerializer.Serialize(questionList);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public void BindEpicSpecialty(int? specialtyId, int version)
        {
            var epicCategoryData = (from ep in _cdb.EpicSpecialties
                                    where ep.Year == version
                                    select new { ep.Specialty, ep.SpecialtyId }).OrderBy(r => r.Specialty).Distinct().ToList();
            if (specialtyId > 0)
                ViewBag.EpicCategoryData = new SelectList(epicCategoryData, "SpecialtyId", "Specialty", specialtyId);
            else
                ViewBag.EpicCategoryData = new SelectList(epicCategoryData, "SpecialtyId", "Specialty");
        }

        public void BindCategoryList(int? categoryId, int apiId)
        {
            var profileDefinidionList = (from rm in _cdb.ProfileDefinitions
                                         join ac in _cdb.APICategories on rm.ProfileDefinitionId equals ac.ProfileDefinitionId
                                         where rm.IsCategory == true && !string.IsNullOrEmpty(rm.ProfileDefinitionName) && ac.APIId == apiId
                                         select new { rm.ProfileDefinitionId, rm.ProfileDefinitionName }).OrderBy(r => r.ProfileDefinitionName).Distinct().ToList();

            if (categoryId > 0)
                ViewBag.CategoryData = new SelectList(profileDefinidionList, "ProfileDefinitionId", "ProfileDefinitionName", categoryId);
            else
                ViewBag.CategoryData = new SelectList(profileDefinidionList, "ProfileDefinitionId", "ProfileDefinitionName");
        }

        public void BindQuestionList(int? questionId, int apiId, int catId)
        {
            List<CategoryQiseQues> que = new List<CategoryQiseQues>();
            var questionList = _epicRepo.GetQuestionListByCategoryId(catId);

            //var questionList = (from q in _cdb.Questions
            //                             join ac in _cdb.APIQuestionMappings on q.QuestionId equals ac.QuestionId
            //                             where ac.APIId == apiId && !string.IsNullOrEmpty(q.QuestionText)
            //                             select new { q.QuestionId, q.QuestionText }).OrderBy(r => r.QuestionText).Distinct().ToList();

            if (questionId > 0)
                ViewBag.CL_QuestionId = new SelectList(questionList, "QuestionId", "QuestionText", questionId);
            else
                ViewBag.CL_QuestionId = new SelectList(questionList, "QuestionId", "QuestionText");
        }

        public void BindQuestionRespponseList(int? questionId, int? responseId)
        {
            var questionList = (from q in _cdb.Questions
                                join ro in _cdb.ResponseOptions on q.QuestionId equals ro.QuestionId
                                where q.QuestionId == questionId && !string.IsNullOrEmpty(ro.ResponseOptionText)
                                select new { ro.ResponseOptionId, ro.ResponseOptionText }).OrderBy(r => r.ResponseOptionText).Distinct().ToList();

            if (questionId > 0)
                ViewBag.CL_RO_Id = new SelectList(questionList, "ResponseOptionId", "ResponseOptionText", responseId);
            else
                ViewBag.CL_RO_Id = new SelectList(questionList, "ResponseOptionId", "ResponseOptionText");
        }
        #endregion

        public ActionResult Delete(int mappingId)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var data = _epicRepo.DeleteMapping(mappingId);
                if (data)
                    ViewBag.SuccessMessage = "Customer deleted successfully. :)";
                else
                    ViewBag.ErrorMessage = "Please try again. :(";
            }
            return PartialView("P_MappingList");
        }

        #region History Paging
        public JsonResult fnPagingHistory()
        {
            string searchpara = Request.Params["sSearch"];
            string sortablecol = Request.Params["iSortCol_0"];
            string sortorder = Request.Params["sSortDir_0"];
            string iDisplayStartstr = Request.Params["iDisplayStart"];
            int iDisplayStart = Convert.ToInt16(iDisplayStartstr);
            string iDisplayLengthstr = Request.Params["iDisplayLength"];
            int iDisplayLength = Convert.ToInt16(iDisplayLengthstr);
            var apiKey = Request.Params["apiKey"];
            var model = _epicRepo.GetEpicUploadHistory(searchpara, sortablecol, sortorder, apiKey).ToList();
            var _Data = model.Skip(iDisplayStart).Take(iDisplayLength).ToList();
            string[][] strarr = new string[_Data.Count()][];
            for (var i = 0; i < _Data.Count(); i++)
            {
                string[] subaray = new string[8];
                subaray[0] = _Data[i].EpicId;
                subaray[1] = _Data[i].EpicFormats;
                subaray[2] = _Data[i].AlphabetFilters;
                subaray[3] = _Data[i].StartDate;
                subaray[4] = _Data[i].EndDate;
                subaray[5] = _Data[i].Without5005;
                subaray[6] = _Data[i].RecordsTransfer.ToString();
                subaray[7] = _Data[i].CreatedDate;
                strarr[i] = subaray;
            }
            return Json(new { sEcho = Request.Params["sEcho"], recordsTotal = model.Count().ToString(), recordsFiltered = model.Count().ToString(), iTotalRecords = model.Count().ToString(), iTotalDisplayRecords = model.Count().ToString(), aaData = strarr }, JsonRequestBehavior.AllowGet);
        }
        #endregion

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
                ViewBag.ProviderTypes = new SelectList(defaultProviderTypes, "Value", "Text", providerType);
            else
                ViewBag.ProviderTypes = defaultProviderTypes;
        }

        public ActionResult EpicLiveReport(string apiKey = "")
        {
            CustomerAPI customerAPI = new CustomerAPI();
            ViewBag.StateList = null;
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    int uid = Convert.ToInt32(Session["UserId"]);
                    int clientId = 0;
                    using (var db = new CarelikeThemeEntities())
                    {
                        var username = db.Tbl_AdminPanelUserMaster.Find(uid).Username;
                        var userdetails = db.Tbl_Client.FirstOrDefault(u => u.Username == username && u.IsDeleted == false);
                        if (uid != 0 && userdetails != null)
                        {
                            clientId = userdetails.ClientId;
                        }
                    }

                    int? apiId = 0;
                    string providerIdType = "";
                    if (!string.IsNullOrEmpty(apiKey))
                    {
                        customerAPI = _cdb.CustomerAPIs.FirstOrDefault(a => a.APIKey == apiKey);
                        if (customerAPI != null)
                        {
                            apiId = customerAPI.APIId;
                            providerIdType = customerAPI.ProviderIdType;
                        }
                    }

                    var result = new List<SelectListItem>();
                    using (var u = new UserRepository())
                    {
                        var stateList = u.GetStateListByUserId(clientId);
                        result = stateList.Where(p => p.StateSelected == "yes").Select(e => new SelectListItem { Text = e.StateCode, Value = e.StateCode }).ToList();
                    }
                    //ViewBag.StateList = _uploadRepo.GetRegionDefinition();
                    ViewBag.StateList = result;
                }
                else
                {
                    return RedirectToAction("Login", "Login");
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("EpicController Epic", ex.Message);
            }
            return View(customerAPI);
        }

        public ActionResult GetBoxCount(string state)
        {
            if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                ViewBag.WoFax = null;
                ViewBag.TotalCount = 0;
                ViewBag.TotalProgress = null;
                ViewBag.UpdateFaxList = null;
                try
                {
                    //if (!string.IsNullOrEmpty(state))
                    //{
                    //    state = state.TrimEnd(',');
                    //}

                    var boxList = new MissingFaxUpdateProgress();
                    boxList = _epicRepo.GetMissingFaxUpdateProgress(state);
                    var tdata = boxList.TotalAndMissings.FirstOrDefault();
                    if(tdata != null)
                    {
                        ViewBag.TotalCount = tdata.TotalEpicProviders;
                        ViewBag.WoFax = tdata.EpicMissingFaxProviders;
                        ViewBag.TotalProgress = tdata.Progress;
                    }

                    var bdata = boxList.MissingFaxProgresses.ToList();
                    if(bdata != null)
                    {
                        ViewBag.UpdateFaxList = bdata.ToList();
                    }
                }
                catch
                {

                }
            }
            return PartialView("P_ProgressList");
        }

        public ActionResult EpicFaxReport()
        {
            string apiKey = "80204683-8f76-4df7-8f3f-51993f8fb124";
            CustomerAPI customerAPI = new CustomerAPI();
            ViewBag.StateList = null;
            try
            {
                if (Session["UserId"] != null && !string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
                {
                    int uid = Convert.ToInt32(Session["UserId"]);
                    int clientId = 0;
                    using (var db = new CarelikeThemeEntities())
                    {
                        var username = db.Tbl_AdminPanelUserMaster.Find(uid).Username;
                        var userdetails = db.Tbl_Client.FirstOrDefault(u => u.Username == username && u.IsDeleted == false);
                        if (uid != 0 && userdetails != null)
                        {
                            clientId = userdetails.ClientId;
                        }
                    }


                    int? apiId = 0;
                    string providerIdType = "";
                    if (!string.IsNullOrEmpty(apiKey))
                    {
                        customerAPI = _cdb.CustomerAPIs.FirstOrDefault(a => a.APIKey == apiKey);
                        if (customerAPI != null)
                        {
                            apiId = customerAPI.APIId;
                            providerIdType = customerAPI.ProviderIdType;
                        }
                    }

                    var result = new List<SelectListItem>();
                    using (var u = new UserRepository())
                    {   
                        var stateList = u.GetStateListByUserId(clientId);
                        result = stateList.Where(p => p.StateSelected == "yes").Select(e => new SelectListItem { Text = e.StateCode, Value = e.StateCode }).ToList();
                    }
                    //ViewBag.StateList = _uploadRepo.GetRegionDefinition();
                    ViewBag.StateList = result;
                }
                else
                {
                    return RedirectToAction("Login", "Login");
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("EpicController Epic", ex.Message);
            }
            return View(customerAPI);
        }
    }
}