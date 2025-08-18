using Carelike.Helper;
using Carelike.Models;
using Carelike.Models.AdminModel;
using Carelike.Models.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Infrastructure;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;

namespace Carelike.Controllers
{
    public class MapDataController : SessionController
    {
        private readonly CareLikeDbEntities _db = new CareLikeDbEntities();
        private readonly ImporterRepository _importerRepo = new ImporterRepository();
        private readonly UploadRepository _uploadRepo = new UploadRepository();
        private readonly MappedTempDataRepository _mappedRepo = new MappedTempDataRepository();

        public ActionResult MapData(int? fileId)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserId"])))
            {
                if (fileId == 0)
                {
                    return View();
                }

                var mapModel = new MapDataModel();
                var fileDetails = (from ud in _db.ImportFileUploadDtls
                                   join fu in _db.ImportFileUploads on ud.FileImportId equals fu.FileImportId
                                   join ft in _db.ImportFileTypeMasters on ud.FileTypeId equals ft.FileTypeId
                                   where ud.FileId == fileId
                                   select new { ud.MapFacilityType, ud.FileOriginalName, ft.FileType, ud.Header, ud.Footer, ft.FileTypeId, ud.FileImportId, ud.IsMultiCategory, ud.IsRowWiseCategory, ud.FileFormatId, ud.IsMsFile }).FirstOrDefault();
                if (fileDetails != null)
                {
                    var fileTypeId = fileDetails.FileTypeId;
                    mapModel.FileId = fileId;
                    mapModel.FileUploadId = fileDetails.FileImportId;
                    mapModel.CategoryName = fileDetails.MapFacilityType;
                    mapModel.FileName = fileDetails.FileOriginalName;
                    mapModel.FileType = fileDetails.FileType;
                    mapModel.FromRow = fileDetails.Header;
                    mapModel.ToRow = fileDetails.Footer;
                    mapModel.HasMultiCatColumn = (fileDetails.IsMultiCategory == true && fileDetails.IsRowWiseCategory == false) ? true : false;
                    mapModel.HasMultiCatXML = (fileDetails.IsMultiCategory == true && fileDetails.IsRowWiseCategory == true) ? true : false;
                    mapModel.IsMsFile = fileDetails.IsMsFile;
                    var uId = Convert.ToInt32(Convert.ToString(Session["UserId"]));

                    #region Get Table Column List
                    var list = new List<TableDetails>();
                    var importApiData = _db.GetTableDetails().ToList();
                    if (importApiData.Any())
                    {
                        var userId = Convert.ToInt32(Session["UserId"]);
                        var headerListData = _db.ImportFileFormats.FirstOrDefault(m => m.UserId == userId && m.FileFormatId == fileDetails.FileFormatId);
                        if (headerListData != null && !string.IsNullOrEmpty(headerListData.HeaderColumns))
                        {
                            var fileFormatId = headerListData.FileFormatId;
                            mapModel.FileFormatId = fileFormatId;
                            mapModel.MultiCatColumns = headerListData.MultiCatList;
                            var data = headerListData.HeaderColumns.Split(',').ToList();
                            ViewBag.FileFormatId = fileDetails.FileFormatId;
                            ViewBag.FileId = fileId;
                            if (_db.ImportFileClmnFormats.Where(e => e.FileFormatId == fileDetails.FileFormatId).Any())
                            {
                                var subdata = _db.ImportFileClmnFormats.Where(e => e.FileFormatId == fileDetails.FileFormatId).Select(e => e.NewColumn).ToList();
                                data.AddRange(subdata);
                            }

                            var hlist = (from item in data
                                         where !string.IsNullOrEmpty(item)
                                         select new HeaderForMapping()
                                         {
                                             HeaderName = item,
                                             HeaderValue = item,
                                             IsSelected = false
                                         }).ToList();
                            var headerList = hlist.OrderBy(m => m.HeaderName).ToList();

                            foreach (var apiData in importApiData)
                            {
                                if (string.IsNullOrEmpty(apiData.Type))
                                {
                                    var mappedColumn = "";
                                    var fileMappedData = _db.ImportFileFormatMapDtls.FirstOrDefault(m => m.FileFormatId == fileFormatId && m.TableName == apiData.TableNames && m.ColumnName == apiData.Coloumn);
                                    if (fileMappedData != null)
                                    {
                                        mappedColumn = fileMappedData.MappedColumn;
                                    }
                                    var apiTableDetail = new TableDetails
                                    {
                                        TableName = apiData.TableNames,
                                        ColumnType = apiData.Type,
                                        Sequence = apiData.Sequence,
                                        Maxlength = apiData.MaxLength,
                                        ColumnName = apiData.Coloumn.Replace("DBAName", "Facility/Provider Name").Replace("FKAName", "Admin First name/Contact/Attention").Replace("LAName", "Administrator Last Name"),
                                        HeaderForMappingList = headerList.Select(e => new SelectListItem { Text = e.HeaderName, Value = e.HeaderValue.ToString(CultureInfo.InvariantCulture), Selected = e.HeaderName == mappedColumn }).ToList()
                                    };
                                    list.Add(apiTableDetail);
                                }
                                else if (apiData.Type.Contains("Payment") || apiData.Type.Contains("Accessibility") || apiData.Type.Contains("Language") || apiData.Type.Contains("Questions") || apiData.Type.Contains("Responses"))
                                {
                                    var type = apiData.Type.Split(',');
                                    foreach (var typeItem in type)
                                    {
                                        var mappedColumn = "";
                                        var fileMappedData = _db.ImportFileFormatMapDtls.FirstOrDefault(m => m.FileFormatId == fileFormatId && m.TableName == apiData.TableNames && m.ColumnName == apiData.Coloumn);
                                        if (fileMappedData != null)
                                        {
                                            mappedColumn = fileMappedData.MappedColumn;
                                        }
                                        var apiTableDetail = new TableDetails
                                        {
                                            TableName = apiData.TableNames,
                                            ColumnType = apiData.Type,
                                            Sequence = apiData.Sequence,
                                            Maxlength = apiData.MaxLength,
                                            ColumnName = typeItem + ":" + apiData.Coloumn,
                                            HeaderForMappingList = headerList.Select(e => new SelectListItem { Text = e.HeaderName, Value = e.HeaderValue.ToString(CultureInfo.InvariantCulture), Selected = e.HeaderName == mappedColumn }).ToList()
                                        };
                                        list.Add(apiTableDetail);

                                        switch (apiData.Sequence)
                                        {
                                            case 240:
                                                mapModel.MultiResponseColumns240 = mappedColumn;
                                                break;
                                            case 241:
                                                mapModel.MultiResponseColumns241 = mappedColumn;
                                                break;
                                            case 242:
                                                mapModel.MultiResponseColumns242 = mappedColumn;
                                                break;
                                            case 244:
                                                mapModel.MultiResponseColumns244 = mappedColumn;
                                                break;
                                            case 245:
                                                mapModel.MultiResponseColumns245 = mappedColumn;
                                                break;
                                            case 246:
                                                mapModel.MultiResponseColumns246 = mappedColumn;
                                                break;
                                            case 247:
                                                mapModel.MultiResponseColumns247 = mappedColumn;
                                                break;
                                            case 248:
                                                mapModel.MultiResponseColumns248 = mappedColumn;
                                                break;
                                            case 249:
                                                mapModel.MultiResponseColumns249 = mappedColumn;
                                                break;
                                            case 250:
                                                mapModel.MultiResponseColumns250 = mappedColumn;
                                                break;
                                            case 251:
                                                mapModel.MultiResponseColumns251 = mappedColumn;
                                                break;
                                        }
                                    }
                                }
                                else
                                {
                                    var type = apiData.Type.Split(',');
                                    foreach (var typeItem in type)
                                    {
                                        var checkColumn = typeItem + ":" + apiData.Coloumn;
                                        var mappedColumn = "";
                                        var fileMappedData = _db.ImportFileFormatMapDtls.FirstOrDefault(m => m.FileFormatId == fileFormatId && m.TableName == apiData.TableNames && m.ColumnName == checkColumn);
                                        if (fileMappedData != null)
                                        {
                                            mappedColumn = fileMappedData.MappedColumn;
                                        }
                                        var apiTableDetail = new TableDetails
                                        {
                                            TableName = apiData.TableNames,
                                            ColumnType = apiData.Type,
                                            Sequence = apiData.Sequence,
                                            Maxlength = apiData.MaxLength,
                                            ColumnName = typeItem + ":" + apiData.Coloumn,
                                            HeaderForMappingList = headerList.Select(e => new SelectListItem { Text = e.HeaderName, Value = e.HeaderValue.ToString(CultureInfo.InvariantCulture), Selected = e.HeaderName == mappedColumn }).ToList()
                                        };
                                        list.Add(apiTableDetail);
                                    }
                                }
                            }
                        }
                    }
                    #endregion
                    mapModel.TableList = list;
                }
                return View(mapModel);
            }
            return RedirectToAction("Login", "Login");
        }

