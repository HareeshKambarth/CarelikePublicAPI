using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Carelike.Helper;
using Carelike.Models.AdminModel;
using Newtonsoft.Json.Linq;
using Microsoft.AspNet.Identity;

namespace Carelike.Models.Repository
{
    public class UserRepository : IDisposable
    {
        readonly CarelikeThemeEntities _db = new CarelikeThemeEntities();
        readonly CareLikeDbEntities _cdb = DbContext.DbEntities();
        //readonly UploadRepository _uploadRepo = new UploadRepository();

        #region Get Admin Users List
        /// <summary>
        /// GetUsersList
        /// </summary>
        /// <param name="searchfilter"></param>
        /// <param name="sortCol"></param>
        /// <param name="sortOrder"></param>
        /// <returns></returns>
        public IEnumerable<UserModel> GetUsersList(string searchfilter, string sortCol, string sortOrder)
        {
            try
            {
                IList<UserModel> usersList = new List<UserModel>();
                if (HttpContext.Current.Session["UserId"] != null)
                {
                    var query = (from m in _db.Tbl_Client
                                 where m.IsDeleted == false && m.ClientId != 1
                                 select new { m.ClientId, m.Username, m.Password, m.CreatedDate, m.ModifiedDate, m.Firstname, m.Lastname, m.Email, m.IsActive, m.IsDeleted }).OrderByDescending(x => x.ModifiedDate).ToList();

                    #region Searching
                    if (!string.IsNullOrEmpty(searchfilter))
                        query = query.Where(e => (!String.IsNullOrEmpty(e.Username) && e.Username.ToUpper().Contains(searchfilter.ToUpper()))).ToList();
                    #endregion

                    #region Sorting Acs/Desc

                    /*-------UserName-----------*/
                    if (sortOrder == "asc")
                    {
                        if (sortCol == "1")
                        {
                            query = query.OrderBy(e => e.Username).ToList();
                        }
                    }
                    else
                    {
                        if (sortCol == "1")
                        {
                            query = query.OrderByDescending(e => e.Username).ToList();
                        }
                    }
                    #endregion

                    foreach (var userData in query)
                    {
                        var auserModel = new UserModel();
                        {
                            auserModel.ClientId = userData.ClientId;
                            auserModel.Firstname = userData.Firstname;
                            auserModel.Lastname = userData.Lastname;
                            auserModel.Email = userData.Email;
                            auserModel.Username = userData.Username;
                            auserModel.Password = userData.Password;
                            auserModel.CreatedDate = userData.CreatedDate;
                            auserModel.ModifiedDate = userData.ModifiedDate;
                            auserModel.IsActive = userData.IsActive;
                            auserModel.IsDeleted = userData.IsDeleted;
                            usersList.Add(auserModel);
                        };
                    }
                }
                return usersList;
            }
            catch (Exception e)
            {
                LogFile.AddException("GetUsersList", e.Message);
                return null;
            }
        }
        #endregion

