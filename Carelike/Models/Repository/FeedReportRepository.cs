using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Web;
using Carelike.Helper;
using Carelike.Models.AdminModel;

namespace Carelike.Models.Repository
{
    public class FeedReportRepository : IDisposable
    {
        readonly CareLikeDbEntities _db = DbContext.DbEntities();

        public IEnumerable<FeedReportModel> GetFileFeedsList(string searchfilter, string sortCol, string sortOrder, DateTime? feedDate)
        {
            IList<FeedReportModel> feedList = new List<FeedReportModel>();
            try
            {
                var userId = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                var feedDataList = _db.GetFeedFileReportData(userId, feedDate).ToList();

                #region Searching
                if (!string.IsNullOrEmpty(searchfilter))
                    feedDataList = feedDataList.Where(e => (!String.IsNullOrEmpty(e.State) && e.State.ToUpper().Contains(searchfilter.ToUpper()))
                        || (!String.IsNullOrEmpty(e.FileOriginalName) && e.FileOriginalName.ToUpper().Contains(searchfilter.ToUpper()))
                        || (!String.IsNullOrEmpty(e.FileType) && e.FileType.ToUpper().Contains(searchfilter.ToUpper()))
                        || (!String.IsNullOrEmpty(e.DateProcessed.ToString()) && e.DateProcessed.ToString().ToUpper().Contains(searchfilter.ToUpper()))
                        || (!String.IsNullOrEmpty(e.FileCreatedDate.ToString(CultureInfo.InvariantCulture)) && e.FileCreatedDate.ToString(CultureInfo.InvariantCulture).ToUpper().Contains(searchfilter.ToUpper()))
                        || (!String.IsNullOrEmpty(e.TotalRecords.ToString()) && e.TotalRecords.ToString().ToUpper().Contains(searchfilter.ToUpper()))
                        || (!String.IsNullOrEmpty(e.TotalSuccess.ToString()) && e.TotalSuccess.ToString().ToUpper().Contains(searchfilter.ToUpper()))
                        || (!String.IsNullOrEmpty(e.TotalFailures.ToString()) && e.TotalFailures.ToString().ToUpper().Contains(searchfilter.ToUpper()))).ToList();
                #endregion

                #region Sorting Acs/Desc
                if (sortOrder == "asc")
                {
                    if (sortCol == "1")
                    {
                        feedDataList = feedDataList.OrderBy(e => e.State).ToList();
                    }
                }
                else
                {
                    if (sortCol == "1")
                    {
                        feedDataList = feedDataList.OrderByDescending(e => e.State).ToList();
                    }
                }

                if (sortOrder == "asc")
                {
                    if (sortCol == "2")
                    {
                        feedDataList = feedDataList.OrderBy(e => e.FileOriginalName).ToList();
                    }
                }
                else
                {
                    if (sortCol == "2")
                    {
                        feedDataList = feedDataList.OrderByDescending(e => e.FileOriginalName).ToList();
                    }
                }

                if (sortOrder == "asc")
                {
                    if (sortCol == "3")
                    {
                        feedDataList = feedDataList.OrderBy(e => e.FileType).ToList();
                    }
                }
                else
                {
                    if (sortCol == "3")
                    {
                        feedDataList = feedDataList.OrderByDescending(e => e.FileType).ToList();
                    }
                }

                if (sortOrder == "asc")
                {
                    if (sortCol == "6")
                    {
                        feedDataList = feedDataList.OrderBy(e => e.TotalRecords).ToList();
                    }
                }
                else
                {
                    if (sortCol == "6")
                    {
                        feedDataList = feedDataList.OrderByDescending(e => e.TotalRecords).ToList();
                    }
                }

                if (sortOrder == "asc")
                {
                    if (sortCol == "7")
                    {
                        feedDataList = feedDataList.OrderBy(e => e.TotalSuccess).ToList();
                    }
                }
                else
                {
                    if (sortCol == "7")
                    {
                        feedDataList = feedDataList.OrderByDescending(e => e.TotalSuccess).ToList();
                    }
                }

                if (sortOrder == "asc")
                {
                    if (sortCol == "8")
                    {
                        feedDataList = feedDataList.OrderBy(e => e.TotalFailures).ToList();
                    }
                }
                else
                {
                    if (sortCol == "8")
                    {
                        feedDataList = feedDataList.OrderByDescending(e => e.TotalFailures).ToList();
                    }
                }
                #endregion

                foreach (var data in feedDataList)
                {
                    var feedData = new FeedReportModel
                    {
                        FileId = data.FileId,
                        State = data.State,
                        FileName = data.FileOriginalName,
                        FileType = data.FileType,
                        DateProcessed = data.DateProcessed,
                        CreatedDate = data.FileCreatedDate,
                        TotalRecords = data.TotalRecords,
                        TotalSuccess = data.TotalSuccess,
                        TotalFailures = data.TotalFailures,
                        ProcessNew = data.ProcessNew,
                        ProcessManual = data.ProcessManual,
                        ProcessAuto = data.ProcessAuto,
                        WorkFlowLink = data.WorkFlowLink,
                        ServiceNameAndId = data.ServiceNameAndId,
                        TotalEscalated = data.TotalEscalated,
                        CompareResults = data.CompareResult,
                        VerifiedDates = data.VerifiedDate.ToString(),
                        MasterMatch = data.MasterMatch,
                        Reccurence = data.Recurrence,
                        ServiceCount = data.ServiceCount,
                        EnhancedProperty = data.EnhancedProperty,
                        SvTypes = data.SvTypes
                    };
                    feedList.Add(feedData);
                }
            }
            catch (Exception e)
            {
                LogFile.AddException("FeedReportRepository GetFileFeedsList", e.Message);
            }
            return feedList;
        }

