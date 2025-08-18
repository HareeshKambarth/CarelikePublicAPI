using Carelike.Enum;
using Carelike.Helper;
using Carelike.Models.AdminModel;
using Dapper;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;

namespace Carelike.Models.Repository
{
    public class ImporterRepository : IDisposable
    {
        readonly CareLikeDbEntities _db = DbContext.DbEntities();
        readonly MappedTempDataRepository _mappRepo = new MappedTempDataRepository();
        readonly UploadRepository _uploadRepo = new UploadRepository();

        #region Commented
        public void ImportData1(int fileId, int userId)
        {
            try
            {
                #region Provider
                var fieldQuery = GetFiledQuery1(userId, "ImportProvider", false);
                var providerdt = ExportFile.RetriveDataTable(fieldQuery);
                var providerFileds = (from DataRow row in providerdt.Rows
                                      select new FiledNameList
                                      {
                                          fileds = (!string.IsNullOrEmpty(row["MappedColumn"].ToString()) ? "[" + row["MappedColumn"] + "] as " : "'' as ") + row["Coloumn"]
                                      }).ToList();
                var dt = string.Join(",", providerFileds.Select(e => e.fileds).ToList());

                var providerFiledsforinsert = (from DataRow row in providerdt.Rows
                                               select new FiledNameList()
                                               {
                                                   fileds = row["Coloumn"].ToString()
                                               }).ToList();
                var dtinsert = string.Join(",", providerFiledsforinsert.Select(e => e.fileds).ToList());


                var insertProviderData = " INSERT INTO [dbo].[ImporterProvider] " +
                    "([FileId],[TempId]," + dtinsert + ",[CreatedDate],[ModifiedDate],[CreatedBy],[ModifiedBy],[NewFlag],[DuplicateFlag],[MergeFlag],[UpdateFlag],[CancelFlag],[ApprovedFlag],[PartialActive],[ActiveFlag])" +
                                                " select " + fileId + " as FileId, TempId as TempId , " + dt + ",'" + DateTime.Now.ToString("yyyy-MM-dd h:mm tt") +
                                                "', '" + DateTime.Now.ToString("yyyy-MM-dd h:mm tt") + "', " + userId + ", " + userId + ", 0,0,0,0,0,0,0,0 from Tbl_temp_" + fileId;
                //1, 0, 0, 0, 0, 0, 0, 0, '', 0, 0 from Tbl_temp_7"
                // var noOfRowUpdated = _db.Database.ExecuteSqlCommand(InsertProviderData); 
                #endregion

                #region ProviderAddress
                var fieldQueryAddress = GetFiledQuery1(userId, "ImportProviderAddress", true, "AddressType", "Address");
                var providerAddressdt = ExportFile.RetriveDataTable(fieldQueryAddress);

                var providerAddressFileds = (from DataRow row in providerAddressdt.Rows
                                             select new FiledNameList()
                                             {
                                                 fileds = (!string.IsNullOrEmpty(row["MappedColumn"].ToString()) ? "[" + row["MappedColumn"] + "] as " : "'' as ") + row["Coloumn"]
                                             }).ToList();
                var paDt = string.Join(",", providerAddressFileds.Select(e => e.fileds).ToList());
                var providerAddressFiledsforinsert = (from DataRow row in providerAddressdt.Rows
                                                      select new FiledNameList()
                                                      {
                                                          fileds = row["Coloumn"].ToString()
                                                      }).ToList();
                var dtPaInsert = string.Join(",", providerAddressFiledsforinsert.Select(e => e.fileds).ToList());

                var providerAddressTypeFileds = (from DataRow row in (ExportFile.RetriveDataTable(GetTypeQuery1(userId, "AddressType", "Address"))).Rows
                                                 select new FiledTypeList()
                                                 {
                                                     MappedColumn = row["MappedColumn"].ToString(),
                                                     Coloumn = row["Coloumn"].ToString(),
                                                     ColumnType = row["ColumnType"].ToString()
                                                 }).ToList();

                foreach (var item in providerAddressTypeFileds)
                {
                    var insertProviderAddressData = " INSERT INTO [dbo].[ImporterProviderAddress] " +
                    "([ImporterProviderId],[AddressTypeId]," + item.Coloumn + "," + dtPaInsert + ",[CreatedDate],[ModifiedDate],[CreatedBy],[ModifiedBy],[NewFlag],[DuplicateFlag],[MergeFlag],[UpdateFlag],[CancelFlag],[ApprovedFlag],[PartialActive],[ActiveFlag])" +
                                                " select ip.ImporterProviderId as ImporterProviderId,  (select at.AddressTypeId from AddressType at where AddressTypeName = '" + item.ColumnType + "') as AddressTypeId, [" + item.MappedColumn + "] as " + item.Coloumn
                                                + "," + paDt + ",'" + DateTime.Now.ToString("yyyy-MM-dd h:mm tt") +
                                                "', '" + DateTime.Now.ToString("yyyy-MM-dd h:mm tt") + "', " + userId + ", " + userId + ", 0,0,0,0,0,0,0,0 from Tbl_temp_" + fileId + " t join ImporterProvider ip on t.TempId = ip.TempId";
                    //1, 0, 0, 0, 0, 0, 0, 0, '', 0, 0 from Tbl_temp_7"
                    var noOfRowUpdatedforAddress = _db.Database.ExecuteSqlCommand(insertProviderAddressData);
                }
                #endregion

                #region ProviderEmail
                var fieldQueryEmail = GetFiledQuery1(userId, "ImportProviderEmail", true, "EmailType", "Email");
                var providerEmaildt = ExportFile.RetriveDataTable(fieldQueryEmail);

                var providerEmailFileds = (from DataRow row in providerEmaildt.Rows
                                           select new FiledNameList()
                                           {
                                               fileds = (!string.IsNullOrEmpty(row["MappedColumn"].ToString()) ? "[" + row["MappedColumn"] + "] as " : "'' as ") + row["Coloumn"]

                                           }).ToList();
                var peDt = string.Join(",", providerEmailFileds.Select(e => e.fileds).ToList());

                var providerEmailFiledsforinsert = (from DataRow row in providerEmaildt.Rows
                                                    select new FiledNameList()
                                                    {
                                                        fileds = row["Coloumn"].ToString()
                                                    }).ToList();
                var dtPeInsert = string.Join(",", providerEmailFiledsforinsert.Select(e => e.fileds).ToList());

                var providerEmailTypeFileds = (from DataRow row in (ExportFile.RetriveDataTable(GetTypeQuery1(userId, "EmailType", "Email"))).Rows
                                               select new FiledTypeList()
                                               {
                                                   MappedColumn = row["MappedColumn"].ToString(),
                                                   Coloumn = row["Coloumn"].ToString(),
                                                   ColumnType = row["ColumnType"].ToString()
                                               }).ToList();

                foreach (var item in providerEmailTypeFileds)
                {
                    var insertProviderEmailData = " INSERT INTO [dbo].[ImporterProviderEmail] " +
                    "([ImporterProviderId],[EmailTypeId]," + item.Coloumn + "," + dtPeInsert + ",[CreatedDate],[ModifiedDate],[CreatedBy],[ModifiedBy],[NewFlag],[DuplicateFlag],[MergeFlag],[UpdateFlag],[CancelFlag],[ApprovedFlag],[PartialActive],[ActiveFlag])" +
                                                " select ip.ImporterProviderId as ImporterProviderId,  (select at.EmailTypeId from EmailType at where EmailTypeName = '" + item.ColumnType + "') as EmailTypeId, [" + item.MappedColumn + "] as " + item.Coloumn
                                                + "," + peDt + ",'" + DateTime.Now.ToString("yyyy-MM-dd h:mm tt") +
                                                "', '" + DateTime.Now.ToString("yyyy-MM-dd h:mm tt") + "', " + userId + ", " + userId + ", 0,0,0,0,0,0,0,0 from Tbl_temp_" + fileId + " t join ImporterProvider ip on t.TempId = ip.TempId";
                    //1, 0, 0, 0, 0, 0, 0, 0, '', 0, 0 from Tbl_temp_7"
                    var noOfRowUpdatedforEmail = _db.Database.ExecuteSqlCommand(insertProviderEmailData);
                }
                #endregion
            }
            catch (Exception ex)
            {
                LogFile.AddException("Importer ImportData1", ex.Message);
            }
        }

