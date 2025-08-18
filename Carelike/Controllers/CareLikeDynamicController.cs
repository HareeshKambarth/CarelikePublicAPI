using Carelike.Helper;
using Carelike.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Carelike.Controllers
{
    public class CareLikeDynamicController : Controller
    {
        // GET: CareLikeDynamic
        /// <summary>
        /// APIText
        /// </summary>
        /// <param name="id">APIKey</param>
        /// <param name="pagesize">Per Page Records</param>
        /// <param name="pageno">Page no</param>
        /// <returns>View</returns>
        /// 

        public ActionResult APIText(string id, int pagesize = 0, int pageno = 0)
        {
            ViewBag.id = id;
            ViewBag.pagesize = pagesize;
            ViewBag.pageno = pageno;
            LogFile._providerData = new List<ProviderData>();
            return View();
        }


        public JsonResult GetTxtData(string Id, int PageSize = 0, int PageNo = 0, int count = 1)
        {
            string Name = "ARF_File_" + DateTime.Now.ToString("yyyyMMdd") + count + ".txt";// +DateTime.Now.ToShortDateString("yyyy") + DateTime.Now.ToShortTimeString() + ".xml";
            string Text = "";
            string Link = General.Sitename() + "/CareLikeDynamic/GetTxtData?Id=&";
            int Size = PageSize;
            int No = PageNo;
            int _count = count;
            try
            {
                StreamWriter sw = null;
                var path = Server.MapPath("~/Content/Upload/TextFile/");
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                var FilePath = path + Name;
                var FileFullPath = "/Content/Upload/TextFile/" + Name;
                if (!System.IO.File.Exists(FilePath))
                {
                    System.IO.File.Create(FilePath).Close();
                }
                else if (PageNo == 1)
                {
                    System.IO.File.WriteAllText(FilePath, string.Empty);
                    //System.IO.File.Delete(FilePath);
                    //System.IO.File.Create(FilePath).Close();
                }
                LogFile.AddException("APIRepository GetAPIData", "Step4: Write into File on path : " + FilePath);

                long size = new FileInfo(FilePath).Length;
                if (size > 10000000000)
                {
                    _count = count + 1;
                    Name = "ARF_File_" + DateTime.Now.ToString("yyyyMMdd") + _count + ".txt";
                    FilePath = path + Name;
                    FileFullPath = "/Content/Upload/TextFile/" + Name;
                    if (!System.IO.File.Exists(FilePath))
                    {
                        System.IO.File.Create(FilePath).Close();
                    }
                    LogFile.AddException("APIRepository GetAPIData", "Step4: Write into File on path : " + FilePath);
                }

                sw = new StreamWriter(FilePath, true);

                if (PageNo > 0)
                {
                    CareLikeDbEntities _db = new CareLikeDbEntities();

                    int start = 1;
                    //int end = 10;
                    if (PageNo > 0)
                    {
                        start = ((PageNo - 1) * PageSize);
                    }

                    if (PageNo == 1)
                    {
                        sw.WriteLine("<Providers>");
                    }




                    if (LogFile._providerData.Count() == 0)
                    {

                        LogFile._providerData = (from DataRow row in (ExportFile.RetriveDataTable(GetQuery("Provider", ""))).Rows
                                                 select new ProviderData
                                                 {
                                                     ProviderId = row.ItemArray[0].ToString(),
                                                     DBAName = row.ItemArray[1].ToString(),
                                                     FKAName = row.ItemArray[2].ToString(),
                                                     IsLegacyPlan = row.ItemArray[3].ToString()
                                                 }).ToList();

                    }




                    List<ProviderData> Data = LogFile._providerData.Skip(start).Take(PageSize).ToList();

                    string ProviderIdList = string.Join("','", Data.Select(e => e.ProviderId).ToList());

                    ProviderIdList = ProviderIdList.Length > 0 ? "'" + ProviderIdList + "'" : "";


                    #region MyRegion
                    List<ProviderAddresscls> AddressData = (from DataRow row in (ExportFile.RetriveDataTable(GetQuery("Address", ProviderIdList))).Rows
                                                            select new ProviderAddresscls
                                                            {

                                                                AddressId = row.ItemArray[0].ToString(),
                                                                ProviderId = row.ItemArray[1].ToString(),
                                                                Address = row.ItemArray[2].ToString(),
                                                                PostalCode = row.ItemArray[3].ToString(),
                                                                City = row.ItemArray[4].ToString(),
                                                                State = row.ItemArray[5].ToString(),
                                                                Latitude = Convert.ToDouble(row.ItemArray[6]),
                                                                Longitude = Convert.ToDouble(row.ItemArray[7]),
                                                                AptOrSuite = row.ItemArray[8].ToString(),
                                                                AddressTypeName = row.ItemArray[9].ToString(),
                                                                Attention = row.ItemArray[10].ToString(),
                                                                IsStandard = row.ItemArray[11].ToString()
                                                            }).ToList();

                    List<ProviderPhonecls> PhoneData = (from DataRow row in (ExportFile.RetriveDataTable(GetQuery("Phone", ProviderIdList))).Rows
                                                        select new ProviderPhonecls
                                                        {

                                                            PhoneId = row.ItemArray[0].ToString(),
                                                            ProviderId = row.ItemArray[1].ToString(),
                                                            PhoneNumber = row.ItemArray[2].ToString(),
                                                            PhoneTypeName = row.ItemArray[3].ToString(),
                                                            CreatedDate = Convert.ToDateTime(row.ItemArray[4]),
                                                            ModifiedDate = row.ItemArray[5].ToString(),
                                                            Extension = row.ItemArray[6].ToString()
                                                        }).ToList();

                    List<ProviderSocialcls> SocialData = (from DataRow row in (ExportFile.RetriveDataTable(GetQuery("Social", ProviderIdList))).Rows
                                                          select new ProviderSocialcls
                                                        {

                                                            SocialMediaId = row.ItemArray[0].ToString(),
                                                            ProviderId = row.ItemArray[1].ToString(),
                                                            SocialMediaType = row.ItemArray[2].ToString(),
                                                            SocialMediaLink = row.ItemArray[3].ToString(),
                                                            CreatedDate = Convert.ToDateTime(row.ItemArray[4])
                                                        }).ToList();



                    List<Membershipcls> MembershipData = (from DataRow row in (ExportFile.RetriveDataTable(GetQuery("Membership", ProviderIdList))).Rows
                                                          select new Membershipcls
                                                          {
                                                              ProviderMembershipId = Convert.ToInt32(row.ItemArray[0]),
                                                              ProviderId = row.ItemArray[1].ToString(),
                                                              Issuer = row.ItemArray[2].ToString(),
                                                              FullName = row.ItemArray[3].ToString(),
                                                              Abbreviation = row.ItemArray[4].ToString(),
                                                              MembershipType = row.ItemArray[5].ToString(),
                                                              MembershipNumber = row.ItemArray[6].ToString(),
                                                              LogoPath = row.ItemArray[7].ToString(),
                                                              MoreInfoURL = row.ItemArray[8].ToString(),
                                                              Description = row.ItemArray[9].ToString()
                                                          }).ToList();

                    List<Regioncls> RegionData = (from DataRow row in (ExportFile.RetriveDataTable(GetQuery("Region", ProviderIdList))).Rows
                                                  select new Regioncls
                                                  {
                                                      ProviderRegionId = Convert.ToInt32(row.ItemArray[0]),
                                                      ProviderId = row.ItemArray[1].ToString(),
                                                      State = row.ItemArray[2].ToString(),
                                                      County = row.ItemArray[3].ToString(),
                                                      BoundingEast = Convert.ToDouble(row.ItemArray[4]),
                                                      InternalPointLon = Convert.ToDouble(row.ItemArray[5]),
                                                      BoundingNorth = Convert.ToDouble(row.ItemArray[6]),
                                                      BoundingSouth = Convert.ToDouble(row.ItemArray[7]),
                                                      BoundingWest = Convert.ToDouble(row.ItemArray[8]),
                                                      InternalPointLat = Convert.ToDouble(row.ItemArray[9]),
                                                      RegionType = row.ItemArray[10].ToString()
                                                  }).ToList();

                    List<ProviderProfilePropcls> ProviderProfileData = (from DataRow row in (ExportFile.RetriveDataTable(GetQuery("Profile", ProviderIdList))).Rows
                                                                        select new ProviderProfilePropcls
                                                                        {
                                                                            ProviderProfileId = row.ItemArray[0].ToString(),
                                                                            ProviderId = row.ItemArray[1].ToString(),
                                                                            ProfileDefinitionName = row.ItemArray[2].ToString(),
                                                                            ProviderProfilePropertyId = row.ItemArray[3].ToString(),
                                                                            UntilDate = row.ItemArray[4].ToString(),
                                                                            Approved = row.ItemArray[5].ToString(),
                                                                            QuestionId = Convert.ToInt16(row.ItemArray[6] == null ? 0 : row.ItemArray[6]),
                                                                            QuestionText = row.ItemArray[7].ToString(),
                                                                            Answer = row.ItemArray[8].ToString()
                                                                        }).ToList();


                    //var hjdasgf = Data.Select(e => 
                    //    FilterProfile(ProviderProfileData, e.ProviderId));

                    #region MyRegion
                    var QueryData = Data.Select(e =>
                                   "<Provider ProviderId=\"" + (!string.IsNullOrEmpty(e.ProviderId) ? e.ProviderId : "") + "\" DBAName=\""
                                   + (!string.IsNullOrEmpty(e.DBAName) ? e.DBAName.Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") : "") + "\" FKAName=\""
                                   + (!string.IsNullOrEmpty(e.FKAName) ? e.FKAName.Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") : "") + "\"" +
                                   (e.IsLegacyPlan == "1" ? " IsLegacyPlan=\"1\" " : "") + ">"

                                   + FilterAddress(AddressData, (!string.IsNullOrEmpty(e.ProviderId) ? e.ProviderId.ToString() : "")) + FilterPhone(PhoneData, (!string.IsNullOrEmpty(e.ProviderId) ? e.ProviderId.ToString() : ""))
                                   + FilterSocial(SocialData, (!string.IsNullOrEmpty(e.ProviderId) ? e.ProviderId.ToString() : ""))
                                   + FilterMembership(MembershipData, (!string.IsNullOrEmpty(e.ProviderId) ? e.ProviderId.ToString() : ""))
                                           + FilterRegion(RegionData, (!string.IsNullOrEmpty(e.ProviderId) ? e.ProviderId.ToString() : "")) + FilterProfile(ProviderProfileData, (!string.IsNullOrEmpty(e.ProviderId) ? e.ProviderId.ToString() : ""))
                                                                 + "</Provider>"
                                   ).ToList();

                    string Querystring = string.Join("\r\n", QueryData);


                    sw.WriteLine(Querystring);
                    #endregion


                    #endregion


                    #region MyRegion

                    //List<ProviderAddresscls> AddressData = (from pa in _db.ProviderAddresses
                    //                                        join at in _db.AddressTypes on pa.AddressTypeId equals at.AddressTypeId
                    //                                        join p in Data on pa.ProviderId equals p.ProviderId
                    //                                        select new ProviderAddresscls
                    //                                        {
                    //                                            AddressId = pa.AddressId,
                    //                                            ProviderId = pa.ProviderId,
                    //                                            Address = pa.Address,
                    //                                            PostalCode = pa.PostalCode,
                    //                                            City = pa.City,
                    //                                            State = pa.State,
                    //                                            Latitude = pa.Latitude ?? 0,
                    //                                            Longitude = pa.Longitude ?? 0,
                    //                                            AptOrSuite = pa.AptOrSuite,
                    //                                            AddressTypeName = at.AddressTypeName
                    //                                        }).ToList();

                    //List<ProviderPhonecls> PhoneData = (from pp in _db.ProviderPhones
                    //                                    join pt in _db.PhoneTypes on pp.PhoneTypeId equals pt.PhoneTypeId
                    //                                    join p in Data on pp.ProviderId equals p.ProviderId
                    //                                    select new ProviderPhonecls
                    //                                    {
                    //                                        PhoneId = pp.PhoneId,
                    //                                        ProviderId = pp.ProviderId,
                    //                                        PhoneNumber = pp.PhoneNumber,
                    //                                        PhoneTypeName = pt.PhoneTypeName,
                    //                                        CreatedDate = pp.CreatedDate
                    //                                    }).ToList();

                    //List<Membershipcls> MembershipData = (from pm in _db.ProviderMemberships
                    //                                      join m in _db.Memberships on pm.MembershipId equals m.MembershipId
                    //                                      join mt in _db.MembershipTypes on m.MembershipTypeId equals mt.MembershipTypeId
                    //                                      join p in Data on pm.ProviderId equals p.ProviderId
                    //                                      select new Membershipcls
                    //                                      {
                    //                                          ProviderMembershipId = pm.ProviderMembershipId,
                    //                                          ProviderId = pm.ProviderId,
                    //                                          Issuer = m.Issuer,
                    //                                          FullName = m.FullName,
                    //                                          Abbreviation = m.Abbreviation,
                    //                                          MembershipType = mt.MembershipType1,
                    //                                          MembershipNumber = pm.MembershipNumber
                    //                                      }).ToList();

                    //List<Regioncls> RegionData = (from pr in _db.ProviderRegions
                    //                              join rd in _db.RegionDefinitions on pr.RegionDefinitionId equals rd.RegionDefinitionId
                    //                              join rt in _db.RegionTypes on rd.RegionTypeId equals rt.RegionTypeId
                    //                              join p in Data on pr.ProviderId equals p.ProviderId
                    //                              select new Regioncls
                    //                              {
                    //                                  ProviderRegionId = pr.ProviderRegionId,
                    //                                  ProviderId = pr.ProviderId,
                    //                                  State = rd.State,
                    //                                  County = rd.County,
                    //                                  BoundingEast = rd.BoundingEast ?? 0,
                    //                                  InternalPointLon = rd.InternalPointLon ?? 0,
                    //                                  BoundingNorth = rd.BoundingNorth ?? 0,
                    //                                  BoundingSouth = rd.BoundingSouth ?? 0,
                    //                                  BoundingWest = rd.BoundingWest ?? 0,
                    //                                  InternalPointLat = rd.InternalPointLat ?? 0,
                    //                                  RegionType = rt.RegionType1
                    //                              }).ToList();




                    #endregion


                    #region MyRegion
                    //var QueryData = Data.Select(e =>
                    //                "<Provider ProviderId=\"" + (!string.IsNullOrEmpty(e.ProviderId) ? e.ProviderId : "") + "\" DBAName=\""
                    //                + (!string.IsNullOrEmpty(e.DBAName) ? e.DBAName.Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") : "") + "\" FKAName=\"" + (!string.IsNullOrEmpty(e.FKAName) ? e.FKAName.Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") : "") + "\">"
                    //                + GetAddressData((!string.IsNullOrEmpty(e.ProviderId) ? e.ProviderId.ToString() : "")) + GetPhoneData((!string.IsNullOrEmpty(e.ProviderId) ? e.ProviderId.ToString() : ""))
                    //                + GetMembershipData((!string.IsNullOrEmpty(e.ProviderId) ? e.ProviderId.ToString() : ""))
                    //                        + GetRegionData((!string.IsNullOrEmpty(e.ProviderId) ? e.ProviderId.ToString() : "")) + GetProfileData((!string.IsNullOrEmpty(e.ProviderId) ? e.ProviderId.ToString() : ""))
                    //                                              + "</Provider>"
                    //                ).ToList();

                    //string Querystring = string.Join("\r\n", QueryData);


                    //sw.WriteLine(Querystring);
                    #endregion



                    if (PageSize > Data.Count())
                    {
                        sw.WriteLine("</Providers>");
                        Text = "Completed on " + (start + Data.Count());
                        LogFile.FileLog("APIRepository GetTxtDataLog", "Completed with Total :" + (start + Data.Count()) + " record fetched file size : " + size + " bytes");
                    }
                    else
                    {
                        LogFile.FileLog("APIRepository GetTxtDataLog", "Total :" + (start + Data.Count()) + " record fetched file size : " + size + " bytes");
                    }
                }
                sw.Flush();
                sw.Close();
                Link += "PageSize=100&PageNo=" + (PageNo + 1);



            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("APIRepository GetTxtData", ex.Message + " at Line: " + line.ToString());
            }

            #region MyRegion
            //try
            //{
            //    #region TextFile
            //    StreamWriter sw = null;
            //    StreamReader sr = null;
            //    var path = Server.MapPath("~/Content/Upload/TextFile/");
            //    if (!Directory.Exists(path))
            //    {
            //        Directory.CreateDirectory(path);
            //    }

            //    var FilePath = path + Name;
            //    var FileFullPath = "/Content/Upload/TextFile/" + Name;
            //    if (!System.IO.File.Exists(FilePath))
            //    {
            //        System.IO.File.Create(FilePath).Close();
            //    }
            //    LogFile.AddException("APIRepository GetAPIData", "Step4: Write into File on path : " + FilePath);
            //    sw = new StreamWriter(FilePath, false);
            //    sw.WriteLine(Text);
            //    sw.Flush();
            //    sw.Close();
            //    Text = FileFullPath;
            //    #endregion
            //}
            //catch (Exception ex)
            //{
            //    var st = new StackTrace(ex, true);
            //    // Get the top stack frame
            //    var frame = st.GetFrame(0);
            //    // Get the line number from the stack frame
            //    int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
            //    LogFile.AddException("APIRepository GetAPIData", ex.Message + " at Line: " + line.ToString());
            //} 
            #endregion
            var jsonResult = Json(new { Name, Text, Link, Size, No, _count }, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        public string FilterAddress(List<ProviderAddresscls> Address, string ProviderId)
        {
            string str = "";
            try
            {
                var _result = Address.Where(e => e.ProviderId == ProviderId).ToList();
                str = string.Join("", _result.Select(e => "<ProviderAddress AddressId=\"" + (!string.IsNullOrEmpty(e.AddressId) ? e.AddressId : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") +
                            "\" ProviderId=\"" + (!string.IsNullOrEmpty(e.ProviderId) ? e.ProviderId : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                            + "\" AddressType=\"" + (!string.IsNullOrEmpty(e.AddressTypeName) ? e.AddressTypeName : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") + "\""
                           + (e.Attention != null ? " Attention=\"" + e.Attention + "\"" : "")
                            + " Address=\"" + (!string.IsNullOrEmpty(e.Address) ? e.Address : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") +
                            " \" AptOrSuite=\"" + (!string.IsNullOrEmpty(e.AptOrSuite) ? e.AptOrSuite : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                            + "\" PostalCode=\"" + (!string.IsNullOrEmpty(e.PostalCode) ? e.PostalCode : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                            + "\" City=\"" + (!string.IsNullOrEmpty(e.City) ? e.City : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") +
                            "\" State=\"" + (!string.IsNullOrEmpty(e.State) ? e.State : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                            + "\" Latitude=\"" + e.Latitude + "\" Longitude=\"" + e.Longitude + "\" " +
                            (e.IsStandard == "1" ? "IsStandard=\"" + e.IsStandard + "\"" : "") +
                            "/>"));

            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("APIRepository FilterAddress", ex.Message + " at Line: " + line.ToString());
            }
            return str;
        }

        public string FilterPhone(List<ProviderPhonecls> Phone, string ProviderId)
        {
            string str = "";
            try
            {
                var _result = Phone.Where(e => e.ProviderId == ProviderId).ToList();
                str = string.Join("", _result.Select(e => "<ProviderPhone PhoneId=\"" + (!string.IsNullOrEmpty(e.PhoneId) ? e.PhoneId : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                    + "\" ProviderId=\"" + (!string.IsNullOrEmpty(e.ProviderId) ? e.ProviderId : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                    + "\" PhoneType=\"" + (!string.IsNullOrEmpty(e.PhoneTypeName) ? e.PhoneTypeName : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                    + "\" PhoneNumber=\""
                    + (!string.IsNullOrEmpty(e.PhoneNumber) ? e.PhoneNumber : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                    + "\" " +
                    (e.Extension != null ? " Extension=\"" + e.Extension.Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") + "\" " : "") +
                    " CreatedDate=\"" + e.CreatedDate.ToString("yyyy-MM-ddTHH:mm:ss") + "\" " +
                    (!string.IsNullOrEmpty(e.ModifiedDate) ? " ModifiedDate=\"" + e.ModifiedDate + "\" " : "") +
                    "/>").ToList());

            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("APIRepository FilterPhone", ex.Message + " at Line: " + line.ToString());
            }
            return str;
        }

        public string FilterSocial(List<ProviderSocialcls> Social, string ProviderId)
        {
            string str = "";
            try
            {
                var _result = Social.Where(e => e.ProviderId == ProviderId).ToList();
                str = string.Join("", _result.Select(e => "<ProviderSocialMedia SocialMediaId=\"" + e.SocialMediaId + "\" ProviderId=\"" + e.ProviderId + "\" " +
                    " SocialMediaType=\"" + e.SocialMediaType.Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") + "\" " +
                    " SocialMediaLink=\"" + e.SocialMediaLink.Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") + "\" " +
                    "CreatedDate=\"" + e.CreatedDate.ToString("yyyy-MM-ddTHH:mm:ss") + "\" />").ToList());

            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("APIRepository FilterPhone", ex.Message + " at Line: " + line.ToString());
            }
            return str;
        }

        public string FilterMembership(List<Membershipcls> Membership, string ProviderId)
        {
            string str = "";
            try
            {
                var _result = Membership.Where(e => e.ProviderId == ProviderId).ToList();
                str = string.Join("", _result.Select(e => "<ProviderMembership ProviderMembershipId=\"" + e.ProviderMembershipId + "\" ProviderId=\""
                    + (!string.IsNullOrEmpty(e.ProviderId) ? e.ProviderId : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") + "\" MembershipType=\"" +
                     (!string.IsNullOrEmpty(e.MembershipType) ? e.MembershipType : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                    + "\" MembershipNumber=\"" + (!string.IsNullOrEmpty(e.MembershipNumber) ? e.MembershipNumber : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                    + "\" Issuer=\"" + (!string.IsNullOrEmpty(e.Issuer) ? e.Issuer : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                    + "\" FullName=\"" + (!string.IsNullOrEmpty(e.FullName) ? e.FullName : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                    + "\" Abbreviation=\"" + (!string.IsNullOrEmpty(e.Abbreviation) ? e.Abbreviation : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") + "\" "
                    + " LogoPath=\"" + e.LogoPath.Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") + "\" " +
                    " MoreInfoURL=\"" + e.MoreInfoURL.Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") + "\" " +
                    "Description=\"" + e.Description.Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") + "\" " +
                    "/>").ToList());

            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("APIRepository FilterMembership", ex.Message + " at Line: " + line.ToString());
            }
            return str;
        }

        public string FilterRegion(List<Regioncls> Region, string ProviderId)
        {
            string str = "";
            try
            {
                var _result = Region.Where(e => e.ProviderId == ProviderId).ToList();
                str = string.Join("", _result.Select(e => "<ProviderRegion ProviderRegionId=\"" + e.ProviderRegionId + "\" ProviderId=\"" +
                    (!string.IsNullOrEmpty(e.ProviderId) ? e.ProviderId : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                    + "\" RegionType=\"" + (!string.IsNullOrEmpty(e.RegionType) ? e.RegionType : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                    + "\" State=\"" + (!string.IsNullOrEmpty(e.State) ? e.State : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") + "\" " +
                    "County=\"" + (!string.IsNullOrEmpty(e.County) ? e.County : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                    + "\" InternalPointLat=\"" + e.InternalPointLat + "\" InternalPointLon=\"" + e.InternalPointLon + "\" " +
                    "BoundingNorth=\"" + e.BoundingNorth + "\" BoundingSouth=\"" + e.BoundingSouth + "\" BoundingEast=\"" + e.BoundingEast + "\" " +
                    "BoundingWest=\"" + e.BoundingWest + "\" />").ToList());
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("APIRepository FilterRegion", ex.Message + " at Line: " + line.ToString());
            }
            return str;
        }

        public string FilterProfile(List<ProviderProfilePropcls> Profile, string ProviderId)
        {
            string str = "";
            try
            {
                // var _result = Profile.Where(e => e.ProviderId == ProviderId).OrderBy(e => e.ProviderProfileId).ToList();
                var _resultSub = Profile.Where(e => e.ProviderId == ProviderId).GroupBy(e => new { e.ProviderProfileId, e.ProviderId, e.ProfileDefinitionName, e.Approved }).ToList();

                foreach (var item in _resultSub)
                {
                    if (item.Count() == 1 && item.ToList()[0].QuestionId == 0)
                    {
                        var items = item.Key;
                        str += "<ProviderProfile ProviderProfileId=\"" + (!string.IsNullOrEmpty(items.ProviderProfileId) ? items.ProviderProfileId : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                            + "\" ProviderId=\"" + (!string.IsNullOrEmpty(items.ProviderId) ? items.ProviderId : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                            + "\" ProfileDefinition=\"" + (!string.IsNullOrEmpty(items.ProfileDefinitionName) ? items.ProfileDefinitionName : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") + "\" " +
                            (!string.IsNullOrEmpty(items.Approved) ? " Approved=\"" + items.Approved + "\"" : "") +
                            "/>";
                    }
                    else
                    {
                        var items = item.Key;
                        str += "<ProviderProfile ProviderProfileId=\"" + (!string.IsNullOrEmpty(items.ProviderProfileId) ? items.ProviderProfileId : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                               + "\" ProviderId=\"" + (!string.IsNullOrEmpty(items.ProviderId) ? items.ProviderId : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                               + "\" ProfileDefinition=\"" + (!string.IsNullOrEmpty(items.ProfileDefinitionName) ? items.ProfileDefinitionName : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") + "\" " +
                               (!string.IsNullOrEmpty(items.Approved) ? " Approved=\"" + items.Approved + "\"" : "") +
                               ">";
                        foreach (var item1 in item)
                        {
                            str += "<ProviderProfileProperty ProviderProfilePropertyId=\"" + (!string.IsNullOrEmpty(item1.ProviderProfilePropertyId) ? item1.ProviderProfilePropertyId : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                                + "\" ProviderProfileId=\"" + (!string.IsNullOrEmpty(item1.ProviderProfileId) ? item1.ProviderProfileId : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                                + "\" QuestionId=\"" + item1.QuestionId + "\" Question=\"" + (!string.IsNullOrEmpty(item1.QuestionText) ? item1.QuestionText : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") + "\"> ";
                            if (!string.IsNullOrEmpty(item1.Answer))
                            {
                                str += " <Answer>" + item1.Answer.ToString().Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") + "</Answer>";
                            }
                            //else if (item1.PropertyDateTime != null)
                            //{
                            //    str += " <Answer>" + item1.PropertyDateTime.ToString() + "</Answer>";
                            //}
                            //else if (item1.PropertyDecimal != null)
                            //{
                            //    str += " <Answer>" + item1.PropertyDecimal.ToString() + "</Answer>";
                            //}
                            //else if (item1.PropertyInt != null)
                            //{
                            //    str += " <Answer>" + item1.PropertyInt.ToString() + "</Answer>";
                            //}
                            //else if (!string.IsNullOrEmpty(item1.PropertyLongText))
                            //{
                            //    str += " <Answer>" + (!string.IsNullOrEmpty(item1.PropertyLongText.ToString()) ? item1.PropertyLongText.ToString() : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") + "</Answer>";
                            //}
                            //else if (!string.IsNullOrEmpty(item1.PropertyShortText))
                            //{
                            //    str += " <Answer>" + (!string.IsNullOrEmpty(item1.PropertyShortText.ToString()) ? item1.PropertyShortText.ToString() : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") + "</Answer>";
                            //}
                            //else if (item1.PropertyMultiOption != null)
                            //{
                            //    str += " <Answer>" + (!string.IsNullOrEmpty(item1.PropertyMultiOption.ToString()) ? item1.PropertyMultiOption.ToString() : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") + "</Answer>";
                            //}
                            else { str += "<Answer />"; }
                            str += " </ProviderProfileProperty>";
                        }
                        str += "</ProviderProfile>";
                    }
                }

                //foreach (var item in _resultSub)
                //{
                //    if(_result)
                //    str+=
                //}

                //var _resultSub = _result.Select(e => new { e.ProviderProfileId, e.ProviderId, e.ProfileDefinitionName }).Distinct().ToList();

                //foreach (var item in _result)

                //    str = string.Join("", _result.Select(e => "<ProviderRegion ProviderRegionId=\"" + e.ProviderRegionId + "\" ProviderId=\"" +
                //        (!string.IsNullOrEmpty(e.ProviderId) ? e.ProviderId : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                //        + "\" RegionType=\"" + (!string.IsNullOrEmpty(e.RegionType) ? e.RegionType : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                //        + "\" State=\"" + (!string.IsNullOrEmpty(e.State) ? e.State : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") + "\" " +
                //        "County=\"" + (!string.IsNullOrEmpty(e.County) ? e.County : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                //        + "\" InternalPointLat=\"" + e.InternalPointLat + "\" InternalPointLon=\"" + e.InternalPointLon + "\" " +
                //        "BoundingNorth=\"" + e.BoundingNorth + "\" BoundingSouth=\"" + e.BoundingSouth + "\" BoundingEast=\"" + e.BoundingEast + "\" " +
                //        "BoundingWest=\"" + e.BoundingWest + "\" />").ToList());
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("APIRepository FileterAddress", ex.Message + " at Line: " + line.ToString());
            }
            return str;
        }


        public string GetSubData(string Type, string ProviderId)
        {
            string str = string.Join("", (from DataRow row in (ExportFile.RetriveDataTable(GetQuery(Type, ProviderId))).Rows
                                          select row.ItemArray[0].ToString()));
            return str;
        }

        public string GetProfileData(string ProviderId)
        {
            string str = "";
            try
            {
                CareLikeDbEntities _db = new CareLikeDbEntities();
                var Data = (from pp in _db.ProviderProfiles
                            join pd in _db.ProfileDefinitions on pp.ProfileDefinitionId equals pd.ProfileDefinitionId
                            where pp.ProviderId == ProviderId && pp.IsRemoved == false
                            select new { pp.ProviderProfileId, pp.ProviderId, pd.ProfileDefinitionName }).ToList();

                foreach (var items in Data)
                {
                    var SubItems = (from ppp in _db.ProviderProfileProperties
                                    join q in _db.Questions on ppp.QuestionId equals q.QuestionId
                                    where ppp.ProviderProfileId == items.ProviderProfileId
                                    select new ProviderProfilePropcls()
                                    {
                                        ProviderProfilePropertyId = ppp.ProviderProfilePropertyId,
                                        ProviderProfileId = ppp.ProviderProfileId,
                                        QuestionId = ppp.QuestionId,
                                        QuestionText = q.QuestionText
                                        //PropertyBool = ppp.PropertyBool,
                                        //PropertyDateTime = ppp.PropertyDateTime,
                                        //PropertyDecimal = ppp.PropertyDecimal,
                                        //PropertyInt = ppp.PropertyInt,
                                        //PropertyLongText = ppp.PropertyLongText,
                                        //PropertyShortText = ppp.PropertyShortText,
                                        //PropertyMultiOption = ppp.PropertyMultiOption
                                    }
                                        ).ToList();
                    if (SubItems.Any())
                    {
                        str += "<ProviderProfile ProviderProfileId=\"" + (!string.IsNullOrEmpty(items.ProviderProfileId) ? items.ProviderProfileId : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                            + "\" ProviderId=\"" + (!string.IsNullOrEmpty(items.ProviderId) ? items.ProviderId : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                            + "\" ProfileDefinition=\"" + (!string.IsNullOrEmpty(items.ProfileDefinitionName) ? items.ProfileDefinitionName : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") + "\">";
                        foreach (var item1 in SubItems)
                        {
                            str += "<ProviderProfileProperty ProviderProfilePropertyId=\"" + (!string.IsNullOrEmpty(item1.ProviderProfilePropertyId) ? item1.ProviderProfilePropertyId : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                                + "\" ProviderProfileId=\"" + (!string.IsNullOrEmpty(item1.ProviderProfileId) ? item1.ProviderProfileId : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                                + "\" QuestionId=\"" + item1.QuestionId + "\" Question=\"" + (!string.IsNullOrEmpty(item1.QuestionText) ? item1.QuestionText : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") + "\"> ";
                            //if (item1.PropertyBool != null)
                            //{
                            //    str += " <Answer>" + item1.PropertyBool.ToString() + "</Answer>";
                            //}
                            //else if (item1.PropertyDateTime != null)
                            //{
                            //    str += " <Answer>" + item1.PropertyDateTime.ToString() + "</Answer>";
                            //}
                            //else if (item1.PropertyDecimal != null)
                            //{
                            //    str += " <Answer>" + item1.PropertyDecimal.ToString() + "</Answer>";
                            //}
                            //else if (item1.PropertyInt != null)
                            //{
                            //    str += " <Answer>" + item1.PropertyInt.ToString() + "</Answer>";
                            //}
                            //else if (!string.IsNullOrEmpty(item1.PropertyLongText))
                            //{
                            //    str += " <Answer>" + (!string.IsNullOrEmpty(item1.PropertyLongText.ToString()) ? item1.PropertyLongText.ToString() : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") + "</Answer>";
                            //}
                            //else if (!string.IsNullOrEmpty(item1.PropertyShortText))
                            //{
                            //    str += " <Answer>" + (!string.IsNullOrEmpty(item1.PropertyShortText.ToString()) ? item1.PropertyShortText.ToString() : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") + "</Answer>";
                            //}
                            //else if (item1.PropertyMultiOption != null)
                            //{
                            //    str += " <Answer>" + (!string.IsNullOrEmpty(item1.PropertyMultiOption.ToString()) ? item1.PropertyMultiOption.ToString() : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") + "</Answer>";
                            //}
                            //else { str += "<Answer />"; }
                            str += " </ProviderProfileProperty>";
                        }
                        str += "</ProviderProfile>";
                    }
                    else
                    {
                        str += "<ProviderProfile ProviderProfileId=\"" + (!string.IsNullOrEmpty(items.ProviderProfileId) ? items.ProviderProfileId : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                            + "\" ProviderId=\"" + (!string.IsNullOrEmpty(items.ProviderId) ? items.ProviderId : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                            + "\" ProfileDefinition=\"" + (!string.IsNullOrEmpty(items.ProfileDefinitionName) ? items.ProfileDefinitionName : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") + "\" />";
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
                LogFile.AddException("CareLikeDynamicController GetProfileData", ex.Message + " at Line: " + line.ToString());
            }

            return str;
        }

        public string GetAddressData(string ProviderId)
        {
            string str = "";
            try
            {
                CareLikeDbEntities _db = new CareLikeDbEntities();
                var Data = (from pa in _db.ProviderAddresses
                            join at in _db.AddressTypes on pa.AddressTypeId equals at.AddressTypeId
                            where pa.ProviderId == ProviderId
                            select new { pa.AddressId, pa.ProviderId, pa.Address, pa.PostalCode, pa.City, pa.State, pa.Latitude, pa.Longitude, pa.AptOrSuite, at.AddressTypeName }).ToList();


                str += string.Join("", Data.Select(e => "<ProviderAddress AddressId=\"" + (!string.IsNullOrEmpty(e.AddressId) ? e.AddressId : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") +
                            "\" ProviderId=\"" + (!string.IsNullOrEmpty(e.ProviderId) ? e.ProviderId : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                            + "\" AddressType=\"" + (!string.IsNullOrEmpty(e.AddressTypeName) ? e.AddressTypeName : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                            + "\" Address=\"" + (!string.IsNullOrEmpty(e.Address) ? e.Address : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") +
                            " \" AptOrSuite=\"" + (!string.IsNullOrEmpty(e.AptOrSuite) ? e.AptOrSuite : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                            + "\" PostalCode=\"" + (!string.IsNullOrEmpty(e.PostalCode) ? e.PostalCode : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                            + "\" City=\"" + (!string.IsNullOrEmpty(e.City) ? e.City : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") +
                            "\" State=\"" + (!string.IsNullOrEmpty(e.State) ? e.State : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                            + "\" Latitude=\"" + e.Latitude + "\" Longitude=\"" + e.Longitude + "\" />").ToList());
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("CareLikeDynamicController GetAddressData", ex.Message + " at Line: " + line.ToString());
            }
            return str;
        }

        public string GetPhoneData(string ProviderId)
        {
            string str = "";
            try
            {
                CareLikeDbEntities _db = new CareLikeDbEntities();
                var Data = (from pp in _db.ProviderPhones
                            join pt in _db.PhoneTypes on pp.PhoneTypeId equals pt.PhoneTypeId
                            where pp.ProviderId == ProviderId
                            select new { pp.PhoneId, pp.ProviderId, pp.PhoneNumber, pt.PhoneTypeName, pp.CreatedDate }).ToList();
                str += string.Join("", Data.Select(e => "<ProviderPhone PhoneId=\"" + (!string.IsNullOrEmpty(e.PhoneId) ? e.PhoneId : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                    + "\" ProviderId=\"" + (!string.IsNullOrEmpty(e.ProviderId) ? e.ProviderId : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                    + "\" PhoneType=\"" + (!string.IsNullOrEmpty(e.PhoneTypeName) ? e.PhoneTypeName : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                    + "\" PhoneNumber=\""
                    + (!string.IsNullOrEmpty(e.PhoneNumber) ? e.PhoneNumber : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                    + "\" CreatedDate=\"" + e.CreatedDate.ToString("yyyy-MM-ddTHH:mm:ss") + "\" />").ToList());
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("CareLikeDynamicController GetPhoneData", ex.Message + " at Line: " + line.ToString());
            }
            return str;
        }

        public string GetMembershipData(string ProviderId)
        {
            string str = "";
            try
            {
                CareLikeDbEntities _db = new CareLikeDbEntities();
                var Data = (from pm in _db.ProviderMemberships
                            join m in _db.Memberships on pm.MembershipId equals m.MembershipId
                            join mt in _db.MembershipTypes on m.MembershipTypeId equals mt.MembershipTypeId
                            where pm.ProviderId == ProviderId
                            select new { pm.ProviderMembershipId, pm.ProviderId, m.Issuer, m.FullName, m.Abbreviation, mt.MembershipType1, pm.MembershipNumber }).ToList();
                str += string.Join("", Data.Select(e => "<ProviderMembership ProviderMembershipId=\"" + e.ProviderMembershipId + "\" ProviderId=\""
                    + (!string.IsNullOrEmpty(e.ProviderId) ? e.ProviderId : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") + "\" MembershipType=\"" +
                     (!string.IsNullOrEmpty(e.MembershipType1) ? e.MembershipType1 : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                    + "\" MembershipNumber=\"" + (!string.IsNullOrEmpty(e.MembershipNumber) ? e.MembershipNumber : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                    + "\" Issuer=\"" + (!string.IsNullOrEmpty(e.Issuer) ? e.Issuer : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                    + "\" FullName=\"" + (!string.IsNullOrEmpty(e.FullName) ? e.FullName : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                    + "\" Abbreviation=\"" + (!string.IsNullOrEmpty(e.Abbreviation) ? e.Abbreviation : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") + "\" />").ToList());
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("CareLikeDynamicController GetMembershipData", ex.Message + " at Line: " + line.ToString());
            }
            return str;
        }

        public string GetRegionData(string ProviderId)
        {
            string str = "";
            try
            {
                CareLikeDbEntities _db = new CareLikeDbEntities();
                var Data = _db.GetRegionData(ProviderId).ToList();
                str += string.Join("", Data.Select(e => "<ProviderRegion ProviderRegionId=\"" + e.ProviderRegionId + "\" ProviderId=\"" +
                    (!string.IsNullOrEmpty(e.ProviderId) ? e.ProviderId : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                    + "\" RegionType=\"" + (!string.IsNullOrEmpty(e.RegionType1) ? e.RegionType1 : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                    + "\" State=\"" + (!string.IsNullOrEmpty(e.State) ? e.State : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;") + "\" " +
                    "County=\"" + (!string.IsNullOrEmpty(e.County) ? e.County : "").Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;")
                    + "\" InternalPointLat=\"" + e.InternalPointLat + "\" InternalPointLon=\"" + e.InternalPointLon + "\" " +
                    "BoundingNorth=\"" + e.BoundingNorth + "\" BoundingSouth=\"" + e.BoundingSouth + "\" BoundingEast=\"" + e.BoundingEast + "\" " +
                    "BoundingWest=\"" + e.BoundingWest + "\" />").ToList());
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                int line = frame.GetFileLineNumber(); // + " at Line: " + line.ToString()
                LogFile.AddException("CareLikeDynamicController GetRegionData", ex.Message + " at Line: " + line.ToString());
            }
            return str;
        }





        private static string GetQuery(string Type, string ProviderId)
        {
            string Query = "";
            switch (Type)
            {
                case "Provider":
                    Query = "select distinct  p.ProviderId, COALESCE(p.DBANAme,'') as DBANAme, COALESCE(p.FKAName,'') as FKAName,(case when IsLegacyPlan = 1 then '1' when IsLegacyPlan = 0 then '0' else '' end) from Provider p " +
                                " join ProviderProfile pp on p.ProviderId = pp.ProviderId " +
                                " join ProfileDefinition pd on pp.ProfileDefinitionId = pd.ProfileDefinitionId " +
                                " WHERE p.ExpiredBy is null and p.IsRemoved =0 and pp.IsRemoved =0 " +
                                " and pd.ProfileDefinitionName in ( " +
    " 'area agency on aging ','home care','home health care','medical equipment providers','pharmacies','physical therapists','state unit on aging','orthopedic surgeons', " +
                                                    " 'primary care physicians','rheumatologists'  " +
    " )";
                    break;
                case "Address":
                    Query = "select pa.AddressId, pa.ProviderId, pa.Address, pa.PostalCode, pa.City, pa.State, CONVERT(varchar(10),coalesce(pa.Latitude,'0')), CONVERT(varchar(10),coalesce(pa.Longitude,'0')), coalesce(pa.AptOrSuite,'')," +
                        " at.AddressTypeName, pa.Attention,(case when IsStandard = 1 then '1' when IsStandard = 0 then '0' else '' end)  from ProviderAddress pa " +
                                " join AddressType at on pa.AddressTypeId = at.AddressTypeId where pa.ProviderId in (" + ProviderId + ")";
                    break;
                case "Phone":
                    Query = "select pp.PhoneId, pp.ProviderId, pp.PhoneNumber, pt.PhoneTypeName, pp.CreatedDate, coalesce(CONVERT(VARCHAR,pp.ModifiedDate, 120),''), Extension  from ProviderPhone pp join PhoneType pt on pp.PhoneTypeId = pt.PhoneTypeId where pp.ProviderId in (" + ProviderId + ")";
                    break;

                case "Social":
                    Query = "select ps.SocialMediaId ,ps.ProviderId, smt.SocialMediaTypeName, ps.SocialMediaLink, ps.CreatedDate " +
                            " From ProviderSocialMedia ps " +
                            " join SocialMediaType smt on ps.SocialMediaTypeId = smt.SocialMediaTypeId " +
                            " where ps.ProviderId in ( " + ProviderId + ") ";

                    break;

                case "Membership":
                    Query = " select pm.ProviderMembershipId, pm.ProviderId, m.Issuer, m.FullName, m.Abbreviation, mt.MembershipType, coalesce(pm.MembershipNumber,'') , coalesce(m.LogoPath,''), coalesce(m.MoreInfoURL,'')" +
                        " , coalesce(m.Description,'') from ProviderMembership pm join Membership  m on pm.MembershipId = m.MembershipId " +
                            "join MembershipType mt on m.MembershipTypeId = mt.MembershipTypeId where pm.ProviderId in (" + ProviderId + " )";
                    break;
                case "Region":
                    Query = "select pr.ProviderRegionId, pr.ProviderId, coalesce(rd.State,''), coalesce(rd.County,''), CONVERT(varchar(10),coalesce(rd.BoundingEast,'0')), CONVERT(varchar(10),coalesce(rd.InternalPointLon,'0')) " +
                        ", CONVERT(varchar(10),coalesce(rd.BoundingNorth,'0'))," +
                        " CONVERT(varchar(10),coalesce(rd.BoundingSouth,'0')), " +
                        " CONVERT(varchar(10),coalesce(rd.BoundingWest,'0')), CONVERT(varchar(10),coalesce(rd.InternalPointLat,'0')), rt.RegionType " +
                            "from ProviderRegion pr join RegionDefinition rd on pr.RegionDefinitionId = rd.RegionDefinitionId join RegionType rt on rd.RegionTypeId = rt.RegionTypeId where pr.ProviderId in (" + ProviderId + ")";
                    break;
                case "Profile":
                    Query = "select " +
                                "coalesce(pp.ProviderProfileId,''), coalesce(pp.ProviderId,''),  coalesce(pd.ProfileDefinitionName,''), coalesce(ppp.ProviderProfilePropertyId,''), coalesce(CONVERT(VARCHAR,pp.UntilDate, 120),'') " +
                                " , (case when pp.Approved = 1 then '1' when pp.Approved = 0 then '0' else '' end), CONVERT(varchar(10), coalesce(ppp.QuestionId,'0')) ,coalesce(q.QuestionText,''), " +
                                "case " +
                                " when ppp.PropertyBool is not null then (case when ppp.PropertyBool = 1 then 'True' else 'False' end) " +
                                "  when ppp.PropertyDateTime is not null then CONVERT(VARCHAR,ppp.PropertyDateTime, 120) " +
                                "  when ppp.PropertyDecimal is not null then convert(varchar(100),ppp.PropertyDecimal) " +
                                "  when ppp.PropertyInt is not null then convert(varchar(100),ppp.PropertyInt)  " +
                                " when ppp.PropertyLongText is not null then ppp.PropertyLongText  " +
                                " when ppp.PropertyShortText is  not null then ppp.PropertyShortText " +
                                " when ppp.PropertyMultiOption is not null then CONVERT(VARCHAR(max),ppp.PropertyMultiOption) " +
                                " else '' " +
                                " end " +
                                "from ProviderProfile pp " +
                                "join ProfileDefinition pd on pp.ProfileDefinitionId = pd.ProfileDefinitionId " +
                                "left outer join ProviderProfileProperty ppp on pp.ProviderProfileId = ppp.ProviderProfileId " +
                                "left outer join Question q on ppp.QuestionId = q.QuestionId " +
                                "where pp.ProviderId in (" + ProviderId + ")";
                    break;
            }
            return Query;
        }
    }


    public class ProviderProfilePropcls
    {

        public string ProviderId { get; set; }
        public string ProfileDefinitionName { get; set; }
        public string ProviderProfilePropertyId { get; set; }
        public string ProviderProfileId { get; set; }
        public int QuestionId { get; set; }
        public string QuestionText { get; set; }
        //public bool? PropertyBool { get; set; }
        //public int? PropertyInt { get; set; }
        //public DateTime? PropertyDateTime { get; set; }
        //public decimal? PropertyDecimal { get; set; }
        //public string PropertyShortText { get; set; }
        //public string PropertyLongText { get; set; }
        //public string PropertyMultiOption { get; set; }
        public string Answer { get; set; }
        public string Approved { get; set; }
        public string UntilDate { get; set; }
    }

    public class ProviderAddresscls
    {
        public string AddressId { get; set; }
        public string ProviderId { get; set; }
        public string Address { get; set; }
        public string PostalCode { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string AptOrSuite { get; set; }
        public string AddressTypeName { get; set; }
        public string Attention { get; set; }
        public string IsStandard { get; set; }
    }

    public class ProviderPhonecls
    {
        public string PhoneId { get; set; }
        public string ProviderId { get; set; }
        public string PhoneNumber { get; set; }
        public string PhoneTypeName { get; set; }
        public DateTime CreatedDate { get; set; }
        public string ModifiedDate { get; set; }
        public string Extension { get; set; }
    }

    public class ProviderSocialcls
    {
        public string SocialMediaId { get; set; }
        public string ProviderId { get; set; }
        public string SocialMediaType { get; set; }
        public string SocialMediaLink { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class Membershipcls
    {
        public int ProviderMembershipId { get; set; }
        public string ProviderId { get; set; }
        public string Issuer { get; set; }
        public string FullName { get; set; }
        public string Abbreviation { get; set; }
        public string MembershipType { get; set; }
        public string MembershipNumber { get; set; }
        public string LogoPath { get; set; }
        public string MoreInfoURL { get; set; }
        public string Description { get; set; }
    }


    public class Regioncls
    {
        public int ProviderRegionId { get; set; }
        public string ProviderId { get; set; }
        public string State { get; set; }
        public string County { get; set; }
        public double BoundingEast { get; set; }
        public double InternalPointLon { get; set; }
        public double BoundingNorth { get; set; }
        public double BoundingSouth { get; set; }
        public double BoundingWest { get; set; }
        public double InternalPointLat { get; set; }
        public string RegionType { get; set; }
    }




}

