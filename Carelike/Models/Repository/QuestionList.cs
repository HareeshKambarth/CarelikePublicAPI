using Carelike.DBHelper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;

namespace Carelike.Models.Repository
{
    public class QuestionList
    {
        public List<QuestionModel> GetQuestionList(string ProviderId)
        {
            List<QuestionModel> lstModel = new List<QuestionModel>();
            try
            {
                DataTable dt = GetQuestionResponse(Convert.ToString(ProviderId));
                if (dt != null && dt.Rows != null && dt.Rows.Count > 0)
                {
                    List<InternalClassModel> lstInternalModel = new List<InternalClassModel>();

                    #region Added data into list
                    foreach (DataRow qst in dt.Rows)
                    {
                        if (SafeValue<string>(qst["QuestionId"]) != "0")
                        {

                            InternalClassModel mdl = new InternalClassModel();
                            mdl.QuestionId = SafeValue<string>(qst["QuestionId"]);
                            mdl.QuestionText = SafeValue<string>(qst["QuestionText"]);
                            mdl.ResponseOptionId = SafeValue<string>(qst["ResponseOptionId"]);
                            mdl.ResponseOptionText = SafeValue<string>(qst["ResponseOptionText"]);
                            lstInternalModel.Add(mdl);
                        }
                    }
                    #endregion

                    var Questions = lstInternalModel.GroupBy(d => new { d.QuestionId, d.QuestionText }).Select(m => new { m.Key.QuestionId, m.Key.QuestionText }).ToList();
                    foreach (var item in Questions.OrderBy(m => m.QuestionId))
                    {
                        QuestionModel _question = new QuestionModel();
                        _question.QuestionId = item.QuestionId;
                        _question.QuestionText = item.QuestionText;

                        List<ResponseModel> lstResponse = new List<ResponseModel>();
                        var QuestionResponse = lstInternalModel.Where(m => m.QuestionId == item.QuestionId).ToList();
                        foreach (var _rspn in QuestionResponse)
                        {
                            ResponseModel _mdl = new ResponseModel();
                            _mdl.ResponseOptionId = _rspn.ResponseOptionId;
                            _mdl.ResponseOptionText = _rspn.ResponseOptionText;
                            lstResponse.Add(_mdl);
                        }
                        _question.Response = lstResponse;
                        lstModel.Add(_question);
                    }


                }

            }
            catch (Exception ex)
            {
            }
            return lstModel;
        }
        // HL- 1692 Question list for non MS Providers 
        public List<QuestionModel> GetNonMSQuestionList(string ProviderId,string Company)
        {
            List<QuestionModel> lstModel = new List<QuestionModel>();
            try
            {
                DataTable dt = GetNonMS_QuestionResponse(Convert.ToString(ProviderId),Company);
                if (dt != null && dt.Rows != null && dt.Rows.Count > 0)
                {
                    List<InternalClassModel> lstInternalModel = new List<InternalClassModel>();

                    #region Added data into list
                    foreach (DataRow qst in dt.Rows)
                    {
                        if (SafeValue<string>(qst["QuestionId"]) != "0")
                        {

                            InternalClassModel mdl = new InternalClassModel();
                            mdl.QuestionId = SafeValue<string>(qst["QuestionId"]);
                            mdl.QuestionText = SafeValue<string>(qst["QuestionText"]);
                            if (SafeValue<string>(qst["QuestionTypeId"]) == "9")
                            {
                                mdl.ResponseOptionId = SafeValue<string>(qst["ResponseOptionId"]);
                                mdl.ResponseOptionText = SafeValue<string>(qst["PropertyBool"]);
                            }
                            else if (SafeValue<string>(qst["QuestionTypeId"]) == "10")
                            {
                                mdl.ResponseOptionId = SafeValue<string>(qst["ResponseOptionId"]);
                                mdl.ResponseOptionText = SafeValue<string>(qst["PropertyDecimal"]);
                            }
                            else if(SafeValue<string>(qst["QuestionTypeId"]) == "12")
                            {
                                mdl.ResponseOptionId = SafeValue<string>(qst["ResponseOptionId"]);
                                mdl.ResponseOptionText = SafeValue<string>(qst["PropertyInt"]);
                            }

                            else
                            {
                                mdl.ResponseOptionId = SafeValue<string>(qst["ResponseOptionId"]);
                                mdl.ResponseOptionText = SafeValue<string>(qst["ResponseOptionText"]);
                            }
                            
                            lstInternalModel.Add(mdl);
                        }
                    }
                    #endregion

                    var Questions = lstInternalModel.GroupBy(d => new { d.QuestionId, d.QuestionText }).Select(m => new { m.Key.QuestionId, m.Key.QuestionText }).ToList();
                    foreach (var item in Questions.OrderBy(m => m.QuestionId))
                    {
                        QuestionModel _question = new QuestionModel();
                        _question.QuestionId = item.QuestionId;
                        _question.QuestionText = item.QuestionText;

                        List<ResponseModel> lstResponse = new List<ResponseModel>();
                        var QuestionResponse = lstInternalModel.Where(m => m.QuestionId == item.QuestionId).ToList();
                        foreach (var _rspn in QuestionResponse)
                        {
                            ResponseModel _mdl = new ResponseModel();
                            _mdl.ResponseOptionId = _rspn.ResponseOptionId;
                            _mdl.ResponseOptionText = _rspn.ResponseOptionText;
                            lstResponse.Add(_mdl);
                        }
                        _question.Response = lstResponse;
                        lstModel.Add(_question);
                    }


                }

            }
            catch (Exception ex)
            {
            }
            return lstModel;
        }
        #region Data Access
        private DataTable GetQuestionResponse(string ProviderId)
        {
            SqlParameter[] sqlParam = new SqlParameter[2];
            sqlParam[0] = new SqlParameter("@ProviderId", SqlDbType.NVarChar);
            sqlParam[0].Value = ProviderId;
            sqlParam[1] = new SqlParameter("@Company", SqlDbType.NVarChar);
            sqlParam[1].Value = "https://ms.providerdata.com/";
            return new dbHelper().DataTable("GetQuestionResponse", sqlParam);
        }
        //HL-1692 Add new question response function for non MS providers
        private DataTable GetNonMS_QuestionResponse(string ProviderId, String Company)
        {
            SqlParameter[] sqlParam = new SqlParameter[2];
            sqlParam[0] = new SqlParameter("@ProviderId", SqlDbType.NVarChar);
            sqlParam[0].Value = ProviderId;
            sqlParam[1] = new SqlParameter("@Company", SqlDbType.NVarChar);
            sqlParam[1].Value = Company;
            return new dbHelper().DataTable("GetQuestionResponse", sqlParam);
        }
        #endregion

