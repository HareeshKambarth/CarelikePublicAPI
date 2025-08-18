using Carelike.Enum;
using Carelike.Helper;
using Carelike.Models.AdminModel;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Transactions;
using System.Web.Mvc;

namespace Carelike.Models.Repository
{
    public class UploadRepository : IDisposable
    {
        readonly CareLikeDbEntities _db = DbContext.DbEntities();

        #region Get ProfileDefination
        /// <summary>
        /// GetProfileDefination
        /// </summary>
        /// <returns>returns list of ProfileDefinations</returns>
        public List<SelectListItem> GetProfileDefination()
        {
            var result = new List<SelectListItem>();
            try
            {
                var facilityList = _db.ProfileDefinitions.Where(m => m.IsCategory && m.ProfileDefinitionName != null && m.ProfileDefinitionName != "").OrderBy(m => m.ProfileDefinitionName).ToList();
                result = facilityList.Select(e => new SelectListItem { Text = e.ProfileDefinitionName, Value = e.ProfileDefinitionName }).ToList();
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                var frame = st.GetFrame(0);
                var line = frame.GetFileLineNumber();
                LogFile.AddException("UploadRepository GetProfileDefination", ex.Message + " at Line: " + line);
            }
            return result;
        }
        #endregion

        #region Get RegionDefinitions
        /// <summary>
        /// GetRegionDefinition
        /// </summary>
        /// <returns>returns list of States</returns>
        public List<SelectListItem> GetRegionDefinition()
        {
            var result = new List<SelectListItem>();
            try
            {
                var stateList = _db.GetStateName().ToList();
                result = stateList.Select(e => new SelectListItem { Text = e.State, Value = e.State }).ToList();
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                var frame = st.GetFrame(0);
                var line = frame.GetFileLineNumber();
                LogFile.AddException("UploadRepository GetRegionDefinition", ex.Message + " at Line: " + line);
            }
            return result;
        }
        #endregion

        #region Get Licence Type
        public List<SelectListItem> GetLicenceType()
        {
            var result = new List<SelectListItem>();
            try
            {
                var licenceList = _db.Memberships.OrderBy(m => m.Abbreviation).ToList();
                result = licenceList.Select(e => new SelectListItem { Text = "(" + e.MembershipId.ToString(CultureInfo.InvariantCulture) + ") " + e.Abbreviation, Value = e.MembershipId.ToString(CultureInfo.InvariantCulture) }).ToList();
                result.Add(new SelectListItem { Text = "CCRC", Value = "0" });
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                var frame = st.GetFrame(0);
                var line = frame.GetFileLineNumber();
                LogFile.AddException("UploadRepository GetLicenceType", ex.Message + " at Line: " + line);
            }
            return result;
        }
        #endregion

        #region SaveImportFileUploadDetails
        public int SaveImportMultiFileUploadDetails(string fileName, string fileOriginalName, string mapFacilityType, string state, string licenceType, int fileUploadId, int fileTypeId, int header, int footer, bool IsMultiCategory, bool CategoryType, int FileFormat, bool hasMaskingAbility, int? customerId, string customerApiKey)
        {
            var flag = 0;
            try
            {
                var ifud = new ImportFileUploadDtl
                {
                    ExceptionFlag = false,
                    FileOriginalName = fileOriginalName,
                    FileName = fileName,
                    FileTypeId = fileTypeId,
                    FileImportId = fileUploadId,
                    Footer = footer,
                    Header = header,
                    IsRejected = false,
                    TotalError = 0,
                    TotalRecord = footer - header,
                    TotalSuccess = 0,
                    MapFacilityType = mapFacilityType,
                    State = state,
                    IsStaged = false,
                    MembershipId = !string.IsNullOrEmpty(licenceType) ? licenceType : "",
                    IsMultiCategory = IsMultiCategory,
                    IsRowWiseCategory = CategoryType,
                    FileFormatId = FileFormat,
                    HasMaskingAbility = hasMaskingAbility,
                    CustomerId = customerId,
                    CustomerApiKey = customerApiKey
                };
                _db.ImportFileUploadDtls.Add(ifud);
                _db.SaveChanges();
                flag = ifud.FileId;
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                var frame = st.GetFrame(0);
                var line = frame.GetFileLineNumber();
                LogFile.AddException("UploadRepository SaveImportMultiFileUploadDetails", ex.Message + " at Line: " + line);
            }
            return flag;
        }
        #endregion