        [HttpPost]
        //public JsonResult MapTableData(string mappedData, int fileFormatId, bool allowInsertNewRows, bool firstRowColumnHeader, bool allowDeleteRows, bool exportAllRows, int fileId, string MultiCat, string que240)
        public JsonResult MapTableData(MapPostData postData)
        {
            LogFile.FileLog("MapTableData", "Step1: Enter");
            var isMapped = false;

            #region Map Column Details
            var dataforMapping = postData.MappedData.Trim().Split(new[] { "##" }, StringSplitOptions.None);
            LogFile.FileLog("MapTableData", "Step2: dataforMapping: " + dataforMapping.Length);
            var newentries = new List<string>();
            foreach (var item in dataforMapping)
            {
                if (!string.IsNullOrEmpty(item))
                {
                    var colData = item.Trim().Split(new[] { "$$" }, StringSplitOptions.None);
                    var tableName = colData[1];
                    var colName = colData[2].Replace("Facility/Provider Name", "DBAName").Replace("Admin First name/Contact/Attention", "FKAName").Replace("Administrator Last Name", "LAName");
                    var mapColumn = colData[3];
                    if (mapColumn != "Select" && !string.IsNullOrEmpty(colName) && colName != "undefined")
                    {
                        colName = _importerRepo.FormatQuestionColumnName(colName);
                        var fileFormatDetails = _db.ImportFileFormatMapDtls.FirstOrDefault(m => m.FileFormatId == postData.FileFormatId && m.ColumnName == colName);
                        if (fileFormatDetails != null)
                        {
                            fileFormatDetails.MappedColumn = mapColumn;
                            fileFormatDetails.ModifiedDate = DateTime.Now;
                            _db.Entry(fileFormatDetails).State = EntityState.Modified;
                            _db.SaveChanges();
                            LogFile.FileLog("MapTableData", "Step3: Save ImportFileFormatMapDtls");
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(colName) || !string.IsNullOrEmpty(tableName) || !string.IsNullOrEmpty(mapColumn))
                            {
                                var fileFormat = new ImportFileFormatMapDtl
                                {
                                    FileFormatId = postData.FileFormatId,
                                    TableName = tableName,
                                    ColumnName = colName,
                                    MappedColumn = mapColumn,
                                    CreatedDate = DateTime.Now,
                                    ModifiedDate = DateTime.Now
                                };
                                _db.ImportFileFormatMapDtls.Add(fileFormat);
                                _db.SaveChanges();
                                LogFile.FileLog("MapTableData", "Step3: Save ImportFileFormatMapDtls");
                            }
                        }
                        newentries.Add(colName);
                    }
                }
                isMapped = true;
            }
            LogFile.FileLog("MapTableData", "Step4: Loop Complete");
            var fileFormatMaster = _db.ImportFileFormats.Where(e => e.FileFormatId == postData.FileFormatId).FirstOrDefault();
            fileFormatMaster.MultiCatList = postData.MultiCat;
            _db.Entry(fileFormatMaster).State = EntityState.Modified;
            _db.SaveChanges();