        #region SafeValue
        private T SafeValue<T>(object value, bool IsAllowNull = false)
        {
            if (value == DBNull.Value || value == null)
            {
                if (typeof(T) == typeof(string))
                {
                    if (IsAllowNull)
                    {
                        return default(T);
                    }
                    else
                    {
                        return (T)Convert.ChangeType(string.Empty, typeof(T));
                    }
                }
                else
                {
                    return default(T);
                }
            }
            else if (value == null)
            {
                return (T)Convert.ChangeType(value, typeof(T));
            }
            //if (typeof(T).IsEnum)
            //{
            //    return (T)Enum.Parse(typeof(T), value.ToString());
            //}
            if (value.GetType() == typeof(StringBuilder))
            {
                value = value.ToString();
            }
            if (value.GetType() == typeof(Guid))
            {
                return (T)Convert.ChangeType(Convert.ToString(value), typeof(T));
            }
            if (value.GetType() == typeof(byte[]))
            {
                return (T)Convert.ChangeType(Convert.ToString(value), typeof(T));
            }
            if (Nullable.GetUnderlyingType(typeof(T)) != null)
            {
                Type t = Nullable.GetUnderlyingType(typeof(T));
                return (T)Convert.ChangeType(value, t);

            }
            else
            {

                return (T)Convert.ChangeType(value, typeof(T));
            }
        }
        #endregion
    }

    #region Class
    public class InternalClassModel
    {
        public string QuestionId { get; set; }
        public string QuestionText { get; set; }
        public string ResponseOptionId { get; set; }
        public string ResponseOptionText { get; set; }
    }

    public class QuestionModel
    {
        public string QuestionId { get; set; }
        public string QuestionText { get; set; }
        public List<ResponseModel> Response { get; set; }
    }

    public class ResponseModel
    {
        public string ResponseOptionId { get; set; }
        public string ResponseOptionText { get; set; }
    }
    #endregion
}