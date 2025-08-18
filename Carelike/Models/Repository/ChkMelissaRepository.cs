using Carelike.Helper;
using Carelike.Models.AdminModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Carelike.Models.Repository
{
    public class ChkMelissaRepository : IDisposable
    {
        private readonly CareLikeDbEntities _db = DbContext.DbEntities();

        public IEnumerable<ChkMelissaModel> GetList()
        {
            try
            {
                IList<ChkMelissaModel> list = new List<ChkMelissaModel>();
                var data = (from fu in _db.ImportFileUploads
                            join ifud in _db.ImportFileUploadDtls on fu.FileImportId equals ifud.FileImportId
                            join ip in _db.ImporterProviders on ifud.FileId equals ip.FileId
                            join ipa in _db.ImporterProviderAddresses on ip.ImporterProviderId equals ipa.ImporterProviderId
                            where ipa.IsMelissaVerified == true && ipa.IsMelissaVerifiedFromProd == false && ipa.IsSecondary == false
                            select new { ifud.FileOriginalName, ip.ImporterProviderId, ipa.Address1, ipa.City, ipa.State, ipa.PostalCode, ipa.AddressTypeId }).ToList();
                foreach (var item in data)
                {
                    var mData = new ChkMelissaModel
                    {
                        Address = item.Address1,
                        AddressType = item.AddressTypeId == 1 ? "Physical Address" : "Mailing Address",
                        City = item.City,
                        FileName = item.FileOriginalName,
                        ImporterProviderId = item.ImporterProviderId,
                        PostalCode = item.PostalCode,
                        State = item.State
                    };
                    list.Add(mData);
                }
                return list;
            }
            catch (Exception e)
            {
                LogFile.AddException("ChkMelissaRepository GetList", e.Message);
                return null;
            }
        }

        public IEnumerable<MelissaLog> GetMelissaLogs()
        {
            try
            {
                IList<MelissaLog> list = new List<MelissaLog>();
                var data = (from fu in _db.Tbl_MelissaLog
                            join ifud in _db.ImportFileUploadDtls on fu.FileId equals ifud.FileId
                            join ip in _db.ImporterProviders on fu.ImporterProviderId equals ip.ImporterProviderId
                            join ipa in _db.ImporterProviderAddresses on ip.ImporterProviderId equals ipa.ImporterProviderId
                            where ipa.IsSecondary == false
                            select new
                            {
                                ifud.FileOriginalName,
                                ip.ImporterProviderId,
                                ip.DBAName,
                                ipa.AddressTypeId,
                                fu.FileId,
                                fu.ProdAddress,
                                fu.ProdCity,
                                fu.ProdState,
                                fu.ProdZipcode,
                                fu.FileAddress,
                                fu.FileCity,
                                fu.FileState,
                                fu.FileZipcode,
                                fu.FileCounty,
                                fu.ProdCounty,
                                fu.CreatedDate
                            }).OrderBy(m=>m.CreatedDate).ToList();
                foreach (var item in data)
                {
                    var mData = new MelissaLog
                    {
                        FileId = item.FileId,
                        FileName = item.FileOriginalName,
                        ProviderName = item.DBAName,
                        ImporterProviderId = item.ImporterProviderId,
                        AddressType = item.AddressTypeId == 1 ? "Physical Address" : "Mailing Address",
                        CreatedDate = Convert.ToDateTime(item.CreatedDate).ToString("MM/dd/yyyy hh:mm"),

                        FileAddress = item.FileAddress,
                        FileCity = item.FileCity,
                        FileState = item.FileState,
                        FilePostalCode = item.FileZipcode,
                        FileCounty = item.FileCounty,

                        ProdAddress = item.ProdAddress,
                        ProdCity = item.ProdCity,
                        ProdState = item.ProdState,
                        ProdPostalCode = item.ProdZipcode,
                        ProdCounty = item.ProdCounty
                    };
                    list.Add(mData);
                }
                return list;
            }
            catch (Exception e)
            {
                LogFile.AddException("ChkMelissaRepository GetMelissaLogs", e.Message);
                return null;
            }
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