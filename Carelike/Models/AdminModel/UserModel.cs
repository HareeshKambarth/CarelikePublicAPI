using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace Carelike.Models.AdminModel
{
    public class UserModel
    {
        public UserModel()
        {
            ApplicationList = new List<ApplicationList>();
            LstDirectLogins = new List<DirectLogin>();
        }
        
        public int ClientId { get; set; }
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public string Email { get; set; }
        public string Username { get; set; }
        public string Logo { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }

        public List<ApplicationList> ApplicationList { get; set; }
        public List<DirectLogin> LstDirectLogins { get; set; }
        public List<StateList> StateList { get; set; }

        public string ClientName { get; set; }
        public string Address { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
    }



    public class ApplicationList
    {
        public int AppId { get; set; }
        public string AppName { get; set; }
        public string AppLogo { get; set; }
        public string AppSelected { get; set; }
        public string AppLinces { get; set; }
    }

    public class StateList
    {
        public string StateCode { get; set; }
        public string StateName { get; set; }
        public string StateSelected { get; set; }
    }

    public class DirectLogin
    {
        public string ApplicationName { get; set; }
        public string ApplicationLink { get; set; }
        public string DirectLoginlink { get; set; }
        public string Loginlink { get; set; }
        public string AppLogo { get; set; }
        public int AppId { get; set; }
        public string RefId { get; set; }
    }

    public static class SelfieBoothSuperAdminId
    {
        public static string SuperAdmin { get { return "6088220a-3638-4e40-98ae-b402b62b8126"; } }
    }
    public static class SelfieBoothRoleId
    {
        public static string SuperAdmin { get { return "6088220a-3638-4e40-98ae-b402b62b8126"; } }
        public static string CompanyAdmin { get { return "6188220a-3638-4e40-98ae-b402b62b8126"; } }
        public static string Default { get { return "ebdb33b0-1f0d-4369-b963-1b74c9a2f8bb"; } }

    }
}