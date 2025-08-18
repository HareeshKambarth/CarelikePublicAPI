namespace Carelike.Models.AdminModel
{
    public class MailSettingModel
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public string FromName { get; set; }
        public string ServerHost { get; set; }
        public int? ServerPort { get; set; }
        public bool Ssl { get; set; }
        public bool Sra { get; set; }
    }
}