        #region Get File Data List
        public IEnumerable<FileDataModel> GetFileDataList(string searchfilter, string sortCol, string sortOrder, string fileId, int type)
        {
            try
            {
                var query = "select DBAName,FKAName,LAName,FacilityId,County,StateLicensedBeds, ProfileDefinition, MedicareLicensedBeds, LicenseNumber " +
                " ,(coalesce(ia1.Address1,'') + coalesce(','+ia1.Address2,'')) as PAddress, ia1.City as [PCity],ia1.State as[PState], ia1.PostalCode as[PPostalCode] " +
                " ,(coalesce(ia2.Address1,'') + coalesce(' ,'+ia2.Address2, '')) as MAddress, ia2.City as [MCity],ia2.State as [MState], ia2.PostalCode as [MPostalCode] " +
                " , ip1.PhoneNumber as [Phone], ip2.PhoneNumber as [Fax], ie.EmailAddress " +
                " from ImporterProvider i  " +
                " left join ImporterProviderAddress ia1 on i.ImporterProviderId = ia1.ImporterProviderId and ia1.AddressTypeId = 1 AND ia1.IsSecondary = 0 " +
                " left join ImporterProviderAddress ia2 on i.ImporterProviderId = ia2.ImporterProviderId and ia2.AddressTypeId = 2 " +
                " left join ImporterProviderPhone ip1 on i.ImporterProviderId = ip1.ImporterProviderId and ip1.PhoneTypeId = 2 " +
                " left join ImporterProviderPhone ip2 on i.ImporterProviderId = ip2.ImporterProviderId and ip2.PhoneTypeId = 4 " +
                " left join ImporterProviderEmail ie on i.ImporterProviderId = ie.ImporterProviderId " +
                " where i.FileId = " + fileId;
                if (!string.IsNullOrEmpty(type.ToString(CultureInfo.InvariantCulture)))
                {
                    if (type == 4)
                    {
                        query += " and i.IsEscasalte = 1";
                    }
                    if (type == 3)
                    {
                        query += " and (i.RejectFlag = 1 or i.ApprovedFlag = 0)";
                    }
                    if (type == 2)
                    {
                        query += " and i.ApprovedFlag = 1";
                    }
                }
                IList<FileDataModel> mappedDataList = new List<FileDataModel>();

                var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["CareLikeDbConnection"].ConnectionString);
                var sqlCommand = new SqlCommand();
                var sqlDataAdapter = new SqlDataAdapter(sqlCommand);
                var ds = new DataSet();

                sqlCommand.CommandType = CommandType.Text;
                sqlCommand.CommandText = query;
                sqlCommand.Connection = sqlConnection;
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
                    LogFile.AddException("FeedReportRepository GetFileDataList", ex.Message + " at Line: " + line);
                }
                if (ds.Tables.Count > 0)
                {
                    IList<FileDataModel> datalist = new List<FileDataModel>();
                    var dt = ds.Tables[0];
                    for (var i = 0; i < dt.Rows.Count; i++)
                    {
                        var modelData = new FileDataModel
                        {
                            FaciltyName = dt.Rows[i]["DBAName"].ToString(),
                            FkaName = dt.Rows[i]["FKAName"].ToString(),
                            LaName = dt.Rows[i]["LAName"].ToString(),
                            FacilityId = dt.Rows[i]["FacilityId"].ToString(),
                            County = dt.Rows[i]["County"].ToString(),
                            StateLicensedBeds = dt.Rows[i]["StateLicensedBeds"].ToString(),
                            ProfileDefinition = dt.Rows[i]["ProfileDefinition"].ToString(),
                            MedicareLicensedBeds = dt.Rows[i]["MedicareLicensedBeds"].ToString(),
                            LicenseNumber = dt.Rows[i]["LicenseNumber"].ToString(),
                            PAddress = dt.Rows[i]["PAddress"].ToString(),
                            PCity = dt.Rows[i]["PCity"].ToString(),
                            PState = dt.Rows[i]["PState"].ToString(),
                            PZip = dt.Rows[i]["PPostalCode"].ToString(),
                            MAddress = dt.Rows[i]["MAddress"].ToString(),
                            MCity = dt.Rows[i]["MCity"].ToString(),
                            MState = dt.Rows[i]["MState"].ToString(),
                            MZip = dt.Rows[i]["MPostalCode"].ToString(),
                            Phone = dt.Rows[i]["Phone"].ToString(),
                            Fax = dt.Rows[i]["Fax"].ToString(),
                            Email = dt.Rows[i]["EmailAddress"].ToString()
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

                            || (!String.IsNullOrEmpty(e.FaciltyName) && e.FaciltyName.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.FkaName) && e.FkaName.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.LaName) && e.LaName.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.FacilityId) && e.FacilityId.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.County) && e.County.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.StateLicensedBeds) && e.StateLicensedBeds.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.ProfileDefinition) && e.ProfileDefinition.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.MedicareLicensedBeds) && e.MedicareLicensedBeds.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.LicenseNumber) && e.LicenseNumber.ToUpper().Contains(searchfilter.ToUpper()))

                            || (!String.IsNullOrEmpty(e.Email) && e.Email.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.Fax) && e.Fax.ToUpper().Contains(searchfilter.ToUpper()))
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

                    if (sortOrder == "asc")
                    {
                        if (sortCol == "1")
                        {
                            datalist = datalist.OrderBy(e => e.PAddress).ToList();
                        }
                    }
                    else
                    {
                        if (sortCol == "1")
                        {
                            datalist = datalist.OrderByDescending(e => e.PAddress).ToList();
                        }
                    }

                    if (sortOrder == "asc")
                    {
                        if (sortCol == "2")
                        {
                            datalist = datalist.OrderBy(e => e.PCity).ToList();
                        }
                    }
                    else
                    {
                        if (sortCol == "2")
                        {
                            datalist = datalist.OrderByDescending(e => e.PCity).ToList();
                        }
                    }

                    if (sortOrder == "asc")
                    {
                        if (sortCol == "3")
                        {
                            datalist = datalist.OrderBy(e => e.PState).ToList();
                        }
                    }
                    else
                    {
                        if (sortCol == "3")
                        {
                            datalist = datalist.OrderByDescending(e => e.PState).ToList();
                        }
                    }

                    if (sortOrder == "asc")
                    {
                        if (sortCol == "4")
                        {
                            datalist = datalist.OrderBy(e => e.PZip).ToList();
                        }
                    }
                    else
                    {
                        if (sortCol == "4")
                        {
                            datalist = datalist.OrderByDescending(e => e.PZip).ToList();
                        }
                    }

                    if (sortOrder == "asc")
                    {
                        if (sortCol == "5")
                        {
                            datalist = datalist.OrderBy(e => e.Phone).ToList();
                        }
                    }
                    else
                    {
                        if (sortCol == "5")
                        {
                            datalist = datalist.OrderByDescending(e => e.Phone).ToList();
                        }
                    }
                    #endregion

                    foreach (var data in datalist)
                    {
                        var mapData = new FileDataModel();
                        {
                            mapData.FaciltyName = data.FaciltyName;
                            mapData.FkaName = data.FkaName;
                            mapData.LaName = data.LaName;
                            mapData.FacilityId = data.FacilityId;
                            mapData.County = data.County;
                            mapData.StateLicensedBeds = data.StateLicensedBeds;
                            mapData.ProfileDefinition = data.ProfileDefinition;
                            mapData.MedicareLicensedBeds = data.MedicareLicensedBeds;
                            mapData.LicenseNumber = data.LicenseNumber;
                            mapData.PAddress = data.PAddress;
                            mapData.PCity = data.PCity;
                            mapData.PState = data.PState;
                            mapData.PZip = data.PZip;
                            mapData.MAddress = data.MAddress;
                            mapData.MCity = data.MCity;
                            mapData.MState = data.MState;
                            mapData.MZip = data.MZip;
                            mapData.Phone = data.Phone;
                            mapData.Fax = data.Fax;
                            mapData.Email = data.Email;
                            mappedDataList.Add(mapData);
                        }
                    }
                }

                return mappedDataList;
            }
            catch (Exception e)
            {
                LogFile.AddException("FeedReportRepository GetFileDataList", e.Message);
                return null;
            }
        }
        #endregion

        #region Get Provider Data List
        public IEnumerable<FileDataModel> GetProviderDataList(string searchfilter, string sortCol, string sortOrder, string fileId, string providerName)
        {
            try
            {
                var query = "select DBAName,FKAName,LAName,FacilityId,County,StateLicensedBeds, ProfileDefinition, MedicareLicensedBeds, LicenseNumber " +
                " ,(coalesce(ia1.Address1,'') + coalesce(','+ia1.Address2,'')) as PAddress, ia1.City as [PCity],ia1.State as[PState], ia1.PostalCode as[PPostalCode] " +
                " ,(coalesce(ia2.Address1,'') + coalesce(' ,'+ia2.Address2, '')) as MAddress, ia2.City as [MCity],ia2.State as [MState], ia2.PostalCode as [MPostalCode] " +
                " , ip1.PhoneNumber as [Phone], ip2.PhoneNumber as [Fax], ie.EmailAddress " +
                " from ImporterProvider i  " +
                " left join ImporterProviderAddress ia1 on i.ImporterProviderId = ia1.ImporterProviderId and ia1.AddressTypeId = 1 AND ia1.IsSecondary = 0 " +
                " left join ImporterProviderAddress ia2 on i.ImporterProviderId = ia2.ImporterProviderId and ia2.AddressTypeId = 2 " +
                " left join ImporterProviderPhone ip1 on i.ImporterProviderId = ip1.ImporterProviderId and ip1.PhoneTypeId = 2 " +
                " left join ImporterProviderPhone ip2 on i.ImporterProviderId = ip2.ImporterProviderId and ip2.PhoneTypeId = 4 " +
                " left join ImporterProviderEmail ie on i.ImporterProviderId = ie.ImporterProviderId " +
                " where i.FileId = " + fileId;
                if (!string.IsNullOrEmpty(providerName))
                {
                    query += " and i.ProfileDefinition = '" + providerName + "'";
                }
                IList<FileDataModel> mappedDataList = new List<FileDataModel>();

                var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["CareLikeDbConnection"].ConnectionString);
                var sqlCommand = new SqlCommand();
                var sqlDataAdapter = new SqlDataAdapter(sqlCommand);
                var ds = new DataSet();

                sqlCommand.CommandType = CommandType.Text;
                sqlCommand.CommandText = query;
                sqlCommand.Connection = sqlConnection;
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
                    LogFile.AddException("FeedReportRepository GetFileDataList", ex.Message + " at Line: " + line);
                }
                if (ds.Tables.Count > 0)
                {
                    IList<FileDataModel> datalist = new List<FileDataModel>();
                    var dt = ds.Tables[0];
                    for (var i = 0; i < dt.Rows.Count; i++)
                    {
                        var modelData = new FileDataModel
                        {
                            FaciltyName = dt.Rows[i]["DBAName"].ToString(),
                            FkaName = dt.Rows[i]["FKAName"].ToString(),
                            LaName = dt.Rows[i]["LAName"].ToString(),
                            FacilityId = dt.Rows[i]["FacilityId"].ToString(),
                            County = dt.Rows[i]["County"].ToString(),
                            StateLicensedBeds = dt.Rows[i]["StateLicensedBeds"].ToString(),
                            ProfileDefinition = dt.Rows[i]["ProfileDefinition"].ToString(),
                            MedicareLicensedBeds = dt.Rows[i]["MedicareLicensedBeds"].ToString(),
                            LicenseNumber = dt.Rows[i]["LicenseNumber"].ToString(),
                            PAddress = dt.Rows[i]["PAddress"].ToString(),
                            PCity = dt.Rows[i]["PCity"].ToString(),
                            PState = dt.Rows[i]["PState"].ToString(),
                            PZip = dt.Rows[i]["PPostalCode"].ToString(),
                            MAddress = dt.Rows[i]["MAddress"].ToString(),
                            MCity = dt.Rows[i]["MCity"].ToString(),
                            MState = dt.Rows[i]["MState"].ToString(),
                            MZip = dt.Rows[i]["MPostalCode"].ToString(),
                            Phone = dt.Rows[i]["Phone"].ToString(),
                            Fax = dt.Rows[i]["Fax"].ToString(),
                            Email = dt.Rows[i]["EmailAddress"].ToString()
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

                            || (!String.IsNullOrEmpty(e.FaciltyName) && e.FaciltyName.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.FkaName) && e.FkaName.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.LaName) && e.LaName.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.FacilityId) && e.FacilityId.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.County) && e.County.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.StateLicensedBeds) && e.StateLicensedBeds.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.ProfileDefinition) && e.ProfileDefinition.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.MedicareLicensedBeds) && e.MedicareLicensedBeds.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.LicenseNumber) && e.LicenseNumber.ToUpper().Contains(searchfilter.ToUpper()))

                            || (!String.IsNullOrEmpty(e.Email) && e.Email.ToUpper().Contains(searchfilter.ToUpper()))
                            || (!String.IsNullOrEmpty(e.Fax) && e.Fax.ToUpper().Contains(searchfilter.ToUpper()))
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

                    if (sortOrder == "asc")
                    {
                        if (sortCol == "1")
                        {
                            datalist = datalist.OrderBy(e => e.PAddress).ToList();
                        }
                    }
                    else
                    {
                        if (sortCol == "1")
                        {
                            datalist = datalist.OrderByDescending(e => e.PAddress).ToList();
                        }
                    }

                    if (sortOrder == "asc")
                    {
                        if (sortCol == "2")
                        {
                            datalist = datalist.OrderBy(e => e.PCity).ToList();
                        }
                    }
                    else
                    {
                        if (sortCol == "2")
                        {
                            datalist = datalist.OrderByDescending(e => e.PCity).ToList();
                        }
                    }

                    if (sortOrder == "asc")
                    {
                        if (sortCol == "3")
                        {
                            datalist = datalist.OrderBy(e => e.PState).ToList();
                        }
                    }
                    else
                    {
                        if (sortCol == "3")
                        {
                            datalist = datalist.OrderByDescending(e => e.PState).ToList();
                        }
                    }

                    if (sortOrder == "asc")
                    {
                        if (sortCol == "4")
                        {
                            datalist = datalist.OrderBy(e => e.PZip).ToList();
                        }
                    }
                    else
                    {
                        if (sortCol == "4")
                        {
                            datalist = datalist.OrderByDescending(e => e.PZip).ToList();
                        }
                    }

                    if (sortOrder == "asc")
                    {
                        if (sortCol == "5")
                        {
                            datalist = datalist.OrderBy(e => e.Phone).ToList();
                        }
                    }
                    else
                    {
                        if (sortCol == "5")
                        {
                            datalist = datalist.OrderByDescending(e => e.Phone).ToList();
                        }
                    }
                    #endregion

                    foreach (var data in datalist)
                    {
                        var mapData = new FileDataModel();
                        {
                            mapData.FaciltyName = data.FaciltyName;
                            mapData.FkaName = data.FkaName;
                            mapData.LaName = data.LaName;
                            mapData.FacilityId = data.FacilityId;
                            mapData.County = data.County;
                            mapData.StateLicensedBeds = data.StateLicensedBeds;
                            mapData.ProfileDefinition = data.ProfileDefinition;
                            mapData.MedicareLicensedBeds = data.MedicareLicensedBeds;
                            mapData.LicenseNumber = data.LicenseNumber;
                            mapData.PAddress = data.PAddress;
                            mapData.PCity = data.PCity;
                            mapData.PState = data.PState;
                            mapData.PZip = data.PZip;
                            mapData.MAddress = data.MAddress;
                            mapData.MCity = data.MCity;
                            mapData.MState = data.MState;
                            mapData.MZip = data.MZip;
                            mapData.Phone = data.Phone;
                            mapData.Fax = data.Fax;
                            mapData.Email = data.Email;
                            mappedDataList.Add(mapData);
                        }
                    }
                }

                return mappedDataList;
            }
            catch (Exception e)
            {
                LogFile.AddException("FeedReportRepository GetFileDataList", e.Message);
                return null;
            }
        }
        #endregion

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