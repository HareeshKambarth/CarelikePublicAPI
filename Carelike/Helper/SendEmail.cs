using System;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web.Configuration;
using Carelike.Controllers;
using Carelike.Models;

namespace Carelike.Helper
{
    public static class SendEmail
    {
        public static void Email(string emailId, string subject, string body, string attachmentFile)
        {
            using (var db = new CarelikeThemeEntities())
            {
                try
                {
                    var mailSettings = db.Tbl_MailSettings.FirstOrDefault();
                    if (mailSettings != null)
                    {
                        var mail = new MailMessage
                        {
                            IsBodyHtml = true,
                            Body = body,
                            From = new MailAddress(mailSettings.UserName, mailSettings.FromName)
                        };

                        mail.To.Add(emailId);
                        mail.Subject = subject;

                        if (!string.IsNullOrEmpty(attachmentFile))
                        {
                            var attachment = new Attachment(attachmentFile);
                            mail.Attachments.Add(attachment);
                        }

                        var cred = new NetworkCredential(mailSettings.UserName, mailSettings.Password);
                        var smtp = new SmtpClient(mailSettings.ServerHost, Convert.ToInt16(mailSettings.ServerPort))
                        {
                            EnableSsl = mailSettings.SSL,
                            DeliveryMethod = SmtpDeliveryMethod.Network,
                            UseDefaultCredentials = false,
                            Credentials = cred
                        };
                        smtp.Send(mail);
                    }
                }
                catch (Exception ex)
                {
                    LogFile.AddException("SendEmail Email", ex.Message);
                }
            }
        }
    }
}