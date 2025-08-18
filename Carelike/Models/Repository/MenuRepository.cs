using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using Carelike.Models.AdminModel;
using System.Data.Entity;
using Carelike.Helper;

namespace Carelike.Models.Repository
{
    public class MenuRepository : IDisposable
    {
        private readonly CarelikeThemeEntities _db = new CarelikeThemeEntities();

        #region Get Menu List
        /// <summary>
        /// Get Menu List
        /// </summary>
        /// <param name="skipRows"></param>
        /// <param name="perPage"></param>
        /// <param name="searchfilter"></param>
        /// <param name="sortCol"></param>
        /// <param name="sortOrder"></param>
        /// <returns></returns>
        public IEnumerable<MenuModel> GetMenuList(int? skipRows, int? perPage, string searchfilter, string sortCol, string sortOrder)
        {
            try
            {
                IList<MenuModel> menuList = new List<MenuModel>();
                var query = _db.GetMenuList(searchfilter, sortCol, sortOrder, skipRows, perPage).ToList();

                foreach (var pageData in query)
                {
                    var pageModel = new MenuModel();
                    {
                        pageModel.MenuId = pageData.MenuId;
                        pageModel.MenusName = pageData.MenuName;
                        pageModel.ControllerName = pageData.ControllerName;
                        pageModel.ActionName = pageData.ActionName;
                        pageModel.ParentMenuId = pageData.ParentId;
                        pageModel.OrderBy = pageData.OrderBy;
                        pageModel.MenuIcon = pageData.MenuIcon;
                        pageModel.IsActive = pageData.IsActive;
                        pageModel.CreatedOn = pageData.CreatedOn;
                        pageModel.IsDeleted = pageData.IsDeleted;
                        pageModel.TotalRows = pageData.TotalRows;
                        menuList.Add(pageModel);
                    }
                }
                return menuList;
            }
            catch (Exception e)
            {
                LogFile.AddException("MenuRepository GetMenuList", e.Message);
                return null;
            }
        }
        #endregion

        #region Add/Edit Menu
        /// <summary>
        /// Save Menu
        /// </summary>
        /// <param name="menus"></param>
        /// <returns></returns>
        public bool SaveMenu(MenuModel menus)
        {
            try
            {
                var menuTbl = new Tbl_MenuMaster();
                if (menus.MenuId == 0)
                {
                    menuTbl.MenuName = menus.MenusName;
                    if (menus.ControllerName != null)
                        menuTbl.ControllerName = menus.ControllerName.Trim();
                    if (menus.ActionName != null)
                        menuTbl.ActionName = menus.ActionName.Trim();
                    menuTbl.ParentId = menus.ParentMenuId;
                    menuTbl.OrderBy = menus.OrderBy;
                    menuTbl.MenuIcon = menus.MenuIcon;
                    menuTbl.IsActive = true;
                    menuTbl.IsDeleted = false;
                    menuTbl.CreatedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    menuTbl.CreatedOn = DateTime.Now;
                    menuTbl.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    menuTbl.ModifiedOn = DateTime.Now;
                    _db.Tbl_MenuMaster.Add(menuTbl);
                }
                else
                {
                    var menu = _db.Tbl_MenuMaster.Find(menus.MenuId);
                    _db.Entry(menu).State = EntityState.Modified;
                    menu.ModifiedOn = DateTime.Now;
                    menu.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                    menu.MenuName = menus.MenusName;
                    if (menus.ControllerName != null)
                        menu.ControllerName = menus.ControllerName.Trim();
                    if (menus.ActionName != null)
                        menu.ActionName = menus.ActionName.Trim();
                    menu.ParentId = menus.ParentMenuId;
                    menu.OrderBy = menus.OrderBy;
                    menu.MenuIcon = menus.MenuIcon;
                }
                _db.SaveChanges();
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("MenuRepository SaveMenu", e.Message);
                return false;
            }
        }

        #endregion

        #region Activate/Deactive Menu
        /// <summary>
        /// SetActiveDeactive
        /// </summary>
        /// <param name="menuId"></param>
        /// <returns></returns>
        public string SetActiveDeactive(int menuId)
        {
            try
            {
                var data = _db.Tbl_MenuMaster.Find(menuId);
                var isActiveMsg = (data.IsActive ? "deactivated" : "activated");
                if (data.IsActive)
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
                return isActiveMsg;
            }
            catch (Exception e)
            {
                LogFile.AddException("MenuRepository SetActiveDeactive", e.Message);
                return "";
            }
        }
        #endregion

        #region Delete Menu
        /// <summary>
        /// Delete Menu
        /// </summary>
        /// <param name="menuId"></param>
        /// <returns></returns>
        public bool DeleteMenu(int menuId)
        {
            try
            {
                var menuData = _db.Tbl_MenuMaster.Find(menuId);
                if (menuData != null)
                {
                    menuData.ModifiedOn = DateTime.Now;
                    menuData.IsDeleted = true;
                    _db.Entry(menuData).CurrentValues.SetValues(menuData);
                    _db.SaveChanges();
                }
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("MenuRepository DeleteMenu", e.Message);
                return false;
            }
        }

        public bool DeleteAllMenus(string menuIds)
        {
            try
            {
                foreach (var item in menuIds.Split(','))
                {
                    var menuId = Convert.ToInt64(item);
                    var menuData = _db.Tbl_MenuMaster.Find(menuId);
                    if (menuData != null)
                    {
                        menuData.ModifiedOn = DateTime.Now;
                        menuData.IsDeleted = true;
                        menuData.ModifiedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
                        _db.Entry(menuData).CurrentValues.SetValues(menuData);
                    }
                }
                _db.SaveChanges();
                return true;
            }
            catch (Exception e)
            {
                LogFile.AddException("MenuRepository DeleteAllMenus", e.Message);
                return false;
            }
        }
        #endregion

        #region Get MenuData By Id
        /// <summary>
        /// Get Menu Data By Id
        /// </summary>
        /// <param name="menuId"></param>
        /// <returns></returns>
        public MenuModel GetMenuDataById(int menuId)
        {
            try
            {
                var menuData = new MenuModel();
                var data = _db.Tbl_MenuMaster.FirstOrDefault(x => x.MenuId == menuId);
                if (data != null)
                {
                    menuData.MenuId = data.MenuId;
                    menuData.MenusName = data.MenuName;
                    menuData.ControllerName = data.ControllerName;
                    menuData.ActionName = data.ActionName;
                    menuData.ParentMenuId = data.ParentId;
                    menuData.OrderBy = data.OrderBy;
                    menuData.MenuIcon = data.MenuIcon;
                    menuData.CreatedOn = data.CreatedOn;
                    menuData.ModifiedOn = data.ModifiedOn;
                    menuData.CreatedBy = data.CreatedBy;
                    menuData.ModifiedBy = data.ModifiedBy;
                    menuData.IsDeleted = data.IsDeleted;
                    menuData.IsActive = data.IsActive;

                    if (data.MenuIcon != null)
                    {
                        var menuIcon = _db.Tbl_MenuIcon.FirstOrDefault(m => m.Id == data.MenuIcon);
                        if (menuIcon != null)
                            menuData.Iconname = menuIcon.IconClass;
                    }
                }
                return menuData;
            }
            catch (Exception e)
            {
                LogFile.AddException("MenuRepository GetMenuDataById", e.Message);
                return null;
            }
        }
        #endregion

        #region Dispose
        private bool _disposed;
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
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        #endregion
    }
}