using System;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using Carelike.Models;
using Carelike.Models.Repository;
using System.Data;
using Newtonsoft.Json.Linq;

namespace Carelike.Helper
{
    public static class ReadJson
    {
        private static readonly CareLikeDbEntities Db = DbContext.DbEntities();
        private static readonly ImporterRepository Importerrepo = new ImporterRepository();

        public static DataTable GetJsonData(string url)
        {
            var dt = new DataTable();
            try
            {
                //var request = WebRequest.Create(url + "?$limit=50000");
                var request = WebRequest.Create(url);
                request.Method = WebRequestMethods.Http.Get;
                request.ContentType = "application/json; charset=UTF-8";
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

                using (var response = (HttpWebResponse)request.GetResponse())
                {
                    using (var streamReader = new StreamReader(response.GetResponseStream()))
                    {
                        var jsondata = streamReader.ReadToEnd();
                        dt = ToDataTable(jsondata);
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("ReadJson GetJsonData", ex.Message);
            }
            return dt;
        }

        public static string GetHeaders(string url)
        {
            var headers = "";
            try
            {
                var request = WebRequest.Create(url);
                request.Method = WebRequestMethods.Http.Get;
                request.ContentType = "application/json; charset=UTF-8";
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

                using (var response = (HttpWebResponse)request.GetResponse())
                {
                    using (var streamReader = new StreamReader(response.GetResponseStream()))
                    {
                        var jsondata = streamReader.ReadToEnd();
                        var array = JArray.Parse(jsondata);
                        var resultDt = new DataTable();
                        foreach (var jproperty in array.SelectMany(row => row.OfType<JProperty>().Where(jproperty => resultDt.Columns[jproperty.Name] == null)))
                        {
                            resultDt.Columns.Add(jproperty.Name, typeof(string));
                        }
                        headers = resultDt.Columns.Cast<object>().Aggregate(headers, (current, cItem) => current + (cItem + ","));
                    }
                }
                if (headers != "")
                {
                    headers = headers.TrimEnd(',');
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("ReadJson GetHeaders", ex.Message);
            }
            return headers;
        }

        private static DataTable ToDataTable(string json)
        {
            var result = new DataTable();
            var jArray = JArray.Parse(json);
            foreach (var jproperty in jArray.SelectMany(row => row.OfType<JProperty>().Where(jproperty => result.Columns[jproperty.Name] == null)))
            {
                result.Columns.Add(jproperty.Name, typeof(string));
            }
            foreach (var row in jArray)
            {
                var datarow = result.NewRow();
                foreach (var jProperty in row.OfType<JProperty>())
                {
                    datarow[jProperty.Name] = jProperty.Value.ToString();
                }
                result.Rows.Add(datarow);
            }
            return result;
        }

        public static void CreateTempTable(string url, string headerString, int startingRecord, int tableName, int FileFormatId, int userId, bool importData)
        {
            try
            {
                var finalColumns = string.Empty;
                var dt = ExportFile.FileDatatableList != null ? ExportFile.FileDatatableList.Where(e => e.FileOriginalName == url).Select(e => e.Filedt).FirstOrDefault() : GetJsonData(url);
                if (dt != null)
                {
                    for (var i = startingRecord - 3; i >= 0; i--)
                    {
                        var dr = dt.Rows[i];
                        dr.Delete();
                    }
                    string[] headerStringarray = headerString.Split(',').Where(e => !e.Contains("@")).ToArray();
                    for (var j = headerStringarray.Count() - 1; j >= 0; j--)
                    {
                        if (string.IsNullOrEmpty(headerStringarray[j]))
                        {
                            dt.Columns.RemoveAt(j);
                        }
                        else
                        {
                            if (string.IsNullOrEmpty(finalColumns))
                            {
                                finalColumns = headerStringarray[j];
                            }
                            else
                            {
                                finalColumns += "," + headerStringarray[j];
                            }
                        }
                    }
                    finalColumns = string.Join(",", finalColumns.Split(',').Reverse().ToArray());

                    dt.AcceptChanges();

                    var dBconString = ConfigurationManager.ConnectionStrings["CareLikeDbConnection"].ConnectionString;

                    #region Create Table
                    var tblName = "Tbl_temp_" + tableName;
                    var tableContent = "";
                    foreach (var c in finalColumns.Split(','))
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
                                sqlBulkCopy.ColumnMappings.Add(dt.Columns[i].ColumnName, finalColumns.Split(',')[i]);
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
                LogFile.AddException("ReadJson CreateTempTable", ex.Message);
            }
        }
    }
}