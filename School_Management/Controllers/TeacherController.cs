using DocumentFormat.OpenXml.Wordprocessing;
using Newtonsoft.Json;
using School_Management.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;
using iTextSharp.text.pdf;
using iTextSharp.text;
using static School_Management.Models.SyllabusViewModel;
using Microsoft.Ajax.Utilities;
using System.Security.Cryptography.X509Certificates;



namespace School_Management.Controllers
{
    public class TeacherController : BaseController
    {
        private SchoolManagementEntities db = new SchoolManagementEntities();
        public ActionResult Index()
        {

            return View();
        }

        public ActionResult Dashboard()
        {
            if (Session["UserRole"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            if (Session["UserId"] != null)
            {
                int userId = Convert.ToInt32(Session["UserId"]);
                string userName = string.Empty;
                string userRole = Session["UserRole"].ToString();

                if (Session["UserRole"].ToString() == "Teacher")
                {
                    var teacher = db.TchngStfDetails.FirstOrDefault(s => s.idKey == userId);
                    if (teacher != null)
                    {
                        userName = teacher.name;
                    }

                    var assignedPages = db.AssignPages
                 .Include(ap => ap.SMSPage)
                 .Where(ap => ap.Role == userRole && ap.Del == false)
                 .Select(ap => ap.SMSPage)
                 .ToList() ?? new List<SMSPage>();

                    Session["AssignedPages"] = assignedPages;

                    ViewBag.AssignedPages = assignedPages;

                    int unseenNotificationCount;
                    var notifications = GetUserNotifications(userId, out unseenNotificationCount);

                    ViewBag.Notifications = notifications;
                    ViewBag.UnseenNotificationCount = unseenNotificationCount;

                    var teacherAssignment = db.TeacherAssignments.FirstOrDefault(ta => ta.Tid == userId && ta.is_subjecttchr == true);
                    if (teacherAssignment != null)
                    {
                        bool isClassTeacher = teacherAssignment.is_classteacher == true;

                        var totalStudents = db.StuAdmissions
                            .Where(s => s.Class == teacherAssignment.Class && s.section == teacherAssignment.section)
                            .ToList();

                        int totalStudent = totalStudents.Count();

                        ViewBag.TotalStudents = totalStudent;

                        int assignmentCount = db.Assignments
                            .Count(a => a.Class == teacherAssignment.Class
                                        && a.Section == teacherAssignment.section
                                        && a.TeacherId == teacherAssignment.Tid
                                        && (a.IsDeleted == false || a.IsDeleted == null));

                        int totalLeave = db.LeaveRequests
                            .Count(l => l.TeacherId == userId && l.Status == "Approved");

                        int newCircularCount = db.Circulars
                            .Count(c => c.Class == teacherAssignment.Class);

                        ViewBag.UserName = userName;
                        ViewBag.AssignmentCount = assignmentCount;
                        ViewBag.TotalLeave = totalLeave;
                        ViewBag.NewCircularCount = newCircularCount;
                        ViewBag.TeacherPhoto = teacher.photo_path;

                        string currentDay = DateTime.Now.DayOfWeek.ToString();
                        var timetableEntries = db.TimeTables
                            .Where(t => t.TeacherId == userId.ToString() && t.Day == currentDay)
                            .ToList();

                        var subjectNames = db.subjectmasters.ToDictionary(s => s.SubjectID.ToString(), s => s.subjectname);
                        var classNames = db.AddClasses.ToDictionary(c => c.ClassId.ToString(), c => c.ClassName);

                        var timetableViewModel = timetableEntries.Select(t => new TimetableEntry
                        {
                            SubjectName = subjectNames.ContainsKey(t.SubjectId.ToString()) ? subjectNames[t.SubjectId.ToString()] : "Unknown Subject",
                            StartTime = t.StartTime ?? DateTime.MinValue,
                            EndTime = t.EndTime ?? DateTime.MinValue,
                            ClassName = t.ClassId,
                            Section = t.Section
                        }).ToList();

                        var studentAttendanceData = db.StuAttendances
                            .Where(sa => sa.Class == teacherAssignment.Class && sa.Section == teacherAssignment.section)
                            .ToList()
                            .Where(sa => int.TryParse(sa.Day, out int day) && day == DateTime.Now.Day)
                            .GroupBy(sa => new { sa.Status, sa.Class, sa.Section })
                            .Select(g => new
                            {
                                Status = g.Key.Status,
                                ClassId = g.Key.Class,
                                Section = g.Key.Section,
                                Count = g.Count()
                            })
                            .ToList();

                        int presentCount = studentAttendanceData.Where(x => x.Status == "P").Sum(x => x.Count);
                        int lateCount = studentAttendanceData.Where(x => x.Status == "L").Sum(x => x.Count);
                        int absentCount = studentAttendanceData.Where(x => x.Status == "A").Sum(x => x.Count);
                        int totalStudentsCount = presentCount + lateCount + absentCount;


                        var timetableModel = new TimetableViewModel
                        {
                            CurrentDay = currentDay,
                            Timetable = timetableViewModel,
                            PresentCount = presentCount,
                            AbsentCount = absentCount,
                            LateCount = lateCount,
                            TotalStudents = totalStudentsCount,
                            ClassName = teacherAssignment.Class,
                            Section = teacherAssignment.section
                        };

                        ViewBag.Timetable = timetableModel;
                        ViewBag.IsClassTeacher = isClassTeacher;
                        ViewBag.IsAttendanceMarked = totalStudentsCount > 0;
                    }
                    else
                    {
                        ViewBag.Timetable = null;
                    }
                }
            }

            Response.ClearHeaders();
            Response.AddHeader("Cache-Control", "no-cache, no-store, max-age=0, must-revalidate");
            Response.AddHeader("Pragma", "no-cache");

            return View();
        }
        private List<NotificationViewModel> GetUserNotifications(int userId, out int unseenNotificationCount)
        {
            var notifications = db.Notices
                .Where(n => n.Visible == true && n.IsDeleted == false)
                .OrderByDescending(n => n.StartDate)
                .ToList();

            var userNotifications = db.UserNotifications
                .Where(un => un.UserId == userId)
                .ToList();

            var notificationViewModels = notifications.Select(notice => new NotificationViewModel
            {
                NoticeId = notice.NoticeId,
                Category = notice.Category,
                Title = notice.Title,
                Description = notice.Description,
                StartDate = notice.StartDate,
                Seen = userNotifications.Any(un => un.NoticeId == notice.NoticeId && un.Seen)
            })
            .ToList();

            unseenNotificationCount = notificationViewModels.Count(n => !n.Seen);

            return notificationViewModels.Where(n => !n.Seen).ToList();
        }


        [HttpPost]
        public ActionResult MarkAsSeen(int NoticeId)
        {
            try
            {
                int userId = Convert.ToInt32(Session["UserId"]);

                var existingUserNotification = db.UserNotifications
                    .FirstOrDefault(un => un.UserId == userId && un.NoticeId == NoticeId);

                if (existingUserNotification == null)
                {
                    var newUserNotification = new UserNotification
                    {
                        UserId = userId,
                        NoticeId = NoticeId,
                        Seen = true,
                        Role = "Teacher",
                        SeenDate = DateTime.Now,
                        CreateDate = DateTime.Now
                    };

                    db.UserNotifications.Add(newUserNotification);

                    db.SaveChanges();
                }

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in MarkAsSeen: " + ex.Message);
                return Json(new { success = false, error = ex.Message });
            }
        }

        [HttpPost]
        public ActionResult ClearAllNotifications()
        {
            try
            {
                int userId = Convert.ToInt32(Session["UserId"]);

                var userNotifications = db.UserNotifications
                    .Where(un => un.UserId == userId && !un.Seen)
                    .ToList();

                foreach (var userNotification in userNotifications)
                {
                    var newNotification = new UserNotification
                    {
                        UserId = userId,
                        NoticeId = userNotification.NoticeId,
                        Seen = true,
                        Role = "Teacher",
                        SeenDate = DateTime.Now,
                        CreateDate = DateTime.Now
                    };

                    db.UserNotifications.Add(newNotification);
                }

                db.SaveChanges();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in ClearAllNotifications: " + ex.Message);
                return Json(new { success = false, error = ex.Message });
            }
        }

        [HttpGet]
        public ActionResult ChangePassword()
        {
            if (Session["UserId"] == null || Session["UserRole"]?.ToString() != "Management")
                return RedirectToAction("Login", "Home");

            return View(); 
        }


        [HttpPost]
        public ActionResult ChangePassword(string CurrentPassword, string NewPassword, string ConfirmPassword)
        {
            int? userId = Session["UserId"] as int?;
            string role = Session["UserRole"]?.ToString();

            if (userId == null || role != "Teacher")
            {
                TempData["PasswordError"] = "Unauthorized access.";
                return RedirectToAction("TeacherProfile");
            }

            var login = db.Logins.FirstOrDefault(x => x.UserId == userId && x.Role == "Teacher");

            if (login == null || login.Password != CurrentPassword)
            {
                TempData["PasswordError"] = "Current password is incorrect.";
                return RedirectToAction("TeacherProfile");
            }

            if (NewPassword != ConfirmPassword)
            {
                TempData["PasswordError"] = "New password and confirm password do not match.";
                return RedirectToAction("TeacherProfile");
            }

            login.Password = NewPassword;
            db.SaveChanges();

            TempData["PasswordSuccess"] = "Password changed successfully.";
            return RedirectToAction("TeacherProfile");
        }


        private void PopulateDropdowns()
        {
            var classes = db.AddClasses
                            .Where(c => c.IsDeleted == false)
                            .Select(c => new SelectListItem
                            {
                                Value = c.ClassId.ToString(),
                                Text = c.ClassName
                            })
                            .ToList();

            var subjects = db.subjectmasters
                             .Select(s => new SelectListItem
                             {
                                 Value = s.SubjectID.ToString(),
                                 Text = s.subjectname
                             })
                             .ToList();

            ViewBag.Classes = new SelectList(classes, "Value", "Text");
            ViewBag.Sections = new SelectList(new List<SelectListItem>
{
    new SelectListItem { Value = "A", Text = "A" },
    new SelectListItem { Value = "B", Text = "B" },
    new SelectListItem { Value = "C", Text = "C" },
    new SelectListItem { Value = "D", Text = "D" }
}, "Value", "Text");

            ViewBag.Subjects = new SelectList(subjects, "Value", "Text");
            var sessions = new List<SelectListItem>
    {
        new SelectListItem { Value = "2025-2026", Text = "2025-2026" },
        new SelectListItem { Value = "2026-2027", Text = "2026-2027" },
        new SelectListItem { Value = "2027-2028", Text = "2027-2028" },
        new SelectListItem { Value = "2028-2029", Text = "2028-2029" },
        new SelectListItem { Value = "2029-2030", Text = "2029-2030" },
        new SelectListItem { Value = "2030-2031", Text = "2030-2031" }
    };

            ViewBag.Sessions = new SelectList(sessions, "Value", "Text");
        }

        private void Dropdown()
        {
            int teacherId = Convert.ToInt32(Session["UserId"]);
            var teacherAssignments = db.TeacherAssignments.Where(ta => ta.Tid == teacherId).ToList();

            // Distinct classes
            var classes = teacherAssignments
                .Select(ta => ta.Class)
                .Distinct()
                .OrderBy(c => c)
                .Select(c => new SelectListItem
                {
                    Value = c,
                    Text = c
                })
                .ToList();

            // Distinct sections
            var sections = teacherAssignments
                .Select(ta => ta.section)
                .Distinct()
                .OrderBy(s => s)
                .Select(s => new SelectListItem
                {
                    Value = s,
                    Text = s
                })
                .ToList();

            var subjectIds = teacherAssignments.Select(ta => ta.SubjectID).Distinct().ToList();

            // Get distinct subjects
            var subjects = db.subjectmasters
                .Where(s => subjectIds.Contains(s.SubjectID))
                .Select(s => new
                {
                    s.SubjectID,
                    DisplayName = s.subjectname + " (" + s.ptype + ")"
                })
                .ToList();

            ViewBag.Classes = new SelectList(classes, "Value", "Text");
            ViewBag.Sections = new SelectList(sections, "Value", "Text");
            ViewBag.Subjects = new SelectList(subjects, "SubjectID", "DisplayName");
        }

        public ActionResult StudentsList(string selectedClass = null, string selectedSection = null)
        {
            if (Session["UserId"] == null)
            {
                return HttpNotFound("Session expired. Please log in again.");
            }

            int userId = Convert.ToInt32(Session["UserId"]);

            var teacher = db.TchngStfDetails.FirstOrDefault(s => s.idKey == userId);
            if (teacher == null)
            {
                return HttpNotFound("Teacher not found.");
            }

            var teacherAssignments = db.TeacherAssignments
                .Where(ta => ta.Tid == userId && (ta.is_classteacher == true || ta.is_subjecttchr == true))
                .Select(ta => new { ta.Class, ta.section })
                .Distinct()
                .ToList();

            if (!teacherAssignments.Any())
            {
                return HttpNotFound("No classes or sections assigned to this teacher.");
            }

            // Distinct classes and sections for dropdowns
            var classes = teacherAssignments
                .Select(ta => new SelectListItem
                {
                    Value = ta.Class,
                    Text = ta.Class
                })
                .Distinct()
                .OrderBy(c => c.Text)
                .ToList();

            var sections = teacherAssignments
                .Select(ta => new SelectListItem
                {
                    Value = ta.section,
                    Text = ta.section
                })
                .Distinct()
                .OrderBy(s => s.Text)
                .ToList();

            var assignedClasses = teacherAssignments.Select(ta => ta.Class).ToList();
            var assignedSections = teacherAssignments.Select(ta => ta.section).ToList();

            var studentsQuery = db.StuAdmissions
                .Where(s => assignedClasses.Contains(s.Class) && assignedSections.Contains(s.section));

            if (!string.IsNullOrEmpty(selectedClass) && !string.IsNullOrEmpty(selectedSection))
            {
                if (!teacherAssignments.Any(ta => ta.Class == selectedClass && ta.section == selectedSection))
                {
                    ViewBag.ErrorMessage = "You are not assigned to selected Class & Section ";
                    selectedClass = null;
                    selectedSection = null;
                }
                else
                {
                    studentsQuery = studentsQuery.Where(s => s.Class == selectedClass && s.section == selectedSection);
                }
            }
            else if (!string.IsNullOrEmpty(selectedClass))
            {
                studentsQuery = studentsQuery.Where(s => s.Class == selectedClass);
            }
            else if (!string.IsNullOrEmpty(selectedSection))
            {
                studentsQuery = studentsQuery.Where(s => s.section == selectedSection);
            }

            var totalStudents = studentsQuery.ToList();

            var viewModel = new StudentsListViewModel
            {
                Students = totalStudents.Any() ? totalStudents : new List<StuAdmission>(),
                Classes = classes,
                Sections = sections,
                SelectedClass = selectedClass,
                SelectedSection = selectedSection
            };

            return View(viewModel);
        }

        public ActionResult CreateAssignment()
        {
            int teacherId = Convert.ToInt32(Session["UserId"]);
            var teacherAssignments = db.TeacherAssignments.Where(ta => ta.Tid == teacherId).ToList();

            Dropdown();

            return View(new Assignment());
        }

        [HttpPost]
        public ActionResult CreateAssignment(Assignment assignment, string section, HttpPostedFileBase Document)
        {
            if (Session["UserId"] == null)
            {
                return HttpNotFound("Session expired. Please log in again.");
            }

            int teacherId = Convert.ToInt32(Session["UserId"]);

            // Validate Class-Section combination
            var isAssigned = db.TeacherAssignments
                .Any(ta => ta.Tid == teacherId && ta.Class == assignment.Class && ta.section == section);
            if (!isAssigned)
            {
                TempData["ErrorMessage"] = "You are not assigned to this Class-Section combination.";
                Dropdown();
                return View(assignment);
            }

            if (ModelState.IsValid)
            {
                if (Document != null && Document.ContentLength > 0)
                {
                    var fileName = Path.GetFileName(Document.FileName);
                    var path = Path.Combine(Server.MapPath("../UploadedFiles/"), fileName);

                    if (!Directory.Exists(Path.GetDirectoryName(path)))
                    {
                        Directory.CreateDirectory(Path.GetDirectoryName(path));
                    }

                    Document.SaveAs(path);
                    assignment.Document = fileName;
                }

                if (assignment.UploadDate == null)
                {
                    assignment.UploadDate = DateTime.Now;
                }

                assignment.TeacherId = teacherId;
                assignment.IsDeleted = false;
                assignment.CreateDate = DateTime.Now;

                // Set session based on current year like AddCircular
                var currentYear = DateTime.Now.Year;
                var currentMonth = DateTime.Now.Month;
                assignment.Session = currentMonth >= 4
                    ? $"{currentYear}-{currentYear + 1}"
                    : $"{currentYear - 1}-{currentYear}";

                assignment.MultiSubmit = Request.Form["MultiSubmit"] == "true";

                if (Request.Form["Subject"] != null)
                {
                    var selectedSubjectId = Convert.ToInt32(Request.Form["Subject"]);
                    var selectedSubject = db.subjectmasters
                        .FirstOrDefault(s => s.SubjectID == selectedSubjectId);

                    if (selectedSubject != null)
                    {
                        assignment.Subject = selectedSubject.SubjectID.ToString();
                        assignment.SubjectName = (selectedSubject.subjectname + " (" + selectedSubject.ptype + ")").Trim();
                    }
                }

                db.Assignments.Add(assignment);
                db.SaveChanges();
                TempData["Msg"] = "Assignment Created successfully!";

                return RedirectToAction("ViewAssignments");
            }

            Dropdown();
            return View(assignment);
        }


        public ActionResult EditAssignment(int AssignmentId)
        {
            var assignment = db.Assignments.Find(AssignmentId);
            if (assignment == null)
            {
                return HttpNotFound("Invalid Assignment");
            }

            if (assignment.UploadDate.HasValue)
            {
                ViewBag.FormattedUploadDate = assignment.UploadDate.Value.ToString("MM/dd/yyyy");
            }
            else
            {
                ViewBag.FormattedUploadDate = null;
            }

            Dropdown();
            return View(assignment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditAssignment(Assignment model, HttpPostedFileBase document)
        {
            if (Session["UserId"] == null)
            {
                return HttpNotFound("Session expired. Please log in again.");
            }

            int teacherId = Convert.ToInt32(Session["UserId"]);

            // Validate Class-Section combination
            var isAssigned = db.TeacherAssignments
                .Any(ta => ta.Tid == teacherId && ta.Class == model.Class && ta.section == model.Section);
            if (!isAssigned)
            {
                TempData["ErrorMessage"] = "You are not assigned to this Class-Section combination.";
                Dropdown();
                return View(model);
            }

            if (!ModelState.IsValid)
            {
                Dropdown();
                return View(model);
            }

            var existingAssignment = db.Assignments.Find(model.AssignmentId);
            if (existingAssignment == null)
            {
                return HttpNotFound("Assignment not found");
            }

            // Update assignment properties
            existingAssignment.Class = model.Class;
            existingAssignment.Section = model.Section; // Capital 'S' for Section
            existingAssignment.Tittle = model.Tittle;
            existingAssignment.Type = model.Type;

            // Set session based on current year/month, like AddCircular
            var currentYear = DateTime.Now.Year;
            var currentMonth = DateTime.Now.Month; // Get month as integer
            existingAssignment.Session = currentMonth >= 4
                ? $"{currentYear}-{currentYear + 1}"
                : $"{currentYear - 1}-{currentYear}";

            // Handle UploadDate based on checkbox
            bool uploadDateChecked = Request.Form["uploadDateCheckbox"] == "on";
            if (uploadDateChecked && model.UploadDate.HasValue)
            {
                existingAssignment.UploadDate = model.UploadDate;
            }
            else
            {
                existingAssignment.UploadDate = null;
            }

            // Handle MultiSubmit
            existingAssignment.MultiSubmit = Request.Form["MultiSubmit"] == "true";

            // Handle document upload
            if (document != null && document.ContentLength > 0)
            {
                var fileName = Path.GetFileName(document.FileName);
                var uploadPath = Path.Combine(Server.MapPath("~/UploadedFiles/"), fileName);

                var directory = Path.GetDirectoryName(uploadPath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                document.SaveAs(uploadPath);
                existingAssignment.Document = fileName;
            }

            existingAssignment.TeacherId = teacherId;
            existingAssignment.ModDate = DateTime.Now;

            db.SaveChanges();

            TempData["Msg"] = "Assignment updated successfully!";

            return RedirectToAction("ViewAssignments", "Teacher");
        }

        public ActionResult ViewAssignments(string selectedClass = null, string selectedSection = null, string SubjectName = null)
        {
            if (Session["UserId"] == null)
            {
                return HttpNotFound("Session expired. Please log in again.");
            }

            int teacherId = Convert.ToInt32(Session["UserId"]);

            var teacherAssignments = db.TeacherAssignments
                .Where(ta => ta.Tid == teacherId)
                .Select(ta => new { ta.Class, ta.section })
                .Distinct()
                .ToList();

            if (!teacherAssignments.Any())
            {
                ViewBag.ErrorMessage = "No classes or sections assigned to this teacher.";
                return View(new List<Assignment>());
            }

            // Distinct classes and sections for dropdowns
            var classes = teacherAssignments
                .Select(ta => new SelectListItem
                {
                    Value = ta.Class,
                    Text = ta.Class
                })
                .Distinct()
                .OrderBy(c => c.Text)
                .ToList();

            var sections = teacherAssignments
                .Select(ta => new SelectListItem
                {
                    Value = ta.section,
                    Text = ta.section
                })
                .Distinct()
                .OrderBy(s => s.Text)
                .ToList();

            ViewBag.Classes = classes;
            ViewBag.Sections = sections;
            ViewBag.SelectedClass = selectedClass;
            ViewBag.SelectedSection = selectedSection;

            var assignments = db.Assignments
                .Where(a => a.IsDeleted != true && a.TeacherId == teacherId);

            // Validate Class-Section combination
            if (!string.IsNullOrEmpty(selectedClass) && !string.IsNullOrEmpty(selectedSection))
            {
                if (!teacherAssignments.Any(ta => ta.Class == selectedClass && ta.section == selectedSection))
                {
                    ViewBag.ErrorMessage = "You are not assigned to this Class-Section combination.";
                    selectedClass = null;
                    selectedSection = null;
                }
                else
                {
                    assignments = assignments.Where(a => a.Class == selectedClass && a.Section == selectedSection);
                }
            }
            else if (!string.IsNullOrEmpty(selectedClass))
            {
                assignments = assignments.Where(a => a.Class == selectedClass);
            }
            else if (!string.IsNullOrEmpty(selectedSection))
            {
                assignments = assignments.Where(a => a.Section == selectedSection);
            }

            if (!string.IsNullOrEmpty(SubjectName))
            {
                assignments = assignments.Where(a => a.SubjectName == SubjectName);
            }

            var sortedAssignments = assignments.OrderByDescending(a => a.CreateDate).ToList();

            return View(sortedAssignments);
        }
        public ActionResult DownloadDocument(string fileName)
        {
            var filePath = Server.MapPath("../UploadedFiles/" + fileName);

            if (System.IO.File.Exists(filePath))
            {
                return File(filePath, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
            }
            else
            {
                return HttpNotFound("Document not found.");
            }
        }
        [HttpPost]
        public JsonResult DeleteAssignment(int AssignmentId)
        {
            var assignment = db.Assignments.Find(AssignmentId);
            if (assignment == null)
            {
                return Json(new { success = false, message = "Assignment not found" });
            }

            assignment.IsDeleted = true;
            db.SaveChanges();

            return Json(new { success = true, message = "Assignment deleted successfully" });
        }
        public ActionResult ViewSyllabus()
        {
            int teacherId = Convert.ToInt32(Session["UserId"]);

            using (var db = new SchoolManagementEntities())
            {
                var syllabusList = (from s in db.Syllabus
                                    join sm in db.subjectmasters on s.SubjectID equals sm.SubjectID
                                    join ta in db.TeacherAssignments on s.SubjectID equals ta.SubjectID
                                    where ta.Tid == teacherId && s.IsDeleted == false
                                    select new SyllabusViewModel
                                    {
                                        SubjectID = s.SubjectID ?? 0,
                                        SubjectName = sm.subjectname,
                                        UploadedFile = s.UploadedFile,
                                        Class = ta.Class
                                    })
                                    .OrderBy(s => s.Class)
                                    .ToList();

                return View(syllabusList);
            }
        }

        [HttpGet]
        public ActionResult UploadMarks(string className = null, string sectionName = null, string subjectName = null, string examType = null)
        {
            int TeacherId = Convert.ToInt32(Session["UserId"]);
            var teacherAssignments = db.TeacherAssignments.Where(ta => ta.Tid == TeacherId).ToList();

            var classes = teacherAssignments.Select(ta => ta.Class).Distinct().OrderBy(c => c).ToList();
            var sections = teacherAssignments.Select(ta => ta.section).Distinct().ToList();
            var subjectIds = teacherAssignments.Select(ta => ta.SubjectID).Distinct().ToList();


            var subjects = db.subjectmasters
                              .Where(s => subjectIds.Contains(s.SubjectID))
                              .Select(s => new
                              {
                                  s.SubjectID,
                                  DisplayName = s.subjectname + " (" + s.ptype + ")"
                              })
                              .ToList();

            ViewBag.Subjects = new SelectList(subjects, "SubjectID", "DisplayName");
            ViewBag.SubjectID = db.subjectmasters
                    .Where(s => s.SubjectID.ToString() == subjectName)
                    .Select(s => s.SubjectID)
                    .FirstOrDefault();

            ViewBag.Classes = new SelectList(classes);
            ViewBag.Sections = new SelectList(sections);
            ViewBag.ExamTypes = new SelectList(db.ExamTypes.Select(e => e.ExamName).Distinct().ToList());

            if (!string.IsNullOrEmpty(className) && !string.IsNullOrEmpty(sectionName) && !string.IsNullOrEmpty(subjectName) && !string.IsNullOrEmpty(examType))
            {
                ViewBag.CriteriaSelected = true;
                ViewBag.MaxMarks = db.ExamTypes.FirstOrDefault(e => e.ExamName == examType)?.MaximumMarks;
                ViewBag.Students = db.StuAdmissions.Where(s => s.Class == className && s.section == sectionName).ToList();
                ViewBag.ExamType = examType;
                ViewBag.SubjectName = subjectName;
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UploadMarks(List<StudentMark> marks, string examType, int SubjectID, int TeacherId, string className, string sectionName)
        {
            if (marks == null || !marks.Any())
            {
                TempData["ErrorMessage"] = "No marks entered.";
                return RedirectToAction("UploadMarks");
            }

            var maxMarks = db.ExamTypes.FirstOrDefault(e => e.ExamName == examType)?.MaximumMarks;

            foreach (var mark in marks)
            {
                if (string.IsNullOrWhiteSpace(mark.MarksObtained.ToString()))
                {
                    TempData["ErrorMessage"] = "All marks fields must be filled.";
                    return RedirectToAction("UploadMarks");
                }

                db.StudentMarks.Add(new StudentMark
                {
                    RollNumber = mark.RollNumber,
                    Name = mark.Name,
                    Class = mark.Class,
                    Section = mark.Section,
                    MarksObtained = mark.MarksObtained,
                    ExamType = examType,
                    SubjectID = SubjectID,
                    TeacherId = TeacherId,
                    MaximumMarks = maxMarks ?? 0,
                    CreateDate = DateTime.Now
                });
            }

            db.SaveChanges();
            TempData["SMesg"] = "Marks uploaded successfully!";

            return RedirectToAction("ViewMarks", new
            {
                className = className,
                sectionName = sectionName,
                subjectName = SubjectID.ToString(),
                examType = examType
            });
        }

        [HttpGet]
        public ActionResult ViewMarks(string className = null, string sectionName = null, string subjectName = null, string examType = null)
        {
            var teacherId = Convert.ToInt32(Session["UserId"]);
            var teacherAssignments = db.TeacherAssignments.Where(ta => ta.Tid == teacherId).ToList();

            var classes = teacherAssignments.Select(ta => ta.Class).Distinct().OrderBy(c => c).ToList();
            var sections = teacherAssignments.Select(ta => ta.section).Distinct().ToList();
            var subjectIds = teacherAssignments.Select(ta => ta.SubjectID).Distinct().ToList();

            var subjects = db.subjectmasters
                               .Where(s => subjectIds.Contains(s.SubjectID))
                               .Select(s => new
                               {
                                   s.SubjectID,
                                   DisplayName = s.subjectname + " (" + s.ptype + ")"
                               })
                               .ToList();

            ViewBag.Classes = new SelectList(classes);
            ViewBag.Sections = new SelectList(sections);
            ViewBag.Subjects = new SelectList(subjects, "SubjectID", "DisplayName");
            ViewBag.ExamTypes = new SelectList(db.ExamTypes.Select(e => e.ExamName).Distinct().ToList());

            if (!string.IsNullOrEmpty(className) && !string.IsNullOrEmpty(sectionName) && !string.IsNullOrEmpty(subjectName) && !string.IsNullOrEmpty(examType))
            {
                if (int.TryParse(subjectName, out int subjectId))
                {
                    var marks = db.StudentMarks
                                   .Where(sm => sm.Class == className && sm.Section == sectionName && sm.SubjectID == subjectId && sm.ExamType == examType)
                                   .ToList();

                    ViewBag.Marks = marks;
                    ViewBag.CriteriaSelected = true;
                }
                else
                {
                    ViewBag.ErrorMessage = "Invalid subject selected.";
                }
            }

            return View();
        }

        public ActionResult Teachers(string teacherType = "", string assignedClass = "")
        {
            var teachers = db.TchngStfDetails.Where(t => t.del == false).ToList();



            var classTeacherIds = db.TeacherAssignments
                                    .Where(t => t.is_classteacher)
                                    .Select(t => t.Tid)
                                    .ToList();
            var teacherTypes = db.TchngStfDetails
        .Where(t => t.del == false)
        .Select(t => t.type)
        .Distinct()
        .ToList();

            var assignedClasses = db.TeacherAssignments
                //.Where(t => !t.IsDeleted)
                .Select(t => t.Class)
                .Distinct()
                .ToList();

            if (!string.IsNullOrEmpty(teacherType))
            {
                teachers = teachers.Where(t => t.type == teacherType).ToList();
            }

            if (!string.IsNullOrEmpty(assignedClass))
            {
                var teacherIds = db.TeacherAssignments
                    .Where(t => t.Class == assignedClass)
                    .Select(t => t.Tid)
                    .ToList();
                teachers = teachers.Where(t => teacherIds.Contains(t.idKey)).ToList();
            }

            ViewBag.TeacherTypes = teacherTypes;
            ViewBag.AssignedClasses = assignedClasses;


            ViewBag.ClassTeacherIds = classTeacherIds;

            return View(teachers);
        }

        [HttpPost]
        public JsonResult DeleteTeacher(int idKey)
        {
            try
            {
                var teacher = db.TchngStfDetails.FirstOrDefault(t => t.idKey == idKey);
                if (teacher == null)
                {
                    return Json(new { success = false, message = "Teacher not found." });
                }

                teacher.del = true;
                teacher.ModDate = DateTime.Now;

                var login = db.Logins.FirstOrDefault(l => l.UserId == teacher.idKey);
                if (login != null)
                {
                    login.Del = true;
                }

                db.SaveChanges();

                var updatedTeachers = db.TchngStfDetails
                                       .Where(t => !t.del)
                                       .Select(t => new
                                       {
                                           t.idKey,
                                           t.name,
                                           t.gender,
                                           t.type,
                                           t.mobileno,
                                           t.email
                                       })
                                       .ToList();


                return Json(new { success = true, message = "Teacher deleted successfully!", teachers = updatedTeachers });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error while deleting teacher: " + ex.Message });
            }
        }
        public ActionResult AddTeacher()
        {
            ViewBag.States = db.StateDists
                               .GroupBy(s => s.StateName)
                               .Select(g => new SelectListItem
                               {
                                   Value = g.Key,
                                   Text = g.Key
                               })
                               .OrderBy(s => s.Text)
                               .ToList();

            return View();
        }

        public JsonResult GetDistricts(string StateName)
        {
            var districts = db.StateDists
                              .Where(d => d.StateName == StateName)
                              .OrderBy(d => d.DistName)
                              .Select(d => new
                              {
                                  Value = d.DistName,
                                  Text = d.DistName
                              })
                              .ToList();

            return Json(districts, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult AddTeacher(TchngStfDetail model, string expYears, string expMonths)
        {
            if (ModelState.IsValid)
            {
                string experience = $"{expYears} years {expMonths} months";

                var teacher = new TchngStfDetail
                {
                    name = model.name,
                    email = model.email,
                    father_name = model.father_name,
                    dob = model.dob,
                    gender = model.gender,
                    mobileno = model.mobileno,
                    dateofappoint = model.dateofappoint,
                    qualification = model.qualification,
                    teach_exprnc = experience,
                    subj_alott = model.subj_alott,
                    address = model.address,
                    city = model.city,
                    state = model.state,
                    pincode = model.pincode,
                    country = model.country,
                    del = false,
                    type = "Teacher",
                    CreateDate = DateTime.Now,
                    aadhar = model.aadhar,
                    pan = model.pan,
                };

                db.TchngStfDetails.Add(teacher);
                db.SaveChanges();

                var login = new Login
                {
                    UserId = teacher.idKey,
                    Role = "Teacher",
                    Name = teacher.name,
                    DOB = teacher.dob,
                    emailId = teacher.email,
                    CreateDate = DateTime.Now,
                    MobileNo = teacher.mobileno,
                    Password = teacher.mobileno,
                    Del = false
                };

                db.Logins.Add(login);
                db.SaveChanges();

                var teacherId = teacher.idKey;

                TempData["SuccessMessage"] = $"Teacher added successfully with Teacher ID: {teacherId}";

                return RedirectToAction("AddTeacher");
            }

            return View(model);
        }

        public ActionResult EditTeacher(int? idKey)
        {
            if (!idKey.HasValue)
            {
                return HttpNotFound("Teacher not found");
            }

            var teacher = db.TchngStfDetails.FirstOrDefault(t => t.idKey == idKey.Value);
            if (teacher == null)
            {
                return HttpNotFound("Teacher not found");
            }

            ViewBag.States = db.StateDists
                                .GroupBy(s => s.StateName)
                                .Select(g => new SelectListItem
                                {
                                    Value = g.Key,
                                    Text = g.Key
                                })
                                .OrderBy(s => s.Text)
                                .ToList();

            ViewBag.Districts = db.StateDists
                                   .Where(d => d.StateName == teacher.state)
                                   .OrderBy(d => d.DistName)
                                   .Select(d => new SelectListItem
                                   {
                                       Value = d.DistName,
                                       Text = d.DistName
                                   })
                                   .ToList();

            return View(teacher);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditTeacher(TchngStfDetail teacher, string expYears, string expMonths)
        {
            try
            {
                if (ModelState.IsValid)
                {

                    var existingTeacher = db.TchngStfDetails.FirstOrDefault(t => t.idKey == teacher.idKey);
                    if (existingTeacher == null)
                    {
                        return HttpNotFound("Teacher not found");
                    }

                    existingTeacher.name = teacher.name;
                    existingTeacher.father_name = teacher.father_name;
                    existingTeacher.dob = teacher.dob;
                    existingTeacher.gender = teacher.gender;
                    existingTeacher.mobileno = teacher.mobileno;
                    existingTeacher.dateofappoint = teacher.dateofappoint;
                    existingTeacher.qualification = teacher.qualification;
                    existingTeacher.teach_exprnc = teacher.teach_exprnc;
                    existingTeacher.subj_alott = teacher.subj_alott;
                    existingTeacher.address = teacher.address;
                    existingTeacher.city = teacher.city;
                    existingTeacher.state = teacher.state;
                    existingTeacher.pincode = teacher.pincode;
                    existingTeacher.country = teacher.country;

                    db.Entry(existingTeacher).State = EntityState.Modified;
                    db.SaveChanges();

                    TempData["SuccessMessage"] = "Teacher updated successfully!";
                    return RedirectToAction("Teachers", "Teacher");
                }
                else
                {
                    foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                    {
                        Console.WriteLine(error.ErrorMessage);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return new HttpStatusCodeResult(HttpStatusCode.InternalServerError, ex.Message);
            }

            return View(teacher);
        }

        public ActionResult TeacherDetail(int idKey)
        {
            var teacher = db.TchngStfDetails.FirstOrDefault(t => t.idKey == idKey);

            if (teacher == null)
            {
                return HttpNotFound();
            }
            if (string.IsNullOrEmpty(teacher.photo_path))
            {
                teacher.photo_path = "~/Content/assets/img/user.jpg";
            }
            return View(teacher);
        }

        public ActionResult AddNonTeachingStaff()
        {
            ViewBag.States = db.StateDists
                .GroupBy(s => s.StateName)
                .Select(g => new SelectListItem
                {
                    Value = g.Key,
                    Text = g.Key
                })
                .OrderBy(s => s.Text)
                .ToList();

            ViewBag.Designations = new List<SelectListItem>
    {
        new SelectListItem { Text = "Accountant", Value = "Accountant" },
        new SelectListItem { Text = "Finance", Value = "Finance" },
        new SelectListItem { Text = "Driver", Value = "Driver" },
        new SelectListItem { Text = "Receptionist", Value = "Receptionist" },
        new SelectListItem { Text = "Front Desk", Value = "Front Desk" },
        new SelectListItem { Text = "Principal", Value = "Principal" }
    };

            return View();
        }


        [HttpPost]
        public ActionResult AddNonTeachingStaff(OthrStfdetail model, HttpPostedFileBase photo)
        {
            if (ModelState.IsValid)
            {

                bool isDuplicate = db.OthrStfdetails.Any(l => l.name == model.name || l.mobileno == model.mobileno);
                if (photo != null && photo.ContentLength > 0)
                {
                    var photoDirectory = Server.MapPath("~/Uploads/Photos");

                    if (!Directory.Exists(photoDirectory))
                    {
                        Directory.CreateDirectory(photoDirectory);
                    }

                    var photoFileName = Path.GetFileName(photo.FileName);

                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                    var extension = Path.GetExtension(photoFileName).ToLower();
                    if (!allowedExtensions.Contains(extension))
                    {
                        ModelState.AddModelError("photo", "Only image files are allowed.");
                        return View(model);
                    }

                    var photoPath = Path.Combine(photoDirectory, photoFileName);

                    photo.SaveAs(photoPath);

                    model.photo_path = photoFileName;
                }
                var staff = new OthrStfdetail
                {
                    name = model.name,
                    dob = model.dob,
                    father_name = model.father_name,
                    mobileno = model.mobileno,
                    email = model.email,
                    designation = model.designation,
                    appoint_date = model.appoint_date,
                    gender = model.gender,
                    dept_name = model.dept_name,
                    photo_path = model.photo_path,
                    address = model.address,
                    aadhar = model.aadhar,
                    district = model.district, 
                    country = model.country,
                    state = model.state,
                    PAN = model.PAN,
                    city = model.city,
                    pincode = model.pincode,
                    CreateDate = DateTime.Now,
                    del = false
                };

                db.OthrStfdetails.Add(staff);
                db.SaveChanges();

                var login = new Login
                {
                    UserId = staff.StaffId,
                    Role = "Management",
                    Designation = staff.designation,
                    Name = staff.name,
                    DOB = staff.dob,
                    MobileNo = staff.mobileno,
                    emailId = staff.email,
                    Password = staff.mobileno, // Set password as mobile number
                    CreateDate = DateTime.Now,
                    Del = false
                };

                db.Logins.Add(login);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Non-Teaching Staff added successfully!";
                return RedirectToAction("AddNonTeachingStaff");
            }

            return View(model);
        }


        public ActionResult NonTeachingStaffs()
        {
            var othrStfdetails = db.OthrStfdetails.Where(o => o.del == false).ToList();

            return View(othrStfdetails);
        }

        [HttpGet]
        public ActionResult EditNonTeachingStaff(int? StaffId)
        {
            if (!StaffId.HasValue)
            {
                return HttpNotFound("not found");
            }
            var staff = db.OthrStfdetails.FirstOrDefault(s => s.StaffId == StaffId.Value);
            if (staff == null)
            {
                return HttpNotFound();
            }
            return View(staff);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditNonTeachingStaff(OthrStfdetail model)
        {
            if (ModelState.IsValid)
            {
                var staff = db.OthrStfdetails.FirstOrDefault(s => s.StaffId == model.StaffId);
                if (staff == null)
                {
                    return HttpNotFound("Teacher not found");
                }
                staff.name = model.name;
                staff.father_name = model.father_name;
                staff.gender = model.gender;
                staff.mobileno = model.mobileno;
                staff.appoint_date = model.appoint_date;
                staff.designation = model.designation;
                staff.dept_name = model.dept_name;


                db.Entry(staff).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("NonTeachingStaffs", "Teacher");

            }
            return View(model);
        }

        [HttpGet]
        public ActionResult DeleteNonTeachingStaff(int StaffId)
        {
            var staff = db.OthrStfdetails.FirstOrDefault(s => s.StaffId == StaffId);
            if (staff == null)
            {
                return HttpNotFound();
            }
            return View(staff);
        }

        [HttpPost]
        public ActionResult DeleteNonTeachingStaffs(int id)
        {
            var staff = db.OthrStfdetails.FirstOrDefault(s => s.StaffId == id);
            if (staff != null)
            {
                staff.del = true;
                db.SaveChanges();
                return Json(new { success = true, message = "Record marked as deleted." });
            }
            return Json(new { success = false, message = "Record not found." });
        }
        public ActionResult AddLibrarian()
        {
            PopulateStates();
            return View();
        }

        [HttpPost]
        public ActionResult AddLibrarian(TchngStfDetail model, string expYears, string expMonths)
        {
            if (ModelState.IsValid)
            {
                bool isDuplicate = db.TchngStfDetails.Any(l => l.aadhar == model.aadhar || l.pan == model.pan);

                if (isDuplicate)
                {
                    TempData["ErrorMessage"] = "A librarian with the same Aadhar or pan already exists!";
                    PopulateStates();
                    return View(model);
                }

                string experience = $"{expYears} years {expMonths} months";
                var Librarian = new TchngStfDetail
                {
                    name = model.name,
                    father_name = model.father_name,
                    email = model.email,
                    dateofappoint = model.dateofappoint,
                    teach_exprnc = experience,
                    qualification = model.qualification,
                    mobileno = model.mobileno,
                    dob = model.dob,
                    gender = model.gender,
                    aadhar = model.aadhar,
                    pan = model.pan,
                    category = model.category,
                    address = model.address,
                    city = model.city,
                    state = model.state,
                    country = model.country,
                    pincode = model.pincode,
                    type = "Librarian",
                    CreateDate = DateTime.Now,
                    del = false
                };

                db.TchngStfDetails.Add(Librarian);
                db.SaveChanges();

                var login = new Login
                {
                    UserId = Librarian.idKey,
                    Role = "Librarian",
                    Name = Librarian.name,
                    DOB = Librarian.dob,
                    MobileNo = Librarian.mobileno,
                    emailId = Librarian.email,
                    Password = Librarian.mobileno, // Set password as mobile number
                    CreateDate = DateTime.Now,
                    Del = false
                };

                db.Logins.Add(login);
                db.SaveChanges();

                var teacherId = Librarian.idKey;
                TempData["SuccessMessage"] = $"Librarian added successfully with Teacher ID: {teacherId}";
                return RedirectToAction("AddLibrarian");
            }

            PopulateStates();
            return View(model);
        }

        private void PopulateStates()
        {
            ViewBag.States = db.StateDists
                .GroupBy(s => s.StateName)
                .Select(g => new SelectListItem
                {
                    Value = g.Key,
                    Text = g.Key
                })
                .OrderBy(s => s.Text)
                .ToList();
        }
        public ActionResult EditLibrarian(int? idKey)
        {
            if (!idKey.HasValue)
            {
                return HttpNotFound("Labrarian not found");
            }
            var labrarian = db.TchngStfDetails.FirstOrDefault(t => t.idKey == idKey.Value);
            if (labrarian == null)
            {
                return HttpNotFound("Teacher not found");
            }

            return View(labrarian);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditLibrarian(TchngStfDetail librarian)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var existingTeacher = db.TchngStfDetails.FirstOrDefault(t => t.idKey == librarian.idKey);
                    if (existingTeacher == null)
                    {
                        return HttpNotFound("Teacher not found");
                    }

                    existingTeacher.name = librarian.name;
                    existingTeacher.email = librarian.email;
                    existingTeacher.dob = librarian.dob;
                    existingTeacher.gender = librarian.gender;
                    existingTeacher.mobileno = librarian.mobileno;
                    existingTeacher.dateofappoint = librarian.dateofappoint;
                    existingTeacher.qualification = librarian.qualification;
                    existingTeacher.teach_exprnc = librarian.teach_exprnc;
                    existingTeacher.pan = librarian.pan;
                    existingTeacher.aadhar = librarian.aadhar;
                    existingTeacher.category = librarian.category;

                    db.Entry(existingTeacher).State = EntityState.Modified; // Ensure the entity is tracked
                    db.SaveChanges();

                    return RedirectToAction("Teachers", "Teacher");
                }
                else
                {
                    foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                    {
                        Console.WriteLine(error.ErrorMessage);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return new HttpStatusCodeResult(HttpStatusCode.InternalServerError, ex.Message);
            }

            return View(librarian);
        }

        public ActionResult LeaveStatus()
        {
            int teacherId = Convert.ToInt32(Session["UserId"]);

            DateTime last30Days = DateTime.Now.AddDays(-30);

            var leaveRequests = db.LeaveRequests
                .Where(l => l.TeacherId == teacherId && l.StartDate >= last30Days)
                .OrderByDescending(l => l.StartDate)
                .ToList();

            return View(leaveRequests);
        }
        public ActionResult TchrAttendance()
        {
            return View();
        }

        public ActionResult TeacherProfile()
        {
            if (Session["UserId"] == null || Session["UserRole"] == null || Session["UserRole"].ToString() != "Teacher")
            {
                return RedirectToAction("Login", "Home");
            }

            string userId = Session["UserId"].ToString();

            using (var db = new SchoolManagementEntities())
            {
                var teacher = db.TchngStfDetails
                                .FirstOrDefault(t => t.idKey.ToString() == userId);

                if (teacher == null)
                {
                    return HttpNotFound();
                }
                string formattedDob = teacher.dob?.ToString("dd-MM-yyyy");

                ViewBag.FormattedDob = formattedDob;

                return View();
            }
        }


        [HttpPost]
        public ActionResult UploadTeacherDocuments(HttpPostedFileBase PhotoFile, HttpPostedFileBase SignFile)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            int userId = Convert.ToInt32(Session["UserId"]);
            var teacher = db.TchngStfDetails.FirstOrDefault(t => t.idKey == userId);

            if (teacher == null)
            {
                return HttpNotFound();
            }

            string uploadRoot = Server.MapPath("~/TeacherDocuments/");
            string doc1Folder = Path.Combine(uploadRoot, "Doc1");
            string doc2Folder = Path.Combine(uploadRoot, "Doc2");

            if (!Directory.Exists(doc1Folder)) Directory.CreateDirectory(doc1Folder);
            if (!Directory.Exists(doc2Folder)) Directory.CreateDirectory(doc2Folder);

            if (PhotoFile != null && PhotoFile.ContentLength > 0)
            {
                if (PhotoFile.ContentLength > 1048576) // 1MB
                {
                    TempData["Msg"] = "Photo size must be less than or equal to 1MB.";
                    return RedirectToAction("TeacherProfile");
                }

                string photoPath = Path.Combine(doc1Folder, userId + "_photo" + Path.GetExtension(PhotoFile.FileName));
                PhotoFile.SaveAs(photoPath);
                teacher.photo_path = "/TeacherDocuments/Doc1/" + Path.GetFileName(photoPath);
            }

            if (SignFile != null && SignFile.ContentLength > 0)
            {
                if (SignFile.ContentLength > 1048576) // 1MB
                {
                    TempData["Msg"] = "Signature size must be less than or equal to 1MB.";
                    return RedirectToAction("TeacherProfile");
                }

                string signPath = Path.Combine(doc2Folder, userId + "_sign" + Path.GetExtension(SignFile.FileName));
                SignFile.SaveAs(signPath);
                teacher.sign_path = "/TeacherDocuments/Doc2/" + Path.GetFileName(signPath);
            }

            db.SaveChanges();
            TempData["Msg"] = "Documents uploaded successfully.";
            return RedirectToAction("TeacherProfile");
        }

        public ActionResult TeacherAssign()
        {
            var teachers = db.TchngStfDetails
                .Select(t => new SelectListItem
                {
                    Value = t.idKey.ToString(),
                    Text = t.name
                }).ToList();

            var classes = db.AddClasses
                .Where(c => c.IsDeleted == false)
                .Select(c => new SelectListItem
                {
                    Value = c.ClassId.ToString(),
                    Text = c.ClassName
                }).ToList(); ViewData["TeacherList"] = teachers;

            ViewData["ClassList"] = classes; return View();
        }
        public JsonResult GetSubjectsByClass(string className)
        {
            var subjects = db.subjectmasters
                .Where(s => s.Class == className)
                .Select(s => new
                {
                    s.SubjectID,
                    s.subjectname,
                    s.ptype
                })
                .ToList(); if (!subjects.Any())
            {
                return Json(new { message = "No subjects found for Class: " + className }, JsonRequestBehavior.AllowGet);
            }
            return Json(subjects, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult AssignTeacher(int TeacherId, string ClassId, int SubjectId, bool? IsClassTeacher, string Section)
        {
            bool assignAsClassTeacher = IsClassTeacher.HasValue && IsClassTeacher.Value;

            var teacher = db.TchngStfDetails.FirstOrDefault(t => t.idKey == TeacherId);
            var subject = db.subjectmasters.FirstOrDefault(s => s.SubjectID == SubjectId);
            var classDetail = db.AddClasses.FirstOrDefault(c => c.ClassId.ToString() == ClassId);

            if (teacher == null || subject == null || classDetail == null)
            {
                TempData["ErrorMessage"] = "Invalid selection for teacher, class, or subject.";
                return RedirectToAction("TeacherAssign");
            }

            string className = classDetail.ClassName;

            DateTime assignedDate = DateTime.Now;

            if (assignAsClassTeacher)
            {
                var existingClassTeacher = db.TeacherAssignments
                    .FirstOrDefault(ta => ta.Class == className && ta.section == Section && ta.is_classteacher);

                if (existingClassTeacher != null && existingClassTeacher.Tid != TeacherId)
                {
                    existingClassTeacher.is_classteacher = false;
                }
            }

            var teacherAssignment = new TeacherAssignment
            {
                Tid = TeacherId,
                T_name = teacher.name,
                SubjectID = SubjectId,
                Class = className,
                section = Section,
                is_classteacher = assignAsClassTeacher,
                is_subjecttchr = true,
                is_sbstitute = false,
                assigned_date = assignedDate
            };

            db.TeacherAssignments.Add(teacherAssignment);


            if (!string.IsNullOrEmpty(teacher.subj_alott))
            {

                var subjects = teacher.subj_alott.Split(',').Select(s => s.Trim()).ToList();
                if (!subjects.Contains(subject.subjectname))
                {
                    subjects.Add(subject.subjectname);
                    teacher.subj_alott = string.Join(", ", subjects);
                }
            }
            else
            {
                teacher.subj_alott = subject.subjectname;
            }

            db.SaveChanges();

            TempData["SuccessMessage"] = "Teacher assigned successfully.";
            return RedirectToAction("TeacherAssign");
        }

        [HttpPost]
        public ActionResult ExportTimetable(string classId, string section, Dictionary<string, List<TimetableEntry>> Timetable)
        {
            try
            {
                foreach (var day in Timetable.Keys)
                {
                    foreach (var entry in Timetable[day])
                    {
                        System.Diagnostics.Debug.WriteLine($"Day: {day}, Subject: {entry.SubjectName}, StartTime: {entry.StartTime}, EndTime: {entry.EndTime}");
                    }
                }

                if (Timetable == null || Timetable.Values.All(v => v.Count == 0))
                {
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "No timetable data found.");
                }

                MemoryStream ms = new MemoryStream();
                iTextSharp.text.Document document = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4.Rotate(), 10f, 10f, 20f, 10f);  // Fully qualified name for Document
                PdfWriter.GetInstance(document, ms);
                document.Open();

                var daysOfWeek = new[] { "Time", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" };
                PdfPTable table = new PdfPTable(daysOfWeek.Length) { WidthPercentage = 100 };

                foreach (var day in daysOfWeek)
                {
                    table.AddCell(new PdfPCell(new Phrase(day, new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 12, iTextSharp.text.Font.BOLD)))  // Fully qualified name for Font
                    {
                        HorizontalAlignment = Element.ALIGN_CENTER
                    });
                }

                int maxRows = Timetable.Values.Max(t => t.Count);

                for (int i = 0; i < maxRows; i++)
                {
                    foreach (var day in daysOfWeek)
                    {
                        if (day == "Time")
                        {
                            if (Timetable.Values.Any(t => i < t.Count))
                            {
                                var entry = Timetable.Values.SelectMany(t => t).ElementAtOrDefault(i);
                                if (entry != null && entry.StartTime != DateTime.MinValue && entry.EndTime != DateTime.MinValue)
                                {
                                    string time = $"{entry.StartTime:hh:mm tt} - {entry.EndTime:hh:mm tt}";
                                    table.AddCell(new PdfPCell(new Phrase(time)));
                                }
                                else
                                {
                                    table.AddCell(new PdfPCell(new Phrase("N/A")));
                                }
                            }
                            else
                            {
                                table.AddCell(new PdfPCell(new Phrase("N/A")));
                            }
                        }
                        else
                        {
                            if (Timetable.TryGetValue(day, out var dayEntries) && i < dayEntries.Count)
                            {
                                var timetableEntry = dayEntries[i];
                                var combinedInfo = $"{timetableEntry.SubjectName}\nTeacher: {timetableEntry.TeacherName}";
                                table.AddCell(new PdfPCell(new Phrase(combinedInfo)));
                            }
                            else
                            {
                                table.AddCell(new PdfPCell(new Phrase("")));  // No timetable entry for this day
                            }
                        }
                    }
                }

                document.Add(table);
                document.Close();

                byte[] fileBytes = ms.ToArray();
                ms.Close();

                return File(fileBytes, "application/pdf", "Timetable.pdf");
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, $"Error generating timetable: {ex.Message}");
            }
        }


        public ActionResult RequestLeave()
        {
            int teacherId = Convert.ToInt32(Session["UserId"]);
            var teacher = db.TchngStfDetails.Find(teacherId);

            if (teacher == null)
            {
                TempData["ErrorMessage"] = "Teacher details not found.";
                return RedirectToAction("Dashboard", "Teacher");
            }

            LeaveRequest model = new LeaveRequest
            {
                TeacherId = teacher.idKey,
                TeacherName = teacher.name,
                TeacherEmail = teacher.email,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now,
            };
            return View(model);
        }

        [HttpPost]
        public ActionResult RequestLeave(LeaveRequest model, HttpPostedFileBase FileUpload)
        {
            if (ModelState.IsValid)
            {
                model.HasAttachment = false;

                if (FileUpload != null && FileUpload.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(FileUpload.FileName);
                    string filePath = Path.Combine(Server.MapPath("~/Upload/LeaveDocuments"), fileName);
                    FileUpload.SaveAs(filePath);

                    model.DocPath = "/Upload/LeaveDocuments/" + fileName;
                    model.HasAttachment = true;

                }


                model.Days = (model.EndDate - model.StartDate).Days + 1;
                model.Status = "Pending";
                model.RequestDate = DateTime.Now;
                model.del = false;
                db.LeaveRequests.Add(model);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Leave request submitted successfully.";
                return RedirectToAction("RequestLeave");
            }

            TempData["ErrorMessage"] = "Failed to submit leave request. Please try again.";
            return View(model);
        }

        public ActionResult ViewTimeTable()
        {
            if (Session["UserRole"] == null || Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            int loggedInTeacherId = Convert.ToInt32(Session["UserId"]);

            using (var db = new SchoolManagementEntities())
            {
                var timetableEntries = db.TimeTables
                    .Where(t => t.TeacherId == loggedInTeacherId.ToString())
                    .ToList();

                var subjectNames = db.subjectmasters
                    .ToDictionary(s => s.SubjectID.ToString(), s => s.subjectname);

                var classNames = db.AddClasses
                    .ToDictionary(c => c.ClassId.ToString(), c => c.ClassName);

                var timetableViewModel = timetableEntries.Select(t => new TimetableEntry
                {
                    Day = t.Day,
                    SubjectName = subjectNames.ContainsKey(t.SubjectId.ToString()) ? subjectNames[t.SubjectId.ToString()] : "Unknown Subject",
                    StartTime = t.StartTime.HasValue ? DateTime.Parse(t.StartTime.Value.ToString("hh:mm tt")) : DateTime.MinValue,
                    EndTime = t.EndTime.HasValue ? DateTime.Parse(t.EndTime.Value.ToString("hh:mm tt")) : DateTime.MinValue,
                    ClassName = classNames.ContainsKey(t.ClassId.ToString()) ? classNames[t.ClassId.ToString()] : "Unknown Class",
                    Section = t.Section
                })
                .OrderBy(t => t.Day)
                .ThenBy(t => t.StartTime)
                .ThenBy(t => t.EndTime)
                .ToList();

                return View(timetableViewModel);
            }
        }


        public ActionResult ViewNotices()
        {
            using (var db = new SchoolManagementEntities())
            {
                DateTime today = DateTime.Now.Date;

                var notices = db.Notices
                                .Where(n => n.Visible == true
                                         && n.IsDeleted == false
                                         && n.EndDate >= today)
                                .ToList();

                return View(notices);
            }
        }

        public ActionResult ViewCircular()
        {
            var dateThreshold = DateTime.Now.AddDays(-15);
            var circulars = db.Circulars
                 .Where(c => c.CreateDate >= dateThreshold)
                 .OrderByDescending(c => c.CreateDate)
                 .ToList();
            return View(circulars);
        }



        public ActionResult AddStudentInlibrary(string selectedClass = null, string selectedSection = null)
        {
            PopulateDropdowns();

            if (!string.IsNullOrEmpty(selectedClass) && !string.IsNullOrEmpty(selectedSection))
            {
                var students = db.StuAdmissions
                                 .Where(s => s.Class == selectedClass && s.section == selectedSection)
                                 .ToList();

                ViewBag.Students = students;

            }

            return View();
        }


        [HttpPost]
        public ActionResult SaveStudents(string[] selectedStudents, string selectedClass)
        {
            if (selectedStudents != null && selectedStudents.Length > 0)
            {
                foreach (var rollNo in selectedStudents)
                {
                    var student = db.StuAdmissions.FirstOrDefault(s => s.roll_no == rollNo);
                    if (student != null)
                    {
                        var libraryEntry = new LibraryMaster
                        {
                            Name = student.Name,
                            roll_no = student.roll_no,
                            Class = student.Class,
                            Section = student.section,
                            Status = "Active",
                            CreateDate = DateTime.Now,
                        };

                        db.LibraryMasters.Add(libraryEntry);
                        db.SaveChanges();

                        student.LibraryId = libraryEntry.LibraryId;
                        db.Entry(student).State = EntityState.Modified;
                    }
                }

                db.SaveChanges();
            }

            return RedirectToAction("AddStudentInlibrary");
        }

        public ActionResult BookIssue()
        {
            var libraryMembers = db.LibraryMasters.ToList();

            ViewBag.LibraryMembers = libraryMembers;

            var bookIssues = db.BookIssues.ToList();
            ViewBag.BookIssues = bookIssues;
            return View();
        }

        [HttpPost]
        public JsonResult GetLibraryIdByNameOrRoll(string searchValue)
        {
            var member = db.LibraryMasters.FirstOrDefault(m => m.Name == searchValue || m.roll_no == searchValue);

            if (member == null)
            {
                return Json(new { error = "No matching Library ID found." });
            }

            var result = new
            {
                LibraryId = member.LibraryId.ToString()
            };

            return Json(result);
        }

        [HttpPost]
        public JsonResult GetBookIdAndQuantity(string bookName)
        {
            var book = db.Libraries.FirstOrDefault(b => b.Name == bookName);

            if (book == null)
            {
                return Json(new { error = "No matching Book ID found." });
            }

            var result = new
            {
                BookId = book.BookId.ToString(),
                Quantity = book.quantity.ToString()
            };

            return Json(result);
        }

        [HttpPost]
        public JsonResult GetBookAndMemberDetails(string memberId, string bookId)
        {
            var member = db.LibraryMasters.FirstOrDefault(m => m.LibraryId.ToString() == memberId);
            var book = db.Libraries.FirstOrDefault(b => b.BookId.ToString() == bookId);

            if (member == null)
            {
                return Json(new { error = "No matching Library ID found." });
            }

            if (book == null)
            {
                return Json(new { error = "No matching Book ID found." });
            }

            var result = new
            {
                MemberName = member.Name,
                BookName = book.Name,
                Class = member.Class,
                Section = member.Section
            };

            return Json(result);
        }

        [HttpPost]
        public JsonResult GetReturnDetails(string libraryId, string bookId)
        {
            int bookIdInt;
            if (!int.TryParse(bookId, out bookIdInt))
            {
                return Json(new { error = "Invalid book ID" });
            }

            var bookIssue = db.BookIssues.FirstOrDefault(b => b.RollNo == libraryId && b.Book_Id == bookIdInt);
            var book = db.Libraries.FirstOrDefault(b => b.BookId == bookIdInt);

            if (bookIssue == null)
            {
                return Json(new { error = "No matching record found for the return." });
            }

            if (book == null)
            {
                return Json(new { error = "No matching Book ID found." });
            }

            var result = new
            {
                StudentName = bookIssue.Name,
                BookName = book.Name,
                Class = bookIssue.Class,
                Section = bookIssue.Section,
                IssueDate = bookIssue.Issue_Date.HasValue ? bookIssue.Issue_Date.Value.ToString("yyyy-MM-dd") : "",
                DueDate = bookIssue.Due_Date.HasValue ? bookIssue.Due_Date.Value.ToString("yyyy-MM-dd") : ""
            };

            return Json(result);
        }

        [HttpPost]
        public JsonResult BookIssuePost(BookIssue bookIssue, string memberId, string bookId)
        {
            if (ModelState.IsValid)
            {
                bookIssue.Class = Request.Form["Class"];
                bookIssue.Section = Request.Form["Section"];
                bookIssue.Book_Id = Convert.ToInt32(bookId);
                bookIssue.Name = Request.Form["memberName"];
                bookIssue.RollNo = Request.Form["memberId"];
                bookIssue.CreateDate = DateTime.Now;
                bookIssue.Is_Returned = false;

                var bookInLibrary = db.Libraries.FirstOrDefault(b => b.BookId == bookIssue.Book_Id);
                if (bookInLibrary != null && int.TryParse(bookInLibrary.quantity, out int currentQuantity) && currentQuantity > 0)
                {
                    bookInLibrary.quantity = (currentQuantity - 1).ToString();

                    db.BookIssues.Add(bookIssue);
                    db.SaveChanges();
                    return Json(new { success = true, message = "Book issued successfully!" });
                }
                else
                {
                    return Json(new { success = false, message = "The book is out of stock." });
                }
            }
            return Json(new { success = false, message = "Invalid data." });
        }

        [HttpPost]
        public JsonResult ReturnBook(string libraryId, string bookId)
        {
            var bookIssue = db.BookIssues.FirstOrDefault(b => b.RollNo.ToString() == libraryId && b.Book_Id.ToString() == bookId);

            if (bookIssue != null)
            {
                if (bookIssue.Is_Returned == true)
                {
                    return Json(new { success = false, message = "The book is already returned." });
                }

                bookIssue.Is_Returned = true;
                bookIssue.ModDate = DateTime.Now;

                var bookInLibrary = db.Libraries.FirstOrDefault(b => b.BookId == bookIssue.Book_Id);
                if (bookInLibrary != null)
                {
                    int currentQuantity = int.TryParse(bookInLibrary.quantity, out int qty) ? qty : 0;
                    bookInLibrary.quantity = (currentQuantity + 1).ToString();

                    if (bookInLibrary.Status == "Out of Stock")
                    {
                        bookInLibrary.Status = "In Stock";
                    }
                }

                db.SaveChanges();
                return Json(new { success = true });
            }

            return Json(new { success = false, message = "Invalid Library ID or Book ID." });
        }


    }
}