        #region Add/Edit Users
        /// <summary>
        /// SaveUser
        /// </summary>
        /// <param name="users"></param>
        /// <returns></returns>
        public bool SaveUser(UserModel users)
        {
            try
            {
                var aUserdata = _db.Tbl_Client.Find(users.ClientId);
                var aUserTable = new Tbl_Client();
                var hasher = new PasswordHasher();
                string hashedPassword = hasher.HashPassword(users.Password);
                if (aUserdata == null)
                {
                    aUserTable.Firstname = users.Firstname;
                    aUserTable.Lastname = users.Lastname;
                    aUserTable.Email = users.Email;
                    aUserTable.Password = users.Password;
                    aUserTable.Username = users.Username;
                    aUserTable.CreatedDate = DateTime.Now;
                    aUserTable.ModifiedDate = DateTime.Now;
                    aUserTable.IsActive = true;
                    aUserTable.IsDeleted = false;
                    aUserTable.ClientName = users.ClientName;
                    aUserTable.Latitude = users.Latitude;
                    aUserTable.Longitude = users.Longitude;
                    aUserTable.Logo = users.Logo;
                    aUserTable.Address = users.Address;
                    aUserTable.PasswordHash= hashedPassword;
                    _db.Tbl_Client.Add(aUserTable);

                    #region AdminPanelUserMaster
                    //var userTable = new Tbl_AdminPanelUserMaster();
                    //userTable.ImagePath = users.Logo;
                    //userTable.Email = users.Email;
                    //userTable.Name = users.Firstname + " " + users.Lastname;
                    //userTable.Password = users.Password;
                    //userTable.Username = users.Username;
                    //userTable.RoleId = General.RoleId.Client;
                    //userTable.CreatedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    //userTable.CreatedOn = DateTime.Now;
                    //userTable.IsDeleted = false;
                    //userTable.IsActive = true;
                    //userTable.ModifiedDate = DateTime.Now;
                    //userTable.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    //_db.Tbl_AdminPanelUserMaster.Add(userTable);
                    #endregion
                }
                else
                {
                    _db.Entry(aUserdata).State = EntityState.Modified;
                    aUserdata.Firstname = users.Firstname;
                    aUserdata.Lastname = users.Lastname;
                    aUserdata.Email = users.Email;
                    aUserdata.ModifiedDate = DateTime.Now;
                    aUserdata.Password = users.Password;
                    aUserdata.Username = users.Username;
                    aUserdata.IsActive = true;
                    aUserdata.Address = users.Address;
                    aUserdata.Latitude = users.Latitude;
                    aUserdata.Longitude = users.Longitude;
                    aUserdata.ClientName = users.ClientName;
                    aUserdata.Logo = users.Logo;
                    aUserdata.IsDeleted = false;
                    aUserdata.PasswordHash = hashedPassword;

                    #region Update AdminPanelUserMasters
                    //var userTable = _db.Tbl_AdminPanelUserMaster.FirstOrDefault(a => a.Username == users.Username);
                    //if (userTable != null)
                    //{
                    //    _db.Entry(userTable).State = EntityState.Modified;
                    //    userTable.ImagePath = users.Logo;
                    //    userTable.Email = users.Email;
                    //    userTable.Name = users.Firstname + " " + users.Lastname;
                    //    userTable.Password = users.Password;
                    //    userTable.IsActive = true;
                    //    userTable.ModifiedDate = DateTime.Now;
                    //    userTable.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    //}
                    #endregion

                }
                _db.SaveChanges();

                var userModel = new AdminPanelUserModel()
                {
                    Image = users.Logo,
                    Username = users.Username,
                    Password = users.Password,
                    Email = users.Email,
                    Name = users.Firstname + " " + users.Lastname,
                    IsActive = users.IsActive,
                    RoleId = General.RoleId.Client,
                    
                };
                SaveAdminUser(userModel,hashedPassword);

                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("SaveUser", e.Message);
                return false;
            }
        }

        public bool SaveAdminUser(AdminPanelUserModel users,string hashedPassword)
        {
            try
            {
                var userdata = _db.Tbl_AdminPanelUserMaster.FirstOrDefault(u => u.Username == users.Username && u.IsDeleted == false);
                var userTable = new Tbl_AdminPanelUserMaster();
                if (userdata == null)
                {
                    userTable.ImagePath = users.Image;
                    userTable.Email = users.Email;
                    userTable.Name = users.Name;
                    userTable.Password = users.Password;
                    userTable.Username = users.Username;
                    userTable.RoleId = users.RoleId;
                    userTable.CreatedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    userTable.CreatedOn = DateTime.Now;
                    userTable.IsDeleted = false;
                    userTable.IsActive = true;
                    userTable.ModifiedDate = DateTime.Now;
                    userTable.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    userTable.PasswordHash = hashedPassword;
                    _db.Tbl_AdminPanelUserMaster.Add(userTable);
                }
                else
                {
                    _db.Entry(userdata).State = EntityState.Modified;
                    userdata.ModifiedDate = DateTime.Now;
                    userdata.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    userdata.Email = users.Email.Trim();
                    userdata.Name = users.Name.Trim();
                    userdata.Password = users.Password;
                    userTable.IsDeleted = false;
                    userTable.IsActive = users.IsActive;
                    userdata.RoleId = userdata.RoleId;
                    userdata.ImagePath = users.Image;
                    userdata.PasswordHash = hashedPassword;
                }
                _db.SaveChanges();
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("AdminPanelUserRepository SaveUser", e.Message);
                return false;
            }
        }
        #endregion

