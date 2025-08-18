using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using Carelike.Models;
using Carelike.Models.AdminModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Carelike.Models.Repository;
using Carelike.Enum;
using Carelike.Helper;
using System.Diagnostics;
using System.Web.Script.Serialization;

namespace Carelike.Controllers
{
    public class UploadController : SessionController
    {
        private readonly CareLikeDbEntities _db = DbContext.DbEntities();
        private readonly UploadRepository _uploadRepo = new UploadRepository();
        private readonly MappedTempDataRepository _repo = new MappedTempDataRepository();
        private readonly ImporterRepository _importerrepo = new ImporterRepository();

        #region Upload Get Method
        /// <summary>
        /// Upload
        /// </summary>
        /// <returns>Upload Files</returns>
        public ActionResult Upload()
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                ViewBag.FacilityTypeList = _uploadRepo.GetProfileDefination();
                ViewBag.StateList = _uploadRepo.GetRegionDefinition();
                ViewBag.LicenceTypeList = _uploadRepo.GetLicenceType();
                ViewBag.CompanyList = _uploadRepo.GetCompanyList();
                ViewBag.CustomerApiKeyList = _uploadRepo.GetCustomerApiKeyList(0);
                ViewBag.FeedTypeList = _uploadRepo.GetFeedTypeList();
                return View();
            }
            return RedirectToAction("Login", "Login");
        }
        #endregion

        #region GetFileHeader
        /// <summary>
        /// GetFileHeader
        /// </summary>
        /// <param name="fileName">FileName</param>
        /// <param name="header">Header row</param>
        /// <returns>headers as comms saperated string in json format</returns>
        public JsonResult GetFileHeader(string fileName, int header)
        {
            var headerString = ReturnHeaderString(fileName, header);
            return Json(headerString, JsonRequestBehavior.AllowGet);
        }

        public string ReturnHeaderString(string fileName, int header)
        {
            var headerString = "";
            try
            {
                #region Excel File
                if (fileName.ToLower().Contains(".xls") || fileName.ToLower().Contains(".xlsx"))
                {
                    DataTable dt = new DataTable();
                    if (ExportFile.FileDatatableList != null)
                    {
                        dt = ExportFile.FileDatatableList.Where(e => e.FileName == fileName).Select(e => e.Filedt).FirstOrDefault();
                    }
                    else
                    {
                        dt = ExportFile.GetExceldt(fileName);
                    }
                    if (header == 1)
                    {
                        if (dt != null)
                        {
                            for (var i = 0; i < dt.Columns.Count; i++)
                            {
                                if (i > 0)
                                {
                                    if (dt.Columns[i].ColumnName != "F" + (i + 1))
                                    {
                                        headerString += "," + dt.Columns[i].ColumnName.Replace(",", "");
                                    }
                                    //headerString += "," + (dt.Columns[i].ColumnName == "F" + (i + 1) ? "" : dt.Columns[i].ColumnName.Replace(",", ""));
                                }
                                else
                                {
                                    if (dt.Columns[i].ColumnName != "F" + (i + 1))
                                    {
                                        headerString = dt.Columns[i].ColumnName.Replace(",", "");
                                    }
                                    //headerString = (dt.Columns[i].ColumnName == "F" + (i + 1) ? "" : dt.Columns[i].ColumnName.Replace(",", ""));
                                }
                            }
                        }
                    }
                    else
                    {
                        if (dt != null)
                        {
                            for (var i = 0; i < dt.Columns.Count; i++)
                            {
                                if (header > 2)
                                {
                                    if (!string.IsNullOrEmpty(headerString))
                                    {
                                        headerString += "," + dt.Rows[header - 2].ItemArray[i];
                                    }
                                    else
                                    {
                                        headerString = dt.Rows[header - 2].ItemArray[i].ToString();
                                    }
                                }
                            }
                        }
                    }
                }
                #endregion

                #region xml File
                if (fileName.ToLower().Contains(".xml"))
                {
                    headerString = ReadXml.GetXmlHeaders(fileName);
                }
                #endregion

                #region Api
                if (fileName.ToLower().Contains(".json"))
                {
                    headerString = ReadJson.GetHeaders(fileName);
                }
                #endregion
            }
            catch (Exception ex)
            {
                LogFile.AddException("Upload ReturnHeaderString", ex.Message + ", InnerException: " + ex.InnerException + ", StackTrace: " + ex.StackTrace);
            }
            return headerString;
        }
        #endregion

        #region SaveFinalFileDetail
        /// <summary>
        /// SaveFileDetail
        /// </summary>
        /// <param name="filedata">_filedata</param>
        /// <returns>Partial view P_Files</returns>
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult SaveFileDetail(FileData filedata)
        {
            var fileList = new List<Files>();
            try
            {
                var userId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                var fileExtention = "";
                if (!filedata.FileName.ToLower().Contains(".json"))
                {
                    var originalDirectory = new DirectoryInfo(string.Format("{0}Upload", General.ImagePath()));
                    var pathString = Path.Combine(originalDirectory.ToString(), "UploadFiles");
                    var filePath = string.Format("{0}\\{1}", pathString, filedata.FileName);
                    fileExtention = Path.GetExtension(filePath);
                    fileExtention = fileExtention.Replace(".", "");
                }
                else
                {
                    fileExtention = "json";
                }

                var fileType = _db.ImportFileTypeMasters.Where(e => e.FileType == fileExtention).Select(e => e.FileTypeId).FirstOrDefault();
                //var fileData = _db.ImportFileFormats.Count(e => e.UserId == userId && e.FileTypeId == fileType);
                var fileData = _db.ImportFileFormats.Count(e => e.UserId == userId && e.OriginalHeaderColumns == filedata.OriginalHeaderString);

                #region Create New Format
                if (fileData == 0)
                {
                    var iff = new ImportFileFormat
                    {
                        FileTypeId = fileType,
                        Header = filedata.HeaderRow,
                        HeaderColumns = filedata.HeaderString ?? "",
                        OriginalHeaderColumns = filedata.OriginalHeaderString ?? "",
                        NameFormat = filedata.FileNameFormat,
                        UserId = Convert.ToInt32(Convert.ToString(Session["UserId"]))
                    };
                    _db.ImportFileFormats.Add(iff);
                    _db.SaveChanges();
                    var ifud = new ImportFileUploadDtl
                    {
                        ExceptionFlag = false,
                        FileName = filedata.FileName,
                        FileTypeId = fileType,
                        FileImportId = filedata.FileUploadId,
                        Footer = filedata.FooterRow,
                        Header = filedata.HeaderRow,
                        TotalError = 0,
                        TotalRecord = filedata.FooterRow - filedata.HeaderRow,
                        TotalSuccess = 0,
                        IsRejected = false,
                        MapFacilityType = filedata.CategoryName,
                        State = filedata.State,
                        FileOriginalName = filedata.FileOriginalName,
                        IsStaged = false,
                        MembershipId = !string.IsNullOrEmpty(filedata.LicenceType) ? filedata.LicenceType : "",
                        IsMultiCategory = filedata.IsMultiCategory,
                        IsRowWiseCategory = filedata.IsRowWiseCategory,
                        FileFormatId = iff.FileFormatId,
                        CustomerApiKey = filedata.CustomerApiKey,
                        CustomerId = filedata.CustomerId,
                        HasMaskingAbility = filedata.HasMaskingAbility
                    };
                    _db.ImportFileUploadDtls.Add(ifud);
                    _db.SaveChanges();

                    if (fileType == 1 || fileType == 2)
                    {
                        CreateTempTable(filedata.FileName, iff.HeaderColumns, filedata.StartingRow, ifud.FileId, iff.FileFormatId, true);
                    }
                    else if (fileType == 4)
                    {
                        ReadXml.CreateTempTable(filedata.FileName, iff.HeaderColumns, filedata.StartingRow, ifud.FileId, iff.FileFormatId, Convert.ToInt32(Convert.ToString(Session["UserId"])), true);
                    }
                    else if (fileType == 5)
                    {
                        ReadJson.CreateTempTable(filedata.FileName, iff.HeaderColumns, filedata.StartingRow, ifud.FileId, iff.FileFormatId, Convert.ToInt32(Convert.ToString(Session["UserId"])), true);
                    }
                }
                #endregion

                fileList = _uploadRepo.GetAllFileList(Convert.ToInt32(Convert.ToString(Session["UserId"])));
            }
            catch (Exception ex)
            {
                LogFile.AddException("UploadController SaveFileDetail", ex.Message);
            }
            return PartialView("P_Files", fileList);
        }
        #endregion

        #region GetHeaderRow
        /// <summary>
        /// GetHeaderRow
        /// </summary>
        /// <param name="fileName">File Name</param>
        /// <param name="categoryName">Category selected</param>
        /// <param name="state">State selected</param>
        /// <returns>FileData as jsonre response</returns>
        public FileData GetHeaderRow(string fileName, string categoryName, string state)
        {
            var filedata = new FileData();
            try
            {
                var dt = new DataTable();
                if (ExportFile.FileDatatableList != null)
                {
                    dt = ExportFile.FileDatatableList.Where(e => e.FileName == fileName).Select(e => e.Filedt).FirstOrDefault();
                }
                else
                {
                    if (fileName.ToLower().Contains(".xls") || fileName.ToLower().Contains(".xlsx"))
                        dt = ExportFile.GetExceldt(fileName);
                    if (fileName.ToLower().Contains(".xml"))
                        dt = ReadXml.GetXmlTableData(fileName);
                    if (fileName.ToLower().Contains(".json"))
                        dt = ReadJson.GetJsonData(fileName);
                }

                #region Excel File
                if (fileName.ToLower().Contains(".xls") || fileName.ToLower().Contains(".xlsx"))
                {
                    var hasHeader = true;
                    var a = 1;
                    if (dt != null)
                    {
                        for (var i = 0; i < dt.Columns.Count; i++)
                        {
                            if (dt.Columns[i].ToString() == "F" + (i + 1))
                            {
                                hasHeader = false;
                                a = -1;
                                break;
                            }
                        }
                    }

                    if (!hasHeader)
                    {
                        for (var i = 0; i < (dt.Rows.Count > 10 ? 10 : dt.Rows.Count); i++)
                        {
                            a = i + 1;
                            for (var j = 0; j < dt.Columns.Count; j++)
                            {
                                if (string.IsNullOrEmpty(dt.Rows[i].ItemArray[j].ToString()))
                                {
                                    a = -1;
                                    break;
                                }
                            }
                        }
                    }

                    filedata = new FileData
                    {
                        FileName = fileName,
                        HeaderRow = a,
                        StartingRow = a + 1,
                        FooterRow = dt != null ? dt.Rows.Count + 1 : 0,
                        FileNameFormat = GetFileNameFormat(fileName, categoryName, state)
                    };
                }
                #endregion

                #region xml File
                if (fileName.ToLower().Contains(".xml"))
                {
                    filedata = new FileData
                    {
                        FileName = fileName,
                        HeaderRow = 0,
                        StartingRow = 1,
                        FooterRow = dt != null ? dt.Rows.Count : 0,
                        FileNameFormat = GetFileNameFormat(fileName, categoryName, state)
                    };
                }
                #endregion

                #region json Api
                if (fileName.ToLower().Contains(".json"))
                {
                    filedata = new FileData
                    {
                        FileName = fileName,
                        HeaderRow = 0,
                        StartingRow = 1,
                        FooterRow = dt != null ? dt.Rows.Count : 0,
                        FileNameFormat = GetFileNameFormat(fileName, categoryName, state)
                    };
                }
                #endregion
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                var frame = st.GetFrame(0);
                var line = frame.GetFileLineNumber();
                LogFile.AddException("ExportFile GetExceldt", ex.Message + " at Line: " + line);
            }
            return filedata;
        }
        #endregion

        #region GetFileNameFormat
        /// <summary>
        /// GetFileNameFormat
        /// </summary>
        /// <param name="fileName">File Name</param>
        /// <param name="categoryName">Category selected</param>
        /// <param name="state">State selected</param>
        /// <returns>predicted file name format</returns>
        public string GetFileNameFormat1(string fileName, string categoryName, string state)
        {
            var format = "";
            try
            {
                #region Excel File
                if (fileName.ToLower().Contains(".xls") || fileName.ToLower().Contains(".xlsx"))
                {
                    var nameList = ExportFile.FileDatatableList[0].FileONWOExt.Split('_');
                    foreach (var item in nameList)
                    {
                        #region MyRegion

                        //if (_db.RegionDefinitions.Where(e => e.RegionTypeId == 1 && e.State == item).Count() > 0 && !Format.Contains("<StateCode>"))
                        //{
                        //    if (!string.IsNullOrEmpty(Format))
                        //    {
                        //        Format += "_<StateCode>";
                        //    }
                        //    else
                        //    {
                        //        Format = "<StateCode>";
                        //    }
                        //}
                        //else if (_db.ProfileDefinationShortForms.Where(e => e.ShortName == item).Count() > 0 && !Format.Contains("<ProfileDefinationShortForm>"))
                        //{
                        //    if (!string.IsNullOrEmpty(Format))
                        //    {
                        //        Format += "_<ProfileDefinationShortForm>";
                        //    }
                        //    else
                        //    {
                        //        Format = "<ProfileDefinationShortForm>";
                        //    }
                        //}
                        //else if (int.TryParse(item, out item1))
                        //{
                        //    if (!string.IsNullOrEmpty(Format))
                        //    {
                        //        Format += "_<yyyymmdd>";
                        //    }
                        //    else
                        //    {
                        //        Format = "<yyyymmdd>";
                        //    }
                        //} 

                        #endregion

                        if (item == state && !format.Contains("<StateCode>"))
                        {
                            if (!string.IsNullOrEmpty(format))
                            {
                                format += "_<StateCode>";
                            }
                            else
                            {
                                format = "<StateCode>";
                            }
                        }
                        else if (_db.ProfileDefinationShortForms.Any(e => e.ShortName == item && e.ProfileDefinationName == categoryName) && !format.Contains("<ProfileDefinationShortForm>"))
                        {
                            if (!string.IsNullOrEmpty(format))
                            {
                                format += "_<ProfileDefinationShortForm>";
                            }
                            else
                            {
                                format = "<ProfileDefinationShortForm>";
                            }
                        }
                        else
                        {
                            int item1;
                            if (!int.TryParse(item, out item1)) continue;
                            if (!string.IsNullOrEmpty(format))
                            {
                                format += "_<yyyymmdd>";
                            }
                            else
                            {
                                format = "<yyyymmdd>";
                            }
                        }
                    }
                }
                #endregion

                #region XML File
                if (fileName.ToLower().Contains(".xml"))
                {
                    var namexmlList = ExportFile.FileDatatableList[0].FileONWOExt.Split(' ');
                    if (namexmlList.Length > 1)
                    {
                        var dateFormat = namexmlList[0].Split('_');
                        foreach (var item in dateFormat)
                        {
                            Int64 item1;
                            if (!Int64.TryParse(item.Replace("-", ""), out item1)) continue;
                            if (!string.IsNullOrEmpty(format))
                            {
                                format += "_<yyyy-mm-dd-hhmmss> ";
                            }
                            else
                            {
                                format = "<yyyymmddhhmm> ";
                            }
                        }
                        var name = namexmlList[1].Split('_');
                        foreach (var item in name)
                        {
                            if (item == state && !format.Contains("<StateCode>"))
                            {
                                if (!string.IsNullOrEmpty(format))
                                {
                                    format += " <StateCode>";
                                }
                                else
                                {
                                    format = "<StateCode>";
                                }
                            }
                            else if (_db.ProfileDefinationShortForms.Any(e => e.ShortName == item && e.ProfileDefinationName == categoryName) && !format.Contains("<ProfileDefinationShortForm>"))
                            {
                                if (!string.IsNullOrEmpty(format))
                                {
                                    format += "_<ProfileDefinationShortForm>";
                                }
                                else
                                {
                                    format = "<ProfileDefinationShortForm>";
                                }
                            }
                            else
                            {
                                try
                                {
                                    var itemData = Convert.ToInt64(item.Replace("-", ""));
                                    if (!string.IsNullOrEmpty(format))
                                    {
                                        format += "_<yyyy-mm-dd-hhmmss>";
                                    }
                                    else
                                    {
                                        format = "<yyyy-mm-dd-hhmmss>";
                                    }
                                }
                                catch
                                {
                                    if (!string.IsNullOrEmpty(format))
                                    {
                                        format += "_" + item;
                                    }
                                    else
                                    {
                                        format = item;
                                    }
                                }
                            }
                        }
                    }
                }
                #endregion

                format += ".<extension>";
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                var frame = st.GetFrame(0);
                var line = frame.GetFileLineNumber();
                LogFile.AddException("ExportFile GetExceldt", ex.Message + " at Line: " + line);
            }
            return format;
        }

        public string GetFileNameFormat(string fileName, string categoryName, string state)
        {
            var format = "";
            try
            {
                #region Excel File
                if (fileName.ToLower().Contains(".xls") || fileName.ToLower().Contains(".xlsx"))
                {
                    var nameList = ExportFile.FileDatatableList[0].FileONWOExt.Split('_');
                    foreach (var item in nameList)
                    {
                        if (item.Contains("-"))
                        {
                            var stateCount = 0;
                            var categoryCount = 0;
                            foreach (var i1 in item.Split('-'))
                            {
                                if (_db.GetStateName().ToList().Count(m => m.State == i1) > 0)
                                {
                                    stateCount++;
                                }
                                if (_db.ProfileDefinationShortForms.Count(e => e.ShortName == i1) > 0)
                                {
                                    categoryCount++;
                                }
                            }
                            if (stateCount > categoryCount)
                            {
                                if (!string.IsNullOrEmpty(format))
                                {
                                    format += "_<StateCode>";
                                }
                                else
                                {
                                    format = "<StateCode>";
                                }
                            }
                            else if (stateCount < categoryCount)
                            {
                                if (!string.IsNullOrEmpty(format))
                                {
                                    format += "_<ProfileDefinationShortForm>";
                                }
                                else
                                {
                                    format = "<ProfileDefinationShortForm>";
                                }
                            }
                        }
                        else
                        {
                            if (item == state && !format.Contains("<StateCode>"))
                            {
                                if (!string.IsNullOrEmpty(format))
                                {
                                    format += "_<StateCode>";
                                }
                                else
                                {
                                    format = "<StateCode>";
                                }
                            }
                            else if (_db.ProfileDefinationShortForms.Any(e => e.ShortName == item && (categoryName.Contains(e.ProfileDefinationName) || e.ProfileDefinationName == categoryName)) && !format.Contains("<ProfileDefinationShortForm>"))
                            {
                                if (!string.IsNullOrEmpty(format))
                                {
                                    format += "_<ProfileDefinationShortForm>";
                                }
                                else
                                {
                                    format = "<ProfileDefinationShortForm>";
                                }
                            }
                            else
                            {
                                int item1;
                                if (!int.TryParse(item, out item1)) continue;
                                if (!string.IsNullOrEmpty(format))
                                {
                                    format += "_<yyyymmdd>";
                                }
                                else
                                {
                                    format = "<yyyymmdd>";
                                }
                            }
                        }
                    }
                }
                #endregion

                #region XML File
                if (fileName.ToLower().Contains(".xml"))
                {
                    var namexmlList = ExportFile.FileDatatableList[0].FileONWOExt.Split(' ');
                    if (namexmlList.Length > 1)
                    {
                        var dateFormat = namexmlList[0].Split('_');
                        foreach (var item in dateFormat)
                        {
                            Int64 item1;
                            if (!Int64.TryParse(item.Replace("-", ""), out item1)) continue;
                            if (!string.IsNullOrEmpty(format))
                            {
                                format += "_<yyyy-mm-dd-hhmmss>";
                            }
                            else
                            {
                                format = "<yyyymmddhhmm>";
                            }
                        }
                        var name = namexmlList[1].Split('_');
                        foreach (var item in name)
                        {
                            if (item == state && !format.Contains("<StateCode>"))
                            {
                                if (!string.IsNullOrEmpty(format))
                                {
                                    format += " <StateCode>";
                                }
                                else
                                {
                                    format = "<StateCode>";
                                }
                            }
                            else if (_db.ProfileDefinationShortForms.Any(e =>
                                        e.ShortName == item && (categoryName.Contains(e.ProfileDefinationName) ||
                                         e.ProfileDefinationName == categoryName)) && !format.Contains("<ProfileDefinationShortForm>"))
                            {
                                if (!string.IsNullOrEmpty(format))
                                {
                                    format += "_<ProfileDefinationShortForm>";
                                }
                                else
                                {
                                    format = "<ProfileDefinationShortForm>";
                                }
                            }
                            else
                            {
                                try
                                {
                                    var itemData = Convert.ToInt64(item.Replace("-", ""));
                                    if (!string.IsNullOrEmpty(format))
                                    {
                                        format += "_<yyyy-mm-dd-hhmmss>";
                                    }
                                    else
                                    {
                                        format = "<yyyy-mm-dd-hhmmss>";
                                    }
                                }
                                catch
                                {
                                    if (!string.IsNullOrEmpty(format))
                                    {
                                        format += "_" + item;
                                    }
                                    else
                                    {
                                        format = item;
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        var name = ExportFile.FileDatatableList[0].FileONWOExt.Split('_');
                        foreach (var item in name)
                        {
                            if (item == state && !format.Contains("<StateCode>"))
                            {
                                if (!string.IsNullOrEmpty(format))
                                {
                                    format += " <StateCode>";
                                }
                                else
                                {
                                    format = "<StateCode>";
                                }
                            }
                            else if (_db.ProfileDefinationShortForms.Any(e => e.ShortName == item && (categoryName.Contains(e.ProfileDefinationName) || e.ProfileDefinationName == categoryName)) && !format.Contains("<ProfileDefinationShortForm>"))
                            {
                                if (!string.IsNullOrEmpty(format))
                                {
                                    format += "_<ProfileDefinationShortForm>";
                                }
                                else
                                {
                                    format = "<ProfileDefinationShortForm>";
                                }
                            }
                            else
                            {
                                try
                                {
                                    var itemData = Convert.ToInt64(item.Replace("-", ""));
                                    if (!string.IsNullOrEmpty(format))
                                    {
                                        format += "_<yyyy-mm-dd-hhmmss>";
                                    }
                                    else
                                    {
                                        format = "<yyyy-mm-dd-hhmmss>";
                                    }
                                }
                                catch
                                {
                                    if (!string.IsNullOrEmpty(format))
                                    {
                                        format += "_" + item;
                                    }
                                    else
                                    {
                                        format = item;
                                    }
                                }
                            }
                        }
                    }
                }
                #endregion

                format += ".<extension>";

                #region json Api
                if (fileName.ToLower().Contains(".json"))
                {
                    try
                    {
                        var apiUri = new Uri(fileName);
                        var host = apiUri.Host;
                        format += host;
                    }
                    catch (Exception ex)
                    {
                        LogFile.AddException("Upload GetFileNameFormat", ex.Message);
                        format += ".<extension>";
                    }
                }
                #endregion
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                var frame = st.GetFrame(0);
                var line = frame.GetFileLineNumber();
                LogFile.AddException("ExportFile GetExceldt", ex.Message + " at Line: " + line);
            }
            return format;
        }
        #endregion

        #region CreateTempTable
        /// <summary>
        /// CreateTempTable
        /// </summary>
        /// <param name="fileName">File Name</param>
        /// <param name="headerString">Headers as comma saperated string</param>
        /// <param name="startingRecord">Starting row</param>
        /// <param name="tableName">Table Name</param>
        public void CreateTempTable(string fileName, string headerString, int startingRecord, int tableName, int FileFormatId, bool importData)
        {
            try
            {
                var finalColumns = string.Empty;
                var dt = ExportFile.FileDatatableList != null ? ExportFile.FileDatatableList.Where(e => e.FileName == fileName).Select(e => e.Filedt).FirstOrDefault() : ExportFile.GetExceldt(fileName);
                if (dt != null)
                {
                    #region GetExcel Data into Datatable
                    //headerString = headerString.TrimEnd(',');
                    for (var i = startingRecord - 3; i >= 0; i--)
                    {
                        var dr = dt.Rows[i];
                        dr.Delete();
                    }

                    for (var j = headerString.Split(',').Count() - 1; j >= 0; j--)
                    {
                        if (string.IsNullOrEmpty(headerString.Split(',')[j].Trim()))
                        {
                            dt.Columns.RemoveAt(j);
                        }
                        else
                        {
                            if (string.IsNullOrEmpty(finalColumns))
                            {
                                finalColumns = headerString.Split(',')[j];
                            }
                            else
                            {
                                finalColumns += "," + headerString.Split(',')[j];
                            }
                        }
                    }

                    finalColumns = string.Join(",", finalColumns.Split(',').Reverse().ToArray());
                    dt.AcceptChanges();
                    #endregion

                    var dBconString = ConfigurationManager.ConnectionStrings["CareLikeDbConnection"].ConnectionString;

                    #region Create Table
                    var tblName = "Tbl_temp_" + tableName; //FileName.Replace(extension, "");
                    var tableContent = ""; //"CREATE TABLE [dbo].[" + tblName + "](";
                    foreach (var c in finalColumns.Split(',')) //loop through the columns. 
                    {
                        if (!string.IsNullOrEmpty(tableContent))
                        {
                            tableContent += ", [" + c + "] [nvarchar](max) NULL ";
                        }
                        else
                        {
                            tableContent = "IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES   WHERE TABLE_SCHEMA = N'dbo'  AND TABLE_NAME = N'" + tblName + "') BEGIN DROP TABLE [dbo].[" + tblName + "] END  CREATE TABLE [dbo].[" + tblName + "]( [TempId] [int] IDENTITY(1,1) NOT NULL," +
                                           "[" + c + "] [nvarchar](max) NULL ";
                        }

                    }
                    tableContent += " , CONSTRAINT [PK_dbo." + tblName +
                                    "] PRIMARY KEY CLUSTERED([TempId] ASC) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 80) ON [PRIMARY] ) ON [PRIMARY]";

                    _db.Database.ExecuteSqlCommand(tableContent);
                    #endregion

                    #region InsertData
                    string[] colarr = finalColumns.Split(',');
                    List<string> dtcolarr = new List<string>();

                    foreach (DataColumn dc in dt.Columns)
                    {
                        dtcolarr.Add(dc.ColumnName);
                    }
                    dtcolarr = dtcolarr.Where(x => colarr.Contains(x)).ToList();
                    colarr = colarr.Where(x => dtcolarr.Contains(x)).ToArray();

                    if (dtcolarr.Count == colarr.Length)
                    {
                        using (var con = new SqlConnection(dBconString))
                        {
                            using (var sqlBulkCopy = new SqlBulkCopy(con))
                            {
                                sqlBulkCopy.DestinationTableName = "dbo." + tblName + "";

                                for (var i = 0; i < dtcolarr.Count; i++)
                                {
                                    sqlBulkCopy.ColumnMappings.Add(dtcolarr[i], colarr[i]);
                                }
                                con.Open();
                                sqlBulkCopy.WriteToServer(dt);
                                con.Close();
                                if (importData)
                                {
                                    _importerrepo.AutoImportCustomColumn(tableName, FileFormatId);
                                    _importerrepo.ImportData(tableName, Convert.ToInt32(Convert.ToString(Session["UserId"])));
                                    _importerrepo.ImportQuestionData(tableName, Convert.ToInt32(Convert.ToString(Session["UserId"])));
                                }
                            }
                        }
                    }
                    #endregion
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("CreateTempTable", ex.Message);
            }
        }
        #endregion

        #region SaveDirectFiles
        public ActionResult GetFileList()
        {
            var files = new List<Files>();
            try
            {
                files = _uploadRepo.GetAllFileList(Convert.ToInt32(Convert.ToString(Session["UserId"])));
            }
            catch (Exception ex)
            {
                LogFile.AddException("GetFileList", ex.Message);
            }
            return PartialView("P_Files", files);
        }
        #endregion

        #region DeleteMappedData
        public ActionResult DeleteMappedData(int? fileId)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                var userId = Convert.ToInt32(Session["UserId"].ToString());
                var flag = _uploadRepo.DeleteMappedData(Convert.ToInt32(fileId), userId);
                if (flag == false)
                    ViewBag.ErrorMessage = "Please try again :(";
                else
                    ViewBag.SuccessMessage = "Record deleted successfully. :)";
                ViewBag.FormType = "";
            }
            var files = new List<Files>();
            try
            {
                files = _uploadRepo.GetAllFileList(Convert.ToInt32(Convert.ToString(Session["UserId"])));
            }
            catch (Exception ex)
            {
                LogFile.AddException("DeleteMappedData", ex.Message);
            }
            return PartialView("P_Files", files);
        }
        #endregion

        #region GetExceptionList
        public JsonResult GetExceptionList(int? fileId)
        {
            var errorList = new List<ImportExceptionTypeMaster>();
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                errorList = _uploadRepo.ExceptionListForFile(Convert.ToInt32(fileId));
            }
            return Json(new { errorList }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Get Mapped File Data
        public JsonResult FnPaging()
        {
            var searchpara = Request.Params["sSearch"];
            var sortablecol = Request.Params["iSortCol_0"];
            var sortorder = Request.Params["sSortDir_0"];
            var iDisplayStartstr = Request.Params["iDisplayStart"];
            int iDisplayStart = Convert.ToInt16(iDisplayStartstr);
            var iDisplayLengthstr = Request.Params["iDisplayLength"];
            int iDisplayLength = Convert.ToInt16(iDisplayLengthstr);
            var fileId = Request.Params["FileId"];
            int fileFormatId = Convert.ToInt32(Request.Params["fileFormatId"]);

            var model = _repo.GetList(searchpara, sortablecol, sortorder, fileId, fileFormatId).ToList();
            var data = model.Skip(iDisplayStart).Take(iDisplayLength).ToList();
            var count = model.Count.ToString(CultureInfo.InvariantCulture);
            var strarr = new string[data.Count][];
            for (var i = 0; i < data.Count; i++)
            {
                var subaray = new string[16];
                subaray[0] = data[i].FaciltyName;
                subaray[1] = data[i].FKAName;
                subaray[2] = data[i].LAName;
                subaray[3] = data[i].FacilityId;

                subaray[4] = data[i].StateLicensedBeds;
                subaray[5] = data[i].ProfileDefinition;
                subaray[6] = data[i].MedicareLicensedBeds;
                subaray[7] = data[i].LicenceType;
                subaray[8] = data[i].LicenceExpiryDate;
                subaray[9] = data[i].LicenseNumber;
                subaray[10] = data[i].PAddress;
                if (!string.IsNullOrEmpty(data[i].PCity))
                    subaray[10] += ", " + data[i].PCity;
                if (!string.IsNullOrEmpty(data[i].PState))
                    subaray[10] += ", " + data[i].PState;
                if (!string.IsNullOrEmpty(data[i].PCounty))
                    subaray[10] += ", " + data[i].PCounty;
                if (!string.IsNullOrEmpty(data[i].PZip))
                    subaray[10] += ", " + data[i].PZip;
                subaray[11] = data[i].MAddress;
                if (!string.IsNullOrEmpty(data[i].MCity))
                    subaray[11] += ", " + data[i].MCity;
                if (!string.IsNullOrEmpty(data[i].MState))
                    subaray[11] += ", " + data[i].MState;
                if (!string.IsNullOrEmpty(data[i].MCounty))
                    subaray[11] += ", " + data[i].MCounty;
                if (!string.IsNullOrEmpty(data[i].MZip))
                    subaray[11] += ", " + data[i].MZip;
                subaray[12] = data[i].Phone;
                subaray[13] = data[i].Fax;
                subaray[14] = data[i].Email;
                subaray[15] = data[i].WebsiteUrl;
                strarr[i] = subaray;
            }
            return Json(new
            {
                sEcho = Request.Params["sEcho"],
                recordsTotal = count,
                recordsFiltered = count,
                iTotalRecords = count,
                iTotalDisplayRecords = count,
                aaData = strarr
            }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Multi File Upload

        #region Save Uploaded File
        [HttpPost]
        public ActionResult MultipleFileUpload()
        {
            var fileList = new List<MultipleFiles>();
            try
            {
                var count = 0;
                var userId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                fileList.AddRange(_uploadRepo.GetMultiFileList(Convert.ToInt32(Convert.ToString(Session["UserId"]))));

                string IsMultiCat = Convert.ToString(Request.Form["IsMultiCat"]);
                string CatType = Convert.ToString(Request.Form["CatType"]);
                string HasAbility = Convert.ToString(Request.Form["HasAbility"]);
                string cmpId = Convert.ToString(Request.Form["CustomerId"]);
                string apiKey = Convert.ToString(Request.Form["CustomerApiKey"]);
                string HasEpicFile = Convert.ToString(Request.Form["HasEpicFile"]);
                int FeedTypeId = Convert.ToInt32(Request.Form["FeedTypeId"]);
                string customerApiKey = null;
                int? customerId = null;

                bool hasMaskingAbility = false;
                if (!string.IsNullOrEmpty(HasAbility) && HasAbility.ToLower() == "true")
                {
                    hasMaskingAbility = true;
                }

                if (!string.IsNullOrEmpty(cmpId))
                {
                    cmpId = cmpId.Replace(",", "").Replace("null", "");
                    customerId = Convert.ToInt32(cmpId);

                    if (!string.IsNullOrEmpty(apiKey) && customerId > 0)
                    {
                        customerApiKey = apiKey.Replace(",", "");
                        hasMaskingAbility = true;
                    }
                }

                var categoryList = _uploadRepo.GetProfileDefination();
                var stateList = _uploadRepo.GetRegionDefinition();
                var licenceList = _uploadRepo.GetLicenceType();
                var tempfileList = new List<MultipleFiles>();

                List<Duplicatefiledata> _duplicateData = new List<Duplicatefiledata>();
                foreach (var file in Request.Files.Cast<string>().Select(fileName => Request.Files[fileName]).Where(file => file != null))
                {
                    if (file.ContentLength > 0)
                    {
                        var fileExtention = Path.GetExtension(file.FileName);

                        if (fileExtention != null)
                        {
                            var fileDatatble = new MultipleFiles
                            {
                                FileId = count,
                                FileOriginalName = file.FileName,
                                Extension = fileExtention.Replace(".", ""),
                                Name = file.FileName.Replace(fileExtention, "") + (DateTime.Now.ToShortDateString() + DateTime.Now.ToShortTimeString()).Replace("/", "").Replace("-", "").Replace(" ", "").Replace(":", "") + fileExtention,
                                UploadDate = DateTime.Now,
                                CategoryList = categoryList,
                                StateList = stateList,
                                LicenceList = licenceList,
                                IsMultiCategory = (IsMultiCat == "Multi" ? true : false),
                                IsRowWiseCategory = (CatType == "Row" ? true : false),
                                HasMaskingAbility = hasMaskingAbility,
                                CustomerId = customerId,
                                CustomerApiKey = customerApiKey
                            };
                            var _duplicateFileData = _db.ImportFileUploadDtls.Where(e => e.FileOriginalName == file.FileName && e.IsRejected == false).FirstOrDefault();
                            if (_duplicateFileData != null)
                            {
                                fileDatatble.IsDuplicate = true;
                                _duplicateData.Add(new Duplicatefiledata()
                                {
                                    category = _duplicateFileData.MapFacilityType,
                                    Cattype = _duplicateFileData.IsRowWiseCategory,
                                    extention = fileExtention,
                                    fileName = fileDatatble.Name,
                                    fileOriginalName = file.FileName,
                                    IsMultiCat = _duplicateFileData.IsMultiCategory,
                                    licenceType = _duplicateFileData.MembershipId,
                                    state = _duplicateFileData.State,
                                    HasMaskingAbility = _duplicateFileData.HasMaskingAbility,
                                    CustomerId = _duplicateFileData.CustomerId,
                                    CustomerApiKey = _duplicateFileData.CustomerApiKey
                                });
                                ViewBag.IsDuplicateFile = true;
                            }
                            tempfileList.Add(fileDatatble);

                            var originalDirectory = new DirectoryInfo(string.Format("{0}Upload", Server.MapPath(@"\")));
                            var pathString = Path.Combine(originalDirectory.ToString(), "UploadFiles");
                            var isExists = Directory.Exists(pathString);
                            if (!isExists)
                            {
                                Directory.CreateDirectory(pathString);
                            }
                            var path = string.Format("{0}\\{1}", pathString, fileDatatble.Name);
                            file.SaveAs(path);
                            count++;
                        }
                    }
                }

                var importId = _uploadRepo.SaveImportMultipleFileUploads(count, userId, FeedTypeId);

                _duplicateData = _duplicateData.Select(e => new Duplicatefiledata()
                {
                    importId = importId,
                    category = e.category,
                    Cattype = e.Cattype,
                    extention = e.extention.Replace(".", ""),
                    fileName = e.fileName,
                    fileOriginalName = e.fileOriginalName,
                    IsMultiCat = e.IsMultiCat,
                    licenceType = e.licenceType,
                    state = e.state,
                    HasMaskingAbility = e.HasMaskingAbility,
                    CustomerId = e.CustomerId,
                    CustomerApiKey = e.CustomerApiKey
                }).ToList();

                var multiFileList = tempfileList.Select(item => new MultipleFiles
                {
                    FileId = item.FileId,
                    FileOriginalName = item.FileOriginalName,
                    Extension = item.Extension,
                    Name = item.Name,
                    UploadDate = item.UploadDate,
                    CategoryList = item.CategoryList,
                    StateList = item.StateList,
                    LicenceList = item.LicenceList,
                    FileImportId = importId,
                    IsMultiCategory = (IsMultiCat == "Multi" ? true : false),
                    IsRowWiseCategory = (CatType == "Row" ? true : false),
                    IsDuplicate = item.IsDuplicate,
                    HasMaskingAbility = hasMaskingAbility,
                    CustomerId = customerId,
                    CustomerApiKey = customerApiKey
                }).ToList();

                fileList.AddRange(multiFileList);
                fileList = fileList.Where(e => e.IsDuplicate != true).ToList();
                ViewBag.DuplicateData = _duplicateData.FirstOrDefault();
                if (tempfileList.Any())
                {
                    foreach (var fileItem in tempfileList)
                    {
                        var fileType = _db.ImportFileTypeMasters.Where(e => e.FileType == fileItem.Extension).Select(e => e.FileTypeId).FirstOrDefault();
                        var multiFile = new ImportMultiFile
                        {
                            FileImportId = importId,
                            FileName = fileItem.Name,
                            FileTypeId = fileType,
                            FileOriginalName = fileItem.FileOriginalName,
                            UploadDate = fileItem.UploadDate,
                            IsMultiCategory = (IsMultiCat == "Multi" ? true : false),
                            IsRowWiseCategory = (CatType == "Row" ? true : false),
                            HasMaskingAbility = hasMaskingAbility,
                            CustomerId = customerId,
                            CustomerApiKey = customerApiKey
                        };
                        _db.ImportMultiFiles.Add(multiFile);
                        _db.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("UploadController MultipleFileUpload", ex.Message);
            }

            return PartialView("P_MultipleFiles", fileList);
        }
        #endregion

        #region Process File
        public JsonResult ProcessMultipleFile(string fileName, int importId, string extention, string fileOriginalName,
            string category, string state, string licenceType, bool IsMultiCat, bool Cattype, bool? hasMaskingAbility, int? customerId, string customerApiKey)
        {
            var fileInfo = new FileData();
            fileInfo.IsMultiCategory = IsMultiCat;
            fileInfo.IsRowWiseCategory = Cattype;
            try
            {
                #region Process Excel File
                if (extention == "xls" || extention == "xlsx")
                {
                    ExportFile.FileDatatableList = new List<FileDtList>();
                    var fileDatatble = new FileDtList
                    {
                        FileOriginalName = fileOriginalName,
                        extension = extention,
                        FileONWOExt = fileOriginalName.Replace("." + extention, ""),
                        FileName = fileName,
                        Filedt = ExportFile.GetExceldt(fileName)
                    };
                    ExportFile.FileDatatableList.Add(fileDatatble);
                    if (ExportFile.FileDatatableList.Any())
                    {
                        fileInfo = GetHeaderRow(ExportFile.FileDatatableList[0].FileName, category, state);
                    }
                    fileInfo.FileUploadId = importId;
                    fileInfo.CategoryName = category;
                    fileInfo.State = state;
                    fileInfo.LicenceType = licenceType;
                    fileInfo.FileOriginalName = fileOriginalName;
                    fileInfo.IsMultiCategory = IsMultiCat;
                    fileInfo.IsRowWiseCategory = Cattype;
                    fileInfo.HasMaskingAbility = (hasMaskingAbility == true );
                    fileInfo.CustomerId = customerId;
                    fileInfo.CustomerApiKey = customerApiKey;
                    #region MyRegion
                    var userId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                    var fileType = _db.ImportFileTypeMasters.Where(e => e.FileType == "xlsx").Select(e => e.FileTypeId).FirstOrDefault();
                    var fileData1 = _db.ImportFileFormats.Where(e => e.UserId == userId && e.FileTypeId == fileType).ToList();
                    if (fileData1.Count() > 0)
                    {
                        var hasException = false;
                        var IsProcessed = false;
                        foreach (var item in ExportFile.FileDatatableList)
                        {
                            var fileData = FindExistingFileHeader(item.Filedt, fileData1);

                            var isDuplicate = _uploadRepo.IsDuplicateFile(item.FileOriginalName, userId);
                            var fileId = _uploadRepo.SaveImportMultiFileUploadDetails(item.FileName, item.FileOriginalName, category,
                                state, licenceType, fileInfo.FileUploadId, fileType, fileData.Header, fileInfo.FooterRow, IsMultiCat,
                                Cattype, fileData.FileFormatId, hasMaskingAbility == true, customerId, customerApiKey);
                            fileInfo.FileId = fileId;
                            if (fileData.FileFormatId > 0)
                            {
                                IsProcessed = true;
                                #region Check for Exception
                                if (isDuplicate)
                                {
                                    _uploadRepo.SaveFileException(fileId, (int)ExceptionTypeEnum.DuplicateFile);
                                    ResolveDuplicateFile(fileId, (int)ExceptionTypeEnum.DuplicateFile);
                                    hasException = true;
                                }
                                //if (fileInfo.FileNameFormat != fileData.NameFormat)
                                //{
                                //    _uploadRepo.SaveFileException(fileId, (int)ExceptionTypeEnum.InvalidNameFormat);
                                //    hasException = true;
                                //}
                                #endregion
                            }
                            else
                            {
                                var fileHeader = ReturnHeaderString(item.FileName, fileData.Header).Split(',');
                                fileHeader = fileHeader.Where(e => !string.IsNullOrEmpty(e)).ToArray();
                                var fileHeaderStr = string.Join(",", fileHeader);
                                if (fileHeaderStr != fileData.HeaderColumns)
                                {
                                    fileInfo.HasHeaderError = true;
                                    _uploadRepo.SaveFileException(fileId, (int)ExceptionTypeEnum.InvalidHeaderFormat);
                                    hasException = true;
                                }
                            }

                            if (hasException)
                            {
                                _uploadRepo.EditImportFileUploadDetails(fileId, false);
                            }
                            else
                            {
                                CreateTempTable(item.FileName, fileData.HeaderColumns, fileInfo.StartingRow, fileId, 0, false);
                            }
                        }
                        fileInfo.Exceptionflag = hasException;
                        fileInfo.IsProcessed = IsProcessed;
                    }
                    #endregion
                }
                #endregion

                #region Process xml File
                if (extention == "xml")
                {
                    ExportFile.FileDatatableList = new List<FileDtList>();
                    var fileDatatble = new FileDtList
                    {
                        FileOriginalName = fileOriginalName,
                        extension = extention,
                        FileONWOExt = fileOriginalName.Replace("." + extention, ""),
                        FileName = fileName,
                        Filedt = ReadXml.GetXmlTableData(fileName)
                    };
                    ExportFile.FileDatatableList.Add(fileDatatble);
                    if (ExportFile.FileDatatableList.Any())
                    {
                        fileInfo = GetHeaderRow(ExportFile.FileDatatableList[0].FileName, category, state);
                    }
                    fileInfo.FileUploadId = importId;
                    fileInfo.CategoryName = category;
                    fileInfo.State = state;
                    fileInfo.LicenceType = licenceType;
                    fileInfo.FileOriginalName = fileOriginalName;
                    fileInfo.IsMultiCategory = IsMultiCat;
                    fileInfo.IsRowWiseCategory = Cattype;
                    fileInfo.HasMaskingAbility = (hasMaskingAbility == true);
                    fileInfo.CustomerId = customerId;
                    fileInfo.CustomerApiKey = customerApiKey;
                    #region MyRegion
                    var userId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                    var fileType = _db.ImportFileTypeMasters.Where(e => e.FileType == "xml").Select(e => e.FileTypeId).FirstOrDefault();
                    var fileData1 = _db.ImportFileFormats.Where(e => e.UserId == userId && e.FileTypeId == fileType).ToList();
                    if (fileData1.Count() > 0)
                    {
                        var hasException = false;
                        var IsProcessed = false;
                        foreach (var item in ExportFile.FileDatatableList)
                        {
                            var fileData = FindExistingFileHeader(item.Filedt, fileData1);
                            var isDuplicate = _uploadRepo.IsDuplicateFile(item.FileOriginalName, userId);
                            var fileId = _uploadRepo.SaveImportMultiFileUploadDetails(item.FileName, item.FileOriginalName, category, state, licenceType, fileInfo.FileUploadId, fileType, fileData.Header, fileInfo.FooterRow, IsMultiCat, Cattype, fileData.FileFormatId,
                                (hasMaskingAbility == true), customerId, customerApiKey);
                            fileInfo.FileId = fileId;
                            if (fileData.FileFormatId > 0)
                            {
                                IsProcessed = true;
                                #region Check for Exception
                                if (isDuplicate)
                                {
                                    _uploadRepo.SaveFileException(fileId, (int)ExceptionTypeEnum.DuplicateFile);
                                    ResolveDuplicateFile(fileId, (int)ExceptionTypeEnum.DuplicateFile);
                                    hasException = true;
                                }
                                //if (fileInfo.FileNameFormat != fileData.NameFormat)
                                //{
                                //    _uploadRepo.SaveFileException(fileId, (int)ExceptionTypeEnum.InvalidNameFormat);
                                //    hasException = true;
                                //}


                                #endregion
                            }
                            else
                            {
                                var fileHeader = ReturnHeaderString(item.FileName, fileData.Header).Split(',');
                                fileHeader = fileHeader.Where(e => !string.IsNullOrEmpty(e)).ToArray();
                                var fileHeaderStr = string.Join(",", fileHeader);
                                if (fileHeaderStr != fileData.HeaderColumns)
                                {
                                    fileInfo.HasHeaderError = true;
                                    _uploadRepo.SaveFileException(fileId, (int)ExceptionTypeEnum.InvalidHeaderFormat);
                                    hasException = true;
                                }
                            }

                            if (hasException)
                            {
                                _uploadRepo.EditImportFileUploadDetails(fileId, false);
                            }
                            else
                            {
                                ReadXml.CreateTempTable(item.FileName, fileData.HeaderColumns, fileInfo.StartingRow, fileId, fileData.FileFormatId, Convert.ToInt32(Convert.ToString(Session["UserId"])), true);
                            }
                        }
                        fileInfo.Exceptionflag = hasException;
                        fileInfo.IsProcessed = IsProcessed;
                    }
                    #endregion
                }
                #endregion

                #region Delete From ImportMultiFile
                var multiData = _db.ImportMultiFiles.FirstOrDefault(m => m.FileImportId == importId && m.FileName == fileName);
                if (multiData != null)
                {
                    _db.Entry(multiData).State = EntityState.Deleted;
                    _db.SaveChanges();
                }
                #endregion
            }
            catch (Exception ex)
            {
                LogFile.AddException("ProcessMultipleFile", ex.Message);
            }
            return Json(new { fileInfo }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Get Not Processed File List
        public ActionResult GetMultiFileList()
        {
            var files = new List<MultipleFiles>();
            try
            {
                files = _uploadRepo.GetMultiFileList(Convert.ToInt32(Convert.ToString(Session["UserId"])));
            }
            catch (Exception ex)
            {
                LogFile.AddException("GetFileList", ex.Message);
            }
            return PartialView("P_MultipleFiles", files);
        }
        #endregion

        #region Get Saved Files List
        public ActionResult GetSavedMultiFilesList()
        {
            var files = new List<Files>();
            try
            {
                files = _uploadRepo.GetAllFileList(Convert.ToInt32(Convert.ToString(Session["UserId"])));
            }
            catch (Exception ex)
            {
                LogFile.AddException("GetSavedMultiFilesList", ex.Message);
            }
            return PartialView("P_Files", files);
        }
        #endregion
        #endregion

        #region ResolveDuplicateFile
        public void ResolveDuplicateFile(int fileId, int ExceptionId)
        {
            try
            {
                var userId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                var count = _uploadRepo.ExceptionListForFile(fileId).Count(e => e.ExceptionTypeId != ExceptionId);
                var fileDetail = _uploadRepo.GetFileDetails(e => e.FileId == fileId).FirstOrDefault();
                var fileCount = _uploadRepo.GetFileDetails(e => e.FileOriginalName == fileDetail.FileOriginalName).Count();
                var fileData = _db.ImportFileFormats.FirstOrDefault(e => e.UserId == userId && e.FileFormatId == fileDetail.FileFormatId);
                if (fileDetail != null)
                {
                    if (fileDetail.FileTypeId == (int)FiletypeEnum.json)
                    {
                        _uploadRepo.EditImportFileUploadDetails(fileId, count > 0, fileDetail.FileOriginalName);
                    }
                    else
                    {
                        _uploadRepo.EditImportFileUploadDetails(fileId, count > 0, fileDetail.FileOriginalName + "(" + (fileCount - 1) + ")");
                    }
                    _db.Database.ExecuteSqlCommand("update ImportFileException set IsResolved = 1 , ResolveDate= '" + DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss") + "', ResolveBy=" + userId + " where FileId = " + fileId + " and ExceptionTypeId=" + ExceptionId);
                    if (count == 0 && fileData != null)
                    {
                        if (fileDetail.FileTypeId == 1 || fileDetail.FileTypeId == 2)
                        {
                            CreateTempTable(fileDetail.FileName, fileData.HeaderColumns, fileDetail.Header + 1, fileId, fileDetail.FileFormatId, true);

                        }
                        else if (fileDetail.FileTypeId == 4)
                        {
                            ReadXml.CreateTempTable(fileDetail.FileName, fileData.HeaderColumns, fileDetail.Header + 1, fileId, fileDetail.FileFormatId, Convert.ToInt32(Convert.ToString(Session["UserId"])), true);

                        }
                        else if (fileDetail.FileTypeId == 5)
                        {
                            ReadJson.CreateTempTable(fileDetail.FileOriginalName, fileData.HeaderColumns, fileDetail.Header + 1, fileId, fileDetail.FileFormatId, Convert.ToInt32(Convert.ToString(Session["UserId"])), true);
                            //AutoImportCustomColumn(fileId, fileDetail.FileFormatId);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("UploadController ResolveDuplicateFile", ex.Message);
            }
        }
        #endregion

        #region GetExistingNameFormat
        public JsonResult GetExistingNameFormat(int FileId)
        {
            var name = string.Empty;
            var currentFileFormat = string.Empty;
            var fileFormatId = 0;
            try
            {
                var data = (from ifud in _db.ImportFileUploadDtls
                            join ifu in _db.ImportFileUploads on ifud.FileImportId equals ifu.FileImportId
                            join iff in _db.ImportFileFormats on new { a = ifu.UserId, b = ifud.FileTypeId } equals new { a = iff.UserId, b = iff.FileTypeId }
                            where ifud.FileId == FileId
                            select new { iff.NameFormat, iff.FileFormatId }).FirstOrDefault();
                if (data != null)
                {
                    name = data.NameFormat;
                    fileFormatId = data.FileFormatId;
                }

                var fileData = _uploadRepo.GetFileDetails(e => e.FileId == FileId).FirstOrDefault();
                if (fileData != null)
                {
                    currentFileFormat = GetFileNameFormat(fileData.FileOriginalName, fileData.MapFacilityType, fileData.State);
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("UploadController GetExistingNameFormat", ex.Message);
            }
            return Json(new { Name = name, FileFormatId = fileFormatId, currentFileFormat }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region ResolveNameFormat
        [ValidateInput(false)]
        public JsonResult ResolveNameFormat(string NameFormat, int FileFormatId, int ExceptionId, int FileId)
        {
            try
            {
                var userId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                var iff = _db.ImportFileFormats.Find(FileFormatId);
                iff.NameFormat = NameFormat;
                _db.Entry(iff).State = EntityState.Modified;
                _db.SaveChanges();

                var count = _uploadRepo.ExceptionListForFile(FileId).Count(e => e.ExceptionTypeId != ExceptionId);
                _uploadRepo.EditImportFileUploadDetails(FileId, count > 0 ? true : false, "");
                _db.Database.ExecuteSqlCommand("update ImportFileException set IsResolved = 1 , ResolveDate= '" + DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss") + "', ResolveBy=" + userId + " where FileId = " + FileId + " and ExceptionTypeId=" + ExceptionId);
                if (count == 0)
                {
                    var fileDetail = _uploadRepo.GetFileDetails(e => e.FileId == FileId).FirstOrDefault();
                    if (fileDetail != null && (fileDetail.FileTypeId == 1 || fileDetail.FileTypeId == 2))
                    {
                        CreateTempTable(fileDetail.FileName, iff.HeaderColumns, fileDetail.Header + 1, FileId, FileFormatId, true);
                    }
                    else if (fileDetail != null && fileDetail.FileTypeId == 4)
                    {
                        ReadXml.CreateTempTable(fileDetail.FileName, iff.HeaderColumns, fileDetail.Header + 1, FileId, FileFormatId, Convert.ToInt32(Convert.ToString(Session["UserId"])), true);
                    }
                    else if (fileDetail != null && fileDetail.FileTypeId == 5)
                    {
                        ReadJson.CreateTempTable(fileDetail.FileOriginalName, iff.HeaderColumns, fileDetail.Header + 1, FileId, FileFormatId, Convert.ToInt32(Convert.ToString(Session["UserId"])), true);
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("UploadController ResolveNameFormat", ex.Message);
            }
            return Json("", JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetExistingHeaderFormat(int FileId)
        {
            var headerRow = 0;
            var headerString = string.Empty;
            var fileFormatId = 0;
            try
            {
                var data = (from ifud in _db.ImportFileUploadDtls
                            join ifu in _db.ImportFileUploads on ifud.FileImportId equals ifu.FileImportId
                            join iff in _db.ImportFileFormats on new { a = ifu.UserId, b = ifud.FileTypeId } equals
                                new { a = iff.UserId, b = iff.FileTypeId }
                            where ifud.FileId == FileId
                            select new { iff.HeaderColumns, iff.FileFormatId, iff.Header }
                    ).FirstOrDefault();
                if (data != null)
                {
                    headerRow = data.Header;
                    headerString = data.HeaderColumns;
                    fileFormatId = data.FileFormatId;
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("UploadController GetExistingHeaderFormat", ex.Message);
            }
            return Json(new { HeaderRow = headerRow, HeaderString = headerString, FileId, FileFormatId = fileFormatId }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetNewHeaderFormat(int FileId, int HeaderRow)
        {
            var headerString = string.Empty;
            var startRow = 0;
            var footer = 0;
            try
            {
                var importFileUploadDtl = _uploadRepo.GetFileDetails(e => e.FileId == FileId).FirstOrDefault();
                if (importFileUploadDtl != null)
                {
                    var fileName = importFileUploadDtl.FileTypeId == (int)FiletypeEnum.json ? importFileUploadDtl.FileOriginalName : importFileUploadDtl.FileName;
                    headerString = ReturnHeaderString(fileName, HeaderRow);
                    DataTable dt;
                    //if (!string.IsNullOrEmpty(headerString))
                    //{
                    if (importFileUploadDtl.FileTypeId == 1 || importFileUploadDtl.FileTypeId == 2)
                    {
                        dt = ExportFile.GetExceldt(fileName);
                        footer = dt != null ? dt.Rows.Count + 1 : 0;
                        startRow = HeaderRow + 1;
                    }
                    else if (importFileUploadDtl.FileTypeId == 4)
                    {
                        dt = ReadXml.GetXmlTableData(fileName);
                        footer = dt != null ? dt.Rows.Count : 0;
                        startRow = HeaderRow + 1;
                    }
                    else if (importFileUploadDtl.FileTypeId == 5)
                    {
                        dt = ReadJson.GetJsonData(fileName);
                        footer = dt != null ? dt.Rows.Count : 0;
                        startRow = HeaderRow + 1;
                    }
                    //}
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("UploadController GetNewHeaderFormat", ex.Message);
            }
            return Json(new { HeaderString = headerString, StartRow = startRow, Footer = footer }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public void SaveNewHeaderFormat(SaveNewHeaderFormat headerInfo)
        {
            try
            {
                var userId = Convert.ToInt32(Convert.ToString(Session["UserId"]));
                var iff = _db.ImportFileFormats.Find(headerInfo.FileFormatId);
                ImportFileFormat iffn = new ImportFileFormat();
                iffn.FileTypeId = iff.FileTypeId;
                iffn.Header = headerInfo.Header;
                iffn.HeaderColumns = headerInfo.HeaderString;
                iffn.NameFormat = iff.NameFormat;
                iffn.OriginalHeaderColumns = !string.IsNullOrEmpty(headerInfo.OriginalHeaderString) ? headerInfo.OriginalHeaderString : "";
                iffn.UserId = iff.UserId;
                _db.ImportFileFormats.Add(iffn);
                _db.SaveChanges();

                //iff.Header = headerInfo.Header;
                //iff.HeaderColumns = headerInfo.HeaderString;
                //_db.Entry(iff).State = EntityState.Modified;
                //_db.SaveChanges();

                var count = _uploadRepo.ExceptionListForFile(headerInfo.FileId).Count(e => e.ExceptionTypeId != headerInfo.ExceptionId);
                _uploadRepo.EditImportFileUploadDetails(headerInfo.FileId, count > 0 ? true : false, "", headerInfo.Header.ToString(CultureInfo.InvariantCulture), headerInfo.Footer.ToString(CultureInfo.InvariantCulture), (headerInfo.Footer - headerInfo.Header).ToString(CultureInfo.InvariantCulture), iffn.FileFormatId);
                _db.Database.ExecuteSqlCommand("update ImportFileException set IsResolved = 1 , ResolveDate= '" + DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss") + "', ResolveBy=" + userId + " where FileId = " + headerInfo.FileId + " and ExceptionTypeId=" + headerInfo.ExceptionId);
                if (count == 0)
                {
                    var fileDetail = _uploadRepo.GetFileDetails(e => e.FileId == headerInfo.FileId).FirstOrDefault();
                    if (fileDetail != null && (fileDetail.FileTypeId == 1 || fileDetail.FileTypeId == 2))
                    {
                        CreateTempTable(fileDetail.FileName, iffn.HeaderColumns, fileDetail.Header + 1, headerInfo.FileId, iffn.FileFormatId, false);
                    }
                    else if (fileDetail != null && fileDetail.FileTypeId == 4)
                    {
                        ReadXml.CreateTempTable(fileDetail.FileName, headerInfo.HeaderString, fileDetail.Header + 1, headerInfo.FileId, iffn.FileFormatId, Convert.ToInt32(Convert.ToString(Session["UserId"])), false);
                    }
                    else if (fileDetail != null && fileDetail.FileTypeId == 5)
                    {
                        ReadJson.CreateTempTable(fileDetail.FileOriginalName, headerInfo.HeaderString, fileDetail.Header + 1, headerInfo.FileId, iffn.FileFormatId, Convert.ToInt32(Convert.ToString(Session["UserId"])), false);
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("UploadController SaveNewHeaderFormat", ex.Message);
            }
        }
        #endregion

        #region Process Api
        public JsonResult ProcessApi(string category, string state, string licenceType, string apiUrl, bool IsMultiCategory = false, bool CategoryType = false)
        {
            var fileInfo = new FileData();
            try
            {
                var userId = Convert.ToInt32(Convert.ToString(Session["UserId"]));

                #region Process Api
                ExportFile.FileDatatableList = new List<FileDtList>();
                const string extention = ".json";

                var fileDatatble = new FileDtList
                {
                    FileOriginalName = apiUrl,
                    extension = extention,
                    FileONWOExt = apiUrl.Replace("." + extention, ""),
                    FileName = apiUrl,
                    Filedt = ReadJson.GetJsonData(apiUrl)
                };
                ExportFile.FileDatatableList.Add(fileDatatble);
                if (ExportFile.FileDatatableList.Any())
                {
                    fileInfo = GetHeaderRow(ExportFile.FileDatatableList[0].FileName, category, state);
                }

                var importId = _uploadRepo.SaveApiUploads(1, userId, category, state);
                var fileType = _db.ImportFileTypeMasters.Where(e => e.FileType == "json").Select(e => e.FileTypeId).FirstOrDefault();
                var multiFile = new ImportMultiFile
                {
                    FileImportId = importId,
                    FileName = fileDatatble.FileName,
                    FileTypeId = fileType,
                    FileOriginalName = fileDatatble.FileOriginalName,
                    UploadDate = DateTime.Now
                };
                _db.ImportMultiFiles.Add(multiFile);
                _db.SaveChanges();

                fileInfo.FileUploadId = importId;
                fileInfo.CategoryName = category;
                fileInfo.State = state;
                fileInfo.LicenceType = licenceType;
                fileInfo.FileOriginalName = apiUrl;
                fileInfo.IsMultiCategory = IsMultiCategory;
                fileInfo.IsRowWiseCategory = CategoryType;

                #region MyRegion
                var fileData1 = _db.ImportFileFormats.Where(e => e.UserId == userId && e.FileTypeId == fileType).ToList();
                if (fileData1.Count() > 0)
                {
                    var hasException = false;
                    var IsProcessed = false;
                    foreach (var item in ExportFile.FileDatatableList)
                    {
                        var fileData = FindExistingFileHeader(item.Filedt, fileData1);
                        var isDuplicate = _uploadRepo.IsDuplicateFile(item.FileOriginalName, userId);
                        var fileId = _uploadRepo.SaveImportMultiFileUploadDetails(item.FileName, item.FileOriginalName, category, state, licenceType, fileInfo.FileUploadId, fileType, fileData.Header, fileInfo.FooterRow, IsMultiCategory, CategoryType, fileData.FileFormatId, false, null, null);
                        fileInfo.FileId = fileId;
                        if (fileData.FileFormatId > 0)
                        {
                            IsProcessed = true;
                            #region Check for Exception
                            if (isDuplicate)
                            {
                                _uploadRepo.SaveFileException(fileId, (int)ExceptionTypeEnum.DuplicateFile);
                                ResolveDuplicateFile(fileId, (int)ExceptionTypeEnum.DuplicateFile);
                                hasException = true;
                            }


                            #endregion
                        }
                        else
                        {
                            var fileHeader = ReturnHeaderString(item.FileName, fileData.Header).Split(',');
                            fileHeader = fileHeader.Where(e => !string.IsNullOrEmpty(e)).ToArray();
                            var fileHeaderStr = string.Join(",", fileHeader);
                            if (fileHeaderStr != fileData.HeaderColumns)
                            {
                                fileInfo.HasHeaderError = true;
                                _uploadRepo.SaveFileException(fileId, (int)ExceptionTypeEnum.InvalidHeaderFormat);
                                hasException = true;
                            }
                        }

                        if (hasException)
                        {
                            _uploadRepo.EditImportFileUploadDetails(fileId, false);
                        }
                        else
                        {
                            ReadJson.CreateTempTable(item.FileName, fileData.HeaderColumns, fileInfo.StartingRow, fileId, fileData.FileFormatId, Convert.ToInt32(Convert.ToString(Session["UserId"])), true);
                        }
                    }
                    fileInfo.Exceptionflag = hasException;
                    fileInfo.IsProcessed = IsProcessed;
                }
                #endregion

                #region Delete From ImportMultiFile
                var multiData = _db.ImportMultiFiles.FirstOrDefault(m => m.FileImportId == importId && m.FileName == fileDatatble.FileName);
                if (multiData != null)
                {
                    fileInfo.IsMultiCategory = multiData.IsMultiCategory;
                    fileInfo.IsRowWiseCategory = multiData.IsRowWiseCategory;
                    _db.Entry(multiData).State = EntityState.Deleted;
                    _db.SaveChanges();
                }
                #endregion
                #endregion
            }
            catch (Exception ex)
            {
                LogFile.AddException("ProcessApi", ex.Message);
            }
            return Json(new { fileInfo }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region FindExistingFileHeader
        public ImportFileFormat FindExistingFileHeader(DataTable dt, List<ImportFileFormat> foramts)
        {
            ImportFileFormat _result = new ImportFileFormat();
            var SelectedValues = dt.AsEnumerable().Where(a => a.ItemArray.Length > 0).Select(e => e.ItemArray).ToArray();

            //var s1 = string.Join(",", SelectedValues.ToString()).ToList();

            //var list = SelectedValues.Select(e => string.Join(",", e.ToString())).ToList();
            var list = SelectedValues.Where(a => a.Length > 0).Select(e => string.Join(",", e.ToList())).ToList();
            list = list.Where(a => !string.IsNullOrEmpty(a.Replace(",", ""))).ToList();

            var list1 = dt.Columns.Cast<DataColumn>()
                .Where(a => !string.IsNullOrEmpty(a.ColumnName))
                .Select(x => x.ColumnName).ToArray();

            //var listBlankCol = dt.Columns.Cast<DataColumn>()
            //    .Where(a => !string.IsNullOrEmpty(a.ColumnName) && a.ColumnName.StartsWith("F") && (a.ColumnName.Length == 2 || a.ColumnName.Length == 3))
            //    .Select(x => x.ColumnName).ToArray();

            //list1 = list1.Except(listBlankCol).ToArray();

            list.Insert(0, (string.Join(",", list1)));
            foreach (var item in foramts)
            {
                var Count = list.Where(e => e == item.OriginalHeaderColumns).Count();
                if (Count > 0) { _result = item; break; }
            }
            return _result;
        }
        #endregion

        #region GetJsonUrl
        public JsonResult GetJsonUrl(string apiurl, string year)
        {
            string jsonUrl = "";
            try
            {
                jsonUrl = _uploadRepo.GetJsonUrl(apiurl, year);
            }
            catch (Exception ex)
            {
                LogFile.AddException("UploadController GetJsonUrl", ex.Message);
            }
            return Json(new { JsonUrl = jsonUrl }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        public ActionResult GetCustomerApiList(int customerId)
        {
            var questionList = _uploadRepo.GetCustomerApiKeyList(customerId);
            JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
            string result = javaScriptSerializer.Serialize(questionList);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
    }
}