        #region EditImportFileUploadDetails
        public int EditImportFileUploadDetails(int fileId, bool isRejected, string originalName = "", string header = "", string footer = "", string totalrecords = "", int FileFormatId = 0)
        {
            var flag = 0;
            try
            {
                //  var _db1 = new CareLikeDbEntities();
                var ifud1 = _db.ImportFileUploadDtls.Where(e => e.FileId == fileId).ToList();
                var ifud = ifud1.FirstOrDefault();
                ifud.ExceptionFlag = isRejected;
                string str = "update ImportFileUploadDtl set  ExceptionFlag= " + (isRejected ? 1 : 0);
                if (isRejected)
                {
                    ifud.ExceptionDate = DateTime.Now;
                    str += " , ExceptionDate='" + DateTime.Now.ToString("yyyy-MM-dd h:mm tt") + "'";
                }
                ifud.IsRejected = isRejected;
                str += " , IsRejected=" + (isRejected ? 1 : 0);
                ifud.FileOriginalName = !string.IsNullOrEmpty(originalName) ? originalName : ifud.FileOriginalName;
                str += " , FileOriginalName='" + (!string.IsNullOrEmpty(originalName) ? originalName : ifud.FileOriginalName) + "'";
                if (!string.IsNullOrEmpty(header))
                {
                    ifud.Header = Convert.ToInt16(header);
                    str += " , Header=" + Convert.ToInt16(header);
                }
                if (!string.IsNullOrEmpty(footer))
                {
                    ifud.Footer = Convert.ToInt16(footer);
                    str += " , Footer=" + Convert.ToInt16(footer);
                }
                if (!string.IsNullOrEmpty(totalrecords))
                {
                    ifud.TotalRecord = Convert.ToInt16(totalrecords);
                    str += " , TotalRecord=" + Convert.ToInt16(totalrecords);
                }
                if (FileFormatId > 0)
                {
                    ifud.FileFormatId = FileFormatId;
                    str += " , FileFormatId=" + Convert.ToInt16(FileFormatId);
                }

                str += "  where FileId = " + fileId;
                _db.Database.ExecuteSqlCommand(str);

                //_db.Entry(ifud).State = EntityState.Modified;
                //_db.SaveChanges();


                flag = ifud.FileId;
            }
            catch (Exception ex)
            {
                LogFile.AddException("UploadRepository EditImportFileUploadDetails", ex.Message);
            }
            return flag;
        }
        #endregion

