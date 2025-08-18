using Carelike.Models.AdminModel;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Carelike.Models.Repository
{
    public class ProfileDefinationRepository : IDisposable
    {
        private readonly CareLikeDbEntities _db = new CareLikeDbEntities();
        private readonly CarelikeThemeEntities _dbTheme = new CarelikeThemeEntities();


        public List<ProviderDefinationList> GetParofileDefinationList()
        {
            return _db.ProfileDefinitions.Select(e => new ProviderDefinationList() { Id = e.ProfileDefinitionId, Name = e.ProfileDefinitionName, Priority = e.PriorityOrder }).ToList();
        }

        public ProviderDefinationPaginatedList GetParofileDefinationListData(int pageNo, int pageSize, string search, string sortcol, string sortDir)
        {

            var data = (from e in _db.ProfileDefinitions
                        select new ProviderDefinationList()
                        {
                            Id = e.ProfileDefinitionId,
                            Name = e.ProfileDefinitionName,
                            Priority = e.PriorityOrder
                        });

            var recordData = new List<ProviderDefinationList>();
            if (sortcol == "0")
            {
                if (sortDir == "desc")
                {
                    data = data.OrderByDescending(e => e.Name);
                }
                else
                {
                    data = data.OrderBy(e => e.Name);
                }
            }
            else if (sortcol == "1")
            {
                if (sortDir == "desc")
                {
                    data = data.OrderByDescending(e => e.Priority);
                }
                else
                {
                    data = data.OrderBy(e => e.Priority);
                }
            }

            if (!string.IsNullOrEmpty(search))
            {
                data = data.Where(e => e.Name.ToLower().Contains(search.ToLower()) || e.Priority.ToString().Contains(search.ToLower()));
            }
            int skip = (pageNo - 1) * pageSize;
            return new ProviderDefinationPaginatedList() { TotalRecords = data.Count(), Datas = data.ToList().Skip(skip).Take(pageSize).ToList() };
        }

        public bool SaveProfileDefination(List<ProviderDefinationList> records)
        {
            int i = 0;
            foreach (var item in records)
            {
                var p = _db.ProfileDefinitions.Find(item.Id);
                if (p != null)
                {
                    p.PriorityOrder = item.Priority;
                    p.ModifiedDate = DateTime.Now;
                    _db.Entry(p).CurrentValues.SetValues(p);
                    _db.SaveChanges();
                    i++;
                }
            }

            if (i > 0)
            {
                return true;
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