            LogFile.FileLog("MapTableData", "Step5: Save ImportFileFormat");

            bool IsMultiCat = _db.ImportFileUploadDtls.Where(e => e.FileId == postData.FileId).FirstOrDefault().IsMultiCategory;

            var validrecords = "('" + string.Join("','", newentries) + "')";
            _db.Database.ExecuteSqlCommand("delete from ImportFileFormatMapDtl where FileFormatId = " + postData.FileFormatId + "  and ColumnName not in " + validrecords);
            LogFile.FileLog("MapTableData", "Step6: Delete from ImportFileFormatMapDtl");
            //  _importerRepo.RemoveImportDataOnReMapping(fileId, Convert.ToInt32(Convert.ToString(Session["UserId"])));
            try
            {
                _mappedRepo.UpdateNewMappedColumnData(postData.FileId, postData.FileFormatId);
                LogFile.FileLog("MapTableData", "Step7: UpdateNewMappedColumnData");
            }
            catch { }
            LogFile.FileLog("MapTableData", "Step8.0: ImportData Begins");
            _importerRepo.ImportData(postData.FileId, Convert.ToInt32(Convert.ToString(Session["UserId"])));
            LogFile.FileLog("MapTableData", "Step8: ImportData");
            #endregion

            #region QuestionResponseMapping
            _mappedRepo.QuestionResponseMap(postData.FileId, postData.FileFormatId, postData.Que240, postData.Que241, postData.Que242, postData.Que244, postData.Que245, postData.Que246, postData.Que247, postData.Que248, postData.Que249, postData.Que250, postData.Que251);
            LogFile.FileLog("MapTableData", "Step9: QuestionResponseMap");
            #endregion

