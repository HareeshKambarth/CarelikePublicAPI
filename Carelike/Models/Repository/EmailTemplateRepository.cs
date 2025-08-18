using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using Carelike.Helper;
using Carelike.Models.AdminModel;

namespace Carelike.Models.Repository
{
    public class EmailTemplateRepository : IDisposable
    {
        private readonly CarelikeThemeEntities _db = new CarelikeThemeEntities();

        #region GetEmailTemplate
        /// <summary>
        /// Get Email Template
        /// </summary>
        /// <param name="searchfilter"></param>
        /// <param name="sortCol"></param>
        /// <param name="sortOrder"></param>
        /// <returns></returns>
        public IEnumerable<EmailTemplateModel> GetEmailTemplate(string searchfilter, string sortCol, string sortOrder)
        {
            try
            {
                IList<EmailTemplateModel> emailTemplateList = new List<EmailTemplateModel>();

                var query = (from em in _db.Tbl_TemplateMaster
                             where em.IsDeleted == false
                             select new { em.TemplateId, em.EmailName, em.Subject, em.EmailType, em.Description, em.CreatedDate, em.IsDeleted }).OrderByDescending(x => x.EmailName).ToList();

                #region Searching
                if (!string.IsNullOrEmpty(searchfilter))
                    query = query.Where(e => (
                        !string.IsNullOrEmpty(e.EmailName) && e.EmailName.ToUpper().Contains(searchfilter.ToUpper()) ||
                        !string.IsNullOrEmpty(e.Subject) && e.Subject.ToUpper().Contains(searchfilter.ToUpper()))).ToList();
                #endregion

                #region Sorting Acs/Desc
                if (sortOrder == "asc")
                {
                    if (sortCol == "0")
                    {
                        query = query.OrderBy(e => e.EmailName).ToList();
                    }
                }
                else
                {
                    if (sortCol == "0")
                    {
                        query = query.OrderByDescending(e => e.EmailName).ToList();
                    }
                }

                if (sortOrder == "asc")
                {
                    if (sortCol == "1")
                    {
                        query = query.OrderBy(e => e.Subject).ToList();
                    }
                }
                else
                {
                    if (sortCol == "1")
                    {
                        query = query.OrderByDescending(e => e.Subject).ToList();
                    }
                }

                #endregion

                foreach (var pageData in query)
                {
                    var pageModel = new EmailTemplateModel();
                    {
                        pageModel.TemplateId = pageData.TemplateId;
                        pageModel.EmailName = pageData.EmailName;
                        pageModel.Subject = pageData.Subject;
                        pageModel.EmailType = Convert.ToInt32(pageData.EmailType);
                        pageModel.TemplateDescription = pageData.Description;
                        pageModel.CreatedDate = pageData.CreatedDate;
                        pageModel.IsDeleted = pageData.IsDeleted;

                        emailTemplateList.Add(pageModel);
                    }
                }
                return emailTemplateList;
            }
            catch (Exception e)
            {
                LogFile.AddException("EmailTemplateRepository GetEmailTemplate", e.Message);
                return null;
            }
        }
        #endregion

        #region Get Email Template By Id
        /// <summary>
        /// Get Email Template By Id
        /// </summary>
        /// <param name="templateId"></param>
        /// <returns></returns>
        public EmailTemplateModel GetEmailTemplateById(int templateId)
        {
            var emailTemplate = _db.Tbl_TemplateMaster.Where(o => o.TemplateId == templateId).Select(u => new EmailTemplateModel
            {
                TemplateId = u.TemplateId,
                EmailName = u.EmailName,
                Subject = u.Subject,
                EmailType = (int)u.EmailType,
                TemplateDescription = u.Description,
                CreatedDate = u.CreatedDate,
                IsDeleted = u.IsDeleted
            }).First();

            return emailTemplate;
        }
        #endregion

        #region Save Email Template
        /// <summary>
        /// Save Email Template
        /// </summary>
        /// <param name="etemp"></param>
        /// <returns></returns>
        public bool SaveEmailTemplate(EmailTemplateModel etemp)
        {
            bool flag;
            try
            {
                var etempcnt = _db.Tbl_TemplateMaster.FirstOrDefault(e => e.TemplateId == etemp.TemplateId);
                if (etempcnt != null)
                {
                    etempcnt.EmailName = etemp.EmailName;
                    etempcnt.Subject = etemp.Subject;
                    etempcnt.Description = etemp.TemplateDescription;
                    _db.Entry(etempcnt).State = EntityState.Modified;
                    _db.SaveChanges();
                }
                else
                {
                    var addEmailTemplate = new Tbl_TemplateMaster
                    {
                        EmailName = etemp.EmailName,
                        Subject = etemp.Subject,
                        EmailType = etemp.EmailType,
                        Description = etemp.TemplateDescription,
                        CreatedDate = DateTime.Now,
                        IsDeleted = false
                    };
                    _db.Tbl_TemplateMaster.Add(addEmailTemplate);
                    _db.SaveChanges();
                }
                flag = true;
            }
            catch (Exception e)
            {
                LogFile.AddException("EmailTemplateRepository SaveEmailTemplate", e.Message);
                flag = false;
            }
            return flag;
        }
        #endregion

        #region Delete Email-Template By Id
        /// <summary>
        /// Delete Email Template By Id
        /// </summary>
        /// <param name="templateId"></param>
        /// <returns></returns>
        public bool DeleteEmailTemplateById(int templateId)
        {
            var db1 = new CarelikeThemeEntities();
            try
            {
                var delEtemp = db1.Tbl_TemplateMaster.FirstOrDefault(e => e.TemplateId == templateId);
                if (delEtemp != null)
                {
                    delEtemp.IsDeleted = true;
                    db1.Entry(delEtemp).State = EntityState.Modified;
                    db1.SaveChanges();
                }
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("EmailTemplateRepository DeleteEmailTemplateById", e.Message);
                return false;
            }
        }
        #endregion

        #region Dispose
        private bool _disposed;

        /// <summary>
        /// Releases unmanaged and - optionally - managed resources.
        /// </summary>
        /// <param name="disposing"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
        private void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    using (var db = new CarelikeThemeEntities())
                    {
                        db.Dispose();
                    }
                }
            }
            _disposed = true;
        }

        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        #endregion
    }
}