using Carelike.Helper;
using Carelike.Models;
using Carelike.Models.AdminModel;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web.Http;

namespace Carelike.Controllers
{
    public class CategorysQuestionListController : ApiController
    {
        CareLikeDbEntities _db = new CareLikeDbEntities();
        public List<CategoryQuestionModel> Get(string id)
        {
            List<CategoryQuestionModel> lstresult = new List<CategoryQuestionModel>();
            try
            {
                var ProCategoryModel = new List<ProCategoryModel>();
                var ProQuestionModel = new List<ProQuestionModel>();
                var ProAnswerOptionModel = new List<ProAnswerOptionModel>();
                var param = new DynamicParameters();
                param.Add("@ApiKey", id);
                using (var conn = CommonDataOperations.GetConnection())
                {
                    var procResult = conn.QueryMultiple("GetCategoryQuestionList", param, commandType: CommandType.StoredProcedure);
                    ProCategoryModel = procResult.Read<ProCategoryModel>().ToList();
                    ProQuestionModel = procResult.Read<ProQuestionModel>().ToList();
                    ProAnswerOptionModel = procResult.Read<ProAnswerOptionModel>().ToList();
                }


                if (ProCategoryModel.Count > 0)
                {

                    foreach (var CategoryItem in ProCategoryModel)
                    {
                        CategoryQuestionModel mdlCategory = new CategoryQuestionModel();
                        mdlCategory.CategoryId = CategoryItem.ProfileDefinitionId;
                        mdlCategory.CategoryName = CategoryItem.ProfileDefinitionName;
                        mdlCategory.Questions = BindQuestion(CategoryItem.ProfileDefinitionId, ProQuestionModel, ProAnswerOptionModel);
                        lstresult.Add(mdlCategory);
                    }
                }

            }
            catch (Exception ex)
            {
                LogFile.AddException("CategorysQuestionListController Get", ex.Message + ", InnerException: " + ex.InnerException.Message  + "");
            }
            return lstresult;
        }

        public List<APIQuestionModel> BindQuestion(int ProfileDefinitionId, List<ProQuestionModel> Question, List<ProAnswerOptionModel> AnswerOption)
        {
            List<APIQuestionModel> lstQuestion = new List<APIQuestionModel>();
            if (Question.Count == 0)
                return lstQuestion;

            var QuestionList = Question.Where(m => m.ProfileDefinitionId == ProfileDefinitionId).ToList();

            if (QuestionList.Count > 0)
            {
                foreach (var QuestionItem in QuestionList)
                {
                    APIQuestionModel mdlQuestion = new APIQuestionModel();
                    mdlQuestion.QuestionId = QuestionItem.QuestionId;
                    mdlQuestion.QuestionText = QuestionItem.QuestionText;
                    mdlQuestion.QuestionType = QuestionItem.QuestionTypeKey;
                    mdlQuestion.Answers = BindAnswer(mdlQuestion.QuestionId, QuestionItem.QuestionTypeKey, QuestionItem.ControlType.ToLower(), AnswerOption);
                    lstQuestion.Add(mdlQuestion);
                }
            }
            return lstQuestion;
        }

        public List<APIAnswerModel> BindAnswer(int QuestionId, string QuestionTypeKey, string ControlType, List<ProAnswerOptionModel> AnswerOption)
        {
            List<APIAnswerModel> lstAnswer = new List<APIAnswerModel>();
            if (ControlType == "dropdown" || ControlType == "checkbox" || ControlType == "radio" || ControlType == "radio")
            {
                if (AnswerOption.Count == 0)
                    return lstAnswer;

                var AnswerList = AnswerOption.Where(m => m.QuestionId == QuestionId).ToList();

                if (AnswerList.Count > 0)
                {
                    foreach (var AnswerItem in AnswerList)
                    {
                        APIAnswerModel mdlAnswer = new APIAnswerModel();
                        mdlAnswer.AnswerOption = AnswerItem.ResponseOptionText;
                        mdlAnswer.AnswerKey = !string.IsNullOrEmpty( AnswerItem.SNAP_PropertyValue)? AnswerItem.SNAP_PropertyValue: AnswerItem.ResponseOptionText;
                        lstAnswer.Add(mdlAnswer);
                    }

                }
            }
            return lstAnswer;
        }
    }
}