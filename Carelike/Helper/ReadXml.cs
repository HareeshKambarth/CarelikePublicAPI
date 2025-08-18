using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Carelike.Models;
using System.IO;
using Carelike.Models.Repository;
using Carelike.Controllers;

namespace Carelike.Helper
{
    public static class ReadXml
    {
        private static readonly CareLikeDbEntities Db = new CareLikeDbEntities();
        private static readonly ImporterRepository Importerrepo = new ImporterRepository();

        public static DataTable GetXmlTableData(string fileName)
        {
            var dt = new DataTable();
            try
            {
                var originalDirectory = new DirectoryInfo(string.Format("{0}Upload", General.ImagePath()));
                var pathString = Path.Combine(originalDirectory.ToString(), "UploadFiles");
                var filePath = string.Format("{0}\\{1}", pathString, fileName);
                var rhDs = new DataSet();
                rhDs.ReadXml(filePath);
                dt = rhDs.Tables[0];
            }
            catch (Exception ex)
            {
                LogFile.AddException("ReadXml GetXmlTableData", ex.Message);
            }
            return dt;
        }

        public static string GetXmlHeaders(string fileName)
        {
            var headers = "";
            try
            {
                var originalDirectory = new DirectoryInfo(string.Format("{0}Upload", General.ImagePath()));
                var pathString = Path.Combine(originalDirectory.ToString(), "UploadFiles");
                var filePath = string.Format("{0}\\{1}", pathString, fileName);
                var rhDs = new DataSet();
                rhDs.ReadXml(filePath);
                var dt = rhDs.Tables[0];
                headers = dt.Columns.Cast<DataColumn>().Aggregate("", (current, column) => current + (column.ColumnName + ","));
                headers = headers != "" ? headers.TrimEnd(',') : headers;
            }
            catch (Exception ex)
            {
                LogFile.AddException("ReadXml GetXmlHeaders", ex.Message);
            }
            return headers;
        }

        public static void CreateTempTable(string fileName, string headerString, int startingRecord, int tableName, int FileFormatId, int userId, bool importData)
        {
            try
            {
                var finalColumns = string.Empty;
                var dt = ExportFile.FileDatatableList != null ? ExportFile.FileDatatableList.Where(e => e.FileName == fileName).Select(e => e.Filedt).FirstOrDefault() : GetXmlTableData(fileName);
                if (dt != null)
                {
                    for (var i = startingRecord - 3; i >= 0; i--)
                    {
                        var dr = dt.Rows[i];
                        dr.Delete();
                    }

                    for (var j = headerString.Split(',').Count() - 1; j >= 0; j--)
                    {
                        if (string.IsNullOrEmpty(headerString.Split(',')[j]))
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

                    var dBconString = ConfigurationManager.ConnectionStrings["CareLikeDbConnection"].ConnectionString;

                    #region Create Table
                    var tblName = "Tbl_temp_" + tableName;
                    var tableContent = "";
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
                    Db.Database.ExecuteSqlCommand(tableContent);
                    #endregion

                    #region InsertData
                    using (var con = new SqlConnection(dBconString))
                    {
                        using (var sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "dbo." + tblName + "";
                            for (var i = 0; i < dt.Columns.Count; i++)
                            {
                                if (finalColumns.Split(',').Count() > i)
                                {
                                    sqlBulkCopy.ColumnMappings.Add(dt.Columns[i].ColumnName, finalColumns.Split(',')[i]);
                                }
                            }
                            con.Open();
                            sqlBulkCopy.WriteToServer(dt);
                            con.Close();
                            if (importData)
                            {
                                Importerrepo.AutoImportCustomColumn(tableName, FileFormatId);
                                Importerrepo.ImportData(tableName, userId);
                            }
                        }
                    }
                    #endregion
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("ReadXml CreateTempTable", ex.Message);
            }
        }
    }
}