            return Json(new
            {
                isMapped,
                IsMultiCat
            }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult AutoCompare(int FileId)
        {
            int Count = 0;
            try
            {
                Count = _db.SP_AutoCompare(FileId, Convert.ToInt32(Convert.ToString(Session["UserId"]))).ToList()[0].Value;
            }
            catch (Exception ex)
            {
                LogFile.AddException("MapDataController AutoCompare ", ex.Message);
            }
            return Json(Count, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetFormatedColumns(int FileFormatId)
        {
            FileColumnFormat _format = new FileColumnFormat
            {
                Columnstring = _db.ImportFileFormats.Where(e => e.FileFormatId == FileFormatId).Select(e => e.HeaderColumns).FirstOrDefault(),
                FormatList = _db.ImportFileClmnFormats.Where(e => e.FileFormatId == FileFormatId).Select(e => new FileColumnFormatList { Id = e.HeaderFormatId, NewColumnName = e.NewColumn, TagFormat = e.TagFormat }).ToList()
            };
            return Json(_format, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult SaveFormatedColumn(NewColumnFormat _format)
        {
            bool _flag = false;
            try
            {
                if (_format._newFormat != null)
                {
                    foreach (var item in _format._newFormat)
                    {
                        if (!_db.ImportFileClmnFormats.Where(e => e.FileFormatId == _format.FileFormatId && e.NewColumn.ToLower() == item.NewColumnName.ToLower()).Any())
                        {
                            ImportFileClmnFormat _obj = new ImportFileClmnFormat
                            {
                                FileFormatId = _format.FileFormatId,
                                NewColumn = item.NewColumnName,
                                TagFormat = item.NewFormat
                            };
                            _db.ImportFileClmnFormats.Add(_obj);
                            _db.SaveChanges();

                            var dbcontextadapter = (IObjectContextAdapter)_db;
                            dbcontextadapter.ObjectContext.CommandTimeout = 0;
                            _db.Database.ExecuteSqlCommand("IF not EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE table_name = 'Tbl_temp_" + _format.FileId + "' AND column_name = '" + item.NewColumnName + "') alter table Tbl_temp_" + _format.FileId + " add [" + item.NewColumnName + "] nvarchar(max) ");

                            string _formatstr = "";
                            foreach (var _item in item.NewFormat.Split(',').ToList())
                            {
                                if (!string.IsNullOrEmpty(_formatstr))
                                {
                                    _formatstr += " + coalesce(" + (!string.IsNullOrEmpty(_item.Trim()) ? "[" + _item + "]" : "'" + _item + "'") + ", '')";
                                }
                                else
                                {
                                    _formatstr += " coalesce(" + (!string.IsNullOrEmpty(_item.Trim()) ? "[" + _item + "]" : "'" + _item + "'") + ", '')";
                                }
                            }
                            string _updateQuery = "update Tbl_temp_" + _format.FileId + " set [" + item.NewColumnName + "] = (" + _formatstr + ")";
                            //_db.Database.ExecuteSqlCommand("update Tbl_temp_" + _format.FileId + " set " + item.NewColumnName + " = (" + _formatstr + ")");
                            try
                            {
                                _db.Database.ExecuteSqlCommand("" + _updateQuery + "");
                                _db.SaveChanges();
                            }
                            catch
                            {
                                _db.Database.ExecuteSqlCommand(_updateQuery);
                                _db.SaveChanges();
                            }
                            //_db.SP_AlterTempTable("Tbl_temp_" + _format.FileId, _selectQuery, _updateQuery);
                        }
                    }
                    _flag = true;
                }
                else if (_format.FileId != 0)
                {
                    _flag = _mappedRepo.UpdateNewMappedColumnData(_format.FileId, _format.FileFormatId);
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("MapDataController SaveFormatedColumn ", ex.Message);
                _flag = false;
            }
            return Json(_flag, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteFormatedColumn(int HeaderFormatId)
        {
            bool _flag = false;
            try
            {
                ImportFileClmnFormat _format = _db.ImportFileClmnFormats.Find(HeaderFormatId);
                if (_format != null)
                {
                    _db.ImportFileClmnFormats.Remove(_format);
                    _db.SaveChanges();
                    _flag = true;
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("MapDataController DeleteFormatedColumn ", ex.Message);
            }
            return Json(new { _flag, HeaderFormatId }, JsonRequestBehavior.AllowGet);
        }

        #region SetMsFileOrNot
        [HttpPost]
        public JsonResult SetMsFileOrNot(int? fileId)
        {
            bool _flag = false;
            try
            {
                if (fileId != null)
                {
                    _flag = _uploadRepo.SetMsFileOrNot(fileId);
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("MapDataController DeleteFormatedColumn ", ex.Message);
            }

            return Json(new { _flag }, JsonRequestBehavior.AllowGet);
        }
        #endregion

    }
}