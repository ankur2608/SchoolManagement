using School_Management.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace School_Management.Controllers
{
    public class HomeController : BaseController
    {
        private SchoolManagementEntities db = new SchoolManagementEntities();

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

        public ActionResult Login()
        {
            if (Session["UserRole"] != null)
            {
                return RedirectToAction("Dashboard", Session["UserRole"].ToString());
            }

            return View();
        }
        [HttpPost]
        public ActionResult Login(string emailId, string password, string role)
        {
            if (string.IsNullOrEmpty(role) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(emailId))
            {
                ModelState.AddModelError("", "All fields are required.");
                return View();
            }

            var login = db.Logins.FirstOrDefault(l =>
                l.emailId == emailId.ToLower() &&
                l.Password == password &&
                l.Role == role
            );

            if (login == null)
            {
                ModelState.AddModelError("", "Invalid credentials.");
                return View();
            }

            if (login.Del == true)
            {
                ModelState.AddModelError("", "Your account has been deactivated.");
                return View();
            }

            db.LoginLogs.Add(new LoginLog
            {
                UserId = login.UserId.ToString(),
                Role = login.Role,
                MobileNo = login.MobileNo,
                IsSuccess = true,
                LoginTimestamp = DateTime.Now
            });
            db.SaveChanges();

            // Set session
            Session["UserRole"] = login.Role;
            Session["UserId"] = login.UserId;
            Session["UserName"] = login.Name;

            // Redirect based on role
            switch (role)
            {
                case "Admin":
                case "SuperAdmin":
                    return RedirectToAction("Dashboard", "Admin");
                case "Teacher":
                    return RedirectToAction("Dashboard", "Teacher");
                case "Student":
                    return RedirectToAction("Dashboard", "Student");
                case "Management":
                    return RedirectToAction("Dashboard", "FeeModule");
                case "Librarian":
                    return RedirectToAction("LibraryDashboard", "Library");
                case "Parents":
                    return RedirectToAction("Dashboard", "Parent");
                default:
                    ModelState.AddModelError("", "Unknown role.");
                    return View();
            }
        }


        public ActionResult ManagementDashboard()
        {
            if (Session["UserRole"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            ViewBag.SkipMenuLoad = true;

            if (Session["UserId"] != null)
            {
                int userId = Convert.ToInt32(Session["UserId"]);
                string userRole = Session["UserRole"].ToString();

                if (userRole == "Management")
                {
                    var teacher = db.OthrStfdetails.FirstOrDefault(s => s.StaffId == userId);
                    if (teacher != null)
                    {
                        ViewBag.UserName = teacher.name;
                    }

                    var assignment = db.UserMenuAssignments.FirstOrDefault(u => u.UserId == userId.ToString());

                    if (assignment != null && !string.IsNullOrEmpty(assignment.PageMenuIds))
                    {
                        var menuIds = assignment.PageMenuIds
                            .Split(',')
                            .Select(id => Convert.ToInt32(id))
                            .ToList();

                        var assignedMenus = db.PageMenus
                            .Where(p => menuIds.Contains(p.id) && !p.isdeleted)
                            .ToList();

                        ViewBag.AssignedMenus = assignedMenus;
                    }
                }
            }

            return View();
        }







        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();

            return RedirectToAction("Login", "Home");
        }


        public ActionResult StudentEnquiry()
        {
            var classes = db.AddClasses.Select(c => new SelectListItem
            {
                Value = c.ClassId.ToString(),
                Text = c.ClassName
            }).ToList();

            ViewBag.Classes = new SelectList(classes, "Value", "Text");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SubmitEnquiry(StudentEnquiry enquiry)
        {
            if (ModelState.IsValid)
            {
                var selectedClassId = enquiry.ClassInterested;
                var selectedClass = db.AddClasses
                    .FirstOrDefault(c => c.ClassName == selectedClassId);

                if (selectedClass != null)
                {
                    enquiry.ClassInterested = selectedClass.ClassName;
                }

                enquiry.CreateDate = DateTime.Now;
                db.StudentEnquiries.Add(enquiry);
                db.SaveChanges();

                return RedirectToAction("ThankYou", new { enquiryId = enquiry.EnquiryID });
            }

            return View("StudentEnquiry");
        }

        public ActionResult ThankYou(int enquiryId)
        {
            ViewBag.EnquiryID = enquiryId;
            return View();
        }
    }



}