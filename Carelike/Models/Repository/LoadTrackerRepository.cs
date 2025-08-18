using Carelike.Helper;
using Carelike.Models.AdminModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace Carelike.Models.Repository
{
    public class LoadTrackerRepository : IDisposable
    {
        private readonly CareLikeDbEntities _db = DbContext.DbEntities();
        //static readonly DO_CareLike_PRODEntities ProDb = new DO_CareLike_PRODEntities();
        private readonly CarelikeThemeEntities _dbTheme = new CarelikeThemeEntities();

        #region GetTrackerReport
        public LoadTrackerPaginated GetLoadTrackerList(int pageNo, int pageSize, string search, string sortcol, string sortDir)
        {

            var data = (from l in _db.LoadTrackerLogs
                        join p in _db.ProfileDefinitions on l.CategoryId equals p.ProfileDefinitionId
                        join f in _db.ImportFileUploadDtls on l.FileId equals f.FileId
                        join fd in _db.ImportFileUploads on f.FileImportId equals fd.FileImportId
                        where l.IsDeleted == false
                        select new LoadTrackerReportData()
                        {
                            State = l.State,
                            Category = p.ProfileDefinitionName,
                            UploadDate = fd.UploadDate,
                            TotalRecord = f.TotalRecord,
                            FileName = f.FileName
                        });

            var recordData = new List<LoadTrackerReportData>();
            if (sortcol == "0")
            {
                if (sortDir == "desc")
                {
                    data = data.OrderByDescending(e => e.State);
                }
                else
                {
                    data = data.OrderBy(e => e.State);
                }
            }
            else if (sortcol == "1")
            {
                if (sortDir == "desc")
                {
                    data = data.OrderByDescending(e => e.Category);
                }
                else
                {
                    data = data.OrderBy(e => e.Category);
                }
            }

            if (!string.IsNullOrEmpty(search))
            {
                data = data.Where(e => e.State.ToLower().Contains(search.ToLower()) || e.Category.ToLower().Contains(search.ToLower()));
            }
            int skip = (pageNo - 1) * pageSize;
            return new LoadTrackerPaginated() { TotalRecords = data.Count(), Datas = data.Skip(skip).Take(pageSize).ToList() };
        }
        #endregion


        #region LoadTrackerList
        public LoadTrackerPaginatedList GetLoadTrackerListData(int pageNo, int pageSize, string search, string sortcol, string sortDir)
        {

            var data = (from l in _db.LoadTrackers
                        join p in _db.ProfileDefinitions on l.Category equals p.ProfileDefinitionId
                        where l.IsDeleted == false
                        select new LoadTrackerListData()
                        {
                            Id = l.Id,
                            State = l.State,
                            Category = p.ProfileDefinitionName,
                            Frequency = l.Frequency,
                            MinRecords = l.MinRecords
                        });

            var recordData = new List<LoadTrackerReportData>();


            if (!string.IsNullOrEmpty(search))
            {
                data = data.Where(e => e.State.ToLower().Contains(search.ToLower()) || e.Category.ToLower().Contains(search.ToLower()));
            }

            if (sortcol == "0")
            {
                if (sortDir == "desc")
                {
                    data = data.OrderByDescending(e => e.State);
                }
                else
                {
                    data = data.OrderBy(e => e.State);
                }
            }
            else if (sortcol == "1")
            {
                if (sortDir == "desc")
                {
                    data = data.OrderByDescending(e => e.Category);
                }
                else
                {
                    data = data.OrderBy(e => e.Category);
                }
            }


            int skip = (pageNo - 1) * pageSize;
            return new LoadTrackerPaginatedList() { TotalRecords = data.Count(), Datas = data.ToList().Skip(skip).Take(pageSize).ToList() };
        }
        #endregion

        #region GetById
        public LoadTracker GetLoadTrackerById(int Id)
        {
            return _db.LoadTrackers.Find(Id);
        }
        #endregion

        #region SaveLoadTracker
        public string SaveLoadTracker(LoadTracker tracker)
        {
            if (tracker.Id == 0)
            {
                var t = _db.LoadTrackers.Where(e => e.State == tracker.State && e.Category == tracker.Category && !e.IsDeleted);
                if (t.Any())
                {
                    return "Record alredy exists.";
                }
                tracker.CreatedBy = Convert.ToString(HttpContext.Current.Session["UserId"]);
                tracker.CreatedDate = DateTime.Now;
                _db.LoadTrackers.Add(tracker);
                _db.SaveChanges();
                return "Record saved successfully.";
            }
            else
            {
                var t = _db.LoadTrackers.Find(tracker.Id);
                t.Frequency = tracker.Frequency;
                t.MinRecords = tracker.MinRecords;
                t.ModifiedBy = Convert.ToString(HttpContext.Current.Session["UserId"]);
                t.ModifiedDate = DateTime.Now;
                t.IsDeleted = false;
                _db.Entry(t).CurrentValues.SetValues(t);
                _db.SaveChanges();
                return "Record saved successfully.";
            }

        }
        #endregion

        #region DeleteLoadTracker
        public bool DeleteLoadTracker(int Id)
        {
            var tracker = _db.LoadTrackers.Find(Id);
            tracker.IsDeleted = true;
            tracker.ModifiedBy = Convert.ToString(HttpContext.Current.Session["UserId"]);
            tracker.ModifiedDate = DateTime.Now;
            _db.Entry(tracker).CurrentValues.SetValues(tracker);
            _db.SaveChanges();
            return true;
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