using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using Carelike.Helper;
using Carelike.Models.AdminModel;
using System.Web.Mvc;
using System.Globalization;
using Dapper;

namespace Carelike.Models.Repository
{
    public class MappedTempDataRepository : IDisposable
    {
        private readonly CareLikeDbEntities _db = DbContext.DbEntities();

        #region Get Temp Mapped Data List
        public IEnumerable<MappedTempDataModel> GetList(string searchfilter, string sortCol, string sortOrder, string fileId, int fileFormatId)
        {
            try
            {
                var query = "select DBAName,FKAName,LAName,FacilityId,StateLicensedBeds, ProfileDefinition, MedicareLicensedBeds, LicenseNumber " +
                " ,(coalesce(ia1.Address1,'') + coalesce(','+ia1.Address2,'')) as PAddress, ia1.City as [PCity],ia1.State as[PState], ia1.County as[PCounty], ia1.PostalCode as[PPostalCode] " +
                " ,(coalesce(ia2.Address1,'') + coalesce(' ,'+ia2.Address2, '')) as MAddress, ia2.City as [MCity],ia2.State as [MState], ia2.County as [MCounty], ia2.PostalCode as [MPostalCode] " +
                " , ip1.PhoneNumber as [Phone], ip2.PhoneNumber as [Fax], ie.EmailAddress, i.WebsiteUrl, m.Abbreviation AS LicenceType, i.LicenceExpiryDate, i.NPI " +
                " from ImporterProvider i  " +
                " left join ImporterProviderAddress ia1 on i.ImporterProviderId = ia1.ImporterProviderId and ia1.AddressTypeId = 1 and IsSecondary = 0" +
                " left join ImporterProviderAddress ia2 on i.ImporterProviderId = ia2.ImporterProviderId and ia2.AddressTypeId = 2 " +
                " left join ImporterProviderPhone ip1 on i.ImporterProviderId = ip1.ImporterProviderId and ip1.PhoneTypeId = 2 " +
                " left join ImporterProviderPhone ip2 on i.ImporterProviderId = ip2.ImporterProviderId and ip2.PhoneTypeId = 4 " +
                " left join ImporterProviderEmail ie on i.ImporterProviderId = ie.ImporterProviderId " +
                " left Join Membership m on (i.LicenceType = m.Abbreviation OR i.LicenceId = m.MembershipId) " +
                " where i.FileId = " + fileId;

                IList<MappedTempDataModel> mappedDataList = new List<MappedTempDataModel>();

                var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["CareLikeDbConnection"].ConnectionString);
                var sqlCommand = new SqlCommand();
                var sqlDataAdapter = new SqlDataAdapter(sqlCommand);
                var ds = new DataSet();

                sqlCommand.CommandType = CommandType.Text;
                sqlCommand.CommandText = query;
                sqlCommand.Connection = sqlConnection;
                sqlCommand.CommandTimeout = 1200;
                try
                {
                    if (sqlConnection.State == ConnectionState.Open)
                    {
                        sqlDataAdapter.Fill(ds);
                        sqlConnection.Close();
                    }
                    else
                    {
                        sqlConnection.Open();
                        sqlDataAdapter.Fill(ds);
                        sqlConnection.Close();
                    }
                }
                catch (Exception ex)
                {
                    sqlConnection.Close();
                    var st = new StackTrace(ex, true);
                    var frame = st.GetFrame(0);
                    var line = frame.GetFileLineNumber();
                    LogFile.AddException("MappedTempDataRepository GetList", ex.Message + " at Line: " + line);
                }
                if (ds.Tables.Count > 0)
                {
                    IList<MappedTempDataModel> datalist = new List<MappedTempDataModel>();
                    var dt = ds.Tables[0];
                    for (var i = 0; i < dt.Rows.Count; i++)
                    {
                        var modelData = new MappedTempDataModel
                        {
                            FaciltyName = dt.Rows[i]["DBAName"].ToString(),
                            FKAName = dt.Rows[i]["FKAName"].ToString(),
                            LAName = dt.Rows[i]["LAName"].ToString(),
                            FacilityId = dt.Rows[i]["FacilityId"].ToString(),
                            StateLicensedBeds = dt.Rows[i]["StateLicensedBeds"].ToString(),
                            ProfileDefinition = dt.Rows[i]["ProfileDefinition"].ToString(),
                            MedicareLicensedBeds = dt.Rows[i]["MedicareLicensedBeds"].ToString(),
                            LicenseNumber = dt.Rows[i]["LicenseNumber"].ToString(),

                            PAddress = dt.Rows[i]["PAddress"].ToString(),
                            PCity = dt.Rows[i]["PCity"].ToString(),
                            PState = dt.Rows[i]["PState"].ToString(),
                            PZip = dt.Rows[i]["PPostalCode"].ToString(),
                            PCounty = dt.Rows[i]["PCounty"].ToString(),

                            MAddress = dt.Rows[i]["MAddress"].ToString(),
                            MCity = dt.Rows[i]["MCity"].ToString(),
                            MState = dt.Rows[i]["MState"].ToString(),
                            MZip = dt.Rows[i]["MPostalCode"].ToString(),
                            MCounty = dt.Rows[i]["MCounty"].ToString(),

                            Phone = dt.Rows[i]["Phone"].ToString(),
                            Fax = dt.Rows[i]["Fax"].ToString(),

                            Email = dt.Rows[i]["EmailAddress"].ToString(),
                            WebsiteUrl = dt.Rows[i]["WebsiteUrl"].ToString(),
                            LicenceType = dt.Rows[i]["LicenceType"].ToString(),
                            LicenceExpiryDate = dt.Rows[i]["LicenceExpiryDate"].ToString(),
                            Npi = dt.Rows[i]["NPI"].ToString()
                        };
                        datalist.Add(modelData);
                    }

                    #region Searching
                    if (!string.IsNullOrEmpty(searchfilter) && datalist.Any())
                        datalist = datalist.Where(e =>
                               (!String.IsNullOrEmpty(e.PAddress) && e.PAddress.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.PCity) && e.PCity.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.PState) && e.PState.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.PZip) && e.PZip.ToUpper().Contains(searchfilter.ToUpper()))