        #region GetUserById
        /// <summary>
        /// Get User By Id
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public UserModel GetUserById(int userId)
        {
            try
            {
                var db = new CarelikeThemeEntities();

                var data = (from m in db.Tbl_Client
                            where m.ClientId == userId
                            select new
                            {
                                m.ClientId,
                                m.Firstname,
                                m.Lastname,
                                m.Email,
                                m.Password,
                                m.Username,
                                m.CreatedDate,
                                m.ModifiedDate,
                                m.IsDeleted,
                                m.IsActive,
                                m.Logo,
                                m.Latitude,
                                m.Longitude,
                                m.Address,
                                m.ClientName
                            }).FirstOrDefault();

                var userData = new UserModel();
                {
                    if (data != null)
                    {
                        userData.ClientId = data.ClientId;
                        userData.Firstname = data.Firstname;
                        userData.Lastname = data.Lastname;
                        userData.Email = data.Email;
                        userData.Password = data.Password;
                        userData.Username = data.Username;
                        userData.CreatedDate = data.CreatedDate;
                        userData.Address = data.Address;
                        userData.Latitude = data.Latitude;
                        userData.Longitude = data.Longitude;
                        userData.ClientName = data.ClientName;
                        userData.ModifiedDate = data.ModifiedDate;

                        userData.Logo = data.Logo;
                    }
                }
                return userData;
            }
            catch (Exception e)
            {
                LogFile.AddException("GetUserById", e.Message);
                return null;
            }
        }
        #endregion

        #region Activate/Deactive User
        /// <summary>
        /// SetActiveDeactive
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public string SetActiveDeactive(int userId)
        {
            try
            {
                var data = _db.Tbl_Client.Find(userId);
                var tblAdminPanelUserMaster = _db.Tbl_AdminPanelUserMaster.FirstOrDefault(um => um.Username == data.Username);
                string isactiveMsg = (data.IsActive ? "deactivated" : "activated");
                if (tblAdminPanelUserMaster != null && tblAdminPanelUserMaster.IsActive)
                {
                    tblAdminPanelUserMaster.IsActive = false;
                    _db.Entry(tblAdminPanelUserMaster).CurrentValues.SetValues(tblAdminPanelUserMaster);
                }
                else
                {
                    if (tblAdminPanelUserMaster != null)
                    {
                        tblAdminPanelUserMaster.IsActive = true;
                        _db.Entry(tblAdminPanelUserMaster).CurrentValues.SetValues(tblAdminPanelUserMaster);
                    }
                }
                if (data.IsActive == true)
                {
                    data.IsActive = false;
                    _db.Entry(data).CurrentValues.SetValues(data);
                }
                else
                {
                    data.IsActive = true;
                    _db.Entry(data).CurrentValues.SetValues(data);

                }
                _db.SaveChanges();
                return isactiveMsg;
            }
            catch (Exception e)
            {
                LogFile.AddException("SetActiveDeactive", e.Message);
                return "";
            }

        }
        #endregion