        private string GetFiledQuery1(int userId, string tableName, bool typeTable, string typecolumn = "", string cName = "")
        {
            if (typeTable)
            {
                return " select fd.MappedColumn, ia.Coloumn from ImportFileFormat f  join ImportFileFormatMapDtl fd  " +
                             " on f.FileFormatId = fd.FileFormatId  " +
                             " join ImportAPI ia on fd.ColumnName = ia.Coloumn and ia.TableNames = '" + tableName + "'   " +
                             " where f.UserId = " + userId + "  " +
                             " union   " +
                             " select '' as MappedColumn, ia.Coloumn from  " +
                             " (select fd.ColumnName, fd.MappedColumn from ImportFileFormat f  " +
                             " join ImportFileFormatMapDtl fd on f.FileFormatId = fd.FileFormatId " +
                             " where f.UserId = " + userId + ") as ft " +
                             " right join ImportAPI ia on ft.ColumnName = ia.Coloumn " +
                             " where ft.ColumnName is null and ia.TableNames = '" + tableName + "' and ia.Coloumn != '" + typecolumn + "' and ia.Coloumn != '" + cName + "'";
            }
            return " select fd.MappedColumn, ia.Coloumn from ImportFileFormat f  join ImportFileFormatMapDtl fd  " +
                   " on f.FileFormatId = fd.FileFormatId  " +
                   " join ImportAPI ia on fd.ColumnName = ia.Coloumn and ia.TableNames = '" + tableName + "'   " +
                   " where f.UserId = " + userId + "  " +
                   " union   " +
                   " select '' as MappedColumn, ia.Coloumn from  " +
                   " (select fd.ColumnName, fd.MappedColumn from ImportFileFormat f  " +
                   " join ImportFileFormatMapDtl fd on f.FileFormatId = fd.FileFormatId " +
                   " where f.UserId = " + userId + ") as ft " +
                   " right join ImportAPI ia on ft.ColumnName = ia.Coloumn " +
                   " where ft.ColumnName is null and ia.TableNames = '" + tableName + "' ";
        }

        private string GetTypeQuery1(int userId, string typeColumn, string column)
        {
            return "select fd.MappedColumn, '" + column + "' as Coloumn, replace(fd.ColumnName,'" + typeColumn + ":','') as ColumnType " +
                     "from ImportFileFormat f  " +
                     "join ImportFileFormatMapDtl fd   on f.FileFormatId = fd.FileFormatId  " +
                     "where f.UserId = 16 and fd.ColumnName like '" + typeColumn + ":%'";
        }
        #endregion

