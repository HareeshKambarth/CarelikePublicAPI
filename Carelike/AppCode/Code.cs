using Carelike.Models;
using Carelike.Models.AdminModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Carelike.AppCode
{
    public static class Code
    {
        #region Review
        public static List<StageDataModel> IdentityReviewList = new List<StageDataModel>();
        //public static List<StageDataListModel> IdentityReviewList = new List<StageDataListModel>();        
        public static List<ProviderDataField> DataFieldReviewList = new List<ProviderDataField>();
        public static List<MembershipReviewData> MembershipReviewList = new List<MembershipReviewData>();

        public static List<StageDataListModel> IdentityPageingReviewList = new List<StageDataListModel>();
        #endregion

        #region Commit
        public static List<ProviderDataField> FileCommitDataList = new List<ProviderDataField>();
        public static List<MemebershipCommiData> MembershipCommitList = new List<MemebershipCommiData>();
        #endregion

        #region Commit To Legacy Ms Unmatched - ImporterProviderIdList
        public static List<int> ImporterProviderIdList = new List<int>();

        internal static bool isNumeric(string providerId)
        {

            int n;
            return int.TryParse(providerId, out n);
            //throw new NotImplementedException();
        }
        #endregion
    }
}