                            || (!String.IsNullOrEmpty(e.MAddress) && e.MAddress.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.MCity) && e.MCity.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.MState) && e.MState.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.MZip) && e.MZip.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.MCounty) && e.MCounty.ToUpper().Contains(searchfilter.ToUpper()))


                            || (!String.IsNullOrEmpty(e.FaciltyName) && e.FaciltyName.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.FKAName) && e.FKAName.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.LAName) && e.LAName.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.FacilityId) && e.FacilityId.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.County) && e.County.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.StateLicensedBeds) && e.StateLicensedBeds.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.ProfileDefinition) && e.ProfileDefinition.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.MedicareLicensedBeds) && e.MedicareLicensedBeds.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.LicenseNumber) && e.LicenseNumber.ToUpper().Contains(searchfilter.ToUpper()))

                            || (!String.IsNullOrEmpty(e.Email) && e.Email.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.WebsiteUrl) && e.WebsiteUrl.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.Fax) && e.Fax.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.LicenceExpiryDate) && e.LicenceExpiryDate.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.LicenceType) && e.LicenceType.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.Npi) && e.Npi.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.Phone) && e.Phone.ToUpper().Contains(searchfilter.ToUpper()))).ToList();
                    #endregion

                    #region Sorting Acs/Desc
                    if (sortOrder == "asc")
                    {
                        if (sortCol == "0")
                        {
                            datalist = datalist.OrderBy(e => e.FaciltyName).ToList();
                        }
                    }
                    else
                    {
                        if (sortCol == "0")
                        {
                            datalist = datalist.OrderByDescending(e => e.FaciltyName).ToList();
                        }
                    }
                    #endregion

                    foreach (var data in datalist)
                    {
                        var mapData = new MappedTempDataModel();
                        {
                            mapData.FaciltyName = data.FaciltyName;
                            mapData.FKAName = data.FKAName;
                            mapData.LAName = data.LAName;
                            mapData.FacilityId = data.FacilityId;
                            mapData.StateLicensedBeds = data.StateLicensedBeds;
                            mapData.ProfileDefinition = data.ProfileDefinition;
                            mapData.MedicareLicensedBeds = data.MedicareLicensedBeds;
                            mapData.LicenseNumber = data.LicenseNumber;

                            mapData.PAddress = data.PAddress;
                            mapData.PCity = data.PCity;
                            mapData.PState = data.PState;
                            mapData.PZip = data.PZip;
                            mapData.PCounty = data.PCounty;

                            mapData.MAddress = data.MAddress;
                            mapData.MCity = data.MCity;
                            mapData.MState = data.MState;
                            mapData.MZip = data.MZip;
                            mapData.MCounty = data.MCounty;

                            mapData.Phone = data.Phone;
                            mapData.Fax = data.Fax;

                            mapData.Email = data.Email;
                            mapData.WebsiteUrl = data.WebsiteUrl;

                            mapData.LicenceType = data.LicenceType;
                            mapData.LicenceExpiryDate = data.LicenceExpiryDate;
                            mapData.Npi = data.Npi;

                            mappedDataList.Add(mapData);
                        }
                    }
                }

                return mappedDataList;
            }
            catch (Exception e)
            {
                LogFile.AddException("MappedTempDataRepository GetList", e.Message);
                return null;
            }
        }
        #endregion

        #region GetMappedFields
        public string GetMappedString(int UserId, int FileId)
        {
            string _response = "";
            try
            {
                List<FiledTypeList> ProviderFields = (from DataRow row in (ExportFile.RetriveDataTable(GetQuery(UserId, FileId, "ImportProvider", false, ""))).Rows
                                                      select new FiledTypeList()
                                                      {
                                                          MappedColumn = "[" + row["MappedColumn"].ToString() + "] as " + row["ColumnName"].ToString().Replace(" ", ""),
                                                          Coloumn = row["ColumnName"].ToString().Replace(" ", "")
                                                      }).ToList();
                if (ProviderFields.Count() > 0)
                {
                    _response += string.Join(",", ProviderFields.Select(e => e.Coloumn));
                }

                if (!_response.Contains("ProfileDefinition"))
                {
                    _response += "ProfileDefinition";
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("MappedTempData GetMappedString", ex.Message);
            }
            return _response;
        }

        public string GetQuery(int UserId, int FileId, string TableName, bool TypedData, string ColumnName = "")
        {
            if (TypedData)
            {
                return "select fd.ColumnName, fd.MappedColumn, fd.TableName from ImportFileFormatMapDtl fd " +
                        " join ImportFileFormat f on fd.FileFormatId = f.FileFormatId join ImportFileUploadDtl fud on f.FileTypeId = fud.FileTypeId " +
                        " where f.UserId = " + UserId + " and TableName = '" + TableName + "' and  fd.ColumnName Like '" + ColumnName + "'  and fud.FileId = " + FileId;
            }
            else
            {
                return "select fd.ColumnName, fd.MappedColumn, fd.TableName from ImportFileFormatMapDtl fd " +
                        " join ImportFileFormat f on fd.FileFormatId = f.FileFormatId join ImportFileUploadDtl fud on f.FileTypeId = fud.FileTypeId " +
                        " where f.UserId = " + UserId + " and TableName = '" + TableName + "'  and fud.FileId = " + FileId;
            }
        }
        #endregion

        #region FileCategoryMapping
        public List<FileCategoryMapping> GetFileCategories(int FileId, int UserId)
        {
            List<FileCategoryMapping> _result = new List<FileCategoryMapping>();
            try
            {

                //string Query = "select distinct ip.ProfileDefinition , (case when ic.ProfileDefinitionId is null then 0 else ic.ProfileDefinitionId end) as ProfileDefinitionId, " +
                //               " (case when ic.MembershipId is null then 0 else ic.MembershipId end) as MembershipId " +
                //               "   from ImporterProvider ip " +
                //               " left join ImporterProviderCategoryMapping ic on ip.ProfileDefinition = ic.FileCategory  and ic.UserId = " + UserId +
                //               " where FileId = " + FileId + " and ip.ProfileDefinition is not null";
                string Query = "select distinct ipp.ProfileDenitionName as ProfileDefinition , (case when ic.ProfileDefinitionId is null then 0 else ic.ProfileDefinitionId end) as ProfileDefinitionId,  " +
                              " (case when ic.MembershipId is null then 0 else ic.MembershipId end) as MembershipId " +
                                " from ImporterProviderProfile ipp " +
                                " join ImporterProvider ip on ipp.ImporterProviderId = ip.ImporterProviderId " +
                                " left join ImporterProviderCategoryMapping ic on ipp.ProfileDenitionName = ic.FileCategory and ic.UserId = " + UserId +
                                " where ip.FileId = " + FileId + " and ipp.ProfileDenitionName is not null";
                _result = (from DataRow row in (ExportFile.RetriveDataTable(Query)).Rows
                           select new FileCategoryMapping()
                           {
                               ProfileDefinition = row["ProfileDefinition"].ToString(),
                               Category = (row["ProfileDefinitionId"].ToString()),
                               MemberShip = (row["MembershipId"].ToString()),
                           }).ToList();
            }
            catch (Exception ex)
            {
                LogFile.AddException("MappedTempData GetFileCategories", ex.Message);
            }
            return _result;
        }

        public List<SelectListItem> GetProfileDefination()
        {
            var result = new List<SelectListItem>();
            try
            {
                var facilityList = _db.ProfileDefinitions.Where(m => m.IsCategory && m.ProfileDefinitionName != null && m.ProfileDefinitionName != "").OrderBy(m => m.ProfileDefinitionName).ToList();
                result = facilityList.Select(e => new SelectListItem { Text = e.ProfileDefinitionName, Value = e.ProfileDefinitionId.ToString(CultureInfo.InvariantCulture) }).ToList();
                result.Insert(0, new SelectListItem { Text = "Ignore", Value = "0" });
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                var frame = st.GetFrame(0);
                var line = frame.GetFileLineNumber();
                LogFile.AddException("MappedTempData GetProfileDefination", ex.Message + " at Line: " + line);
            }
            return result;
        }

        public List<SelectListItem> GetLicenceType()
        {
            var result = new List<SelectListItem>();
            try
            {
                var licenceList = _db.Memberships.OrderBy(m => m.Abbreviation).ToList();
                result = licenceList.Select(e => new SelectListItem { Text = "(" + e.MembershipId.ToString(CultureInfo.InvariantCulture) + ") " + e.Abbreviation, Value = e.MembershipId.ToString(CultureInfo.InvariantCulture) }).ToList();
                result.Insert(0, new SelectListItem { Text = "Ignore", Value = "0" });
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                var frame = st.GetFrame(0);
                var line = frame.GetFileLineNumber();
                LogFile.AddException("MappedTempData GetLicenceType", ex.Message + " at Line: " + line);
            }
            return result;
        }

        public ImportFileUploadDtl GetFileDetail(int FileID)
        {
            ImportFileUploadDtl _result = new ImportFileUploadDtl();
            try
            {
                _result = _db.ImportFileUploadDtls.Where(e => e.FileId == FileID).FirstOrDefault();
            }
            catch (Exception ex)
            {
                LogFile.AddException("MappedTempData GetFileDetail", ex.Message);
            }
            return _result;
        }

        public bool SaveCategoryMapping(string[] SubCategory, string[] ProfileDefinitionId, string[] MembershipId, int FileId, int UserId)
        {
            string Step = "0";
            bool _result = false;
            try
            {
                var SubCategoryarr = SubCategory;//.Split(',');
                var ProfileDefinitionIDarr = ProfileDefinitionId;//.Split(',');
                var Membershiparr = MembershipId;//.Split(',');

                for (var i = 0; i < SubCategoryarr.Count(); i++)
                {
                    string _subcat = SubCategoryarr[i].Replace("'", "''");

                    if (Membershiparr[i] != "0" && ProfileDefinitionIDarr[i] != "0")
                    {
                        if (_db.ImporterProviderCategoryMappings.Where(e => e.FileCategory == _subcat && e.UserId == UserId).Any())
                        {
                            string CategoryMapping = "Update [dbo].[ImporterProviderCategoryMapping] set [ProfileDefinitionId] = " + (!string.IsNullOrEmpty(ProfileDefinitionIDarr[i]) ? ProfileDefinitionIDarr[i] : "0")
                                + " ,  [MembershipId] = " + (!string.IsNullOrEmpty(Membershiparr[i]) ? Membershiparr[i] : "0") + " where FileCategory = '" + _subcat + "' and UserId=" + UserId;

                            _db.Database.ExecuteSqlCommand(CategoryMapping);
                            Step = "1.1";
                        }
                        else
                        {
                            string CategoryMapping = "INSERT INTO [dbo].[ImporterProviderCategoryMapping]([ProfileDefinitionId],[FileCategory],[UserId],[MembershipId]) " +
                                                        " VALUES (" + (!string.IsNullOrEmpty(ProfileDefinitionIDarr[i]) ? ProfileDefinitionIDarr[i] : "0") + ",'" + _subcat + "'," + UserId + "," + (!string.IsNullOrEmpty(Membershiparr[i]) ? Membershiparr[i] : "0") + ") ";
                            _db.Database.ExecuteSqlCommand(CategoryMapping);
                            Step = "1.2";
                        }
                    }

                    string ImporterProviderQuery = "Update ImporterProvider set ProfileDefinitionId = " + (!string.IsNullOrEmpty(ProfileDefinitionIDarr[i]) ? ProfileDefinitionIDarr[i] : "0") + " where ProfileDefinition = '" + _subcat + "' and FileId = " + FileId;
                    _db.Database.ExecuteSqlCommand(ImporterProviderQuery);
                    Step = "2";

                    if (Membershiparr[i] != "0" && ProfileDefinitionIDarr[i] != "0")
                    {
                        string ImporterProviderProfileQuery = " Update ipp " +
                                                                 " Set [ProfileDefinitionId] = " + Convert.ToInt16(!string.IsNullOrEmpty(ProfileDefinitionIDarr[i]) ? ProfileDefinitionIDarr[i] : "0") + ",[MembershipId] =  " +
                                                                 Convert.ToInt16(!string.IsNullOrEmpty(Membershiparr[i]) ? Membershiparr[i] : "0") +
                                                                 " From [ImporterProviderProfile] ipp  " +
                                                                "  Join ImporterProvider ip on ipp.ImporterProviderId = ip.ImporterProviderId " +
                                                                 " Where ip.FileId = " + FileId + " and ipp.ProfileDenitionName = '" + _subcat + "'";
                        _db.Database.ExecuteSqlCommand(ImporterProviderProfileQuery);
                        Step = "3";
                    }
                }

                // Update Table ReviewReportList
                _db.UpdateReviewReportList(FileId, UserId);
                _db.SaveChanges();
                Step = "4";

                // Delete From Importer Profile
                var deleteIgnoredProviderProfileQuery = "Delete From ImporterProviderProfile WHERE ImporterProviderId IN(Select ImporterProviderId From ImporterProvider WHERE ProfileDefinitionId = 0 AND FileId = " + FileId + ")";
                _db.Database.ExecuteSqlCommand(deleteIgnoredProviderProfileQuery);
                Step = "5";

                // Delete From Importer Address
                var deleteIgnoredProviderAddressQuery = "Delete From ImporterProviderAddress WHERE ImporterProviderId IN(Select ImporterProviderId From ImporterProvider WHERE ProfileDefinitionId = 0 AND FileId = " + FileId + ")";
                _db.Database.ExecuteSqlCommand(deleteIgnoredProviderAddressQuery);
                Step = "6";

                // Delete From Importer Email
                var deleteIgnoredProviderEmailQuery = "Delete From ImporterProviderEmail WHERE ImporterProviderId IN(Select ImporterProviderId From ImporterProvider WHERE ProfileDefinitionId = 0 AND FileId = " + FileId + ")";
                _db.Database.ExecuteSqlCommand(deleteIgnoredProviderEmailQuery);
                Step = "7";

                // Delete From Importer Phone
                var deleteIgnoredProviderPhoneQuery = "Delete From ImporterProviderPhone WHERE ImporterProviderId IN(Select ImporterProviderId From ImporterProvider WHERE ProfileDefinitionId = 0 AND FileId = " + FileId + ")";
                _db.Database.ExecuteSqlCommand(deleteIgnoredProviderPhoneQuery);
                Step = "8";

                // Delete From Importer Membership
                var deleteIgnoredProviderMembershipQuery = "Delete From ImporterProviderMembership WHERE ImporterProviderId IN(Select ImporterProviderId From ImporterProvider WHERE ProfileDefinitionId = 0 AND FileId = " + FileId + ")";
                _db.Database.ExecuteSqlCommand(deleteIgnoredProviderMembershipQuery);
                Step = "9";

                // Delete From Importer QuestionMapping
                var deleteIgnoredProviderQuestionMappingQuery = "Delete From ImporterProviderQuestionMapping WHERE ImporterProviderId IN(Select ImporterProviderId From ImporterProvider WHERE ProfileDefinitionId = 0 AND FileId = " + FileId + ")";
                _db.Database.ExecuteSqlCommand(deleteIgnoredProviderQuestionMappingQuery);
                Step = "10";

                // Delete From Importer
                var deleteIgnoredQuery = "Delete From ImporterProvider WHERE ProfileDefinitionId = 0 AND FileId = " + FileId + "";
                _db.Database.ExecuteSqlCommand(deleteIgnoredQuery);
                Step = "11";

                int exceptionId = (int)Carelike.Enum.ExceptionTypeEnum.UnMappedCategories;
                if (_db.ImportFileExceptions.Where(e => e.FileId == FileId && e.ExceptionTypeId == exceptionId).Any())
                {
                    ImportFileException IFE = _db.ImportFileExceptions.Where(e => e.FileId == FileId && e.ExceptionTypeId == exceptionId).FirstOrDefault();
                    IFE.IsResolved = true;
                    IFE.ResolveBy = UserId;
                    IFE.ResolveDate = DateTime.Now;
                    _db.Entry(IFE).State = EntityState.Modified;
                    _db.SaveChanges();
                    Step = "12";
                }
                _result = true;
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("MappedTempData SaveCategoryMapping", ex.Message + ", InnerException: " + ex.InnerException.Message + " at Line: " + line.ToString() + ", Step:" + Step);
                _result = false;
            }
            return _result;
        }

        public bool IsCategoryMapped(int FileId, int UserId)
        {
            bool _result = false;
            try
            {
                string Query = "select case when Count(*) > 0 then 0 else 1 end  as Cnt from (select distinct (ip.ProfileDefinition) from ImporterProvider ip " +
                                " join ImportFileUploadDtl ifud on ip.FileId = ifud.FileId " +
                                " join ImportFileUpload ifu on ifud.FileImportId = ifu.FileImportId " +
                                " where ProfileDefinition not in (select FileCategory from ImporterProviderCategoryMapping where UserId = " + UserId + ")  and ifu.UserId = " + UserId + " and Ip.ProfileDefinition is not null) as tbl";
                _result = (from DataRow row in (ExportFile.RetriveDataTable(Query)).Rows
                           select Convert.ToBoolean(row["Cnt"])).FirstOrDefault();
            }
            catch (Exception ex)
            {
                LogFile.AddException("MappedTempData IsCategoryMapped", ex.Message);
                _result = false;
            }
            return _result;
        }
        #endregion

        public bool GenerateHashId(int fileId)
        {
            bool isGenerated = false;
            try
            {
                _db.Database.ExecuteSqlCommand("EXEC GenerateFileAndProviderHashId " + fileId);
                _db.SaveChanges();

                LogFile.FileLog("MappedTempDataRepository GenerateHashId GenerateFileAndProviderHashId", "HashId generated for file " + fileId);
            }
            catch (Exception ex)
            {
                LogFile.AddException("MappedTempDataRepository GenerateHashId", ex.Message);
            }
            return isGenerated;
        }

        public bool UpdateNewMappedColumnData(int fileId, int fileFormatId)
        {
            bool flag = false;
            var existingMappedFormat = _db.ImportFileClmnFormats.Where(e => e.FileFormatId == fileFormatId).FirstOrDefault();
            if (existingMappedFormat != null)
            {
                var dbcontextadapter = (System.Data.Entity.Infrastructure.IObjectContextAdapter)_db;
                dbcontextadapter.ObjectContext.CommandTimeout = 0;
                _db.Database.ExecuteSqlCommand("IF not EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE table_name = 'Tbl_temp_" + fileId + "' AND column_name = '" + existingMappedFormat.NewColumn + "') alter table Tbl_temp_" + fileId + " add [" + existingMappedFormat.NewColumn + "] nvarchar(max) ");

                string _formatstr = "";
                foreach (var _item in existingMappedFormat.TagFormat.Split(',').ToList())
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
                string _updateQuery = "update Tbl_temp_" + fileId + " set [" + existingMappedFormat.NewColumn + "] = (" + _formatstr + ")";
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
            }
            return flag;
        }

        public void QuestionResponseMap(int fileId, int formatId, string que240, string que241, string que242, string que244, string que245, string que246, string que247, string que248, string que249, string que250, string que251)
        {
            try
            {
                var data = (from p in _db.ImporterProviders
                            join m in _db.ImporterProviderQueRespMappings on p.ImporterProviderId equals m.ImporterProviderId
                            where p.FileId == fileId
                            select p).ToList();
                if (!data.Any() && fileId > 0 && formatId > 0)
                {
                    LogFile.AddException("Start Step", "12");
                    int catId = 0;
                    var fileImportData = _db.ImportFileUploadDtls.FirstOrDefault(p => p.FileId == fileId);

                    if (fileImportData != null && !fileImportData.IsMultiCategory)
                    {
                        var profileData = _db.ProfileDefinitions.FirstOrDefault(p => p.ProfileDefinitionName == fileImportData.MapFacilityType);
                        if (profileData != null)
                        {
                            catId = profileData.ProfileDefinitionId;
                        }
                    }

                    if (catId > 0)
                    {
                        #region Que240
                        if (!string.IsNullOrEmpty(que240))
                        {
                            int queId = GetQuestionId(catId, 240);
                            try
                            {
                                if (queId > 0)
                                {
                                    _db.Database.ExecuteSqlCommand("DELETE FROM ImportQueRespMappingFormat WHERE FormatId = " + formatId + "  AND QuestionId = " + queId + " AND ProfileDefinitionId = " + catId);
                                    string[] strHeader = que240.Trim().Split(',');
                                    foreach (var item in strHeader)
                                    {
                                        ImportQueRespMappingFormat importQue = new ImportQueRespMappingFormat()
                                        {
                                            FormatId = formatId,
                                            QuestionId = queId,
                                            ProfileDefinitionId = catId,
                                            ResponseHeader = item,
                                            CreatedDate = DateTime.Now
                                        };
                                        _db.ImportQueRespMappingFormats.Add(importQue);
                                    }
                                    _db.SaveChanges();

                                    var result = InsertProviderQueResToStage(fileId, queId, catId, formatId);
                                }
                            }
                            catch (Exception ex)
                            {
                                LogFile.AddException("MappedTempDataRepository QuestionResponseMap", "Getting an error while process sequence 240, " + ex.Message);
                            }
                        }
                        #endregion

                        #region Que241
                        if (!string.IsNullOrEmpty(que241))
                        {
                            int queId = GetQuestionId(catId, 241);
                            try
                            {
                                if (queId > 0)
                                {
                                    _db.Database.ExecuteSqlCommand("DELETE FROM ImportQueRespMappingFormat WHERE FormatId = " + formatId + "  AND QuestionId = " + queId + " AND ProfileDefinitionId = " + catId);
                                    string[] strHeader = que241.Trim().Split(',');
                                    foreach (var item in strHeader)
                                    {
                                        ImportQueRespMappingFormat importQue = new ImportQueRespMappingFormat()
                                        {
                                            FormatId = formatId,
                                            QuestionId = queId,
                                            ProfileDefinitionId = catId,
                                            ResponseHeader = item,
                                            CreatedDate = DateTime.Now
                                        };
                                        _db.ImportQueRespMappingFormats.Add(importQue);
                                    }
                                    _db.SaveChanges();

                                    var result = InsertProviderQueResToStage(fileId, queId, catId, formatId);
                                }
                            }
                            catch (Exception ex)
                            {
                                LogFile.AddException("MappedTempDataRepository QuestionResponseMap", "Getting an error while process sequence 241, " + ex.Message);
                            }
                        }
                        #endregion

                        #region Que242
                        if (!string.IsNullOrEmpty(que242))
                        {
                            int queId = GetQuestionId(catId, 242);
                            try
                            {
                                if (queId > 0)
                                {
                                    _db.Database.ExecuteSqlCommand("DELETE FROM ImportQueRespMappingFormat WHERE FormatId = " + formatId + "  AND QuestionId = " + queId + " AND ProfileDefinitionId = " + catId);
                                    string[] strHeader = que242.Trim().Split(',');
                                    foreach (var item in strHeader)
                                    {
                                        ImportQueRespMappingFormat importQue = new ImportQueRespMappingFormat()
                                        {
                                            FormatId = formatId,
                                            QuestionId = queId,
                                            ProfileDefinitionId = catId,
                                            ResponseHeader = item,
                                            CreatedDate = DateTime.Now
                                        };
                                        _db.ImportQueRespMappingFormats.Add(importQue);
                                    }
                                    _db.SaveChanges();

                                    var result = InsertProviderQueResToStage(fileId, queId, catId, formatId);
                                }
                            }
                            catch (Exception ex)
                            {
                                LogFile.AddException("MappedTempDataRepository QuestionResponseMap", "Getting an error while process sequence 242, " + ex.Message);
                            }
                        }
                        #endregion

                        #region Que244
                        if (!string.IsNullOrEmpty(que244))
                        {
                            int queId = GetQuestionId(catId, 244);
                            try
                            {
                                if (queId > 0)
                                {
                                    _db.Database.ExecuteSqlCommand("DELETE FROM ImportQueRespMappingFormat WHERE FormatId = " + formatId + "  AND QuestionId = " + queId + " AND ProfileDefinitionId = " + catId);
                                    string[] strHeader = que244.Trim().Split(',');
                                    foreach (var item in strHeader)
                                    {
                                        ImportQueRespMappingFormat importQue = new ImportQueRespMappingFormat()
                                        {
                                            FormatId = formatId,
                                            QuestionId = queId,
                                            ProfileDefinitionId = catId,
                                            ResponseHeader = item,
                                            CreatedDate = DateTime.Now
                                        };
                                        _db.ImportQueRespMappingFormats.Add(importQue);
                                    }
                                    _db.SaveChanges();

                                    var result = InsertProviderQueResToStage(fileId, queId, catId, formatId);
                                }
                            }
                            catch (Exception ex)
                            {
                                LogFile.AddException("MappedTempDataRepository QuestionResponseMap", "Getting an error while process sequence 244, " + ex.Message);
                            }
                        }
                        #endregion

                        #region Que245
                        if (!string.IsNullOrEmpty(que245))
                        {
                            int queId = GetQuestionId(catId, 245);
                            try
                            {
                                if (queId > 0)
                                {
                                    _db.Database.ExecuteSqlCommand("DELETE FROM ImportQueRespMappingFormat WHERE FormatId = " + formatId + "  AND QuestionId = " + queId + " AND ProfileDefinitionId = " + catId);
                                    string[] strHeader = que245.Trim().Split(',');
                                    foreach (var item in strHeader)
                                    {
                                        ImportQueRespMappingFormat importQue = new ImportQueRespMappingFormat()
                                        {
                                            FormatId = formatId,
                                            QuestionId = queId,
                                            ProfileDefinitionId = catId,
                                            ResponseHeader = item,
                                            CreatedDate = DateTime.Now
                                        };
                                        _db.ImportQueRespMappingFormats.Add(importQue);
                                    }
                                    _db.SaveChanges();

                                    var result = InsertProviderQueResToStage(fileId, queId, catId, formatId);
                                }
                            }
                            catch (Exception ex)
                            {
                                LogFile.AddException("MappedTempDataRepository QuestionResponseMap", "Getting an error while process sequence 245, " + ex.Message);
                            }
                        }
                        #endregion

                        #region Que246
                        if (!string.IsNullOrEmpty(que246))
                        {
                            int queId = GetQuestionId(catId, 246);
                            try
                            {
                                if (queId > 0)
                                {
                                    _db.Database.ExecuteSqlCommand("DELETE FROM ImportQueRespMappingFormat WHERE FormatId = " + formatId + "  AND QuestionId = " + queId + " AND ProfileDefinitionId = " + catId);
                                    string[] strHeader = que246.Trim().Split(',');
                                    foreach (var item in strHeader)
                                    {
                                        ImportQueRespMappingFormat importQue = new ImportQueRespMappingFormat()
                                        {
                                            FormatId = formatId,
                                            QuestionId = queId,
                                            ProfileDefinitionId = catId,
                                            ResponseHeader = item,
                                            CreatedDate = DateTime.Now
                                        };
                                        _db.ImportQueRespMappingFormats.Add(importQue);
                                    }
                                    _db.SaveChanges();

                                    var result = InsertProviderQueResToStage(fileId, queId, catId, formatId);
                                }
                            }
                            catch (Exception ex)
                            {
                                LogFile.AddException("MappedTempDataRepository QuestionResponseMap", "Getting an error while process sequence 246, " + ex.Message);
                            }
                        }
                        #endregion

                        #region Que247
                        if (!string.IsNullOrEmpty(que247))
                        {
                            int queId = GetQuestionId(catId, 247);
                            try
                            {
                                if (queId > 0)
                                {
                                    _db.Database.ExecuteSqlCommand("DELETE FROM ImportQueRespMappingFormat WHERE FormatId = " + formatId + "  AND QuestionId = " + queId + " AND ProfileDefinitionId = " + catId);
                                    string[] strHeader = que247.Trim().Split(',');
                                    foreach (var item in strHeader)
                                    {
                                        ImportQueRespMappingFormat importQue = new ImportQueRespMappingFormat()
                                        {
                                            FormatId = formatId,
                                            QuestionId = queId,
                                            ProfileDefinitionId = catId,
                                            ResponseHeader = item,
                                            CreatedDate = DateTime.Now
                                        };
                                        _db.ImportQueRespMappingFormats.Add(importQue);
                                    }
                                    _db.SaveChanges();

                                    var result = InsertProviderQueResToStage(fileId, queId, catId, formatId);
                                }
                            }
                            catch (Exception ex)
                            {
                                LogFile.AddException("MappedTempDataRepository QuestionResponseMap", "Getting an error while process sequence 247, " + ex.Message);
                            }
                        }
                        #endregion

                        #region Que248
                        if (!string.IsNullOrEmpty(que248))
                        {
                            int queId = GetQuestionId(catId, 248);
                            try
                            {
                                if (queId > 0)
                                {
                                    _db.Database.ExecuteSqlCommand("DELETE FROM ImportQueRespMappingFormat WHERE FormatId = " + formatId + "  AND QuestionId = " + queId + " AND ProfileDefinitionId = " + catId);
                                    string[] strHeader = que248.Trim().Split(',');
                                    foreach (var item in strHeader)
                                    {
                                        ImportQueRespMappingFormat importQue = new ImportQueRespMappingFormat()
                                        {
                                            FormatId = formatId,
                                            QuestionId = queId,
                                            ProfileDefinitionId = catId,
                                            ResponseHeader = item,
                                            CreatedDate = DateTime.Now
                                        };
                                        _db.ImportQueRespMappingFormats.Add(importQue);
                                    }
                                    _db.SaveChanges();

                                    var result = InsertProviderQueResToStage(fileId, queId, catId, formatId);
                                }
                            }
                            catch (Exception ex)
                            {
                                LogFile.AddException("MappedTempDataRepository QuestionResponseMap", "Getting an error while process sequence 248, " + ex.Message);
                            }
                        }
                        #endregion

                        #region Que249
                        if (!string.IsNullOrEmpty(que249))
                        {
                            int queId = GetQuestionId(catId, 249);
                            try
                            {
                                if (queId > 0)
                                {
                                    _db.Database.ExecuteSqlCommand("DELETE FROM ImportQueRespMappingFormat WHERE FormatId = " + formatId + "  AND QuestionId = " + queId + " AND ProfileDefinitionId = " + catId);
                                    string[] strHeader = que249.Trim().Split(',');
                                    foreach (var item in strHeader)
                                    {
                                        ImportQueRespMappingFormat importQue = new ImportQueRespMappingFormat()
                                        {
                                            FormatId = formatId,
                                            QuestionId = queId,
                                            ProfileDefinitionId = catId,
                                            ResponseHeader = item,
                                            CreatedDate = DateTime.Now
                                        };
                                        _db.ImportQueRespMappingFormats.Add(importQue);
                                    }
                                    _db.SaveChanges();

                                    var result = InsertProviderQueResToStage(fileId, queId, catId, formatId);
                                }
                            }
                            catch (Exception ex)
                            {
                                LogFile.AddException("MappedTempDataRepository QuestionResponseMap", "Getting an error while process sequence 249, " + ex.Message);
                            }
                        }
                        #endregion

                        #region Que250
                        if (!string.IsNullOrEmpty(que250))
                        {
                            int queId = GetQuestionId(catId, 250);
                            try
                            {
                                if (queId > 0)
                                {
                                    _db.Database.ExecuteSqlCommand("DELETE FROM ImportQueRespMappingFormat WHERE FormatId = " + formatId + "  AND QuestionId = " + queId + " AND ProfileDefinitionId = " + catId);
                                    string[] strHeader = que250.Trim().Split(',');
                                    foreach (var item in strHeader)
                                    {
                                        ImportQueRespMappingFormat importQue = new ImportQueRespMappingFormat()
                                        {
                                            FormatId = formatId,
                                            QuestionId = queId,
                                            ProfileDefinitionId = catId,
                                            ResponseHeader = item,
                                            CreatedDate = DateTime.Now
                                        };
                                        _db.ImportQueRespMappingFormats.Add(importQue);
                                    }
                                    _db.SaveChanges();

                                    var result = InsertProviderQueResToStage(fileId, queId, catId, formatId);
                                }
                            }
                            catch (Exception ex)
                            {
                                LogFile.AddException("MappedTempDataRepository QuestionResponseMap", "Getting an error while process sequence 250, " + ex.Message);
                            }
                        }
                        #endregion

                        #region Que251
                        if (!string.IsNullOrEmpty(que251))
                        {
                            int queId = GetQuestionId(catId, 251);
                            try
                            {
                                if (queId > 0)
                                {
                                    _db.Database.ExecuteSqlCommand("DELETE FROM ImportQueRespMappingFormat WHERE FormatId = " + formatId + "  AND QuestionId = " + queId + " AND ProfileDefinitionId = " + catId);
                                    string[] strHeader = que251.Trim().Split(',');
                                    foreach (var item in strHeader)
                                    {
                                        ImportQueRespMappingFormat importQue = new ImportQueRespMappingFormat()
                                        {
                                            FormatId = formatId,
                                            QuestionId = queId,
                                            ProfileDefinitionId = catId,
                                            ResponseHeader = item,
                                            CreatedDate = DateTime.Now
                                        };
                                        _db.ImportQueRespMappingFormats.Add(importQue);
                                    }
                                    _db.SaveChanges();

                                    var result = InsertProviderQueResToStage(fileId, queId, catId, formatId);
                                }
                            }
                            catch (Exception ex)
                            {
                                LogFile.AddException("MappedTempDataRepository QuestionResponseMap", "Getting an error while process sequence 251, " + ex.Message);
                            }
                        }
                        #endregion

                    }

                    LogFile.AddException("End Step", "12");
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("MappedTempDataRepository QuestionResponseMap", ex.Message);
            }
        }

        public int GetQuestionId(int catId, int seqId)
        {
            int queId = 0;
            try
            {
                var param = new DynamicParameters();
                param.Add("@CategoryId", catId);
                param.Add("@SequenceId", seqId);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    queId = conn.Query<int>("GetQuestionIdBySequence", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("MappedTempDataRepository GetQuestionId", ex.Message);
            }
            return queId;
        }

        public bool InsertProviderQueResToStage(int fileId, int queId, int catId, int formatId)
        {
            try
            {
                var param = new DynamicParameters();
                param.Add("@FileId", fileId);
                param.Add("@QuestionId", queId);
                param.Add("@ProfileDefinitionId", catId);
                param.Add("@FormatId", formatId);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var result = conn.Query("InsertProviderQueResToStage", param, commandType: CommandType.StoredProcedure);
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("MappedTempDataRepository InsertProviderQueResToStage", ex.Message);
                return false;
            }
            return false;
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