        #region Delete User
        /// <summary>
        /// DeleteUser
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public bool DeleteUser(int userId)
        {
            try
            {
                var db = new CarelikeThemeEntities();
                var userData = db.Tbl_Client.Find(userId);
                if (userData != null)
                {
                    userData.ModifiedDate = DateTime.Now;
                    userData.IsDeleted = true;
                    userData.IsActive = false;
                    db.Entry(userData).CurrentValues.SetValues(userData);
                    db.SaveChanges();

                    #region Delete from Login
                    try
                    {
                        var adminData = db.Tbl_AdminPanelUserMaster.FirstOrDefault(a => a.Username == userData.Username && a.IsDeleted == false);
                        if (adminData != null)
                        {
                            adminData.ModifiedDate = DateTime.Now;
                            adminData.IsDeleted = true;
                            adminData.IsActive = false;
                            db.Entry(adminData).CurrentValues.SetValues(adminData);
                            db.SaveChanges();
                        }
                    }
                    catch (Exception e)
                    {
                        LogFile.AddException("DeleteUser", e.Message);
                    }
                    #endregion
                }
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("DeleteUser", e.Message);
                return false;
            }
        }
        #endregion

        #region Delete All Users
        /// <summary>
        /// DeleteAllUser
        /// </summary>
        /// <param name="userIds"></param>
        /// <returns></returns>
        public bool DeleteAllUser(string userIds)
        {
            try
            {
                var db = new CarelikeThemeEntities();
                foreach (var item in userIds.Split(','))
                {
                    var userId = Convert.ToInt64(item);
                    var userData = db.Tbl_Client.Find(userId);
                    if (userData != null)
                    {
                        userData.ModifiedDate = DateTime.Now;
                        userData.IsDeleted = true;
                        userData.IsActive = false;
                        db.Entry(userData).CurrentValues.SetValues(userData);
                    }
                }
                db.SaveChanges();
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("DeleteAllUser", e.Message);
                return false;
            }
        }
        #endregion

