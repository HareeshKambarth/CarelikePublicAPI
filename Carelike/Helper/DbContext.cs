using System.Data.Entity.Infrastructure;
using Carelike.Models;

namespace Carelike.Helper
{
    public static class DbContext
    {
        public static CareLikeDbEntities DbEntities()
        {
            var db = new CareLikeDbEntities();
            var dbcontextadapter = (IObjectContextAdapter)db;
            dbcontextadapter.ObjectContext.CommandTimeout = 0;
            return db;
        }
    }
}