        public void ImportData(int fileId, int userId)
        {
            string Step = "";
            try
            {
                LogFile.FileLog("MapTableData", "Step8.1: ImportData Enter");
                if (!_db.ImporterProviders.Where(e => e.FileId == fileId).Any())
                {
                    var noOfRowUpdatedProvider = 0;
                    var FileData = (from a in _db.ImportFileFormats
                                        // join b in _db.ImportFileUploads on a.UserId equals b.UserId
                                    join c in _db.ImportFileUploadDtls on a.FileFormatId equals c.FileFormatId
                                    where c.FileId == fileId
                                    select new { a.MultiCatList, c.IsMultiCategory, c.IsRowWiseCategory, c.FileFormatId, c.IsMsFile, c.FileName, c.FileTypeId, c.CustomerId, c.CustomerApiKey }).FirstOrDefault();
                    LogFile.FileLog("MapTableData", "Step8.2: FileData:" + FileData.CustomerApiKey);
                    #region Remove from Temp table who has not Awards
                    if (FileData.FileTypeId == (int)FiletypeEnum.json && FileData.FileName.Contains("_Award.json"))
                    {
                        RemoveDataWhoHasNotAwards(fileId);
                        LogFile.FileLog("MapTableData", "Step8.3: RemoveDataWhoHasNotAwards");
                    }
                    #endregion

                    Step = "1";
                    #region Provider
                    var providerFields = (from DataRow row in (ExportFile.RetriveDataTable(GetQuery(userId, fileId, "ImportProvider", false, "", FileData.FileFormatId))).Rows
                                          select new FiledTypeList
                                          {
                                              MappedColumn = "[" + row["MappedColumn"] + "] as " + row["ColumnName"].ToString().Replace(" ", ""),
                                              //MappedColumn = "CASE WHEN[" + row["MappedColumn"] + "] = 'Y' THEN 1  WHEN[" + row["MappedColumn"] + "] = 'N' THEN 0 ELSE [" + row["MappedColumn"] + "] END as " + row["ColumnName"].ToString().Replace(" ", ""),
                                              Coloumn = row["ColumnName"].ToString().Replace(" ", "")
                                          }).ToList();
                    LogFile.FileLog("MapTableData", "Step8.4: providerFields:" + providerFields.Count);
                    if (providerFields.Any())
                    {
                        var providerInsertFields = string.Join(",", providerFields.Select(e => e.Coloumn.Split('(')[0]));
                        var providerSelectFields = string.Join(",", providerFields.Select(e => e.MappedColumn.Split('(')[0]));
                        string profileDefinitionIdMulti = "";
                        var profileDefinationInsert = "";
                        var profileDefinationValue = "";
                        if (!providerInsertFields.Contains("ProfileDefinition"))
                        {
                            profileDefinationInsert = "ProfileDefinition";
                            profileDefinationValue = _db.ImportFileUploadDtls.Where(e => e.FileId == fileId).Select(e => e.MapFacilityType).FirstOrDefault();
                            if (profileDefinationValue != null && profileDefinationValue.Contains(","))
                            {
                                profileDefinationInsert = "";
                                profileDefinationValue = "";
                            }
                            if (profileDefinationValue != null)
                            {
                                var profData = _db.ProfileDefinitions.FirstOrDefault(p => p.ProfileDefinitionName == profileDefinationValue);
                                if (profData != null)
                                {
                                    profileDefinitionIdMulti = profData.ProfileDefinitionId.ToString();
                                }
                            }

                        }

                        if (!string.IsNullOrEmpty(providerSelectFields))
                        {
                            providerSelectFields = providerSelectFields.Replace("[Preferred Provider (Y/N)]", "Cast((Case When [Preferred Provider (Y/N)] = 'y' then 1 else 0 end) as bit)");
                        }


                        var insertProviderData = "";
                        var msFileFlag = FileData.IsMsFile == true ? 1 : 0;
                        if (!(FileData.IsMultiCategory == true && FileData.IsRowWiseCategory == false))
                        {
                            insertProviderData = " INSERT INTO [dbo].[ImporterProvider] " +
                                "([FileId],[TempId]," + providerInsertFields + (!string.IsNullOrEmpty(profileDefinationInsert) && (!string.IsNullOrEmpty(profileDefinationValue)) ? "," + profileDefinationInsert : "") + ",[CreatedDate],[ModifiedDate],[CreatedBy],[ModifiedBy],[NewFlag],[DuplicateFlag],[MergeFlag],[UpdateFlag],[CancelFlag],[ApprovedFlag],[PartialActive],[ActiveFlag],[ProfileDefinitionId],[IsMsFile],[ProfileDefinitionId_Multi])" +
                                                            " select " + fileId + " as FileId, TempId as TempId , " + providerSelectFields + (!string.IsNullOrEmpty(profileDefinationValue) ? ",'" + profileDefinationValue + "'" : "") + ",'" + DateTime.Now.ToString("yyyy-MM-dd h:mm tt") +
                                                            "', '" + DateTime.Now.ToString("yyyy-MM-dd h:mm tt") + "', " + userId + ", " + userId + ", 0,0,0,0,0,0,0,0,0," + msFileFlag + "," + profileDefinitionIdMulti + " from Tbl_temp_" + fileId;
                        }
                        else
                        {
                            insertProviderData = " INSERT INTO [dbo].[ImporterProvider] " +
                                "([FileId],[TempId]," + providerInsertFields + ",ProfileDefinition"
                                + " ,[CreatedDate],[ModifiedDate],[CreatedBy],[ModifiedBy],[NewFlag],[DuplicateFlag],[MergeFlag],[UpdateFlag],[CancelFlag],[ApprovedFlag],[PartialActive],[ActiveFlag],[ProfileDefinitionId],[IsMsFile]" +
                                                            " select " + fileId + " as FileId, TempId as TempId , " + providerSelectFields
                                                             + ", CASE WHEN substring(" + FormatProfileDefinition(FileData.MultiCatList) + ", 1, 1) <> ',' THEN " + FormatProfileDefinition(FileData.MultiCatList) + " ELSE substring(" + FormatProfileDefinition(FileData.MultiCatList) + ", 2, LEN(" + FormatProfileDefinition(FileData.MultiCatList) + ")) END "
                                                             + ",'" + DateTime.Now.ToString("yyyy-MM-dd h:mm tt") +
                                                            "', '" + DateTime.Now.ToString("yyyy-MM-dd h:mm tt") + "', " + userId + ", " + userId + ", 0,0,0,0,0,0,0,0,0," + msFileFlag + " from Tbl_temp_" + fileId;
                        }
                        noOfRowUpdatedProvider = _db.Database.ExecuteSqlCommand(insertProviderData);

                        if (noOfRowUpdatedProvider > 0)
                        {
                            string impDbaNullData = " Delete from ImporterProvider where FileId = " + fileId + " and DBAName IS NULL ";
                            _db.Database.ExecuteSqlCommand(impDbaNullData);
                            LogFile.FileLog("MapTableData", "Step8.5: Delete ImporterProvider");
                        }

                        #region Update ImoprterProvider ProfileDefinition_Multi field
                        UpdateProfileDefinitionIdMulti(fileId);
                        LogFile.FileLog("MapTableData", "Step8.6: UpdateProfileDefinitionIdMulti");
                        #endregion
                        Step = "2";
                    }
                    #endregion
                    LogFile.FileLog("MapTableData", "Step8.7: noOfRowUpdatedProvider:" + noOfRowUpdatedProvider);
                    if (noOfRowUpdatedProvider > 0)
                    {

                        #region ProviderAddress
                        foreach (var item in System.Enum.GetValues(typeof(ProviderAddressTypeEnum)).Cast<ProviderAddressTypeEnum>())
                        {
                            LogFile.FileLog("MapTableData", "Step8.8: " + item.ToString());
                            string isSecondary = "0";
                            string colName = item.ToString().Replace("_", " ").Replace("Second", "(Second)").Replace("Third", "(Third)").Replace("Fourth", "(Fourth)");
                            string colTypeName = item.ToString().Replace("_", " ").Replace("Second", "").Replace("Third", "").Replace("Fourth", "").Trim();
                            var providerAddressFields = (from DataRow row in (ExportFile.RetriveDataTable(GetQuery(userId, fileId, "ImportProviderAddress", true, colName + ":%", FileData.FileFormatId))).Rows
                                                         select new FiledTypeList()
                                                         {
                                                             MappedColumn = "t.[" + row["MappedColumn"] + "] as " + row["ColumnName"].ToString().Replace(colName + ":", "").Replace("Zip", "PostalCode"),
                                                             Coloumn = row["ColumnName"].ToString().Replace(colName + ":", "").Replace("Zip", "PostalCode")
                                                         }).ToList();
                            LogFile.FileLog("MapTableData", "Step8.9: ");
                            if (providerAddressFields.Any())
                            {

                                LogFile.FileLog("MapTableData", "Step8.10 ");
                                if (colName.Contains("Second") || colName.Contains("Third") || colName.Contains("Fourth"))
                                {
                                    isSecondary = "1";
                                }
                                var providerAddressInsertFields = string.Join(",", providerAddressFields.Select(e => e.Coloumn));
                                var providerAddressSelectFields = string.Join(",", providerAddressFields.Select(e => e.MappedColumn));
                                var stateInsert = "";
                                var stateValue = "";
                                if (!providerAddressInsertFields.Contains("State"))
                                {
                                    stateInsert = "State";
                                    stateValue = _db.ImportFileUploadDtls.Where(e => e.FileId == fileId).Select(e => e.State).FirstOrDefault();
                                    LogFile.FileLog("MapTableData", "Step8.11 ");
                                    if (stateValue != null && stateValue.Contains(","))
                                    {
                                        stateInsert = "";
                                        stateValue = "";
                                    }
                                }
                                LogFile.FileLog("MapTableData", "Step8.12 ");
                                var insertProviderAddressData = " INSERT INTO [dbo].[ImporterProviderAddress] " +
                                    "([ImporterProviderId],[AddressTypeId]," + providerAddressInsertFields + (!string.IsNullOrEmpty(stateInsert) ? "," + stateInsert : "") + ",[CreatedDate],[ModifiedDate],[CreatedBy],[ModifiedBy],[NewFlag],[DuplicateFlag],[MergeFlag],[UpdateFlag],[CancelFlag],[ApprovedFlag],[PartialActive],[ActiveFlag],[IsSecondary])" +
                                     " select ip.ImporterProviderId as ImporterProviderId,  (select at.AddressTypeId from AddressType at where AddressTypeName = '" + colTypeName + "') as AddressTypeId, " +
                                     providerAddressSelectFields + (!string.IsNullOrEmpty(stateInsert) ? ",'" + stateValue + "'" : "") + ",'" + DateTime.Now.ToString("yyyy-MM-dd h:mm tt") +
                                     "', '" + DateTime.Now.ToString("yyyy-MM-dd h:mm tt") + "', " + userId + ", " + userId + ", 0,0,0,0,0,0,0,0," + isSecondary + " from Tbl_temp_" + fileId + " t join ImporterProvider ip on t.TempId = ip.TempId and ip.FileId = " + fileId;

                                //insertProviderAddressData = insertProviderAddressData.ToUpper().Replace("[COUNTY]", "t.[COUNTY]");
                                LogFile.FileLog("MapTableData", "Step8.13 Query:insertProviderAddressData  :" + insertProviderAddressData);
                                var noOfRowUpdatedProviderAddress = _db.Database.ExecuteSqlCommand(insertProviderAddressData);

                                LogFile.FileLog("MapTableData", "Step8.13 ");


                                Step = "3";
                            }
                        }
                        #region Update ImoprterProvider HasMultiAddress Flag
                        LogFile.FileLog("MapTableData", "Step8.14 ");
                        UpdateHasMultiAddressFlag(fileId);
                        #endregion

                        #endregion

                        #region ProviderPhone
                        foreach (var item in System.Enum.GetValues(typeof(ProviderPhoneTypeEnum)).Cast<ProviderPhoneTypeEnum>())
                        {
                            LogFile.FileLog("MapTableData", "Step8.15 ");
                            var providerPhoneFields = (from DataRow row in (ExportFile.RetriveDataTable(GetQuery(userId, fileId, "ImportProviderPhone", true, item.ToString(), FileData.FileFormatId))).Rows
                                                       select new FiledTypeList()
                                                       {
                                                           MappedColumn = "[" + row["MappedColumn"] + "] as PhoneNumber",
                                                           Coloumn = "PhoneNumber"
                                                       }).ToList();
                            LogFile.FileLog("MapTableData", "Step8.16 ");
                            if (providerPhoneFields.Any())
                            {
                                LogFile.FileLog("MapTableData", "Step8.17 ");
                                var providerPhoneInsertFields = string.Join(",", providerPhoneFields.Select(e => e.Coloumn));
                                var providerPhoneSelectFields = string.Join(",", providerPhoneFields.Select(e => e.MappedColumn));
                                var insertProviderPhoneData = " INSERT INTO [dbo].[ImporterProviderPhone] " +
                               "([ImporterProviderId],[PhoneTypeId]," + providerPhoneInsertFields + ",[CreatedDate],[ModifiedDate],[CreatedBy],[ModifiedBy],[NewFlag],[DuplicateFlag],[MergeFlag],[UpdateFlag],[CancelFlag],[ApprovedFlag],[PartialActive],[ActiveFlag])" +
                                                           " select ip.ImporterProviderId as ImporterProviderId,  (select at.PhoneTypeId from PhoneType at where PhoneTypeName = '" + item + "') as PhoneTypeId, " +
                                                            providerPhoneSelectFields + ",'" + DateTime.Now.ToString("yyyy-MM-dd h:mm tt") +
                                                           "', '" + DateTime.Now.ToString("yyyy-MM-dd h:mm tt") + "', " + userId + ", " + userId + ", 0,0,0,0,0,0,0,0 from Tbl_temp_" + fileId + " t  WITH (NOLOCK) join ImporterProvider ip WITH (NOLOCK)        on t.TempId = ip.TempId and ip.FileId = " + fileId;
                                var noOfRowUpdatedProviderPhone = _db.Database.ExecuteSqlCommand(insertProviderPhoneData);
                                Step = "4";
                                LogFile.FileLog("MapTableData", "Step8.17 ");
                            }
                        }
                        #endregion
                        LogFile.FileLog("MapTableData", "Step8.18 ");
                        #region ProviderEmail
                        var providerEmailFields = (from DataRow row in (ExportFile.RetriveDataTable(GetQuery(userId, fileId, "ImportProviderEmail", false, "", FileData.FileFormatId))).Rows
                                                   select new FiledTypeList()
                                                   {
                                                       MappedColumn = "[" + row["MappedColumn"] + "] as EmailAddress",
                                                       Coloumn = "EmailAddress"
                                                   }).ToList();
                        LogFile.FileLog("MapTableData", "Step8.19 ");
                        if (providerEmailFields.Any())
                        {
                            LogFile.FileLog("MapTableData", "Step8.20 ");
                            var providerEmailInsertFields = string.Join(",", providerEmailFields.Select(e => e.Coloumn));
                            var providerEmailSelectFields = string.Join(",", providerEmailFields.Select(e => e.MappedColumn));
                            var insertProviderEmailData = " INSERT INTO [dbo].[ImporterProviderEmail] " +
                           "([ImporterProviderId],[EmailTypeId]," + providerEmailInsertFields + ",[CreatedDate],[ModifiedDate],[CreatedBy],[ModifiedBy],[NewFlag],[DuplicateFlag],[MergeFlag],[UpdateFlag],[CancelFlag],[ApprovedFlag],[PartialActive],[ActiveFlag])" +
                                                       " select ip.ImporterProviderId as ImporterProviderId,  (select at.EmailTypeId from EmailType at WITH (NOLOCK)  where EmailTypeName = 'general') as EmailTypeId, " +
                                                        providerEmailSelectFields + ",'" + DateTime.Now.ToString("yyyy-MM-dd h:mm tt") +
                                                       "', '" + DateTime.Now.ToString("yyyy-MM-dd h:mm tt") + "', " + userId + ", " + userId + ", 0,0,0,0,0,0,0,0 from Tbl_temp_" + fileId + " t WITH (NOLOCK)        join ImporterProvider ip WITH (NOLOCK)        on t.TempId = ip.TempId and ip.FileId = " + fileId;
                            var noOfRowUpdatedProviderEmail = _db.Database.ExecuteSqlCommand(insertProviderEmailData);
                            Step = "5";
                            LogFile.FileLog("MapTableData", "Step8.21 ");
                        }
                        #endregion
                        LogFile.FileLog("MapTableData", "Step8.22 ");
                        #region ProviderProfile
                        if (!(FileData.IsMultiCategory == true && FileData.IsRowWiseCategory == false))
                        {
                            LogFile.FileLog("MapTableData", "Step8.23 ");
                            //Juhi select * from ImporterProvider where (ProfileDefinition is not null and ProfileDefinition != '')  and FileId = 176
                            if (FileData.IsMultiCategory)
                            {
                                string ProviderProfileQuery = "INSERT INTO [dbo].[ImporterProviderProfile]([ImporterProviderId],[ProfileDenitionName],[CreatedDate],[ModifiedDate],[CreatedBy]," +
                                    "[ModifiedBy],[NewFlag],[DuplicateFlag],[MergeFlag],[UpdateFlag]," +
                                    "[CancelFlag],[ApprovedFlag],[PartialActive],[ActiveFlag],[RejectFlag],[ProfileDefinitionId],[MembershipId])" +
                                                                " select [ImporterProviderId],ProfileDefinition, '" + DateTime.Now.ToString("yyyy-MM-dd h:mm tt") + "' , '" +
                                                                DateTime.Now.ToString("yyyy-MM-dd h:mm tt") +
                                                                "'," + userId + ", " + userId + ", 0,0,0,0,0,0,0,0,0,0,0  from ImporterProvider WITH (NOLOCK)        where (ProfileDefinition is not" +
                                                                " null and ProfileDefinition != '')  and FileId = " + fileId;
                                var noOfRowInseredProviderProfile = _db.Database.ExecuteSqlCommand(ProviderProfileQuery);
                                Step = "6.1";
                                LogFile.FileLog("MapTableData", "Step8.24 ");
                            }
                            if (!FileData.IsMultiCategory)
                            {
                                string ProviderProfileQuery = "INSERT INTO [dbo].[ImporterProviderProfile]([ImporterProviderId],[ProfileDenitionName],[CreatedDate],[ModifiedDate],[CreatedBy]," +
                                        "[ModifiedBy],[NewFlag],[DuplicateFlag],[MergeFlag],[UpdateFlag]," +
                                        "[CancelFlag],[ApprovedFlag],[PartialActive],[ActiveFlag],[RejectFlag],[ProfileDefinitionId],[MembershipId])" +
                                                                    " select ip.[ImporterProviderId], pd.ProfileDefinitionName,'" +
                                                                    DateTime.Now.ToString("yyyy-MM-dd h:mm tt") + "' , '" +
                                                                    DateTime.Now.ToString("yyyy-MM-dd h:mm tt") +
                                                                    "'," + userId + ", " + userId + ", 0,0,0,0,0,0,0,0,0,pd.ProfileDefinitionId,ifud.MembershipId " +
                                                                    " from ImporterProvider ip  WITH (NOLOCK)       " +
                                                "join [ImportFileUploadDtl] ifud WITH (NOLOCK)        on ip.FileId = ifud.FileId " +
                                                " join ProfileDefinition pd WITH (NOLOCK)        on ifud.MapFacilityType = pd.ProfileDefinitionName " +
                                                " where (ProfileDefinition is not null and ProfileDefinition != '')  and ip.FileId =  " + fileId;
                                var noOfRowInseredProviderProfile = _db.Database.ExecuteSqlCommand(ProviderProfileQuery);
                                Step = "6.2";
                                LogFile.FileLog("MapTableData", "Step8.25 ");
                            }
                        }
                        else
                        {
                            foreach (string _catstr in FileData.MultiCatList.Split(','))
                            {

                                LogFile.FileLog("MapTableData", "Step8.23 ");
                                string ProviderProfileQuery = "INSERT INTO [dbo].[ImporterProviderProfile]([ImporterProviderId],[ProfileDenitionName],[CreatedDate],[ModifiedDate],[CreatedBy]," +
                                    "[ModifiedBy],[NewFlag],[DuplicateFlag],[MergeFlag],[UpdateFlag]," +
                               "[CancelFlag],[ApprovedFlag],[PartialActive],[ActiveFlag],[RejectFlag],[ProfileDefinitionId],[MembershipId])" +
                                                           " select [ImporterProviderId],'" + _catstr.Replace("'", "''") + "', '" + DateTime.Now.ToString("yyyy-MM-dd h:mm tt") + "' , '" +
                                                           DateTime.Now.ToString("yyyy-MM-dd h:mm tt") +
                                                           "'," + userId + ", " + userId + ", 0,0,0,0,0,0,0,0,0,0,0  from ImporterProvider WITH (NOLOCK)        where ProfileDefinition like '%" +
                                                           _catstr.Replace("'", "''") + "%'  and FileId = " + fileId;
                                var noOfRowInseredProviderProfile = _db.Database.ExecuteSqlCommand(ProviderProfileQuery);
                                Step = "6.3"; LogFile.FileLog("MapTableData", "Step8.24 ");
                            }
                            LogFile.FileLog("MapTableData", "Step8.25 ");
                            //string ProviderProfileQuery = "INSERT INTO [dbo].[ImporterProviderProfile]([ImporterProviderId],[ProfileDenitionName],[CreatedDate],[ModifiedDate],[CreatedBy],[ModifiedBy],[NewFlag],[DuplicateFlag],[MergeFlag],[UpdateFlag]," +
                            //   "[CancelFlag],[ApprovedFlag],[PartialActive],[ActiveFlag],[RejectFlag],[ProfileDefinitionId],[MembershipId])" +
                            //                               "select [ImporterProviderId],ProfileDefinition, '" + DateTime.Now.ToString("yyyy-MM-dd h:mm tt") + "' , '" + DateTime.Now.ToString("yyyy-MM-dd h:mm tt") +
                            //                               "'," + userId + ", " + userId + ", 0,0,0,0,0,0,0,0,0,0,0  from ImporterProvider where (ProfileDefinition is not null and ProfileDefinition != '')  and FileId = " + fileId;
                            //select * from ImporterProvider where ProfileDefinition like '%Alzheimer''s Facility%' and FileId = 176
                        }
                        #endregion

                        #region ProviderAward
                        if (FileData.FileTypeId == (int)FiletypeEnum.json && FileData.FileName.Contains("_Award.json"))
                        {
                            LogFile.FileLog("Start Inserting", "Award");
                            InsertAwardDetail(fileId);
                            Step = "7";
                            LogFile.FileLog("End Inserting", "Award");
                        }
                        LogFile.FileLog("MapTableData", "Step8.26 ");
                        #endregion

                        #region ProviderContacts
                        if (FileData.CustomerId > 0 && string.IsNullOrEmpty(FileData.CustomerApiKey))
                        {
                            LogFile.FileLog("MapTableData", "Step8.27 ");
                            for (int p = 1; p <= 10; p++)
                            {
                                try
                                {
                                    LogFile.FileLog("MapTableData", "Step8.28 ");
                                    string colName = "Contact " + p;
                                    //string colTypeName = item.ToString().Replace("_", " ").Replace("10", "").Replace("1", "").Replace("2", "").Replace("3", "").Replace("4", "").Replace("5", "").Replace("6", "").Replace("7", "").Replace("8", "").Replace("9", "").Replace("0", "").Trim();
                                    var providerContactFields = (from DataRow row in (ExportFile.RetriveDataTable(GetQuery(userId, fileId, "ImporterProviderContacts", true, colName + ":%", FileData.FileFormatId))).Rows
                                                                 select new FiledTypeList()
                                                                 {
                                                                     MappedColumn = "[" + row["MappedColumn"] + "] as " + row["ColumnName"].ToString().Replace(colName + ":", ""),
                                                                     Coloumn = row["ColumnName"].ToString().Replace(colName + ":", "")
                                                                 }).ToList();
                                    if (providerContactFields.Any())
                                    {
                                        var providerContactInsertFields = string.Join(",", providerContactFields.Select(e => e.Coloumn));
                                        var providerContactSelectFields = string.Join(",", providerContactFields.Select(e => e.MappedColumn));

                                        var insertProviderContactData = " INSERT INTO [dbo].[ImporterProviderContacts] " +
                                            "([ImporterProviderId]," + providerContactInsertFields + ",[CreatedDate],[ModifiedDate],[CreatedBy],[ModifiedBy],[UntilDate],[ContactNote],[CustomerId],[APIId])" +
                                             " select ip.ImporterProviderId as ImporterProviderId, " +
                                             providerContactSelectFields + ",'" + DateTime.Now.ToString("yyyy-MM-dd h:mm tt") +
                                             "', '" + DateTime.Now.ToString("yyyy-MM-dd h:mm tt") + "', " + userId + ", " + userId + ", '" + DateTime.Now.ToString("yyyy-MM-dd h:mm tt") + "', '', " + FileData.CustomerId + ",0 from Tbl_temp_" + fileId + " t WITH (NOLOCK)        join ImporterProvider ip WITH (NOLOCK)        on t.TempId = ip.TempId and ip.FileId = " + fileId;

                                        var noOfRowUpdatedProviderContact = _db.Database.ExecuteSqlCommand(insertProviderContactData);
                                        #region Remove signs from Phonenumbers

                                        try
                                        {
                                            var param = new DynamicParameters();
                                            param.Add("@CustomerId", FileData.CustomerId);
                                            param.Add("@FileId", fileId);
                                            using (var conn = CommonDataOperations.GetConnection())
                                            {
                                                var result = conn.Query("UpdateStageContact", param, commandType: CommandType.StoredProcedure);
                                                LogFile.FileLog("MapTableData", "Step8.29 ");
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            LogFile.AddException("ImporterRepository Remove signs from Phonenumbers", ex.Message);
                                        }

                                        #endregion
                                        Step = "8";
                                    }
                                    else
                                    {
                                        break;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    LogFile.AddException("ImporterRepository ProviderContacts", ex.Message);
                                }
                            }
                        }
                        #endregion

                        #region Questions Debug for Lat
                        ImportNewQuestionData(fileId, userId, FileData.FileFormatId);
                        #endregion
                        //var noOfRowUpdatedProvidertemp = _db.Database.ExecuteSqlCommand("DROP TABLE [dbo].[Tbl_temp_" + fileId + "] ");
                        LogFile.FileLog("Start Step", "9");
                        var noOfRowUpdatedfile = _db.Database.ExecuteSqlCommand("UPDATE ImportFileUploadDtl set IsStaged = 1 where FileId = " + fileId);
                        _db.SaveChanges();
                        LogFile.FileLog("End Step", "9");
                        Step = "9";
                        LogFile.FileLog("ImporterRepo ImportData StagedLogCount ", "Count: " + noOfRowUpdatedfile + " for fileId: " + fileId);
                        //var ifud = _db.ImportFileUploadDtls.Where(e => e.FileId == fileId).FirstOrDefault();
                        //ifud.IsStaged = true;
                        //_db.Entry(ifud).State = EntityState.Modified;
                        //_db.SaveChanges();

                        // Insert InTo Table Tbl_ReviewReportList
                        LogFile.FileLog("Start Step", "10");
                        _db.InsertReviewReportList(fileId, userId);
                        _db.SaveChanges();
                        LogFile.FileLog("End Step", "10");
                        Step = "10";

                        LogFile.FileLog("Start Step", "11");
                        _db.Database.ExecuteSqlCommand("UPDATE Tbl_ReviewReportList SET IsInMelissaProcess = 1 WHERE FileId = " + fileId + "");
                        _db.SaveChanges();
                        LogFile.FileLog("End Step", "11");
                        Step = "11";

                        //LogFile.AddException("START: Update provider full address", "12");
                        //_db.Database.ExecuteSqlCommand("UPDATE tbl1  SET tbl1.Address1 = upper(STUFF((SELECT  ' ' + COALESCE(b.fullword, a.items) from dbo.Split(tbl1.Address1,' ') a  left join AddressFullForm b on a.items = b.shortword FOR XML PATH('')), 1, 1,'') )  from ImporterProviderAddress tbl1 inner join ImporterProvider tbl2 on tbl1.ImporterProviderId = tbl2.ImporterProviderId where tbl2.FileId = " + fileId + "");
                        //_db.SaveChanges();
                        //LogFile.AddException("END: Update provider full address", "12");

                        //if (_db.ImporterProviderCategoryMappings.Where(e => e.UserId == userId).Any())
                        //{
                        //    if (!_mappRepo.IsCategoryMapped(fileId, userId))
                        //    {
                        //        //  _uploadRepo.SaveFileException(fileId, (int)ExceptionTypeEnum.UnMappedCategories);
                        //    }
                        //}
                        //// _db.SP_AutoCompare(fileId, userId);
                    }
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("ImporterRepo ImportData", ex.Message + ", InnerException: " + ex.InnerException.Message + " at Line: " + line.ToString() + ", Step:" + Step);
            }
        }

        public void ImportQuestionData(int fileId, int userId)
        {
            try
            {
                var dataAdded = _db.ImporterProviders.Count(m => m.FileId == fileId);
                if (dataAdded > 0)
                {
                    #region Question Mapping
                    var dt = ExportFile.RetriveDataTable(GetQuestionMappingQuery(userId, fileId));
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        var dataRows = (from DataRow row in (ExportFile.RetriveDataTable(GetQuestionMappingQuery(userId, fileId))).Rows
                                        select new QuestionTypeList
                                        {
                                            QuestionId = Convert.ToInt32(row["QuestionId"].ToString()),
                                            FieldName = "[" + row["FieldName"] + "] as Answer",
                                            ProfileDefinitionId = row["ProfileDefinitionId"].ToString()
                                        }).ToList();
                        foreach (var item in dataRows)
                        {
                            try
                            {
                                var queId = item.QuestionId;
                                var column = item.FieldName;
                                var profileDefinitionId = Convert.ToInt32(item.ProfileDefinitionId);
                                var insertProviderQuestionData = " INSERT INTO [dbo].[ImporterProviderQuestionMapping] " +
                                    "([ImporterProviderId],[QuestionId],[Answer],[CreatedDate],[ModifiedDate],[CreatedBy],[ModifiedBy],[NewFlag],[DuplicateFlag],[MergeFlag],[UpdateFlag],[CancelFlag],[ApprovedFlag],[PartialActive],[ActiveFlag],[RejectFlag],[ResponseOptionId])" +
                                    " select ip.ImporterProviderId as ImporterProviderId," + queId + "," + column + ",'" + DateTime.Now.ToString("yyyy-MM-dd h:mm tt") +
                                        "', '" + DateTime.Now.ToString("yyyy-MM-dd h:mm tt") + "', " + userId + ", " + userId + ",0,0,0,0,0,0,0,0,0,null from Tbl_temp_" + fileId + " t " +
                                        " join ImporterProvider ip on t.TempId = ip.TempId and ip.FileId = " + fileId +
                                        " join ProfileDefinition p on (p.ProfileDefinitionName = ip.ProfileDefinition OR p.ProfileDefinitionId = ip.ProfileDefinitionId) " +
                                        " where p.ProfileDefinitionId = " + profileDefinitionId;
                                //_db.Database.ExecuteSqlCommand(insertProviderQuestionData);
                            }
                            catch (Exception ex)
                            {
                                LogFile.AddException("ImportData Question Mapping ", ex.Message);
                            }
                        }
                    }
                    #endregion

                    //_db.Database.ExecuteSqlCommand("DROP TABLE [dbo].[Tbl_temp_" + fileId + "] ");
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("ImporterRepository ImportQuestionData", ex.Message);
            }
        }

        public void ImportNewQuestionData(int fileId, int userId, int fileFormatId)
        {
            try
            {
                var dataAdded = _db.ImporterProviders.Count(m => m.FileId == fileId);
                if (dataAdded > 0)
                {
                    #region Question Mapping
                    var dt = ExportFile.RetriveDataTable(GetQuestionMappingQuery(userId, fileId));
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        var dataRows = (from DataRow row in (ExportFile.RetriveDataTable(GetQuestionMappingQuery(userId, fileId))).Rows
                                        select new QuestionTypeList
                                        {
                                            QuestionId = Convert.ToInt32(row["QuestionId"].ToString()),
                                            FieldName = "[" + row["FieldName"] + "] as Answer",
                                            ProfileDefinitionId = row["ProfileDefinitionId"].ToString()
                                        }).ToList();
                        foreach (var item in dataRows)
                        {
                            try
                            {
                                var queId = item.QuestionId;
                                var column = item.FieldName;
                                var profileDefinitionId = Convert.ToInt32(item.ProfileDefinitionId);
                                var insertProviderQuestionData = " INSERT INTO [dbo].[ImporterProviderQuestionMapping] " +
                                    "([ImporterProviderId],[QuestionId],[Answer],[CreatedDate],[ModifiedDate],[CreatedBy],[ModifiedBy],[NewFlag],[DuplicateFlag]," +
                                    "[MergeFlag],[UpdateFlag],[CancelFlag],[ApprovedFlag],[PartialActive],[ActiveFlag],[RejectFlag],[ResponseOptionId])" +
                                    " SELECT ip.ImporterProviderId as ImporterProviderId," + queId + "," + column.Replace(",", "") + ",'" + DateTime.Now.ToString("yyyy-MM-dd h:mm tt") +
                                        "', '" + DateTime.Now.ToString("yyyy-MM-dd h:mm tt") + "', " + userId + ", " + userId + ",0,0,0,0,0,0,0,0,0," +
                                        " (SELECT DISTINCT TOP(1) ro.ResponseOptionId " +
                                        " FROM ResponseOption ro " +
                                        " JOIN ImportFileFormatMapDtl f on ro.ResponseOptionText = f.ColumnName " +
                                        //" join ImportQuestionMappingFormat f on ro.ResponseOptionText = f.Response " +
                                        " where ro.QuestionId = " + queId + " and f.FileFormatId = " + fileFormatId + " and f.TableName = 'ImportQuestionMappingFormat' and f.MappedColumn = '" + column.Replace(" as Answer", "").Replace("[", "").Replace("]", "") + "') as ResponseOptionId " +
                                        " FROM Tbl_temp_" + fileId + " t  WITH (NOLOCK)       " +
                                        " JOIN ImporterProvider ip WITH (NOLOCK)        on t.TempId = ip.TempId and ip.FileId = " + fileId +
                                        " JOIN ProfileDefinition p WITH (NOLOCK)        on (p.ProfileDefinitionName = ip.ProfileDefinition OR p.ProfileDefinitionId = ip.ProfileDefinitionId) " +
                                        " WHERE p.ProfileDefinitionId = " + profileDefinitionId +
                                        " AND t." + column.Replace(" as Answer", "").Replace(",", "") + " IS NOT NULL AND t." + column.Replace(" as Answer", "").Replace(",", "") + " <> ''";
                                _db.Database.ExecuteSqlCommand(insertProviderQuestionData);
                            }
                            catch (Exception ex)
                            {
                                LogFile.AddException("ImportData Question Mapping ", ex.Message);
                            }
                        }

                        try
                        {
                            string deletenullresponse = "Delete from ImporterProviderQuestionMapping " +
                            "where ImporterProviderId in (select ImporterProviderId from ImporterProvider WITH (NOLOCK)        where fileid = " + fileId + ") " +
                            "and ResponseOptionId is null";
                            _db.Database.ExecuteSqlCommand(deletenullresponse);
                        }
                        catch { }
                    }
                    #endregion

                    //_db.Database.ExecuteSqlCommand("DROP TABLE [dbo].[Tbl_temp_" + fileId + "] ");
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("ImporterRepository ImportQuestionData", ex.Message);
            }
        }

        private static string GetQuery(int userId, int fileId, string tableName, bool typedData, string columnName = "", int FileFormatId = 0)
        {
            string query = "";
            if (typedData)
            {
                query = "select fd.ColumnName, fd.MappedColumn, fd.TableName from ImportFileFormatMapDtl fd  WITH (NOLOCK)       " +
                        " join ImportFileFormat f  WITH (NOLOCK)       on fd.FileFormatId = f.FileFormatId join ImportFileUploadDtl fud  WITH (NOLOCK)       on f.FileTypeId = fud.FileTypeId " +
                        " where f.UserId = " + userId + " and TableName = '" + tableName + "' and  LTRIM(RTRIM(fd.ColumnName)) Like '" + columnName + "'  and fud.FileId = " + fileId + (FileFormatId > 0 ? ("  and f.FileFormatId = " + FileFormatId) : "");
                return query;
            }

            query = "select fd.ColumnName, fd.MappedColumn, fd.TableName from ImportFileFormatMapDtl fd  WITH (NOLOCK)       " +
                   " join ImportFileFormat f WITH (NOLOCK)        on fd.FileFormatId = f.FileFormatId join ImportFileUploadDtl fud WITH (NOLOCK)        on f.FileTypeId = fud.FileTypeId " +
                   " where f.UserId = " + userId + " and TableName = '" + tableName + "'  and fud.FileId = " + fileId + (FileFormatId > 0 ? ("  and f.FileFormatId = " + FileFormatId) : "");

            return query;
        }

        private static string GetQuestionMappingQuery(int userId, int fileId)
        {
            return "Select q.QuestionId, q.FieldName, q.ProfileDefinitionId" +
                " From ImportQuestionMappingFormat q WITH (NOLOCK)        " +
                    " JOIN ProfileDefinition p WITH (NOLOCK)        on q.ProfileDefinitionId = p.ProfileDefinitionId " +
                    " JOIN ImporterProvider i WITH (NOLOCK)        on (p.ProfileDefinitionName = i.ProfileDefinition OR p.ProfileDefinitionId = i.ProfileDefinitionId)" +
                    " JOIN ImportFileUploadDtl d WITH (NOLOCK)        on q.FileTypeId = d.FileTypeId AND i.FileId = d.FileId" +
                " WHERE i.FileId = " + fileId + " AND q.UserId = " + userId +
                " GROUP BY q.QuestionId, q.FieldName, q.ProfileDefinitionId";
        }

        public void RemoveImportDataOnReMapping(int fileId, int userId)
        {
            try
            {
                _db.Database.ExecuteSqlCommand("DELETE FROM ImporterProviderAddress WHERE ImporterProviderId IN(Select ImporterProviderId FROM ImporterProvider WHERE FileId = " + fileId + ")");
                _db.Database.ExecuteSqlCommand("DELETE FROM ImporterProviderPhone WHERE ImporterProviderId IN(Select ImporterProviderId FROM ImporterProvider WHERE FileId = " + fileId + ")");
                _db.Database.ExecuteSqlCommand("DELETE FROM ImporterProviderEmail WHERE ImporterProviderId IN(Select ImporterProviderId FROM ImporterProvider WHERE FileId = " + fileId + ")");
                _db.Database.ExecuteSqlCommand("DELETE FROM ImporterProvider WHERE FileId = " + fileId + "");
                _db.Database.ExecuteSqlCommand("UPDATE ImportFileUploadDtl SET IsStaged = 0 WHERE FileId = " + fileId + "");
                _db.Database.ExecuteSqlCommand("DELETE FROM Tbl_ReviewReportList WHERE FileId = " + fileId + "");
                _db.Database.ExecuteSqlCommand("DROP TABLE [dbo].[Tbl_temp_" + fileId + "] ");
            }
            catch (Exception ex)
            {
                LogFile.AddException("ImporterRepository RemoveImportDataOnReMapping", ex.Message);
            }
        }

        public void DropTempTable(int? fileId)
        {
            try
            {
                //_db.Database.ExecuteSqlCommand("DROP TABLE [dbo].[Tbl_temp_" + fileId + "] ");
                //_db.SaveChanges();
            }
            catch (Exception ex)
            {
                LogFile.AddException(" DropTempTable", ex.Message);
            }
        }

        public string FormatProfileDefinition(string Catstr)
        {
            string str = "";
            try
            {
                foreach (string item in Catstr.Split(','))
                {
                    if (str.Length == 0)
                    {
                        //str += "(COALESCE(case when [" + item + "] = 'Yes' then '" + item.Replace("'", "''") + "' else '' end  , '')";
                        str += "(COALESCE(case when [" + item + "] !=  '' and [" + item + "] is not null then case when [" + item + "] = 'Yes' then '" + item.Replace("'", "''") + "' else case when  [" + item + "] = 'No' then '' else '" + item.Replace("'", "''") + "'  end end else '' end , ''))";
                    }
                    else
                    {
                        //str += "+ COALESCE( case when [" + item + "] = 'Yes' then '," + item.Replace("'", "''") + "' else '' end , '')";

                        str += " + (COALESCE(case when [" + item + "] !=  '' and [" + item + "] is not null then case when [" + item + "] = 'Yes' then '," + item.Replace("'", "''") + "' else case when  [" + item + "] = 'No' then '' else '," + item.Replace("'", "''") + "'  end end else '' end , ''))";
                    }
                }
                //if (str.Length > 0)
                //{
                //    str += ")";
                //}
            }
            catch (Exception ex)
            {
                LogFile.AddException("ImporterRepo FormatProfileDefinition", ex.Message);
            }
            return str;
        }

        #region AutoImportCustomColumns
        public void AutoImportCustomColumn(int FileId, int FileFormatId)
        {
            try
            {
                foreach (var item in _db.ImportFileClmnFormats.Where(e => e.FileFormatId == FileFormatId).ToList())
                {

                    _db.Database.ExecuteSqlCommand("IF not EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE table_name = 'Tbl_temp_" + FileId + "' AND column_name = '" + item.NewColumn + "') alter table Tbl_temp_" + FileId + " add " + item.NewColumn + " nvarchar(max) ");
                    string _formatstr = "";
                    foreach (var _item in item.TagFormat.Split(',').ToList())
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
                    _db.Database.ExecuteSqlCommand("update Tbl_temp_" + FileId + " set " + item.NewColumn + " = (" + _formatstr + ")");
                    _db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("Upload AutoImportCustomColumn", ex.Message + " at Line: " + line.ToString());
            }

        }
        #endregion

        public string FormatQuestionColumnName(string ColName)
        {
            string str = "";
            try
            {
                switch (ColName)
                {
                    case "Please provide a brief overview of your services.":
                        str = "BriefOverview";
                        break;
                    case "What are your hours of operations?":
                        str = "HoursOperations";
                        break;
                    case "Approximate number of unique patients (unduplicated) with MS seen annually.":
                        str = "MSUniquePatientsSeenAnnually";
                        break;
                    case "Please describe any specialized training you or your staff have received on MS.":
                        str = "SpecializedMSTraining";
                        break;
                    case "Are Home visits or telemedicine offered?":
                        str = "HomeVisitsTelemedicineOffered";
                        break;
                    case "Do you have experience working with patients with multiple sclerosis?":
                        str = "ExperienceWithMS";
                        break;
                    default:
                        str = ColName;
                        break;
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("ImporterRepo FormatProfileDefinition", ex.Message);
            }
            return str;
        }

        public void UpdateProfileDefinitionIdMulti(int fileId)
        {
            try
            {
                var param = new DynamicParameters();
                param.Add("@FileId", fileId);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var result = conn.QueryMultiple("UpdateProfileDefinitionIdMulti", param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("ImporterRepo UpdateProfileDefinitionIdMulti", ex.Message);
            }
        }

        public void UpdateHasMultiAddressFlag(int fileId)
        {
            try
            {
                var param = new DynamicParameters();
                param.Add("@FileId", fileId);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var result = conn.QueryMultiple("UpdateHasMultiAddressFlag", param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("ImporterRepo UpdateHasMultiAddressFlag", ex.Message);
            }
        }

        #region Award Stuff        
        public void InsertAwardDetail(int fileId)
        {
            try
            {
                var param = new DynamicParameters();
                param.Add("@FileId", fileId);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var result = conn.Query<AwardTempTable>("GetAwardDataFromTempTable", param, commandType: CommandType.StoredProcedure).ToList();
                    if (result.Any())
                    {
                        int updatecount = 0;
                        string query = "";
                        foreach (var awarditem in result)
                        {
                            try
                            {
                                JArray jsonVal = JArray.Parse(awarditem.awards) as JArray;
                                dynamic albums = jsonVal;
                                foreach (dynamic album in albums)
                                {
                                    query += "  INSERT INTO ImporterProviderAwardsDetail (ImporterProviderId,AwardId,EarnedDate,AwardYear,CreatedDate) VALUES (" + awarditem.ImporterProviderId + ", CAST('" + album.awardId.ToString() + "' as int), CAST('" + album.earnedDate.ToString() + "' as datetime), CAST('" + album.awardYear.ToString() + "' as datetime), GETDATE());  " + Environment.NewLine;
                                    updatecount++;
                                    if (updatecount >= 50)
                                    {
                                        try
                                        {
                                            _db.Database.ExecuteSqlCommand(query);
                                            updatecount = 0;
                                            query = "";
                                        }
                                        catch (Exception ex)
                                        {
                                            LogFile.AddException("ImporterRepo InsertAwardDetail ExecuteSqlCommand", ex.Message);
                                        }
                                    }
                                }
                            }
                            catch { }
                        }
                        if (updatecount > 0 && !string.IsNullOrEmpty(query))
                        {
                            try
                            {
                                _db.Database.ExecuteSqlCommand(query);
                            }
                            catch (Exception ex)
                            {
                                LogFile.AddException("ImporterRepo InsertAwardDetail ExecuteSqlCommand", ex.Message);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("ImporterRepo InsertAwardDetail", ex.Message);
            }
        }

        public void RemoveDataWhoHasNotAwards(int fileId)
        {
            try
            {
                #region Remove Providers from ImporterProvider Who has not award
                var param = new DynamicParameters();
                param.Add("@FileId", fileId);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var result = conn.QueryMultiple("RemoveFromTempTableWhoHasNotAwards", param, commandType: CommandType.StoredProcedure);
                }
                #endregion
            }
            catch (Exception ex)
            {
                LogFile.AddException("ImporterRepo RemoveDataWhoHasNotAwards", ex.Message);
            }
        }
        #endregion



        #region ProviderApproval

        public Paginated<ProviderProfileApproveDto> GetProviderProfileApprove(int pageNo, int pageSize, string profileDefinationId, string searchStr, string sortStr, string sortDir, string status, string fromDate, string toDate)
        {
            var data = (from ppa in _db.ProviderProfileApproves
                        join pp in _db.ProviderProfiles on ppa.ProviderProfileId equals pp.ProviderProfileId
                        join pd in _db.ProfileDefinitions on pp.ProfileDefinitionId equals pd.ProfileDefinitionId
                        join p in _db.Providers on ppa.ProviderId equals p.ProviderId
                        select new ProviderProfileApproveDto()
                        {
                            Id = ppa.Id,
                            CreatedDate = ppa.CreatedDate,
                            IsApproved = ppa.IsApproved,
                            ModifiedDate = ppa.ModifiedDate,
                            ProviderId = ppa.ProviderId,
                            ProviderProfileId = ppa.ProviderProfileId,
                            ProfileDefinitionId = pp.ProfileDefinitionId,
                            ProfileDefinitionName = pd.ProfileDefinitionName,
                            DBAName = p.DBAName
                        });


            if (!string.IsNullOrEmpty(profileDefinationId))
            {
                int pd = Convert.ToInt32(profileDefinationId);
                data = data.Where(e => e.ProfileDefinitionId == pd);
            }
            if (!string.IsNullOrEmpty(fromDate)) {
                DateTime FromDateTime = DateTime.ParseExact(fromDate, "MM/dd/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                data = data.Where(e => e.CreatedDate >= FromDateTime);
            }
            if (!string.IsNullOrEmpty(toDate)) {
                DateTime ToDateTime = DateTime.ParseExact(toDate, "MM/dd/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                data = data.Where(e => e.CreatedDate <= ToDateTime);
            }
            if (!string.IsNullOrEmpty(status)) {
                switch (status) {
                    case "pending":
                        data = data.Where(e => e.IsApproved == null);
                        break;
                    case "approved":
                        data = data.Where(e => e.IsApproved == true);
                        break;
                    case "rejected":
                        data = data.Where(e => e.IsApproved == false);
                        break;
                }
            }

            if (!string.IsNullOrEmpty(searchStr))
            {
                data = data.Where(e => e.ProfileDefinitionName.ToLower().Contains(searchStr.ToLower()) || e.DBAName.ToLower().Contains(searchStr.ToLower()));
            }
            data = data.OrderByDescending(e => e.ModifiedDate);

            if (sortDir == "asc")
            {
                switch (sortStr)
                {
                    case "1":
                        data = data.OrderBy(e => e.DBAName);
                        break;
                    case "2":
                        data = data.OrderBy(e => e.ProfileDefinitionName);
                        break;
                    case "3":
                        data = data.OrderBy(e => e.IsApproved);
                        break;
                }
            }
            else if (sortDir == "desc")
            {
                switch (sortStr)
                {
                    case "1":
                        data = data.OrderByDescending(e => e.DBAName);
                        break;
                    case "2":
                        data = data.OrderByDescending(e => e.ProfileDefinitionName);
                        break;
                    case "3":
                        data = data.OrderByDescending(e => e.IsApproved);
                        break;
                }
            }



            return new Paginated<ProviderProfileApproveDto>() { Datas = data.Skip((pageNo) * pageSize).Take(pageSize).ToList(), TotalRecords = data.Count() };
        }


        public bool SaveApproval(List<int> Id, bool IsApproved)
        {
            int updatedRecord = 0;

            foreach (var item in Id)
            {
                var ProviderApprove = _db.ProviderProfileApproves.Find(item);
                if (ProviderApprove != null)
                {
                    ProviderApprove.IsApproved = IsApproved;
                    ProviderApprove.ModifiedDate = DateTime.Now;
                    _db.Entry(ProviderApprove).State = EntityState.Modified;

                    if (IsApproved)
                    {
                        var providerprofile = _db.ProviderProfiles.Find(ProviderApprove.ProviderProfileId);
                        if (providerprofile != null)
                        {
                            providerprofile.UntilDate = null;
                            providerprofile.ModifiedDate = DateTime.Now;
                            _db.Entry(providerprofile).State = EntityState.Modified;
                        }
                    }
                    _db.SaveChanges();
                    updatedRecord++;
                }
            }

            //int updatedRecord = _db.Database.ExecuteSqlCommand($@"update ProviderProfileApprove set IsApproved=@IsApproved, ModifiedDate=getDate() where Id in ({string.Join(",", Id)})", new { IsApproved });
            //if (IsApproved)
            //{
            //    int updatedProfileRecord = _db.Database.ExecuteSqlCommand($@"update ProviderProfile set UntilDate = null where ProviderProfileId in (select ProviderProfileId from ProviderProfileApprove  where Id in ({string.Join(",", Id)}))", new { IsApproved });
            //}


            return updatedRecord > 0;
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








