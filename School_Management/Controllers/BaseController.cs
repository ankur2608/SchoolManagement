using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using School_Management.Models;

namespace School_Management.Controllers
{
    public class BaseController : Controller
    {
        protected SchoolManagementEntities db = new SchoolManagementEntities();

        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var userRole = Session["UserRole"]?.ToString();

            if (!string.IsNullOrEmpty(userRole))
            {
                if (userRole == "Admin")
                {
                    // 🔥 Super Admin sees everything
                    ViewBag.AssignedMenus = db.PageMenus
                        .Where(p => !p.isdeleted)
                        .OrderBy(p => p.display_name)
                        .ToList();
                }
                else
                {
                    LoadAssignedMenus(); // for Teacher, Student, etc.
                }
            }

            base.OnActionExecuting(filterContext);
        }

        private void LoadAssignedMenus()
        {
            if (Session["UserId"] != null)
            {
                int userId = Convert.ToInt32(Session["UserId"]);
                var assignment = db.UserMenuAssignments
                    .Where(u => u.UserId == userId.ToString())
                    .OrderByDescending(a => a.AssignedOn)
                    .FirstOrDefault();

                if (assignment != null && !string.IsNullOrEmpty(assignment.PageMenuIds))
                {
                    var menuIds = assignment.PageMenuIds
                        .Split(',').Select(int.Parse).ToList();

                    ViewBag.AssignedMenus = db.PageMenus
                        .Where(m => menuIds.Contains(m.id) && !m.isdeleted)
                        .OrderBy(m => m.display_name)
                        .ToList();
                }
                else
                {
                    ViewBag.AssignedMenus = new List<PageMenu>();
                }
            }
        }



    }
}
