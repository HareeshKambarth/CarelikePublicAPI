using Carelike.Enum;
using Carelike.Helper;
using Carelike.Models.AdminModel;
using Dapper;
using OfficeOpenXml.FormulaParsing.Excel.Functions.RefAndLookup;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;

namespace Carelike.Models.Repository
{
    public class WhitelistRepository : IDisposable
    {
        private readonly CareLikeDbEntities _db = DbContext.DbEntities();
        private readonly CarelikeThemeEntities _tDb = new CarelikeThemeEntities();
        private readonly MelissaRepository _repo = new MelissaRepository();

        #region Continue

        #region Continue Party List
        public IEnumerable<EditedParty> EditedPartyList(string searchfilter, string sortCol, string sortOrder, string userId)
        {
            var partyList = new List<EditedParty>();
            try
            {
                //var query = _db.Sp_WhitelistProvider().ToList();
                var query = new List<WhitelistProviders>();

                var param = new DynamicParameters();
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var result = conn.Query<WhitelistProviders>("Sp_WhitelistProviders", commandType: CommandType.StoredProcedure).ToList();
                    if (result.Any())
                    {
                        query = result.ToList();
                    }
                }

                var roleId = 0;
                if (HttpContext.Current.Session["RoleId"] != null)
                {
                    roleId = Convert.ToInt32(HttpContext.Current.Session["RoleId"]);
                }

                if (query.Any())
                {
                    if (roleId == (int)UserRole.Healthlink || !string.IsNullOrEmpty(userId) && (userId == "76" || userId == "75"))
                    {
                        query = query.Where(m => m.IsEscalated == false && m.Issuer.Contains("HealthLink Dimensions") && !string.IsNullOrEmpty(m.MembershipNumber)).ToList();
                    }
                    else if (roleId == (int)UserRole.MsSociety)
                    {
                        query = query.Where(m => m.IsEscalated == true && m.EditedBy.Contains("@nmss.org") && string.IsNullOrEmpty(m.MembershipNumber)).ToList();
                    }
                    else if (!string.IsNullOrEmpty(userId) && userId != "76" && userId != "75")
                    {
                        query = query.Where(m => m.IsEscalated == false).ToList();

                        var healthlink = query.Where(m => m.Issuer.Contains("HealthLink Dimensions") && !string.IsNullOrEmpty(m.MembershipNumber)).ToList();

                        query = query.Except(healthlink).ToList();
                    }
                }

                //if (query.Any() && !string.IsNullOrEmpty(userId) && (userId == "76" || userId == "75"))
                //{
                //    query = query.Where(m => m.IsEscalated == false && (m.Issuer.Contains("HealthLink Dimensions") || m.Issuer.Contains("MS Society"))).ToList();
                //}
                //if (query.Any() && !string.IsNullOrEmpty(userId) && userId != "76" && userId != "75")
                //{
                //    //query = query.Where(m => !m.Issuer.Contains("HealthLink Dimensions")).ToList();                    
                //    query = query.Where(m => !m.Issuer.Contains("HealthLink Dimensions")).ToList();
                //}

                #region Searching
                if (!string.IsNullOrEmpty(searchfilter))
                    query = query.Where(e => (!String.IsNullOrEmpty(e.DBAName) && e.DBAName.ToUpper().Contains(searchfilter.ToUpper()))
                        || (!String.IsNullOrEmpty(e.ProviderId.ToString()) && e.ProviderId.ToString().ToUpper().Contains(searchfilter.ToUpper()))
                        || (!String.IsNullOrEmpty(e.EditedBy) && e.EditedBy.ToUpper().Contains(searchfilter.ToUpper()))).ToList();
                #endregion

                #region Sorting Acs/Desc
                if (sortOrder == "asc")
                {
                    switch (sortCol)
                    {
                        case "0": /*-------Party Id-----------*/
                            query = query.OrderByDescending(e => e.ProviderId).ToList();
                            break;
                        case "1": /*-------Party Name-----------*/
                            query = query.OrderBy(e => e.DBAName).ToList();
                            break;
                        case "5": /*-------Requested Date-----------*/
                            query = query.OrderBy(e => e.RequestedDate).ToList();
                            break;
                    }
                }
                else
                {
                    switch (sortCol)
                    {
                        case "0": /*-------Party Id-----------*/
                            query = query.OrderByDescending(e => e.ProviderId).ToList();
                            break;
                        case "1": /*-------Party Name-----------*/
                            query = query.OrderByDescending(e => e.DBAName).ToList();
                            break;
                        case "5": /*-------Requested Date------*/
                            query = query.OrderByDescending(e => e.RequestedDate).ToList();
                            break;
                    }
                }
                #endregion

                foreach (var data in query)
                {
                    var providerId = data.ProviderId;
                    if (data.HasRequest == 0)
                    {
                        var count = partyList.Where(m => m.ProviderId == providerId).ToList().Count;
                        if (count == 0)
                        {
                            bool isExp = false;
                            if (data.UntilDate != null && data.UntilDate < DateTime.Now)
                            {
                                isExp = true;
                            }
                            var partyData = new EditedParty
                            {
                                ProviderId = data.ProviderId,
                                PartyName = data.DBAName,
                                EditedBy = data.EditedBy,
                                IsExpired = isExp,
                                HasRequest = data.HasRequest,
                                CreatedDate = data.RequestedDate
                            };
                            partyList.Add(partyData);
                        }
                    }
                    else
                    {
                        bool isExp = false;
                        if (data.UntilDate != null && data.UntilDate < DateTime.Now)
                        {
                            isExp = true;
                        }
                        var partyData = new EditedParty
                        {
                            ProviderId = data.ProviderId,
                            PartyName = data.DBAName,
                            EditedBy = data.EditedBy,
                            IsExpired = isExp,
                            HasRequest = data.HasRequest,
                            CreatedDate = data.RequestedDate
                        };
                        partyList.Add(partyData);
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("WhitelistRepository EditedPartyList ", ex.Message);
            }
            return partyList;
        }
        #endregion

        #region ContinueEdit
        public ContinuePartyEditList ContinueEdit(string partyId, string editedByEmail)
        {
            var editData = new ContinuePartyEditList
            {
                PartyId = partyId
            };
            try
            {
                var userId = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
                var roleId = Convert.ToInt32(HttpContext.Current.Session["RoleId"].ToString());

                var partyDetails = GetPartyDetails(partyId);
                if (partyDetails != null)
                {
                    editData.PartyName = partyDetails.ProviderName;
                    editData.RoleId = roleId;
                    editData.NpiId = partyDetails.NpiId;
                    editData.UserType = GetUserType(editedByEmail);
                    editData.IsComprehensiveCare = partyDetails.IsComprehensiveCare;
                    editData.IsPartnerInCare = partyDetails.IsPartnerInCare;
                    if (partyDetails.EmailList.Any())
                    {
                        foreach (var item in partyDetails.EmailList)
                        {
                            editData.PartyEmails += item.EmailAddress + ";";
                        }
                    }
                    if (!string.IsNullOrEmpty(editData.PartyEmails))
                        editData.PartyEmails = editData.PartyEmails.TrimEnd(';');

                    if (partyDetails.Licenses.Any())
                    {
                        foreach (var item in partyDetails.Licenses)
                        {
                            if (!string.IsNullOrEmpty(item.MembershipNumber) && item.Issuer.Contains("HealthLink Dimensions"))
                            {
                                editData.MembershipNumber = item.MembershipNumber;
                                break;
                            }
                        }
                    }
                }

                var partyEditData = new List<ContinuePartyData>();
                var hasData = new List<ContinuePartyEdit>();

                //var fieldData = _db.Tbl_EditedPartyDetails.Where(m => m.ProviderId == partyId && m.IsCommitted == false && m.IsRejected == false && m.FieldName != "Comment").Select(m => m.FieldId).Distinct().ToList();
                var fieldData = _db.Tbl_EditedPartyDetails.Where(m => m.ProviderId == partyId && m.IsCommitted == false && m.IsRejected == false).Select(m => m.FieldId).Distinct().ToList();
                foreach (var fieldItem in fieldData)
                {
                    var fieldId = fieldItem;
                    var partyData = new ContinuePartyData()
                    {
                        FieldId = fieldId
                    };

                    var partyEditList = new List<ContinuePartyEdit>();
                    var editList = _db.Tbl_EditedPartyDetails.Where(m => m.ProviderId == partyId && m.FieldId == fieldId && m.IsCommitted == false && m.IsRejected == false).ToList();
                    foreach (var editListItem in editList)
                    {
                        if (string.IsNullOrEmpty(editListItem.NewValue) && string.IsNullOrEmpty(editListItem.OldValue))
                        {

                        }
                        else
                        {
                            var eParty = new ContinuePartyEdit
                            {
                                Id = editListItem.Id,
                                FieldName = editListItem.FieldName,
                                OldValue = editListItem.OldValue,
                                NewValue = editListItem.FieldName == "PhoneNumberType" || editListItem.FieldName == "PhoneTypeId" ? editListItem.NewValue.Replace("2", "Phone").Replace("3", "Mobile").Replace("4", "Fax").Replace("5", "Intake Fax") : editListItem.NewValue,
                                IsNew = editListItem.IsNew,
                                IsToDelete = editListItem.IsToDelete,
                            };
                            partyEditList.Add(eParty);
                            hasData.Add(eParty);
                        }
                    }

                    var hasPhysicalAddress = partyEditList.Where(p => p.FieldName == "PhysicalAddress:Address" || p.FieldName == "PhysicalAddress:City" || p.FieldName == "PhysicalAddress:State" || p.FieldName == "PhysicalAddress:PostalCode" || p.FieldName == "PhysicalAddress:County" || p.FieldName == "PhysicalAddress:AptOrSuite").ToList();
                    if (hasPhysicalAddress.Any())
                    {
                        #region Physical Address                
                        var pAddressData1 = partyEditList.Where(p => p.FieldName == "PhysicalAddress:Address").FirstOrDefault();
                        if (pAddressData1 == null)
                        {
                            var eParty = new ContinuePartyEdit
                            {
                                Id = 0,
                                FieldName = "PhysicalAddress:Address",
                                OldValue = partyDetails.PAddress,
                                NewValue = partyDetails.PAddress,
                                IsNew = false,
                                IsToDelete = false,
                            };
                            partyEditList.Add(eParty);
                            hasData.Add(eParty);
                        }

                        var pCityData1 = partyEditList.Where(p => p.FieldName == "PhysicalAddress:City").FirstOrDefault();
                        if (pCityData1 == null)
                        {
                            var eParty = new ContinuePartyEdit
                            {
                                Id = 0,
                                FieldName = "PhysicalAddress:City",
                                OldValue = partyDetails.PCity,
                                NewValue = partyDetails.PCity,
                                IsNew = false,
                                IsToDelete = false,
                            };
                            partyEditList.Add(eParty);
                            hasData.Add(eParty);
                        }

                        var pStateData1 = partyEditList.Where(p => p.FieldName == "PhysicalAddress:State").FirstOrDefault();
                        if (pStateData1 == null)
                        {
                            var eParty = new ContinuePartyEdit
                            {
                                Id = 0,
                                FieldName = "PhysicalAddress:State",
                                OldValue = partyDetails.PState,
                                NewValue = partyDetails.PState,
                                IsNew = false,
                                IsToDelete = false,
                            };
                            partyEditList.Add(eParty);
                            hasData.Add(eParty);
                        }

                        var pZipdata1 = partyEditList.Where(p => p.FieldName == "PhysicalAddress:PostalCode").FirstOrDefault();
                        if (pZipdata1 == null)
                        {
                            var eParty = new ContinuePartyEdit
                            {
                                Id = 0,
                                FieldName = "PhysicalAddress:PostalCode",
                                OldValue = partyDetails.PZip,
                                NewValue = partyDetails.PZip,
                                IsNew = false,
                                IsToDelete = false,
                            };
                            partyEditList.Add(eParty);
                            hasData.Add(eParty);
                        }

                        var pCountyData1 = partyEditList.Where(p => p.FieldName == "PhysicalAddress:County").FirstOrDefault();
                        if (pCountyData1 == null)
                        {
                            var eParty = new ContinuePartyEdit
                            {
                                Id = 0,
                                FieldName = "PhysicalAddress:County",
                                OldValue = partyDetails.PCounty,
                                NewValue = partyDetails.PCounty,
                                IsNew = false,
                                IsToDelete = false,
                            };
                            partyEditList.Add(eParty);
                            hasData.Add(eParty);
                        }

                        var pSuitData1 = partyEditList.Where(p => p.FieldName == "PhysicalAddress:AptOrSuite").FirstOrDefault();
                        if (pSuitData1 == null)
                        {
                            var eParty = new ContinuePartyEdit
                            {
                                Id = 0,
                                FieldName = "PhysicalAddress:AptOrSuite",
                                OldValue = partyDetails.PSuite,
                                NewValue = partyDetails.PSuite,
                                IsNew = false,
                                IsToDelete = false,
                            };
                            partyEditList.Add(eParty);
                            hasData.Add(eParty);
                        }

                        partyEditList = partyEditList.OrderByDescending(p => p.FieldName == "PhysicalAddress:Address").ThenBy(p => p.FieldName == "PhysicalAddress:City").ThenBy(p => p.FieldName == "PhysicalAddress:State").ThenBy(p => p.FieldName == "PhysicalAddress:PostalCode").ThenBy(p => p.FieldName == "PhysicalAddress:County").ThenBy(p => p.FieldName == "PhysicalAddress:AptOrSuite").ToList();
                        #endregion
                    }

                    var hasMailingAddressAddress = partyEditList.Where(p => p.FieldName == "MailingAddress:Address" || p.FieldName == "MailingAddress:City" || p.FieldName == "MailingAddress:State" || p.FieldName == "MailingAddress:PostalCode" || p.FieldName == "MailingAddress:County" || p.FieldName == "MailingAddress:AptOrSuite").ToList();
                    if (hasMailingAddressAddress.Any())
                    {
                        #region Mailing Address                
                        var pAddressData1 = partyEditList.Where(p => p.FieldName == "MailingAddress:Address").FirstOrDefault();
                        if (pAddressData1 == null)
                        {
                            var eParty = new ContinuePartyEdit
                            {
                                Id = 0,
                                FieldName = "MailingAddress:Address",
                                OldValue = partyDetails.MAddress,
                                NewValue = partyDetails.MAddress,
                                IsNew = false,
                                IsToDelete = false,
                            };
                            partyEditList.Add(eParty);
                            hasData.Add(eParty);
                        }

                        var pCityData1 = partyEditList.Where(p => p.FieldName == "MailingAddress:City").FirstOrDefault();
                        if (pCityData1 == null)
                        {
                            var eParty = new ContinuePartyEdit
                            {
                                Id = 0,
                                FieldName = "MailingAddress:City",
                                OldValue = partyDetails.MCity,
                                NewValue = partyDetails.MCity,
                                IsNew = false,
                                IsToDelete = false,
                            };
                            partyEditList.Add(eParty);
                            hasData.Add(eParty);
                        }

                        var pStateData1 = partyEditList.Where(p => p.FieldName == "MailingAddress:State").FirstOrDefault();
                        if (pStateData1 == null)
                        {
                            var eParty = new ContinuePartyEdit
                            {
                                Id = 0,
                                FieldName = "MailingAddress:State",
                                OldValue = partyDetails.MState,
                                NewValue = partyDetails.MState,
                                IsNew = false,
                                IsToDelete = false,
                            };
                            partyEditList.Add(eParty);
                            hasData.Add(eParty);
                        }

                        var pZipdata1 = partyEditList.Where(p => p.FieldName == "MailingAddress:PostalCode").FirstOrDefault();
                        if (pZipdata1 == null)
                        {
                            var eParty = new ContinuePartyEdit
                            {
                                Id = 0,
                                FieldName = "MailingAddress:PostalCode",
                                OldValue = partyDetails.MZip,
                                NewValue = partyDetails.MZip,
                                IsNew = false,
                                IsToDelete = false,
                            };
                            partyEditList.Add(eParty);
                            hasData.Add(eParty);
                        }

                        var pCountyData1 = partyEditList.Where(p => p.FieldName == "MailingAddress:County").FirstOrDefault();
                        if (pCountyData1 == null)
                        {
                            var eParty = new ContinuePartyEdit
                            {
                                Id = 0,
                                FieldName = "MailingAddress:County",
                                OldValue = partyDetails.MCounty,
                                NewValue = partyDetails.MCounty,
                                IsNew = false,
                                IsToDelete = false,
                            };
                            partyEditList.Add(eParty);
                            hasData.Add(eParty);
                        }

                        var pSuitData1 = partyEditList.Where(p => p.FieldName == "MailingAddress:AptOrSuite").FirstOrDefault();
                        if (pSuitData1 == null)
                        {
                            var eParty = new ContinuePartyEdit
                            {
                                Id = 0,
                                FieldName = "MailingAddress:AptOrSuite",
                                OldValue = partyDetails.MSuite,
                                NewValue = partyDetails.MSuite,
                                IsNew = false,
                                IsToDelete = false,
                            };
                            partyEditList.Add(eParty);
                            hasData.Add(eParty);
                        }

                        partyEditList = partyEditList.OrderByDescending(p => p.FieldName == "MailingAddress:Address").ThenBy(p => p.FieldName == "MailingAddress:City").ThenBy(p => p.FieldName == "MailingAddress:State").ThenBy(p => p.FieldName == "MailingAddress:PostalCode").ThenBy(p => p.FieldName == "MailingAddress:County").ThenBy(p => p.FieldName == "MailingAddress:AptOrSuite").ToList();
                        #endregion
                    }

                    partyData.PartyEditList = partyEditList;
                    if (partyData.PartyEditList.Any())
                        partyEditData.Add(partyData);
                }

                //Start
                #region Not Changed Data                

                ////ProviderName
                //var pDbaName = hasData.Where(p => p.FieldName == "ProviderName").FirstOrDefault();
                //if (pDbaName == null)
                //{
                //    var existingPartyEditList1 = new List<ContinuePartyEdit>();
                //    var partyData = new ContinuePartyData()
                //    {
                //        FieldId = ""
                //    };
                //    var eParty = new ContinuePartyEdit
                //    {
                //        Id = 0,
                //        FieldName = "ProviderName",
                //        OldValue = partyDetails.ProviderName,
                //        NewValue = partyDetails.ProviderName,
                //        IsNew = false,
                //        IsToDelete = false,
                //    };
                //    existingPartyEditList1.Add(eParty);

                //    partyData.PartyEditList = existingPartyEditList1;
                //    if (partyData.PartyEditList.Any())
                //        partyEditData.Add(partyData);
                //}


                ////PhoneNumber
                //var pPhone = hasData.Where(p => p.FieldName == "PhoneNumber").FirstOrDefault();
                //if (pPhone == null)
                //{
                //    try
                //    {
                //        var existingPartyEditList1 = new List<ContinuePartyEdit>();
                //        var partyData = new ContinuePartyData()
                //        {
                //            FieldId = ""
                //        };
                //        var eParty = new ContinuePartyEdit
                //        {
                //            Id = 0,
                //            FieldName = "PhoneNumber",
                //            OldValue = partyDetails.PhoneList.FirstOrDefault().PhoneNumber,
                //            NewValue = partyDetails.PhoneList.FirstOrDefault().PhoneNumber,
                //            IsNew = false,
                //            IsToDelete = false,
                //        };
                //        existingPartyEditList1.Add(eParty);

                //        partyData.PartyEditList = existingPartyEditList1;
                //        if (partyData.PartyEditList.Any())
                //            partyEditData.Add(partyData);
                //    }
                //    catch
                //    {

                //    }
                //}

                ////Website
                //var pWebsite = hasData.Where(p => p.FieldName == "Website").FirstOrDefault();
                //if (pWebsite == null)
                //{
                //    try
                //    {
                //        var existingPartyEditList1 = new List<ContinuePartyEdit>();
                //        var partyData = new ContinuePartyData()
                //        {
                //            FieldId = ""
                //        };
                //        var eParty = new ContinuePartyEdit
                //        {
                //            Id = 0,
                //            FieldName = "Website",
                //            OldValue = partyDetails.WebsiteList.FirstOrDefault().WebsiteAddress,
                //            NewValue = partyDetails.WebsiteList.FirstOrDefault().WebsiteAddress,
                //            IsNew = false,
                //            IsToDelete = false,
                //        };
                //        existingPartyEditList1.Add(eParty);
                //        partyData.PartyEditList = existingPartyEditList1;
                //        if (partyData.PartyEditList.Any())
                //            partyEditData.Add(partyData);
                //    }
                //    catch
                //    {

                //    }
                //}

                //#region Physical Address                
                //var existingPartyEditList = new List<ContinuePartyEdit>();
                //var pAddressData = hasData.Where(p => p.FieldName == "PhysicalAddress:Address").FirstOrDefault();
                //if (pAddressData == null)
                //{
                //    var eParty = new ContinuePartyEdit
                //    {
                //        Id = 0,
                //        FieldName = "PhysicalAddress:Address",
                //        OldValue = partyDetails.PAddress,
                //        NewValue = partyDetails.PAddress,
                //        IsNew = false,
                //        IsToDelete = false,
                //    };
                //    existingPartyEditList.Add(eParty);
                //}

                //var pCityData = hasData.Where(p => p.FieldName == "PhysicalAddress:City").FirstOrDefault();
                //if (pCityData == null)
                //{
                //    var eParty = new ContinuePartyEdit
                //    {
                //        Id = 0,
                //        FieldName = "PhysicalAddress:City",
                //        OldValue = partyDetails.PCity,
                //        NewValue = partyDetails.PCity,
                //        IsNew = false,
                //        IsToDelete = false,
                //    };
                //    existingPartyEditList.Add(eParty);
                //}

                //var pStateData = hasData.Where(p => p.FieldName == "PhysicalAddress:State").FirstOrDefault();
                //if (pStateData == null)
                //{
                //    var eParty = new ContinuePartyEdit
                //    {
                //        Id = 0,
                //        FieldName = "PhysicalAddress:State",
                //        OldValue = partyDetails.PState,
                //        NewValue = partyDetails.PState,
                //        IsNew = false,
                //        IsToDelete = false,
                //    };
                //    existingPartyEditList.Add(eParty);
                //}

                //var pZipdata = hasData.Where(p => p.FieldName == "PhysicalAddress:PostalCode").FirstOrDefault();
                //if (pZipdata == null)
                //{
                //    var eParty = new ContinuePartyEdit
                //    {
                //        Id = 0,
                //        FieldName = "PhysicalAddress:PostalCode",
                //        OldValue = partyDetails.PZip,
                //        NewValue = partyDetails.PZip,
                //        IsNew = false,
                //        IsToDelete = false,
                //    };
                //    existingPartyEditList.Add(eParty);
                //}

                //var pCountyData = hasData.Where(p => p.FieldName == "PhysicalAddress:County").FirstOrDefault();
                //if (pCountyData == null)
                //{
                //    var eParty = new ContinuePartyEdit
                //    {
                //        Id = 0,
                //        FieldName = "PhysicalAddress:County",
                //        OldValue = partyDetails.PCounty,
                //        NewValue = partyDetails.PCounty,
                //        IsNew = false,
                //        IsToDelete = false,
                //    };
                //    existingPartyEditList.Add(eParty);
                //}

                //var pSuitData = hasData.Where(p => p.FieldName == "PhysicalAddress:AptOrSuite").FirstOrDefault();
                //if (pSuitData == null)
                //{
                //    var eParty = new ContinuePartyEdit
                //    {
                //        Id = 0,
                //        FieldName = "PhysicalAddress:AptOrSuite",
                //        OldValue = partyDetails.PSuite,
                //        NewValue = partyDetails.PSuite,
                //        IsNew = false,
                //        IsToDelete = false,
                //    };
                //    existingPartyEditList.Add(eParty);
                //}

                ////Add Phy Address
                //if (pAddressData == null)
                //{
                //    var partyData2 = new ContinuePartyData()
                //    {
                //        FieldId = ""
                //    };
                //    partyData2.PartyEditList = existingPartyEditList;
                //    if (partyData2.PartyEditList.Any())
                //        partyEditData.Add(partyData2);
                //}
                //#endregion

                //#region Mailing Address
                //var mexistingPartyEditList = new List<ContinuePartyEdit>();
                //var mAddressData = hasData.Where(p => p.FieldName == "MailingAddress:Address").FirstOrDefault();
                //if (mAddressData == null)
                //{
                //    var eParty = new ContinuePartyEdit
                //    {
                //        Id = 0,
                //        FieldName = "MailingAddress:Address",
                //        OldValue = partyDetails.MAddress,
                //        NewValue = partyDetails.MAddress,
                //        IsNew = false,
                //        IsToDelete = false,
                //    };
                //    mexistingPartyEditList.Add(eParty);
                //}

                //var mCityData = hasData.Where(p => p.FieldName == "MailingAddress:City").FirstOrDefault();
                //if (mCityData == null)
                //{
                //    var eParty = new ContinuePartyEdit
                //    {
                //        Id = 0,
                //        FieldName = "MailingAddress:City",
                //        OldValue = partyDetails.MCity,
                //        NewValue = partyDetails.MCity,
                //        IsNew = false,
                //        IsToDelete = false,
                //    };
                //    mexistingPartyEditList.Add(eParty);
                //}

                //var mStateData = hasData.Where(p => p.FieldName == "MailingAddress:State").FirstOrDefault();
                //if (mStateData == null)
                //{
                //    var eParty = new ContinuePartyEdit
                //    {
                //        Id = 0,
                //        FieldName = "MailingAddress:State",
                //        OldValue = partyDetails.MState,
                //        NewValue = partyDetails.MState,
                //        IsNew = false,
                //        IsToDelete = false,
                //    };
                //    mexistingPartyEditList.Add(eParty);
                //}

                //var mZipdata = hasData.Where(p => p.FieldName == "MailingAddress:PostalCode").FirstOrDefault();
                //if (mZipdata == null)
                //{
                //    var eParty = new ContinuePartyEdit
                //    {
                //        Id = 0,
                //        FieldName = "MailingAddress:PostalCode",
                //        OldValue = partyDetails.MZip,
                //        NewValue = partyDetails.MZip,
                //        IsNew = false,
                //        IsToDelete = false,
                //    };
                //    mexistingPartyEditList.Add(eParty);
                //}

                //var mCountyData = hasData.Where(p => p.FieldName == "MailingAddress:County").FirstOrDefault();
                //if (mCountyData == null)
                //{
                //    var eParty = new ContinuePartyEdit
                //    {
                //        Id = 0,
                //        FieldName = "MailingAddress:County",
                //        OldValue = partyDetails.PCounty,
                //        NewValue = partyDetails.PCounty,
                //        IsNew = false,
                //        IsToDelete = false,
                //    };
                //    mexistingPartyEditList.Add(eParty);
                //}

                //var mSuitData = hasData.Where(p => p.FieldName == "MailingAddress:AptOrSuite").FirstOrDefault();
                //if (mSuitData == null)
                //{
                //    var eParty = new ContinuePartyEdit
                //    {
                //        Id = 0,
                //        FieldName = "MailingAddress:AptOrSuite",
                //        OldValue = partyDetails.MSuite,
                //        NewValue = partyDetails.MSuite,
                //        IsNew = false,
                //        IsToDelete = false,
                //    };
                //    mexistingPartyEditList.Add(eParty);
                //}

                ////Add Mailing Address
                //if (mAddressData == null)
                //{
                //    var partyData = new ContinuePartyData()
                //    {
                //        FieldId = ""
                //    };
                //    partyData.PartyEditList = mexistingPartyEditList;
                //    if (partyData.PartyEditList.Any())
                //        partyEditData.Add(partyData);
                //}
                //#endregion                
                #endregion
                //End

                #region PartnerCare
                //Partner care
                var pIsComprehensiveCare = hasData.Where(p => p.FieldName == "IsComprehensiveCare").FirstOrDefault();
                if (pIsComprehensiveCare != null)
                {
                    editData.IsComprehensiveCare = pIsComprehensiveCare.NewValue.ToString().ToLower() == "true" ? true : false;

                    if (editData.IsComprehensiveCare == true)
                        editData.IsPartnerInCare = false;
                }

                var pIsPartnerInCare = hasData.Where(p => p.FieldName == "IsPartnerInCare").FirstOrDefault();
                if (pIsPartnerInCare != null)
                {
                    editData.IsPartnerInCare = pIsPartnerInCare.NewValue.ToString().ToLower() == "true" ? true : false;
                    if (editData.IsPartnerInCare == true)
                        editData.IsComprehensiveCare = false;
                }
                #endregion

                if (!string.IsNullOrEmpty(editData.PartyEmails))
                    editData.PartyEmails += ";" + editedByEmail;
                else
                    editData.PartyEmails = editedByEmail;

                editData.PartyEditData = partyEditData;
            }
            catch (Exception ex)
            {
                LogFile.AddException("WhitelistRepository ContinueEdit ", ex.Message);
            }
            return editData;
        }
        #endregion

        #region Continue Party Save
        public bool ContinuePartySave(string partyId, string acceptstr)
        {
            var flag = true;
            try
            {
                var userId = Convert.ToString(HttpContext.Current.Session["UserId"]);

                #region Commit
                if (!string.IsNullOrEmpty(acceptstr))
                {
                    var str = acceptstr.TrimEnd(',').Split(',');
                    foreach (var item in str)
                    {
                        var id = item;

                        _db.Database.ExecuteSqlCommand("Update Tbl_EditedPartyDetails SET IsCommitted = 1, CreatedBy = '" + userId + "' Where ProviderId = '" + partyId + "' AND FieldId = '" + id + "' AND IsCommitted = 0 AND IsRejected = 0");
                        _db.SaveChanges();

                        var data = _db.Tbl_EditedPartyDetails.Where(m => m.FieldId == id).FirstOrDefault();
                        if (data != null)
                        {
                            #region Insert New Record
                            if (data.IsNew == true)
                            {
                                #region Phone Number
                                if (data.FieldName == "PhoneNumber" || data.FieldName == "PhoneTypeId" || data.FieldName == "Extension" || data.FieldName == "PhoneNumberType")
                                {
                                    var phoneNumber = "";
                                    var phoneTypeId = 0;
                                    var extension = "";
                                    var phoneNumberData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "PhoneNumber");
                                    if (phoneNumberData != null)
                                    {
                                        phoneNumber = phoneNumberData.NewValue.Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "");
                                    }
                                    var phoneTypeData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && (m.FieldName == "PhoneTypeId" || m.FieldName == "PhoneNumberType"));
                                    if (phoneTypeData != null)
                                    {
                                        phoneTypeId = Convert.ToInt32(phoneTypeData.NewValue);
                                    }
                                    var phoneExtensionData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "Extension");
                                    if (phoneExtensionData != null)
                                    {
                                        extension = phoneExtensionData.NewValue;
                                    }

                                    var providerPhone = new ProviderPhone
                                    {
                                        PhoneId = Guid.NewGuid().ToString(),
                                        ProviderId = partyId,
                                        PhoneTypeId = phoneTypeId,
                                        PhoneNumber = phoneNumber,
                                        Extension = extension,
                                        CreatedDate = DateTime.Now
                                    };
                                    _db.ProviderPhones.Add(providerPhone);
                                    _db.SaveChanges();
                                }
                                #endregion

                                #region Email
                                if (data.FieldName == "EmailAddress")
                                {
                                    var providerEmail = new ProviderEmail
                                    {
                                        EmailId = Guid.NewGuid().ToString(),
                                        ProviderId = partyId,
                                        EmailTypeId = 1,
                                        EmailAddress = data.NewValue,
                                        CreatedDate = DateTime.Now
                                    };
                                    _db.ProviderEmails.Add(providerEmail);
                                    _db.SaveChanges();
                                }
                                #endregion

                                #region Website
                                if (data.FieldName == "Website")
                                {
                                    var providerSocialMedia = new ProviderSocialMedia
                                    {
                                        SocialMediaId = Guid.NewGuid().ToString(),
                                        ProviderId = partyId,
                                        SocialMediaTypeId = 1,
                                        SocialMediaLink = data.NewValue,
                                        CreatedDate = DateTime.Now
                                    };
                                    _db.ProviderSocialMedias.Add(providerSocialMedia);
                                    _db.SaveChanges();
                                }
                                #endregion

                                #region Mailing Address
                                if (data.FieldName == "MailingAddress:IsStandard" || data.FieldName == "MailingAddress:Address" || data.FieldName == "MailingAddress:AptOrSuite" || data.FieldName == "MailingAddress:City" || data.FieldName == "MailingAddress:State" || data.FieldName == "MailingAddress:County" || data.FieldName == "MailingAddress:PostalCode" || data.FieldName == "MailingAddress:Lattitude" || data.FieldName == "MailingAddress:Longitude")
                                {
                                    var address = "";
                                    var aptOrSuite = "";
                                    var city = "";
                                    var state = "";
                                    var postalCode = "";
                                    var county = "";
                                    double lat = (double)0.00;
                                    double lng = (double)0.00;

                                    var addressData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "MailingAddress:Address");
                                    if (addressData != null)
                                    {
                                        address = addressData.NewValue;
                                    }
                                    var aptOrSuiteData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "MailingAddress:AptOrSuite");
                                    if (aptOrSuiteData != null)
                                    {
                                        aptOrSuite = aptOrSuiteData.NewValue;
                                    }
                                    var cityData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "MailingAddress:City");
                                    if (cityData != null)
                                    {
                                        city = cityData.NewValue;
                                    }
                                    var stateData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "MailingAddress:State");
                                    if (stateData != null)
                                    {
                                        state = stateData.NewValue;
                                    }
                                    var countyData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "MailingAddress:County");
                                    if (countyData != null)
                                    {
                                        county = countyData.NewValue;
                                    }
                                    var postalCodeData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "MailingAddress:PostalCode");
                                    if (postalCodeData != null)
                                    {
                                        postalCode = postalCodeData.NewValue;
                                    }

                                    try
                                    {
                                        var latData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "MailingAddress:Lattitude");
                                        if (latData != null && !string.IsNullOrEmpty(latData.NewValue))
                                        {
                                            lat = Convert.ToDouble(latData.NewValue);
                                        }
                                        var lngData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "MailingAddress:Longitude");
                                        if (lngData != null && !string.IsNullOrEmpty(lngData.NewValue))
                                        {
                                            lng = Convert.ToDouble(lngData.NewValue);
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        LogFile.AddException("Save Mailing Lattitude & Longitude ", ex.Message);
                                    }

                                    var providerAddress = new ProviderAddress
                                    {
                                        AddressId = Guid.NewGuid().ToString(),
                                        ProviderId = partyId,
                                        AddressTypeId = 2,
                                        Attention = "",
                                        Address = address,
                                        AptOrSuite = aptOrSuite,
                                        PostalCode = postalCode,
                                        City = city,
                                        State = state,
                                        Latitude = lat,
                                        Longitude = lng,
                                        CreatedDate = DateTime.Now,
                                        County = county
                                    };
                                    _db.ProviderAddresses.Add(providerAddress);
                                    _db.SaveChanges();
                                }
                                #endregion
                            }
                            #endregion

                            #region Delete Record
                            else if (data.IsToDelete == true)
                            {
                                #region Physical Address or Mailing Address
                                if (data.FieldName == "PhysicalAddress" || data.FieldName == "MailingAddress")
                                {
                                    //var addressData = _db.ProviderAddresses.FirstOrDefault(m => m.AddressId == data.FieldId && m.ProviderId == partyId);
                                    //var addressData = new TblProviderAddress();
                                    using (var conn = CommonDataOperations.GetConnection())
                                    {
                                        try
                                        {
                                            conn.Query<TblProviderAddress>("Delete FROM ProviderAddress WHERE AddressId = '" + data.FieldId + "' ProviderId = '" + partyId + "'").FirstOrDefault();
                                        }
                                        catch { }
                                    }
                                    //if (addressData != null)
                                    //{
                                    //    _db.Entry(addressData).State = EntityState.Deleted;
                                    //    _db.SaveChanges();
                                    //}
                                }
                                #endregion

                                #region Phone Number
                                if (data.FieldName == "PhoneNumber")
                                {
                                    var phoneData = _db.ProviderPhones.FirstOrDefault(m => m.PhoneId == data.FieldId && m.ProviderId == partyId);
                                    if (phoneData != null)
                                    {
                                        _db.Entry(phoneData).State = EntityState.Deleted;
                                        _db.SaveChanges();
                                    }
                                }
                                #endregion

                                #region Email
                                if (data.FieldName == "EmailAddress")
                                {
                                    var emailData = _db.ProviderEmails.FirstOrDefault(m => m.EmailId == data.FieldId && m.ProviderId == partyId);
                                    if (emailData != null)
                                    {
                                        _db.Entry(emailData).State = EntityState.Deleted;
                                        _db.SaveChanges();
                                    }
                                }
                                #endregion

                                #region Website
                                if (data.FieldName == "Website")
                                {
                                    var socialMediaData = _db.ProviderSocialMedias.FirstOrDefault(m => m.SocialMediaId == data.FieldId && m.ProviderId == partyId);
                                    if (socialMediaData != null)
                                    {
                                        _db.Entry(socialMediaData).State = EntityState.Deleted;
                                        _db.SaveChanges();
                                    }
                                }
                                #endregion
                            }
                            #endregion

                            #region Update Existing Record
                            else
                            {
                                #region ProviderName or UntillDate
                                if (data.FieldName == "ProviderName" || data.FieldName == "UntillDate")
                                {
                                    var providerData = _db.Providers.FirstOrDefault(m => m.ProviderId == partyId);
                                    if (providerData != null)
                                    {
                                        if (data.FieldName == "ProviderName")
                                        {
                                            providerData.DBAName = data.NewValue;
                                        }
                                        //if (data.FieldName == "UntillDate")
                                        //{
                                        //    providerData.UntilDate = Convert.ToDateTime(data.NewValue);
                                        //}
                                        _db.Entry(providerData).State = EntityState.Modified;
                                        _db.SaveChanges();
                                    }
                                }
                                #endregion

                                #region Effective Date
                                if (data.FieldName == "EffectiveDate")
                                {

                                }
                                #endregion

                                #region Phy. Address
                                if (data.FieldName == "PhysicalAddress:Address" || data.FieldName == "PhysicalAddress:AptOrSuite" || data.FieldName == "PhysicalAddress:City" || data.FieldName == "PhysicalAddress:State" || data.FieldName == "PhysicalAddress:County" || data.FieldName == "PhysicalAddress:PostalCode" || data.FieldName == "PhysicalAddress:Lattitude" || data.FieldName == "PhysicalAddress:Longitude" || data.FieldName == "PhysicalAddress:IsStandard")
                                {
                                    var addressId = data.FieldId;
                                    //var addressData = _db.ProviderAddresses.FirstOrDefault(m => m.AddressId == addressId);
                                    var addressData = new TblProviderAddress();
                                    using (var conn = CommonDataOperations.GetConnection())
                                    {
                                        addressData = conn.Query<TblProviderAddress>("Select * FROM ProviderAddress WHERE AddressId = '" + addressId + "'").FirstOrDefault();
                                    }
                                    if (addressData != null)
                                    {
                                        string updateAddress = "";
                                        var addData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "PhysicalAddress:Address");
                                        if (addData != null)
                                        {
                                            addressData.Address = addData.NewValue;
                                            updateAddress += " Address = '" + addData.NewValue + "',";
                                        }
                                        var aptOrSuiteData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "PhysicalAddress:AptOrSuite");
                                        if (aptOrSuiteData != null)
                                        {
                                            addressData.AptOrSuite = aptOrSuiteData.NewValue;
                                            updateAddress += " AptOrSuite = '" + aptOrSuiteData.NewValue + "',";
                                        }
                                        var cityData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "PhysicalAddress:City");
                                        if (cityData != null)
                                        {
                                            addressData.City = cityData.NewValue;
                                            updateAddress += " City = '" + cityData.NewValue + "',";
                                        }
                                        var stateData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "PhysicalAddress:State");
                                        if (stateData != null)
                                        {
                                            addressData.State = stateData.NewValue;
                                            updateAddress += " State = '" + stateData.NewValue + "',";
                                        }
                                        var countyData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "PhysicalAddress:County");
                                        if (countyData != null)
                                        {
                                            addressData.County = countyData.NewValue;
                                            updateAddress += " County = '" + countyData.NewValue + "',";
                                        }
                                        var postalData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "PhysicalAddress:PostalCode");
                                        if (postalData != null)
                                        {
                                            addressData.PostalCode = postalData.NewValue;
                                            updateAddress += " PostalCode = '" + postalData.NewValue + "',";
                                        }
                                        //var latData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "PhysicalAddress:Lattitude");
                                        //if (latData != null && !string.IsNullOrEmpty(latData.NewValue))
                                        //{
                                        //    addressData.Latitude = Convert.ToDouble(latData.NewValue);
                                        //}
                                        //var lngData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "PhysicalAddress:Longitude");
                                        //if (lngData != null && !string.IsNullOrEmpty(lngData.NewValue))
                                        //{
                                        //    addressData.Longitude = Convert.ToDouble(lngData.NewValue);
                                        //}
                                        if (!string.IsNullOrEmpty(updateAddress))
                                        {
                                            updateAddress = updateAddress.TrimEnd(',');
                                            using (var conn = CommonDataOperations.GetConnection())
                                            {
                                                conn.Query<TblProviderAddress>("Update ProviderAddress set " + updateAddress + " WHERE AddressId = '" + addressId + "'").FirstOrDefault();
                                            }
                                        }
                                        //_db.Entry(addressData).State = EntityState.Modified;
                                        //_db.SaveChanges();
                                    }
                                }
                                #endregion

                                #region Mailing Address
                                if (data.FieldName == "MailingAddress:Address" || data.FieldName == "MailingAddress:AptOrSuite" || data.FieldName == "MailingAddress:City" || data.FieldName == "MailingAddress:State" || data.FieldName == "MailingAddress:County" || data.FieldName == "MailingAddress:PostalCode" || data.FieldName == "MailingAddress:Lattitude" || data.FieldName == "MailingAddress:Longitude" || data.FieldName == "MailingAddress:IsStandard")
                                {
                                    var addressId = data.FieldId;
                                    //var addressData = _db.ProviderAddresses.FirstOrDefault(m => m.AddressId == addressId);
                                    var addressData = new TblProviderAddress();
                                    using (var conn = CommonDataOperations.GetConnection())
                                    {
                                        addressData = conn.Query<TblProviderAddress>("Select * FROM ProviderAddress WHERE AddressId = '" + addressId + "'").FirstOrDefault();
                                    }
                                    if (addressData != null)
                                    {
                                        string updateAddress = "";
                                        var addData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "MailingAddress:Address");
                                        if (addData != null)
                                        {
                                            addressData.Address = addData.NewValue;
                                            updateAddress += " Address = '" + addData.NewValue + "',";
                                        }
                                        var aptOrSuiteData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "MailingAddress:AptOrSuite");
                                        if (aptOrSuiteData != null)
                                        {
                                            addressData.AptOrSuite = aptOrSuiteData.NewValue;
                                            updateAddress += " AptOrSuite = '" + aptOrSuiteData.NewValue + "',";
                                        }
                                        var cityData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "MailingAddress:City");
                                        if (cityData != null)
                                        {
                                            addressData.City = cityData.NewValue;
                                            updateAddress += " City = '" + cityData.NewValue + "',";
                                        }
                                        var stateData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "MailingAddress:State");
                                        if (stateData != null)
                                        {
                                            addressData.State = stateData.NewValue;
                                            updateAddress += " State = '" + stateData.NewValue + "',";
                                        }
                                        var countyData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "MailingAddress:County");
                                        if (countyData != null)
                                        {
                                            addressData.County = countyData.NewValue;
                                            updateAddress += " County = '" + countyData.NewValue + "',";
                                        }
                                        var postalData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "MailingAddress:PostalCode");
                                        if (postalData != null)
                                        {
                                            addressData.PostalCode = postalData.NewValue;
                                            updateAddress += " PostalCode = '" + postalData.NewValue + "',";
                                        }
                                        //var latData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "MailingAddress:Lattitude");
                                        //if (latData != null && !string.IsNullOrEmpty(latData.NewValue))
                                        //{
                                        //    addressData.Latitude = Convert.ToDouble(latData.NewValue);
                                        //}
                                        //var lngData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "MailingAddress:Longitude");
                                        //if (lngData != null && !string.IsNullOrEmpty(lngData.NewValue))
                                        //{
                                        //    addressData.Longitude = Convert.ToDouble(lngData.NewValue);
                                        //}
                                        //_db.Entry(addressData).State = EntityState.Modified;
                                        //_db.SaveChanges();
                                        if (!string.IsNullOrEmpty(updateAddress))
                                        {
                                            updateAddress = updateAddress.TrimEnd(',');
                                            using (var conn = CommonDataOperations.GetConnection())
                                            {
                                                conn.Query<TblProviderAddress>("Update ProviderAddress set " + updateAddress + " WHERE AddressId = '" + addressId + "'").FirstOrDefault();
                                            }
                                        }
                                    }
                                }
                                #endregion

                                #region Phone
                                if (data.FieldName == "PhoneNumber" || data.FieldName == "PhoneTypeId" || data.FieldName == "Extension" || data.FieldName == "PhoneNumberType")
                                {
                                    var phoneNumber = "";
                                    var phoneTypeId = 0;
                                    var extension = "";
                                    var phoneNumberData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "PhoneNumber");
                                    if (phoneNumberData != null)
                                    {
                                        phoneNumber = phoneNumberData.NewValue.Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "");
                                    }
                                    var phoneTypeData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "PhoneTypeId");
                                    if (phoneTypeData != null)
                                    {
                                        phoneTypeId = Convert.ToInt32(phoneTypeData.NewValue);
                                    }
                                    var phoneExtensionData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "Extension");
                                    if (phoneExtensionData != null)
                                    {
                                        extension = phoneExtensionData.NewValue;
                                    }

                                    var phoneId = data.FieldId;
                                    var phoneData = _db.ProviderPhones.FirstOrDefault(m => m.PhoneId == phoneId);
                                    if (phoneData != null)
                                    {
                                        phoneData.PhoneNumber = phoneNumber;
                                        phoneData.PhoneTypeId = phoneTypeId;
                                        phoneData.Extension = extension;
                                        _db.Entry(phoneData).State = EntityState.Modified;
                                        _db.SaveChanges();
                                    }
                                }
                                #endregion

                                #region Email
                                if (data.FieldName == "EmailAddress")
                                {
                                    var emailId = data.FieldId;
                                    var emailData = _db.ProviderEmails.FirstOrDefault(m => m.EmailId == emailId);
                                    if (emailData != null)
                                    {
                                        emailData.EmailAddress = data.NewValue;
                                        _db.Entry(emailData).State = EntityState.Modified;
                                        _db.SaveChanges();
                                    }
                                }
                                #endregion

                                #region Website
                                if (data.FieldName == "Website")
                                {
                                    var socialMediaId = data.FieldId;
                                    var socialData = _db.ProviderSocialMedias.FirstOrDefault(m => m.SocialMediaId == socialMediaId);
                                    if (socialData != null)
                                    {
                                        socialData.SocialMediaLink = data.NewValue;
                                        _db.Entry(socialData).State = EntityState.Modified;
                                        _db.SaveChanges();
                                    }
                                }
                                #endregion
                            }
                            #endregion
                        }
                    }

                    _db.UpdateStaticTable(partyId);
                    _db.SaveChanges();
                }
                #endregion

                _db.Database.ExecuteSqlCommand("Delete From Tbl_EditedPartyDetails Where ProviderId = '" + partyId + "' AND IsCommitted = 0 AND IsRejected = 0");
                _db.SaveChanges();
            }
            catch (Exception ex)
            {
                LogFile.AddException("WhitelistRepository ContinuePartySave ", ex.Message);
                flag = false;
            }
            return flag;
        }

        public bool ContinuePartySaveOrReject(string partyId, string acceptstr, string rejectstr)
        {
            var flag = true;
            try
            {
                var userId = Convert.ToString(HttpContext.Current.Session["UserId"]);

                #region Commit
                if (!string.IsNullOrEmpty(acceptstr))
                {
                    var str = acceptstr.TrimEnd(',').Split(',');
                    foreach (var item in str)
                    {
                        var id = item;
                        var data = _db.Tbl_EditedPartyDetails.Where(m => m.FieldId == id).FirstOrDefault();
                        if (data != null)
                        {
                            #region Insert New Record
                            if (data.IsNew == true)
                            {
                                #region Phone Number
                                if (data.FieldName == "PhoneNumber" || data.FieldName == "PhoneTypeId" || data.FieldName == "Extension" || data.FieldName == "PhoneNumberType")
                                {
                                    var phoneNumber = "";
                                    var phoneTypeId = 0;
                                    var extension = "";
                                    var phoneNumberData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "PhoneNumber");
                                    if (phoneNumberData != null)
                                    {
                                        phoneNumber = phoneNumberData.NewValue.Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "");
                                    }
                                    var phoneTypeData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && (m.FieldName == "PhoneTypeId" || m.FieldName == "PhoneNumberType"));
                                    if (phoneTypeData != null)
                                    {
                                        phoneTypeId = Convert.ToInt32(phoneTypeData.NewValue);
                                    }
                                    var phoneExtensionData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "Extension");
                                    if (phoneExtensionData != null)
                                    {
                                        extension = phoneExtensionData.NewValue;
                                    }

                                    var providerPhone = new ProviderPhone
                                    {
                                        PhoneId = Guid.NewGuid().ToString(),
                                        ProviderId = partyId,
                                        PhoneTypeId = phoneTypeId,
                                        PhoneNumber = phoneNumber,
                                        Extension = extension,
                                        CreatedDate = DateTime.Now
                                    };
                                    _db.ProviderPhones.Add(providerPhone);
                                    _db.SaveChanges();
                                }
                                #endregion

                                #region Email
                                if (data.FieldName == "EmailAddress")
                                {
                                    var providerEmail = new ProviderEmail
                                    {
                                        EmailId = Guid.NewGuid().ToString(),
                                        ProviderId = partyId,
                                        EmailTypeId = 1,
                                        EmailAddress = data.NewValue,
                                        CreatedDate = DateTime.Now
                                    };
                                    _db.ProviderEmails.Add(providerEmail);
                                    _db.SaveChanges();
                                }
                                #endregion

                                #region Website
                                if (data.FieldName == "Website")
                                {
                                    var providerSocialMedia = new ProviderSocialMedia
                                    {
                                        SocialMediaId = Guid.NewGuid().ToString(),
                                        ProviderId = partyId,
                                        SocialMediaTypeId = 1,
                                        SocialMediaLink = data.NewValue,
                                        CreatedDate = DateTime.Now
                                    };
                                    _db.ProviderSocialMedias.Add(providerSocialMedia);
                                    _db.SaveChanges();
                                }
                                #endregion

                                #region Physical Address
                                if (data.FieldName == "PhysicalAddress:IsStandard" || data.FieldName == "PhysicalAddress:Address" || data.FieldName == "PhysicalAddress:AptOrSuite" || data.FieldName == "PhysicalAddress:City" || data.FieldName == "PhysicalAddress:State" || data.FieldName == "PhysicalAddress:County" || data.FieldName == "PhysicalAddress:PostalCode" || data.FieldName == "PhysicalAddress:Lattitude" || data.FieldName == "PhysicalAddress:Longitude")
                                {
                                    var address = "";
                                    var aptOrSuite = "";
                                    var city = "";
                                    var state = "";
                                    var postalCode = "";
                                    var county = "";
                                    double lat = (double)0.00;
                                    double lng = (double)0.00;

                                    var addressData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "PhysicalAddress:Address");
                                    if (addressData != null)
                                    {
                                        address = addressData.NewValue;
                                    }
                                    var aptOrSuiteData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "PhysicalAddress:AptOrSuite");
                                    if (aptOrSuiteData != null)
                                    {
                                        aptOrSuite = aptOrSuiteData.NewValue;
                                    }
                                    var cityData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "PhysicalAddress:City");
                                    if (cityData != null)
                                    {
                                        city = cityData.NewValue;
                                    }
                                    var stateData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "PhysicalAddress:State");
                                    if (stateData != null)
                                    {
                                        state = stateData.NewValue;
                                    }
                                    var countyData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "PhysicalAddress:County");
                                    if (countyData != null)
                                    {
                                        county = countyData.NewValue;
                                    }
                                    var postalCodeData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "PhysicalAddress:PostalCode");
                                    if (postalCodeData != null)
                                    {
                                        postalCode = postalCodeData.NewValue;
                                    }

                                    //try
                                    //{
                                    //    var latData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "PhysicalAddress:Lattitude");
                                    //    if (latData != null && !string.IsNullOrEmpty(latData.NewValue))
                                    //    {
                                    //        lat = Convert.ToDouble(latData.NewValue);
                                    //    }
                                    //    var lngData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "PhysicalAddress:Longitude");
                                    //    if (lngData != null && !string.IsNullOrEmpty(lngData.NewValue))
                                    //    {
                                    //        lng = Convert.ToDouble(lngData.NewValue);
                                    //    }
                                    //}
                                    //catch (Exception ex)
                                    //{
                                    //    LogFile.AddException("Save Mailing Lattitude & Longitude ", ex.Message);
                                    //}

                                    var providerAddress = new ProviderAddress
                                    {
                                        AddressId = Guid.NewGuid().ToString(),
                                        ProviderId = partyId,
                                        AddressTypeId = 1,
                                        Attention = "",
                                        Address = address,
                                        AptOrSuite = aptOrSuite,
                                        PostalCode = postalCode,
                                        City = city,
                                        State = state,
                                        Latitude = lat,
                                        Longitude = lng,
                                        CreatedDate = DateTime.Now,
                                        County = county
                                    };
                                    _db.ProviderAddresses.Add(providerAddress);
                                    _db.SaveChanges();
                                    _repo.UpdateAddressLatLongFromMelissa(providerAddress.AddressId);
                                }
                                #endregion

                                #region Mailing Address
                                if (data.FieldName == "MailingAddress:IsStandard" || data.FieldName == "MailingAddress:Address" || data.FieldName == "MailingAddress:AptOrSuite" || data.FieldName == "MailingAddress:City" || data.FieldName == "MailingAddress:State" || data.FieldName == "MailingAddress:County" || data.FieldName == "MailingAddress:PostalCode" || data.FieldName == "MailingAddress:Lattitude" || data.FieldName == "MailingAddress:Longitude")
                                {
                                    var address = "";
                                    var aptOrSuite = "";
                                    var city = "";
                                    var state = "";
                                    var postalCode = "";
                                    var county = "";
                                    double lat = (double)0.00;
                                    double lng = (double)0.00;

                                    var addressData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "MailingAddress:Address");
                                    if (addressData != null)
                                    {
                                        address = addressData.NewValue;
                                    }
                                    var aptOrSuiteData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "MailingAddress:AptOrSuite");
                                    if (aptOrSuiteData != null)
                                    {
                                        aptOrSuite = aptOrSuiteData.NewValue;
                                    }
                                    var cityData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "MailingAddress:City");
                                    if (cityData != null)
                                    {
                                        city = cityData.NewValue;
                                    }
                                    var stateData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "MailingAddress:State");
                                    if (stateData != null)
                                    {
                                        state = stateData.NewValue;
                                    }
                                    var countyData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "MailingAddress:County");
                                    if (countyData != null)
                                    {
                                        county = countyData.NewValue;
                                    }
                                    var postalCodeData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "MailingAddress:PostalCode");
                                    if (postalCodeData != null)
                                    {
                                        postalCode = postalCodeData.NewValue;
                                    }

                                    //try
                                    //{
                                    //    var latData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "MailingAddress:Lattitude");
                                    //    if (latData != null && !string.IsNullOrEmpty(latData.NewValue))
                                    //    {
                                    //        lat = Convert.ToDouble(latData.NewValue);
                                    //    }
                                    //    var lngData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "MailingAddress:Longitude");
                                    //    if (lngData != null && !string.IsNullOrEmpty(lngData.NewValue))
                                    //    {
                                    //        lng = Convert.ToDouble(lngData.NewValue);
                                    //    }
                                    //}
                                    //catch (Exception ex)
                                    //{
                                    //    LogFile.AddException("Save Mailing Lattitude & Longitude ", ex.Message);
                                    //}

                                    var providerAddress = new ProviderAddress
                                    {
                                        AddressId = Guid.NewGuid().ToString(),
                                        ProviderId = partyId,
                                        AddressTypeId = 2,
                                        Attention = "",
                                        Address = address,
                                        AptOrSuite = aptOrSuite,
                                        PostalCode = postalCode,
                                        City = city,
                                        State = state,
                                        Latitude = lat,
                                        Longitude = lng,
                                        CreatedDate = DateTime.Now,
                                        County = county
                                    };
                                    _db.ProviderAddresses.Add(providerAddress);
                                    _db.SaveChanges();
                                    _repo.UpdateAddressLatLongFromMelissa(providerAddress.AddressId);
                                }
                                #endregion

                                #region Partner In Care
                                if (data.FieldName == "IsPartnerInCare")
                                {
                                    //var providerEmail = new ProviderEmail
                                    //{
                                    //    EmailId = Guid.NewGuid().ToString(),
                                    //    ProviderId = partyId,
                                    //    EmailTypeId = 1,
                                    //    EmailAddress = data.NewValue,
                                    //    CreatedDate = DateTime.Now
                                    //};
                                    //_db.ProviderEmails.Add(providerEmail);
                                    //_db.SaveChanges();
                                }
                                #endregion

                                #region Comprehensive Care
                                if (data.FieldName == "IsComprehensiveCare")
                                {
                                    //var providerEmail = new ProviderEmail
                                    //{
                                    //    EmailId = Guid.NewGuid().ToString(),
                                    //    ProviderId = partyId,
                                    //    EmailTypeId = 1,
                                    //    EmailAddress = data.NewValue,
                                    //    CreatedDate = DateTime.Now
                                    //};
                                    //_db.ProviderEmails.Add(providerEmail);
                                    //_db.SaveChanges();
                                }
                                #endregion
                            }
                            #endregion

                            #region Delete Record
                            else if (data.IsToDelete == true)
                            {
                                #region Physical Address or Mailing Address
                                if (data.FieldName == "PhysicalAddress" || data.FieldName == "MailingAddress")
                                {
                                    //var addressData = _db.ProviderAddresses.FirstOrDefault(m => m.AddressId == data.FieldId && m.ProviderId == partyId);
                                    var addressData = new TblProviderAddress();
                                    using (var conn = CommonDataOperations.GetConnection())
                                    {
                                        try
                                        {
                                            conn.Query("Delete FROM ProviderAddress WHERE AddressId = '" + data.FieldId + "' ProviderId = '" + partyId + "'");
                                        }
                                        catch { }
                                    }
                                }
                                #endregion

                                #region Phone Number
                                if (data.FieldName == "PhoneNumber")
                                {
                                    var phoneData = _db.ProviderPhones.FirstOrDefault(m => m.PhoneId == data.FieldId && m.ProviderId == partyId);
                                    if (phoneData != null)
                                    {
                                        _db.Entry(phoneData).State = EntityState.Deleted;
                                        _db.SaveChanges();
                                    }
                                }
                                #endregion

                                #region Email
                                if (data.FieldName == "EmailAddress")
                                {
                                    var emailData = _db.ProviderEmails.FirstOrDefault(m => m.EmailId == data.FieldId && m.ProviderId == partyId);
                                    if (emailData != null)
                                    {
                                        _db.Entry(emailData).State = EntityState.Deleted;
                                        _db.SaveChanges();
                                    }
                                }
                                #endregion

                                #region Website
                                if (data.FieldName == "Website")
                                {
                                    var socialMediaData = _db.ProviderSocialMedias.FirstOrDefault(m => m.SocialMediaId == data.FieldId && m.ProviderId == partyId);
                                    if (socialMediaData != null)
                                    {
                                        _db.Entry(socialMediaData).State = EntityState.Deleted;
                                        _db.SaveChanges();
                                    }
                                }
                                #endregion
                            }
                            #endregion

                            #region Update Existing Record
                            else
                            {
                                #region ProviderName or UntillDate
                                if (data.FieldName == "ProviderName")
                                {
                                    var providerData = _db.Providers.FirstOrDefault(m => m.ProviderId == partyId);
                                    if (providerData != null)
                                    {
                                        if (data.FieldName == "ProviderName")
                                        {
                                            providerData.DBAName = data.NewValue;
                                        }
                                        _db.Entry(providerData).State = EntityState.Modified;
                                        _db.SaveChanges();
                                    }
                                }
                                #endregion

                                #region Physical Address
                                if (data.FieldName == "PhysicalAddress:Address" || data.FieldName == "PhysicalAddress:AptOrSuite" || data.FieldName == "PhysicalAddress:City" || data.FieldName == "PhysicalAddress:State" || data.FieldName == "PhysicalAddress:County" || data.FieldName == "PhysicalAddress:PostalCode" || data.FieldName == "PhysicalAddress:Lattitude" || data.FieldName == "PhysicalAddress:Longitude" || data.FieldName == "PhysicalAddress:IsStandard")
                                {
                                    var addressId = data.FieldId;
                                    //var addressData = _db.ProviderAddresses.FirstOrDefault(m => m.AddressId == addressId);
                                    var addressData = new TblProviderAddress();
                                    addressData = _repo.GetProviderAddressDetail(addressId);
                                    
                                    if (addressData != null)
                                    {
                                        string updateAddress = "";
                                        var addData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "PhysicalAddress:Address");
                                        if (addData != null)
                                        {
                                            addressData.Address = addData.NewValue;
                                            updateAddress += " Address = '" + addData.NewValue + "',";
                                        }
                                        var aptOrSuiteData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "PhysicalAddress:AptOrSuite");
                                        if (aptOrSuiteData != null)
                                        {
                                            addressData.AptOrSuite = aptOrSuiteData.NewValue;
                                            updateAddress += " AptOrSuite = '" + aptOrSuiteData.NewValue + "',";
                                        }
                                        var cityData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "PhysicalAddress:City");
                                        if (cityData != null)
                                        {
                                            addressData.City = cityData.NewValue;
                                            updateAddress += " City = '" + cityData.NewValue + "',";
                                        }
                                        var stateData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "PhysicalAddress:State");
                                        if (stateData != null)
                                        {
                                            addressData.State = stateData.NewValue;
                                            updateAddress += " State = '" + stateData.NewValue + "',";
                                        }
                                        var countyData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "PhysicalAddress:County");
                                        if (countyData != null)
                                        {
                                            addressData.County = countyData.NewValue;
                                            updateAddress += " County = '" + countyData.NewValue + "',";
                                        }
                                        var postalData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "PhysicalAddress:PostalCode");
                                        if (postalData != null)
                                        {
                                            addressData.PostalCode = postalData.NewValue;
                                            updateAddress += " PostalCode = '" + postalData.NewValue + "',";
                                        }
                                        //var latData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "PhysicalAddress:Lattitude");
                                        //if (latData != null && !string.IsNullOrEmpty(latData.NewValue))
                                        //{
                                        //    addressData.Latitude = Convert.ToDouble(latData.NewValue);
                                        //}
                                        //var lngData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "PhysicalAddress:Longitude");
                                        //if (lngData != null && !string.IsNullOrEmpty(lngData.NewValue))
                                        //{
                                        //    addressData.Longitude = Convert.ToDouble(lngData.NewValue);
                                        //}
                                        //_db.Entry(addressData).State = EntityState.Modified;
                                        //_db.SaveChanges();

                                        if (!string.IsNullOrEmpty(updateAddress))
                                        {
                                            updateAddress = updateAddress.TrimEnd(',');
                                            using (var conn = CommonDataOperations.GetConnection())
                                            {
                                                //conn.Query<TblProviderAddress>("Update ProviderAddress set " + updateAddress + " WHERE AddressId = '" + addressId + "'").FirstOrDefault();
                                                conn.Query("Update ProviderAddress set " + updateAddress + " WHERE AddressId = '" + addressId + "'");
                                                _repo.UpdateAddressLatLongFromMelissa(addressId);
                                            }
                                        }
                                    }
                                }
                                #endregion

                                #region Mailing Address
                                if (data.FieldName == "MailingAddress:Address" || data.FieldName == "MailingAddress:AptOrSuite" || data.FieldName == "MailingAddress:City" || data.FieldName == "MailingAddress:State" || data.FieldName == "MailingAddress:County" || data.FieldName == "MailingAddress:PostalCode" || data.FieldName == "MailingAddress:Lattitude" || data.FieldName == "MailingAddress:Longitude" || data.FieldName == "MailingAddress:IsStandard")
                                {
                                    var addressId = data.FieldId;
                                    //var addressData = _db.ProviderAddresses.FirstOrDefault(m => m.AddressId == addressId);
                                    var addressData = new TblProviderAddress();
                                    addressData = _repo.GetProviderAddressDetail(addressId);
                                    if (addressData != null)
                                    {
                                        string updateAddress = "";
                                        var addData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "MailingAddress:Address");
                                        if (addData != null)
                                        {
                                            addressData.Address = addData.NewValue;
                                            updateAddress += " Address = '" + addData.NewValue + "',";
                                        }
                                        var aptOrSuiteData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "MailingAddress:AptOrSuite");
                                        if (aptOrSuiteData != null)
                                        {
                                            addressData.AptOrSuite = aptOrSuiteData.NewValue;
                                            updateAddress += " AptOrSuite = '" + aptOrSuiteData.NewValue + "',";
                                        }
                                        var cityData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "MailingAddress:City");
                                        if (cityData != null)
                                        {
                                            addressData.City = cityData.NewValue;
                                            updateAddress += " City = '" + cityData.NewValue + "',";
                                        }
                                        var stateData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "MailingAddress:State");
                                        if (stateData != null)
                                        {
                                            addressData.State = stateData.NewValue;
                                            updateAddress += " State = '" + stateData.NewValue + "',";
                                        }
                                        var countyData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "MailingAddress:County");
                                        if (countyData != null)
                                        {
                                            addressData.County = countyData.NewValue;
                                            updateAddress += " County = '" + countyData.NewValue + "',";
                                        }
                                        var postalData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "MailingAddress:PostalCode");
                                        if (postalData != null)
                                        {
                                            addressData.PostalCode = postalData.NewValue;
                                            updateAddress += " PostalCode = '" + postalData.NewValue + "',";
                                        }
                                        //var latData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "MailingAddress:Lattitude");
                                        //if (latData != null && !string.IsNullOrEmpty(latData.NewValue))
                                        //{
                                        //    addressData.Latitude = Convert.ToDouble(latData.NewValue);
                                        //}
                                        //var lngData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "MailingAddress:Longitude");
                                        //if (lngData != null && !string.IsNullOrEmpty(lngData.NewValue))
                                        //{
                                        //    addressData.Longitude = Convert.ToDouble(lngData.NewValue);
                                        //}
                                        //_db.Entry(addressData).State = EntityState.Modified;
                                        //_db.SaveChanges();
                                        if (!string.IsNullOrEmpty(updateAddress))
                                        {
                                            updateAddress = updateAddress.TrimEnd(',');
                                            using (var conn = CommonDataOperations.GetConnection())
                                            {
                                                //conn.Query<TblProviderAddress>("Update ProviderAddress set " + updateAddress + " WHERE AddressId = '" + addressId + "'").FirstOrDefault();
                                                conn.Query("Update ProviderAddress set " + updateAddress + " WHERE AddressId = '" + addressId + "'");
                                                _repo.UpdateAddressLatLongFromMelissa(addressId);
                                            }
                                        }
                                    }
                                }
                                #endregion

                                #region Phone
                                if (data.FieldName == "PhoneNumber" || data.FieldName == "PhoneTypeId" || data.FieldName == "Extension" || data.FieldName == "PhoneNumberType")
                                {
                                    var phoneNumber = "";
                                    var phoneTypeId = 0;
                                    var extension = "";
                                    var phoneNumberData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "PhoneNumber");
                                    if (phoneNumberData != null)
                                    {
                                        phoneNumber = phoneNumberData.NewValue.Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "");
                                    }
                                    var phoneTypeData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "PhoneTypeId");
                                    if (phoneTypeData != null)
                                    {
                                        phoneTypeId = Convert.ToInt32(phoneTypeData.NewValue);
                                    }
                                    var phoneExtensionData = _db.Tbl_EditedPartyDetails.FirstOrDefault(m => m.FieldId == id && m.FieldName == "Extension");
                                    if (phoneExtensionData != null)
                                    {
                                        extension = phoneExtensionData.NewValue;
                                    }

                                    var phoneId = data.FieldId;
                                    var phoneData = _db.ProviderPhones.FirstOrDefault(m => m.PhoneId == phoneId);
                                    if (phoneData != null)
                                    {
                                        var phUpdateCount = 0;
                                        if (!string.IsNullOrEmpty(phoneNumber))
                                        {
                                            phoneData.PhoneNumber = phoneNumber;
                                            phUpdateCount++;
                                        }
                                        if (phoneTypeId != 0)
                                        {
                                            phoneData.PhoneTypeId = phoneTypeId;
                                            phUpdateCount++;
                                        }
                                        if (!string.IsNullOrEmpty(extension))
                                        {
                                            phoneData.Extension = extension;
                                            phUpdateCount++;
                                        }
                                        if (phUpdateCount != 0)
                                        {
                                            _db.Entry(phoneData).State = EntityState.Modified;
                                            _db.SaveChanges();
                                        }
                                    }
                                }
                                #endregion

                                #region Email
                                if (data.FieldName == "EmailAddress")
                                {
                                    var emailId = data.FieldId;
                                    var emailData = _db.ProviderEmails.FirstOrDefault(m => m.EmailId == emailId);
                                    if (emailData != null)
                                    {
                                        emailData.EmailAddress = data.NewValue;
                                        _db.Entry(emailData).State = EntityState.Modified;
                                        _db.SaveChanges();
                                    }
                                }
                                #endregion

                                #region Website
                                if (data.FieldName == "Website")
                                {
                                    var socialMediaId = data.FieldId;
                                    var socialData = _db.ProviderSocialMedias.FirstOrDefault(m => m.SocialMediaId == socialMediaId);
                                    if (socialData != null)
                                    {
                                        socialData.SocialMediaLink = data.NewValue;
                                        _db.Entry(socialData).State = EntityState.Modified;
                                        _db.SaveChanges();
                                    }
                                }
                                #endregion

                                #region Partner In Care and Comprehensive Care
                                if (data.FieldName == "IsComprehensiveCare")
                                {
                                    bool isUpdate = false;
                                    if (data.NewValue.ToString().ToLower() == "true")
                                    {
                                        isUpdate = true;
                                    }
                                    var param = new DynamicParameters();
                                    param.Add("@ProviderId", partyId);
                                    param.Add("@FieldName", data.FieldName);
                                    param.Add("@Update", isUpdate);
                                    using (var conn = CommonDataOperations.GetConnection())
                                    {
                                        conn.Query("MSProviderInsertUpdate_PartnerCare", param, commandType: CommandType.StoredProcedure);
                                    }
                                }
                                if (data.FieldName == "IsPartnerInCare")
                                {
                                    bool isUpdate = false;
                                    if (data.NewValue.ToString().ToLower() == "true")
                                    {
                                        isUpdate = true;
                                    }
                                    var param = new DynamicParameters();
                                    param.Add("@ProviderId", partyId);
                                    param.Add("@FieldName", data.FieldName);
                                    param.Add("@Update", isUpdate);
                                    using (var conn = CommonDataOperations.GetConnection())
                                    {
                                        conn.Query("MSProviderInsertUpdate_PartnerCare", param, commandType: CommandType.StoredProcedure);
                                    }
                                }
                                #endregion
                            }
                            #endregion
                        }
                    }
                }
                #endregion

                #region Reject
                if (!string.IsNullOrEmpty(rejectstr))
                {
                    var str = rejectstr.TrimEnd(',').Split(',');
                    foreach (var item in str)
                    {
                        var id = item;
                        _db.Database.ExecuteSqlCommand("Update Tbl_EditedPartyDetails SET IsRejected = 1, CreatedBy = '" + userId + "' Where ProviderId = '" + partyId + "' AND FieldId = '" + id + "' AND IsCommitted = 0 AND IsRejected = 0");
                        _db.SaveChanges();
                    }
                }
                #endregion

                #region Send Email
                //SendRejectEmail(subject, toEmail, comment);
                #endregion

                _db.Database.ExecuteSqlCommand("Delete From Tbl_EditedPartyDetails Where ProviderId = '" + partyId + "' AND IsCommitted = 0 AND IsRejected = 0");
                _db.SaveChanges();

                _db.UpdateStaticTable(partyId);
                _db.SaveChanges();
            }
            catch (Exception ex)
            {
                LogFile.AddException("WhitelistRepository ContinuePartySaveOrReject ", ex.Message);
                flag = false;
            }
            return flag;
        }
        #endregion

        #region Get Searched Party Data
        public SearchedPartyData GetPartyDetails(string partyId)
        {
            var party = new SearchedPartyData();
            try
            {
                #region Basic Info
                var basicData = _db.Providers.FirstOrDefault(m => m.ProviderId == partyId);
                if (basicData != null)
                {
                    party.ProviderId = !string.IsNullOrEmpty(basicData.ProviderId) ? basicData.ProviderId : "";
                    party.ProviderName = !string.IsNullOrEmpty(basicData.DBAName) ? basicData.DBAName : "";
                    //party.EffectiveDate = (DateTime?)null;
                    //party.UntillDate = !string.IsNullOrEmpty(basicData.UntilDate.ToString()) ? Convert.ToDateTime(basicData.UntilDate) : (DateTime?)null;
                    //party.ListingViewerLink = "";
                    party.NpiId = !string.IsNullOrEmpty(basicData.NPI) ? basicData.NPI : "";
                }
                #endregion

                var param = new DynamicParameters();
                param.Add("@ProviderId", partyId);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var result = conn.Query<PartyPartnerCare>("GetPartnerCareValue", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    if (result != null)
                    {
                        party.IsPartnerInCare = result.IsPartnerInCare;
                        party.IsComprehensiveCare = result.IsComprehensiveCare;
                    }
                }

                #region Address
                var addressData = new List<TblProviderAddress>();
                using (var conn = CommonDataOperations.GetConnection())
                {
                    addressData = conn.Query<TblProviderAddress>("Select * FROM ProviderAddress WHERE ProviderId = '" + partyId + "'").ToList();
                }
                //var addressData = _db.ProviderAddresses.Where(m => m.ProviderId == partyId).ToList();
                if (addressData.Any())
                {
                    var phyData = addressData.FirstOrDefault(m => m.AddressTypeId == 1 && m.IsSecondary == false);
                    if (phyData != null)
                    {
                        party.PAddressId = !string.IsNullOrEmpty(phyData.AddressId) ? phyData.AddressId : "";
                        party.PAddress = !string.IsNullOrEmpty(phyData.Address) ? phyData.Address.TrimEnd(' ') : "";
                        party.PSuite = !string.IsNullOrEmpty(phyData.AptOrSuite) ? phyData.AptOrSuite.TrimEnd(' ') : "";
                        party.PCity = !string.IsNullOrEmpty(phyData.City) ? phyData.City.TrimEnd(' ') : "";
                        party.PState = !string.IsNullOrEmpty(phyData.State) ? phyData.State.TrimEnd(' ') : "";
                        party.PCounty = !string.IsNullOrEmpty(phyData.County) ? phyData.County.TrimEnd(' ') : "";
                        party.PZip = !string.IsNullOrEmpty(phyData.PostalCode) ? phyData.PostalCode.TrimEnd(' ') : "";
                        party.PIsStandard = !string.IsNullOrEmpty(phyData.IsStandard.ToString()) ? phyData.IsStandard : false;
                        party.PIsStageData = true;
                    }
                    var mailingData = addressData.FirstOrDefault(m => m.AddressTypeId == 2);
                    if (mailingData != null)
                    {
                        party.MAddressId = !string.IsNullOrEmpty(mailingData.AddressId) ? mailingData.AddressId : "";
                        party.MAddress = !string.IsNullOrEmpty(mailingData.Address) ? mailingData.Address.TrimEnd(' ') : "";
                        party.MSuite = !string.IsNullOrEmpty(mailingData.AptOrSuite) ? mailingData.AptOrSuite.TrimEnd(' ') : "";
                        party.MCity = !string.IsNullOrEmpty(mailingData.City) ? mailingData.City.TrimEnd(' ') : "";
                        party.MState = !string.IsNullOrEmpty(mailingData.State) ? mailingData.State.TrimEnd(' ') : "";
                        party.MCounty = !string.IsNullOrEmpty(mailingData.County) ? mailingData.County.TrimEnd(' ') : "";
                        party.MZip = !string.IsNullOrEmpty(mailingData.PostalCode) ? mailingData.PostalCode.TrimEnd(' ') : "";
                        party.MIsStandard = !string.IsNullOrEmpty(mailingData.IsStandard.ToString()) ? mailingData.IsStandard : false;
                        party.MIsStageData = true;
                    }
                }
                #endregion

                #region Phone Data
                var phoneList = new List<PartyPhoneList>();
                var phoneData = (from sm in _db.ProviderPhones
                                 join mt in _db.PhoneTypes on sm.PhoneTypeId equals mt.PhoneTypeId
                                 where sm.ProviderId == partyId
                                 select new { sm.Extension, mt.PhoneTypeName, sm.PhoneTypeId, sm.PhoneId, sm.PhoneNumber }).ToList();
                if (phoneData.Any())
                {
                    foreach (var item in phoneData)
                    {
                        var phone = new PartyPhoneList
                        {
                            Extension = item.Extension,
                            PhoneId = item.PhoneId,
                            PhoneNumber = item.PhoneNumber,
                            PhoneType = item.PhoneTypeName,
                            PhoneTypeId = item.PhoneTypeId
                        };
                        phoneList.Add(phone);
                    }
                }
                party.PhoneList = phoneList;
                #endregion

                #region Email Data
                var emailList = new List<PartyEmailList>();
                var emailData = (from sm in _db.ProviderEmails
                                 join mt in _db.EmailTypes on sm.EmailTypeId equals mt.EmailTypeId
                                 where sm.ProviderId == partyId && mt.EmailTypeId == 1
                                 select new { sm.EmailAddress, mt.EmailTypeName, sm.EmailTypeId, sm.EmailId }).ToList();
                if (emailData.Any())
                {
                    foreach (var item in emailData)
                    {
                        var email = new PartyEmailList
                        {
                            EmailId = item.EmailId,
                            EmailAddress = item.EmailAddress,
                            EmailType = item.EmailTypeName,
                            EmailTypeId = item.EmailTypeId
                        };
                        emailList.Add(email);
                    }
                }
                party.EmailList = emailList;
                #endregion

                #region Website Data
                var WebsiteList = new List<PartyWebsiteList>();
                var webData = (from sm in _db.ProviderSocialMedias
                               join mt in _db.SocialMediaTypes on sm.SocialMediaTypeId equals mt.SocialMediaTypeId
                               where sm.ProviderId == partyId && mt.SocialMediaTypeId == 1
                               select new { sm.SocialMediaLink, mt.SocialMediaTypeName, sm.SocialMediaTypeId, sm.SocialMediaId }).ToList();
                if (webData.Any())
                {
                    foreach (var item in webData)
                    {
                        var website = new PartyWebsiteList
                        {
                            WebsiteId = item.SocialMediaId,
                            WebsiteAddress = item.SocialMediaLink,
                            WebsiteType = item.SocialMediaTypeName,
                            WebsiteTypeId = item.SocialMediaTypeId
                        };
                        WebsiteList.Add(website);
                    }
                }
                party.WebsiteList = WebsiteList;
                #endregion

                #region Photo Data
                var photoList = new List<PartyPhotoList>();
                var photoData = (from pp in _db.ProviderPhotoes
                                 join pt in _db.PhotoTypes on pp.PhotoTypeId equals pt.PhotoTypeId
                                 where pp.ProviderId == partyId
                                 select new { pt.PhotoTypeName, pp.PhotoTypeId, pp.Portrait, pp.ProviderPhotoId, pp.ImagePath, pp.ImageOrder, pp.ImageCaption }).OrderBy(m => m.ImageOrder).ToList();
                foreach (var item in photoData)
                {
                    var photo = new PartyPhotoList
                    {
                        PhotoId = item.ProviderPhotoId,
                        ImageCaption = item.ImageCaption,
                        ImageOrder = item.ImageOrder,
                        ImagePath = item.ImagePath,
                        IsPortrait = item.Portrait,
                        PhotoType = item.PhotoTypeName,
                        PhotoTypeId = item.PhotoTypeId
                    };
                    photoList.Add(photo);
                }
                party.PhotoList = photoList;
                #endregion

                #region Licenses
                var licensesList = new List<PartyMemberShipList>();
                var licenses = (from pm in _db.ProviderMemberships
                                join p in _db.Memberships on pm.MembershipId equals p.MembershipId
                                where pm.ProviderId == partyId
                                select new PartyMemberShipList()
                                {
                                    ProviderMembershipId = pm.ProviderMembershipId,
                                    MembershipId = pm.MembershipId,
                                    MembershipNumber = pm.MembershipNumber,
                                    Issuer = p.Issuer,
                                    MemberShip = p.FullName
                                }).ToList();
                foreach (var item in licenses)
                {
                    var license = new PartyMemberShipList
                    {
                        ProviderMembershipId = item.ProviderMembershipId,
                        MembershipId = item.MembershipId,
                        MembershipNumber = item.MembershipNumber,
                        Issuer = item.Issuer,
                        MemberShip = item.MemberShip
                    };
                    licensesList.Add(license);
                }
                party.Licenses = licensesList;
                #endregion

                #region Profiles
                var profileList = new List<PartyProfileList>();
                var profileData = (from pp in _db.ProviderProfiles
                                   join pd in _db.ProfileDefinitions on pp.ProfileDefinitionId equals pd.ProfileDefinitionId
                                   where pp.ProviderId == partyId
                                   select new { pp.ProviderProfileId, pd.ProfileDefinitionDescription, pd.ProfileDefinitionName, pp.UntilDate }).ToList();
                if (profileData.Any())
                {
                    foreach (var item in profileData)
                    {
                        var profile = new PartyProfileList
                        {
                            ProviderProfileId = item.ProviderProfileId,
                            ProfileDefinitionName = item.ProfileDefinitionName,
                            ProfileDefinitionDescription = item.ProfileDefinitionDescription,
                            UntilDate = !string.IsNullOrEmpty(item.UntilDate.ToString()) ? Convert.ToDateTime(item.UntilDate) : (DateTime?)null,
                            Effective = (DateTime?)null
                        };
                        profileList.Add(profile);
                    }
                }
                party.Profiles = profileList;
                #endregion
            }
            catch (Exception ex)
            {
                LogFile.AddException("WhitelistRepository GetPartyDetails ", ex.Message);
            }
            return party;
        }
        #endregion

        public bool IsSentReviewEmail(string subject, string toEmail, string comment)
        {
            try
            {
                var mailData = _tDb.Tbl_MailSettings.FirstOrDefault();
                if (mailData != null)
                {
                    var userId = mailData.FromEmail;
                    var password = mailData.Password;
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    var msg = new MailMessage
                    {
                        From = new MailAddress(userId, mailData.FromName),
                        Subject = subject,
                        Body = comment,
                        IsBodyHtml = true
                    };
                    try
                    {
                        if (toEmail.Contains(";"))
                        {
                            var mailarr = toEmail.Split(';');
                            foreach (var item in mailarr)
                            {
                                if (!string.IsNullOrEmpty(item))
                                {
                                    msg.To.Add(item);
                                }
                            }
                        }
                        else
                        {
                            msg.To.Add(toEmail);
                        }
                    }
                    catch
                    {
                        if (toEmail.Contains(";"))
                        {
                            toEmail = toEmail.Split(';')[0];
                            msg.To.Add(toEmail);
                        }
                    }

                    var smtp = new SmtpClient
                    {
                        Host = mailData.ServerHost,
                        Port = (int)mailData.ServerPort,
                        Credentials = new NetworkCredential(userId, password),
                        EnableSsl = mailData.SSL,
                    };
                    smtp.Send(msg);
                    return true;
                }
                else
                {
                    const string userId = "carelikebacklog@gmail.com";
                    const string password = "Carelike123$@!";
                    var msg = new MailMessage
                    {
                        From = new MailAddress(userId, "Carelike"),
                        Subject = subject,
                        Body = comment,
                        IsBodyHtml = true
                    };
                    msg.To.Add(toEmail);
                    var smtp = new SmtpClient
                    {
                        Host = "smtp.gmail.com",
                        Port = 587,
                        Credentials = new NetworkCredential(userId, password),
                        EnableSsl = true
                    };
                    smtp.Send(msg);
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("WhitelistRepository IsSentReviewEmail ", ex.Message + ", EmailAddresses: " + toEmail);
                return false;
            }
        }
        #endregion

        #region Remove Provider
        public bool RemoveProvider(string providerId)
        {
            var flag = false;
            try
            {
                if (!string.IsNullOrEmpty(providerId))
                {

                    var userId = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    var basicData = _db.Tbl_ProviderRemoval.FirstOrDefault(p => p.ProviderId == providerId);
                    if (basicData != null)
                    {
                        basicData.ModifiedBy = userId;
                        _db.Entry(basicData).State = EntityState.Modified;
                        _db.SaveChanges();
                    }

                    var providerData = _db.Providers.FirstOrDefault(p => p.ProviderId == providerId);
                    if (providerData != null)
                    {
                        _db.RemoveProvider(providerData.ProviderId);
                        //providerData.IsRemoved = true;
                        //providerData.UntilDate = DateTime.Now;
                        //_db.Entry(providerData).State = EntityState.Modified;
                        //_db.SaveChanges();
                    }
                    flag = true;
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("WhitelistRepository RemoveProvider ", ex.Message);
                flag = false;
            }
            return flag;
        }
        #endregion

        #region Reject Provider
        public bool RejectProvider(string providerId)
        {
            var flag = false;
            try
            {
                if (!string.IsNullOrEmpty(providerId))
                {
                    var providerData = _db.Tbl_ProviderRemoval.FirstOrDefault(p => p.ProviderId == providerId);
                    if (providerData != null)
                    {
                        _db.Entry(providerData).State = EntityState.Deleted;
                        _db.SaveChanges();
                    }
                    flag = true;
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("WhitelistRepository RejectProvider ", ex.Message);
                flag = false;
            }
            return flag;
        }
        #endregion

        #region Escalate Provider
        public bool EscalateProvider(string providerId)
        {
            var flag = false;
            try
            {
                if (!string.IsNullOrEmpty(providerId))
                {
                    var removalData = _db.Tbl_ProviderRemoval.FirstOrDefault(p => p.ProviderId == providerId);
                    if (removalData != null)
                    {
                        removalData.IsEscalated = true;
                        _db.Entry(removalData).State = EntityState.Modified;
                        _db.SaveChanges();
                        flag = true;
                    }

                    if (removalData == null)
                    {
                        var editedData = _db.Tbl_EditedPartyDetails.Where(p => p.ProviderId == providerId).ToList();
                        if (editedData.Any())
                        {
                            var count = 0;
                            foreach (var item in editedData)
                            {
                                item.IsEscalated = true;
                                _db.Entry(item).State = EntityState.Modified;
                                count++;
                            }
                            if (count > 0)
                            {
                                _db.SaveChanges();
                                flag = true;
                            }

                            try
                            {
                                var roleId = 0;
                                if (HttpContext.Current.Session["RoleId"] != null)
                                {
                                    roleId = Convert.ToInt32(HttpContext.Current.Session["RoleId"]);
                                }
                                if (roleId == (int)UserRole.MsSociety || roleId == (int)UserRole.Healthlink)
                                {
                                    _db.Database.ExecuteSqlCommand("Delete From Tbl_EditedPartyDetails Where ProviderId = '" + providerId + "' AND IsCommitted = 0 AND IsRejected = 0");
                                }
                            }
                            catch { }
                        }
                    }
                    //string QueryString = "Update [Provider] set IsEscalated = 1 WHERE ProviderId ='" + providerId + "'";
                    //if (!string.IsNullOrEmpty(QueryString))
                    //{
                    //    _db.Database.ExecuteSqlCommand(QueryString);
                    //    flag = true;
                    //}
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("WhitelistRepository EscalateProvider ", ex.Message);
                flag = false;
            }
            return flag;
        }
        #endregion

        #region Party Review
        public PartyReview PartyReview(string providerId)
        {
            var reviewData = new PartyReview();
            try
            {
                var data = (from pr in _db.Tbl_ProviderRemoval
                            join p in _db.Providers on pr.ProviderId equals p.ProviderId
                            where pr.ProviderId == providerId
                            select new { pr.ProviderId, p.DBAName, pr.ReasonType, pr.Description, pr.RequestCreateBy, pr.CreatedDate }).FirstOrDefault();
                if (data != null)
                {
                    reviewData.ProviderId = data.ProviderId;
                    reviewData.ProviderName = data.DBAName;
                    reviewData.Reason = !string.IsNullOrEmpty(data.ReasonType.ToString()) ? data.ReasonType.ToString().Replace("1", "This business has closed").Replace("2", "This is duplicate listing").Replace("3", "Other") : "";
                    reviewData.Description = data.Description;
                    reviewData.RequestedBy = data.RequestCreateBy;
                    reviewData.RequestedOn = data.CreatedDate;
                }

                #region Licenses
                var licensesList = new List<PartyMemberShipList>();
                var licenses = (from pm in _db.ProviderMemberships
                                join p in _db.Memberships on pm.MembershipId equals p.MembershipId
                                where pm.ProviderId == providerId
                                select new PartyMemberShipList()
                                {
                                    ProviderMembershipId = pm.ProviderMembershipId,
                                    MembershipId = pm.MembershipId,
                                    MembershipNumber = pm.MembershipNumber,
                                    Issuer = p.Issuer,
                                    MemberShip = p.FullName
                                }).ToList();

                foreach (var item in licenses)
                {
                    if (!string.IsNullOrEmpty(item.MembershipNumber))
                    {
                        reviewData.MembershipNumber = item.MembershipNumber;
                        break;
                    }
                }
                #endregion
            }
            catch (Exception ex)
            {
                LogFile.AddException("WhitelistRepository PartyReview ", ex.Message);
            }
            return reviewData;
        }
        #endregion

        #region GetUserType
        public int GetUserType(string editedBy)
        {
            int userType = (int)WhitelistUserType.Carelike;
            if (!string.IsNullOrEmpty(editedBy))
            {
                try
                {
                    var domain = "@" + editedBy.Split('@')[1];
                    var userTypeData = _tDb.Tbl_SearchUsers.FirstOrDefault(s => s.Name.ToLower() == domain.ToLower() && s.IsActive == true);
                    if (userTypeData != null)
                    {
                        userType = userTypeData.Id;
                    }
                }
                catch { }
            }
            return userType;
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