        #region ApplicationList
        /// <summary>
        /// ApplicationList
        /// </summary>
        /// <returns></returns>
        public List<ApplicationList> ApplicationList()
        {
            List<ApplicationList> lstApplication = new List<ApplicationList>();
            try
            {
                using (var db = new CarelikeThemeEntities())
                {
                    lstApplication = (from a in db.Tbl_Application
                                      where a.IsDeleted == false && a.IsActive
                                      select new ApplicationList()
                                      {
                                          AppId = a.AppId,
                                          AppName = a.AppName,
                                          AppLogo = a.Logo,
                                      }).ToList();
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            return lstApplication;
        }

        /// <summary>
        /// DirectLogin
        /// </summary>
        /// <param name="Userid"></param>
        /// <returns></returns>
        public List<DirectLogin> DirectLogin(int Userid)
        {
            List<DirectLogin> lstDirectLogin = new List<DirectLogin>();
            try
            {
                using (var db = new CarelikeThemeEntities())
                {
                    lstDirectLogin = (from a in db.Tbl_Application
                                      join ua in db.Tbl_UserApp on a.AppId equals ua.AppId
                                      join u in db.Tbl_Client on ua.UserId equals u.ClientId
                                      where a.IsDeleted == false && a.IsActive && u.IsActive && u.IsDeleted == false && ua.UserId == Userid
                                      select new DirectLogin()
                                      {
                                          ApplicationLink = a.Url,
                                          ApplicationName = a.AppName,
                                          AppLogo = a.Logo,
                                          AppId = a.AppId,
                                          RefId = ua.RefId,
                                          Loginlink = a.DirectLoginUrl,
                                          DirectLoginlink = a.DirectLoginUrl + "?username=" + u.Username + "&password=" + u.Password
                                      }).ToList();
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            return lstDirectLogin;
        }

        /// <summary>
        /// GetApplicationListByUserId
        /// </summary>
        /// <param name="UserId"></param>
        /// <returns></returns>
        public List<ApplicationList> GetApplicationListByUserId(int UserId)
        {
            List<ApplicationList> lstApplication = new List<ApplicationList>();
            try
            {
                using (var db = new CarelikeThemeEntities())
                {
                    var data = (from a in db.Tbl_Application
                                where a.IsDeleted == false && a.IsActive == true
                                select new ApplicationList()
                                {
                                    AppId = a.AppId,
                                    AppName = a.AppName,
                                    AppLogo = a.Logo,
                                    AppSelected = "no"
                                }).ToList();

                    var UserApp = (from a in db.Tbl_UserApp where a.UserId == UserId select a).ToList();
                    foreach (var item in data)
                    {
                        if (!string.IsNullOrEmpty(item.AppLogo))
                        {
                            string logo = item.AppLogo.Split('/').Last();
                            item.AppLogo = item.AppLogo.Replace(logo, "Thumb_" + logo);
                        }
                        foreach (var item1 in UserApp)
                        {
                            if (Convert.ToInt32(item.AppId) == item1.AppId)
                            {
                                item.AppSelected = "yes";
                                item.AppLinces = Convert.ToString(item1.NoOfLicence);
                                break;
                            }
                        }
                    }
                    lstApplication = data;
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            return lstApplication;
        }
        #endregion

        #region User App Mapping
        /// <summary>
        /// User App Mapping
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="appidlist"></param>
        /// <returns></returns>
        public bool User_AppMapping(string userId, string appidlist)
        {
            bool flag = false;
            try
            {
                int uid = Convert.ToInt32(userId);
                #region Remove CustomerStateMapping from table
                _db.Database.ExecuteSqlCommand("Delete from Tbl_UserApp where UserId = " + uid + "");
                #endregion

                #region Insert mapping data and application related data
                if (!string.IsNullOrEmpty(appidlist))
                {
                    var idWithData = appidlist.Trim(',').Split(',');
                    if (idWithData.Length > 0)
                    {
                        foreach (var ids in idWithData)
                        {
                            var appids = ids.Split('~');
                            int appid = Convert.ToInt32(appids[0]);
                            int userid = Convert.ToInt32(userId);

                            var applicationdetails = _db.Tbl_Application.FirstOrDefault(a => a.AppId == appid);
                            var userdetails = _db.Tbl_Client.FirstOrDefault(u => u.ClientId == userid);
                            if (applicationdetails != null && userdetails != null)
                            {

                                #region Insert record to UserApp
                                var objtbusapp = new Tbl_UserApp();
                                objtbusapp.AppId = Convert.ToInt32(appids[0]);
                                if (!string.IsNullOrEmpty(Convert.ToString(appids[1])))
                                {
                                    objtbusapp.NoOfLicence = 1;
                                }
                                objtbusapp.UserId = Convert.ToInt32(userId);
                                objtbusapp.CreatedDate = DateTime.Now;
                                objtbusapp.RefId = "";
                                _db.Tbl_UserApp.Add(objtbusapp);
                                _db.SaveChanges();
                                #endregion

                                #region Assign RoleId
                                if (applicationdetails.AppName.ToLower().Contains("ms society") || appid == 6)
                                {
                                    //HttpContext.Current.Session["UserId"];
                                    var userdata = _db.Tbl_AdminPanelUserMaster.FirstOrDefault(u => u.Username == userdetails.Username && u.IsActive == true && u.IsDeleted == false);
                                    if (userdata != null)
                                    {
                                        _db.Entry(userdata).State = EntityState.Modified;
                                        userdata.ModifiedDate = DateTime.Now;
                                        userdata.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                                        userdata.RoleId = 11;
                                        _db.SaveChanges();
                                    }
                                }
                                else if (applicationdetails.AppName.ToLower().Contains("healthlink") || appid == 7)
                                {
                                    //HttpContext.Current.Session["UserId"];
                                    var userdata = _db.Tbl_AdminPanelUserMaster.FirstOrDefault(u => u.Username == userdetails.Username && u.IsActive == true && u.IsDeleted == false);
                                    if (userdata != null)
                                    {
                                        _db.Entry(userdata).State = EntityState.Modified;
                                        userdata.ModifiedDate = DateTime.Now;
                                        userdata.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                                        userdata.RoleId = 10;
                                        _db.SaveChanges();
                                    }
                                }
                                #endregion
                            }
                        }
                    }
                }
                #endregion
                return true;
            }
            catch (Exception ex)
            {
                LogFile.AddException("User_AppMapping", ex.Message + Environment.NewLine + ex.StackTrace);
                return flag;
            }
        }
        #endregion

        #region Api Methods
        /// <summary>
        /// RemoveAppAcceses
        /// </summary>
        /// <param name="UserName"></param>
        /// <param name="AppId"></param>
        /// <returns></returns>
        public bool RemoveAppAcceses(string UserName, int AppId)
        {
            try
            {
                var dataexist = _db.Tbl_Client.FirstOrDefault(a => a.Username == UserName);
                if (dataexist != null)
                {
                    _db.Database.ExecuteSqlCommand("delete from Tbl_UserApp where AppId=" + AppId + " and UserId=" + dataexist.ClientId);
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("RemoveAppAcceses", ex.Message);
            }
            return false;
        }
        #endregion

        #region Dispose
        private bool _disposed = false;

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

        #region Userfull Methods
        public string LoginRandomNumber()
        {
            //string rNumber;
            return "1";
        }
        private static long GetCurrentCounter()
        {
            DateTime UNIX_EPOCH = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            return GetCurrentCounter(DateTime.UtcNow, UNIX_EPOCH, 30);
        }
        private static long GetCurrentCounter(DateTime now, DateTime epoch, int timeStep)
        {
            return (long)(now - epoch).TotalSeconds / timeStep;
        }
        public string GeneratePassword()
        {
            string secret = "000111"; int digits = 10;
            long iterationNumber = GetCurrentCounter();
            byte[] counter = BitConverter.GetBytes(iterationNumber);
            if (BitConverter.IsLittleEndian)
                Array.Reverse(counter);
            byte[] key = Encoding.ASCII.GetBytes(secret);
            HMACSHA1 hmac = new HMACSHA1(key, true);
            byte[] hash = hmac.ComputeHash(counter);
            int offset = hash[hash.Length - 1] & 0xf;
            // Convert the 4 bytes into an integer, ignoring the sign.
            int binary =
                ((hash[offset] & 0x7f) << 24)
                | (hash[offset + 1] << 16)
                | (hash[offset + 2] << 8)
                | (hash[offset + 3]);
            // Limit the number of digits
            int password = binary % (int)Math.Pow(10, digits);
            // Pad to required digits
            string generated = password.ToString(new string('0', digits));
            //using (var context = new HardRockEntities())
            //{
            //    int isExist = (from su in context.TblSystemUsers where su.AuthToken == generated select su).Count();
            //    if (isExist > 0)
            //    {
            //        generated = GeneratePassword();
            //    }
            //}
            return generated;
        }

        static byte[] GenerateSaltedHash(byte[] plainText, byte[] salt)
        {
            HashAlgorithm algorithm = new SHA256Managed();

            byte[] plainTextWithSaltBytes =
              new byte[plainText.Length + salt.Length];

            for (int i = 0; i < plainText.Length; i++)
            {
                plainTextWithSaltBytes[i] = plainText[i];
            }
            for (int i = 0; i < salt.Length; i++)
            {
                plainTextWithSaltBytes[plainText.Length + i] = salt[i];
            }

            return algorithm.ComputeHash(plainTextWithSaltBytes);
        }

        public string CompanyRandomNumber()
        {
            //string rNumber;
            //using (var context = new HardRockEntities())
            //{
            //    var opParam = new ObjectParameter("result", typeof(string));
            //    context.Pro_GenerateCompanyRandomNumber(opParam);
            //    rNumber = Convert.ToString(opParam.Value);
            //}
            return "1";
        }

        #region ResizeImage
        public string ResizeImage(int maxHeight, int maxwidth, string filePath, string FileName)
        {
            var thumb = "";
            try
            {
                using (var image = Image.FromFile(General.ImagePath() + filePath))
                using (var newImage = ScaleImage(image, maxHeight, maxwidth))
                {
                    //thumb = "/Content/Upload/CharityLogo/Thumb/Thumb_" + Guid.NewGuid() + ".jpg";
                    thumb = "/Content/Upload/SelfieBooth/Thumb/";
                    if (!System.IO.Directory.Exists(General.ImagePath() + thumb))
                    {
                        System.IO.Directory.CreateDirectory(General.ImagePath() + thumb);
                    }
                    var fullPath = General.ImagePath() + thumb + FileName;
                    newImage.Save(fullPath, ImageFormat.Jpeg);
                }
            }
            catch (Exception ex)
            {
                LogFile.AddException("GetSmallThumb", ex.Message + " Source: " + ex.Message + " Stack Trace: " + ex.StackTrace);
            }
            return thumb;
        }
        #endregion

        private static System.Drawing.Image ScaleImage(System.Drawing.Image image, int newHeight = 100, int newWidth = 100)
        {
            var newImage = new Bitmap(newWidth, newHeight);

            using (var graphics = Graphics.FromImage(newImage))
            {
                graphics.CompositingMode = CompositingMode.SourceCopy;
                graphics.CompositingQuality = CompositingQuality.HighQuality;
                graphics.SmoothingMode = SmoothingMode.HighQuality;
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                graphics.DrawImage(image, 0, 0, newWidth, newHeight);
            }
            return newImage;
        }
        #endregion

        #region User State Mapping
        public List<StateList> StateList()
        {
            List<StateList> lstState = new List<StateList>();
            try
            {
                using (var db = new CareLikeDbEntities())
                {
                    lstState = (from a in db.GetStateName()
                                select new StateList()
                                {
                                    StateCode = a.State,
                                    StateName = a.State
                                }).ToList();
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            return lstState;
        }
        public List<StateList> GetStateListByUserId(int UserId)
        {
            List<StateList> lstStates = new List<StateList>();
            try
            {
                var data = (from a in _cdb.GetStateName()
                            select new StateList()
                            {
                                StateCode = a.State,
                                StateName = a.State,
                                StateSelected = "no"
                            }).ToList();

                var UserApp = (from a in _db.Tbl_UserState where a.UserId == UserId select a).ToList();
                foreach (var item in data)
                {
                    foreach (var item1 in UserApp)
                    {
                        if (item.StateCode == item1.StateCode)
                        {
                            item.StateSelected = "yes";
                            break;
                        }
                    }
                }
                lstStates = data;
            }
            catch (Exception ex)
            {

                throw ex;
            }
            return lstStates;
        }

        public bool User_StateMapping(string userId, string statelist)
        {
            try
            {
                int uid = Convert.ToInt32(userId);
                #region Remove CustomerStateMapping from table
                _db.Database.ExecuteSqlCommand("Delete from Tbl_UserState where UserId = " + uid + "");
                #endregion

                #region Insert mapping data and application related data
                if (!string.IsNullOrEmpty(statelist))
                {
                    var idWithData = statelist.Trim().TrimEnd(',').Split(',');
                    if (idWithData.Length > 0)
                    {
                        foreach (var ids in idWithData)
                        {
                            string state = ids.Trim();
                            #region Insert record to UserState
                            var objtbusstate = new Tbl_UserState();
                            objtbusstate.StateCode = ids.Trim();
                            objtbusstate.UserId = Convert.ToInt32(userId);
                            objtbusstate.CreatedDate = DateTime.Now;
                            _db.Tbl_UserState.Add(objtbusstate);
                            #endregion
                        }
                        _db.SaveChanges();
                    }
                }
                #endregion
                return true;
            }
            catch (Exception ex)
            {
                LogFile.AddException("UserRepository User_StateMapping", ex.Message + Environment.NewLine + ex.StackTrace);
                return false;
            }
        }
        #endregion

        #region No Fax data
        public List<StateList> GetStateList()
        {
            List<StateList> lstStates = new List<StateList>();
            try
            {
                var data = (from a in _cdb.GetStateName()
                            select new StateList()
                            {
                                StateCode = a.State,
                                StateName = a.State,
                                StateSelected = "no"
                            }).ToList();
                lstStates = data;
            }
            catch (Exception ex)
            {

                throw ex;
            }
            return lstStates;
        }
        #endregion
    }
}