        #region SaveFileException
        public void SaveFileException(int fileId, int exceptionId)
        {
            try
            {
                if (!_db.ImportFileExceptions.Where(e => e.FileId == fileId && e.ExceptionTypeId == exceptionId).Any())
                {
                    var ife = new ImportFileException
                    {
                        ExceptionDate = DateTime.Now,
                        ExceptionTypeId = exceptionId,
                        FileId = fileId,
                        IsResolved = false
                    };
                    _db.ImportFileExceptions.Add(ife);
                    _db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("UploadRepository SaveFileException", ex.Message);
            }
        }
        #endregion

        #region GetFileList
        public List<Files> GetSavedMultiFilesList(int userId)
        {
            var files = new List<Files>();
            try
            {
                var fileData = (from a in _db.ImportFileFormats
                                join b in _db.ImportFileFormatMapDtls on a.FileFormatId equals b.FileFormatId
                                where a.UserId == userId
                                select a).ToList();

                var data = _db.GetUserUploadFileDetails(userId).Where(m => m.UploadType == "Multi").ToList();
                var importFileFormat = fileData.FirstOrDefault();
                var fileFormatId = 1;
                if (importFileFormat != null && fileData.Any())
                {
                    fileFormatId = importFileFormat.FileFormatId;
                }
                files = data.Select(e => new Files
                {
                    FileId = e.FileId,
                    Category = e.MapFacilityType,
                    Name = e.FileName,
                    OriginalName = e.FileOriginalName,
                    State = e.State,
                    Type = ((FiletypeEnum)e.FileTypeId).ToString(),
                    IsRejected = e.IsRejected,
                    IsStaged = e.IsStaged,
                    AllowAction = !(fileData.Any(w => w.FileTypeId == e.FileTypeId)),
                    ExceptionCount = _db.ImportFileExceptions.Count(w => w.FileId == e.FileId && w.IsResolved == false),
                    UploadDate = e.UploadDate,
                    MappedColumnCount = e.MappedColumnCount,
                    FileFormatId = fileFormatId,//e.FileFormatId,
                    FileDataCount = GetFileDataCount(e.FileId)
                }).OrderByDescending(p => p.UploadDate).ToList();
            }
            catch (Exception ex)
            {
                LogFile.AddException("UploadRepository GetFileList", ex.Message);
            }
            return files;
        }

        public List<Files> GetAllFileList(int userId)
        {
            var files = new List<Files>();
            try
            {
                var data = _db.GetUserUploadedFiles(userId).ToList();

                files = data.Select(e => new Files
                {
                    FileId = e.FileId,
                    OriginalName = e.OriginalName,
                    Type = e.Type,
                    IsRejected = e.IsRejected,
                    IsStaged = e.IsStaged,
                    IsDuplicate = e.IsDuplicate == "True" ? true : false,
                    ExceptionCount = Convert.ToInt32(e.ExceptionCount),
                    UploadDate = e.UploadDate,
                    MappedColumnCount = e.MappedColumnCount,
                    FileFormatId = e.FileFormatId,
                    FileDataCount = Convert.ToInt32(e.FileDataCount),
                    IsMsFile = e.IsMsFile
                }).OrderByDescending(p => p.UploadDate).ToList();
            }
            catch (Exception ex)
            {
                LogFile.AddException("UploadRepository GetFileList", ex.Message);
            }
            return files;
        }
        #endregion

        #region IsDuplicateFile
        /// <summary>
        /// IsDuplicateFile
        /// </summary>
        /// <param name="fileName">FileName</param>
        /// <param name="userId">UserId</param>
        /// <returns>true/false( i.e. true for duplicate and flase for fresh file)</returns>
        public bool IsDuplicateFile(string fileName, int userId)
        {
            bool flag;
            try
            {
                var count = (from ifu in _db.ImportFileUploads
                             join ifud in _db.ImportFileUploadDtls on ifu.FileImportId equals ifud.FileImportId
                             where ifu.UserId == userId && ifud.FileOriginalName == fileName
                             select ifud).Count();
                flag = count > 0;
            }
            catch (Exception ex)
            {
                flag = false;
                var st = new StackTrace(ex, true);
                var frame = st.GetFrame(0);
                var line = frame.GetFileLineNumber();
                LogFile.AddException("UploadRepository SaveImportFileUploads", ex.Message + " at Line: " + line);
            }
            return flag;
        }
        #endregion

        #region Delete Mapped Data
        public bool DeleteMappedData(int fileId, int userId)
        {
            try
            {
                var fileData = _db.ImportFileUploadDtls.Find(fileId);
                if (fileData != null)
                {
                    try
                    {
                        var tablename = "Tbl_temp_" + fileId;
                        _db.Database.ExecuteSqlCommand("DROP TABLE IF EXISTS " + tablename + "");
                    }
                    catch (Exception e)
                    {
                        LogFile.AddException("UploadRepository IsDuplicateFile", e.Message);
                    }

                    #region Temp Code
                    var fileUploadData = (from f in _db.ImportFileUploadDtls
                                          join u in _db.ImportFileUploads on f.FileImportId equals u.FileImportId
                                          where u.UserId == userId
                                          select new { f, u }).Count();

                    if (fileUploadData == 1)
                    {
                        var fileFormatData = _db.ImportFileFormats.FirstOrDefault(p => p.UserId == userId);
                        if (fileFormatData != null)
                        {
                            var fileFormatDetailData = _db.ImportFileFormatMapDtls.Where(f => f.FileFormatId == fileFormatData.FileFormatId).ToList();
                            if (fileFormatDetailData.Any())
                            {
                                try
                                {
                                    _db.Database.ExecuteSqlCommand(
                                        "Delete from ImportFileFormatMapDtl where FileFormatId = " +
                                        fileFormatData.FileFormatId + "");
                                }
                                catch (Exception e1)
                                {
                                    LogFile.AddException("UploadRepository IsDuplicateFile", e1.Message);
                                }
                            }
                            try
                            {
                                _db.Database.ExecuteSqlCommand("Delete from ImportFileFormat where UserId = " + userId + "");
                            }
                            catch (Exception e2)
                            {
                                LogFile.AddException("UploadRepository IsDuplicateFile", e2.Message);
                            }
                        }
                    }
                    try
                    {
                        _db.Database.ExecuteSqlCommand("Delete from ImportFileException where FileId = " + fileId + "");
                    }
                    catch (Exception ex)
                    {
                        LogFile.AddException("UploadRepository IsDuplicateFile", ex.Message);
                    }
                    #endregion

                    _db.Entry(fileData).State = EntityState.Deleted;
                    _db.SaveChanges();
                }

                try
                {
                    _db.DeleteFileData(fileId);
                    _db.SaveChanges();
                }
                catch (Exception ex)
                {
                    LogFile.AddException("UploadRepository Remove File Data", ex.Message);
                }
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("UploadRepository DeleteMappedData", e.Message);
                return false;
            }
        }
        #endregion

        #region Exception List For File
        public List<ImportExceptionTypeMaster> ExceptionListForFile(int fileId)
        {
            var files = new List<ImportExceptionTypeMaster>();
            try
            {
                var exceptionData = (from d in _db.ImportFileExceptions
                                     join m in _db.ImportExceptionTypeMasters on d.ExceptionTypeId equals m.ExceptionTypeId
                                     where d.FileId == fileId && d.IsResolved == false
                                     select new
                                     {
                                         m.Description,
                                         m.ExceptionTypeId,
                                         m.Exception
                                     }).ToList();
                files.AddRange(exceptionData.Select(item => new ImportExceptionTypeMaster
                {
                    Description = item.Description,
                    Exception = item.Exception,
                    ExceptionTypeId = item.ExceptionTypeId
                }));
            }
            catch (Exception e)
            {
                LogFile.AddException("UploadRepository ExceptionListForFile", e.Message);
            }
            return files;
        }
        #endregion

        #region Save Import Multiple FileUploads
        /// <summary>
        /// SaveImportFileUploads
        /// </summary>
        /// <param name="filecount">total no of files uploaded</param>
        /// <param name="userId">UserId</param>
        /// <returns>FileImportId</returns>
        public int SaveImportMultipleFileUploads(int filecount, int userId, int FeedTypeId)
        {
            int flag;
            try
            {
                using (var context = new TransactionScope())
                {
                    var ifu = new ImportFileUpload
                    {
                        MultiFlag = true,
                        TotalFiles = filecount,
                        UploadDate = DateTime.UtcNow,
                        UploadType = "Multi",
                        UserId = userId,
                        MapFacilityType = "",
                        State = "",
                        FeedTypeId = FeedTypeId
                    };
                    _db.ImportFileUploads.Add(ifu);
                    _db.SaveChanges();
                    context.Complete();
                    flag = ifu.FileImportId;
                }
            }
            catch (Exception ex)
            {
                flag = 0;
                var st = new StackTrace(ex, true);
                var frame = st.GetFrame(0);
                var line = frame.GetFileLineNumber();
                LogFile.AddException("UploadRepository SaveImportMultipleFileUploads", ex.Message + " at Line: " + line);
            }
            return flag;
        }
        #endregion

        #region Get Multi File List
        public List<MultipleFiles> GetMultiFileList(int userId)
        {
            var files = new List<MultipleFiles>();
            try
            {
                var fileData = (from a in _db.ImportMultiFiles
                                join c in _db.ImportFileUploads on a.FileImportId equals c.FileImportId
                                join b in _db.ImportFileTypeMasters on a.FileTypeId equals b.FileTypeId
                                where c.UserId == userId
                                select new { a.FileId, a.FileName, a.FileOriginalName, a.UploadDate, b.FileType, c.FileImportId, a.FileTypeId, a.IsMultiCategory, a.IsRowWiseCategory, a.HasMaskingAbility, a.CustomerId, a.CustomerApiKey }).ToList();

                var categoryList = GetProfileDefination();
                var stateList = GetRegionDefinition();
                var licenceList = GetLicenceType();
                files = fileData.Select(e => new MultipleFiles
                {
                    FileId = e.FileId,
                    Name = e.FileName,
                    FileOriginalName = e.FileOriginalName,
                    UploadDate = Convert.ToDateTime(e.UploadDate),
                    Extension = e.FileType,
                    FileImportId = e.FileImportId,
                    CategoryList = categoryList,
                    StateList = stateList,
                    LicenceList = licenceList,
                    IsMultiCategory = e.IsMultiCategory,
                    IsRowWiseCategory = e.IsRowWiseCategory,
                    HasMaskingAbility = e.HasMaskingAbility,
                    CustomerId = e.CustomerId,
                    CustomerApiKey = e.CustomerApiKey
                }).OrderByDescending(p => p.UploadDate).ToList();
            }
            catch (Exception ex)
            {
                LogFile.AddException("UploadRepository GetMultiFileList", ex.Message);
            }
            return files;
        }
        #endregion

        #region MyRegion
        public IEnumerable<ImportFileUploadDtl> GetFileDetails(Expression<Func<ImportFileUploadDtl, bool>> where)
        {
            var result = new List<ImportFileUploadDtl>();
            try
            {
                result = _db.ImportFileUploadDtls.Where(where).ToList();
            }
            catch (Exception ex)
            {
                LogFile.AddException("UploadRepository GetFileDetails", ex.Message);
            }
            return result;
        }
        #endregion

        #region Save Api FileUploads
        public int SaveApiUploads(int filecount, int userId, string facilityType, string state)
        {
            int flag;
            try
            {
                using (var context = new TransactionScope())
                {
                    var ifu = new ImportFileUpload
                    {
                        MultiFlag = false,
                        TotalFiles = filecount,
                        UploadDate = DateTime.UtcNow,
                        UploadType = "Api",
                        UserId = userId,
                        MapFacilityType = facilityType,
                        State = state
                    };
                    _db.ImportFileUploads.Add(ifu);
                    _db.SaveChanges();
                    context.Complete();
                    flag = ifu.FileImportId;
                }
            }
            catch (Exception ex)
            {
                flag = 0;
                var st = new StackTrace(ex, true);
                var frame = st.GetFrame(0);
                var line = frame.GetFileLineNumber();
                LogFile.AddException("UploadRepository SaveApiUploads", ex.Message + " at Line: " + line);
            }
            return flag;
        }
        #endregion

        private int GetFileDataCount(int fileId)
        {
            int dataCount;
            try
            {
                var query = "Select * From Tbl_temp_" + fileId;
                dataCount = (from DataRow row in (ExportFile.RetriveDataTable(query)).Rows select row).ToList().Count;
            }
            catch (Exception ex)
            {
                LogFile.AddException("UploadRepo GetFileDataCount", ex.Message);
                dataCount = _db.ImporterProviders.Count(m => m.FileId == fileId);
            }
            if (dataCount == 0)
            {
                dataCount = _db.ImporterProviders.Count(m => m.FileId == fileId);
            }
            return dataCount;
        }

        #region Set MsFile Or Not
        /// <summary>
        /// SetMsFileOrNot
        /// </summary>
        /// <param name="fileId"></param>
        /// <returns></returns>
        public bool SetMsFileOrNot(int? fileId)
        {
            bool isActiveMsg = false;
            try
            {
                var data = _db.ImportFileUploadDtls.Find(fileId);
                if (data.IsMsFile)
                {
                    data.IsMsFile = false;
                    _db.Entry(data).CurrentValues.SetValues(data);

                    try
                    {
                        _db.Database.ExecuteSqlCommand("Update ImporterProvider set IsMsFile = 0 where FileId = " + fileId + ")");
                    }
                    catch { }
                }
                else
                {
                    data.IsMsFile = true;
                    _db.Entry(data).CurrentValues.SetValues(data);
                    try
                    {
                        _db.Database.ExecuteSqlCommand("Update ImporterProvider set IsMsFile = 1 where FileId = " + fileId + ")");
                    }
                    catch { }
                }
                _db.SaveChanges();
                isActiveMsg = true;
                return isActiveMsg;
            }
            catch (Exception e)
            {
                LogFile.AddException("UploadRepository SetMsFileOrNot", e.Message);
                return isActiveMsg;
            }
        }
        #endregion

        #region Json Url
        public string GetJsonUrl(string url, string year)
        {
            string jsonapiurl = "";
            try
            {
                if (string.IsNullOrEmpty(url))
                {
                    url = "https://vantage.homecarepulse.com/api/v2_1/get_client_awards";
                }
                if (string.IsNullOrEmpty(year))
                {
                    year = DateTime.Now.Year.ToString();
                }
                year = "[" + year + "]";
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                HttpWebRequest WebRequestObject = (HttpWebRequest)HttpWebRequest.Create(url);
                WebRequestObject.ContentType = "application/x-www-form-urlencoded";
                WebRequestObject.Method = "POST";
                string strNew = "&dev_key=FE3F97AF-CD85-48F0-AB1C-1BA92F00084E&years=" + year;
                using (var streamWriter = new StreamWriter(WebRequestObject.GetRequestStream()))
                {
                    streamWriter.Write(strNew);
                    streamWriter.Flush();
                    streamWriter.Close();
                }

                var httpResponse = (HttpWebResponse)WebRequestObject.GetResponse();
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    var result = streamReader.ReadToEnd();
                    var obj = JObject.Parse(result);
                    if (result.Length > 100)
                    {
                        result = result.Replace("{\"status\":\"ok\",\"results\":", "").TrimEnd('}');
                        jsonapiurl = PrintJson(result, year);
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("UploadController GetJsonUrl", ex.Message);
            }
            return jsonapiurl;
        }

        public static string PrintJson(string jsonresult, string year)
        {
            var jsonPath = "";
            try
            {
                year = year.Replace(",", "_").Replace("[", "").Replace("]", "");
                string monthName = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(DateTime.Now.Month) + "_" + year;
                var filename = string.Format("{0}_{1}", monthName, "HCP_Award.json");
                var path = General.ImagePath() + "\\Upload\\AwardJson\\" + filename;
                if (!File.Exists(path))
                {
                    using (var sw = File.CreateText(path))
                    {
                        sw.WriteLine(jsonresult);
                    }
                }
                else
                {
                    File.WriteAllText(path, jsonresult);
                }
                jsonPath = General.Sitename() + "/Upload/AwardJson/" + filename;
            }
            catch (Exception ex)
            {
                LogFile.AddException("UploadController PrintJson", ex.Message);
            }
            return jsonPath;
        }
        #endregion

        #region Get Company List
        /// <summary>
        /// GetProfileDefination
        /// </summary>
        /// <returns>returns list of ProfileDefinations</returns>
        public List<SelectListItem> GetCompanyList()
        {
            var result = new List<SelectListItem>();
            try
            {
                var companyList = _db.Customers.Where(m => m.IsDeleted == false && m.Active == true).OrderBy(m => m.CompanyName).ToList();
                result = companyList.Select(e => new SelectListItem { Text = e.CompanyName, Value = e.CustomerId.ToString() }).ToList();
            }
            catch (Exception ex)
            {
                LogFile.AddException("UploadRepository GetProfileDefination", ex.Message);
            }
            return result;
        }
        public List<SelectListItem> GetCustomerApiKeyList(int customerId)
        {
            var result = new List<SelectListItem>();
            try
            {
                var keyList = _db.CustomerAPIs.Where(m => m.CustomerId == customerId && m.IsDelete == false && m.IsActive == true).OrderBy(m => m.Name).ToList();
                result = keyList.Select(e => new SelectListItem { Text = e.Name, Value = e.APIKey }).ToList();
            }
            catch (Exception ex)
            {
                LogFile.AddException("UploadRepository GetCustomerApiKeyList", ex.Message);
            }
            return result;
        }
        public List<SelectListItem> GetFeedTypeList()
        {
            var result = new List<SelectListItem>();
            try
            {
                var keyList = _db.FeedTypes.OrderBy(e => e.PriorityOrder).ToList();
                result = keyList.Select(e => new SelectListItem { Text = e.FeedTypeName, Value = e.FeedTypeId.ToString() }).ToList();
            }
            catch (Exception ex)
            {
                LogFile.AddException("UploadRepository GetFeedTypeList", ex.Message);
            }
            return result;
        }
        #endregion

        public List<SelectListItem> GetProfileDefinationList()
        {
            var result = new List<SelectListItem>();
            try
            {
                var facilityList = _db.ProfileDefinitions.Where(m => m.IsCategory && m.ProfileDefinitionName != null && m.ProfileDefinitionName != "").OrderBy(m => m.ProfileDefinitionName).ToList();
                result = facilityList.Select(e => new SelectListItem { Text = e.ProfileDefinitionName, Value = e.ProfileDefinitionId.ToString() }).ToList();
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                var frame = st.GetFrame(0);
                var line = frame.GetFileLineNumber();
                LogFile.AddException("UploadRepository GetProfileDefination", ex.Message + " at Line: " + line);
            }
            return result;
        }

        #region Dispose
        private bool _disposed;
        private void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _db.Dispose();
                }
            }
            _disposed = true;
        }
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        #endregion
    }
}