using MVC_LoginDemo;
using School_Management.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using ClosedXML.Excel;
using System.Net.Mail;
using System.Text;
using System.Web.Mail;
using System.Web.Services.Description;
using DocumentFormat.OpenXml.Office2010.Excel;
using System.Windows.Interop;
using System.Web.Configuration;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.VariantTypes;
using Newtonsoft.Json;
using Microsoft.Ajax.Utilities;
using System.Data.Entity.Validation;


namespace School_Management.Controllers
{
    public class AdminController : BaseController
    {
        private SchoolManagementEntities db = new SchoolManagementEntities();

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Dashboard()
        {
            Response.ClearHeaders();
            Response.AddHeader("Cache-Control", "no-cache, no-store, max-age=0, must-revalidate");
            Response.AddHeader("Pragma", "no-cache");

            if (Session["UserRole"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            //TempData["SkipMenuLoad"] = true;

            HttpContext.Items["UseAdminLayout"] = true;


            int totalStudents = db.StuAdmissions.Count(s => s.IsDeleted == false);
            int maleStudents = db.StuAdmissions.Count(s => s.IsDeleted == false && s.Gender == "Male");
            int femaleStudents = db.StuAdmissions.Count(s => s.IsDeleted == false && s.Gender == "Female");
            double malePercentage = totalStudents > 0 ? (maleStudents * 100.0) / totalStudents : 0;
            double femalePercentage = totalStudents > 0 ? (femaleStudents * 100.0) / totalStudents : 0;
           
            
            int totalSubjects = db.subjectmasters.Count(s => s.del == false);

            int totalTeachers = db.TchngStfDetails.Count(s => s.del == false);
            int maleTeachers = db.TchngStfDetails.Count(s => s.del == false && s.gender == "Male");
            int femaleTeachers = db.TchngStfDetails.Count(s => s.del == false && s.gender == "Female");
            double malePercent = totalTeachers > 0 ? (maleTeachers * 100.0) / totalTeachers : 0;
            double femalePercent = totalTeachers > 0 ? (femaleTeachers * 100.0) / totalTeachers : 0;

            // Define the date threshold (last 15 days)
            var dateThreshold = DateTime.Now.AddDays(-15);

            // Total count of circulars that meet the display criteria
            int totalCirculars = db.Circulars
                .Count(s => s.del == false
                         && s.IsExpired == false
                         && s.CreateDate >= dateThreshold);

            // Pass the total count to the view
            //ViewBag.TotalCirculars = totalCirculars;

            int leaverequests = db.LeaveRequests.Count(lr => lr.Status == "Pending");
            int studentleaverequests = db.StuLeaves.Count(lr => lr.Status == "Pending");

            ViewBag.TotalStudents = totalStudents;
            ViewBag.MaleStudents = $"{maleStudents} ({malePercentage:F2}%)";
            ViewBag.FemaleStudents = $"{femaleStudents} ({femalePercentage:F2}%)";
            ViewBag.TotalTeachers = totalTeachers;
            ViewBag.MaleTeachers = $"{maleTeachers} ({malePercent:F2}%)";
            ViewBag.FemaleTeachers = $"{femaleTeachers} ({femalePercent:F2}%)";
            ViewBag.TotalSubjects = totalSubjects;
            ViewBag.totalCirculars = totalCirculars;
            ViewBag.leaverequests = leaverequests;
            ViewBag.stutleavereq = studentleaverequests;
          
            ViewBag.ProgressStats = new { NewAdmission = 229, Total = 716, NewStaff = 9 };

            ViewBag.OtherData = new
            {
             
                Messages = 0,
                Notices = 0,
              
                Attendance = "0%",
                StudentsInfirmary = 0,
                Workload = 0,
                NewStudents = 0,
                PhotoRequests = 0,
                Questionnaire = 0,
                Thoughts = 0,
                ICardRequests = 0
            };

            ViewBag.SkipMenuLoad = true;
            return View();

        }


        public ActionResult Notices()
        {
             if (Session["UserRole"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Notices(Notice notice)
        {
            if (ModelState.IsValid)
            {
                notice.CreateDate = DateTime.Now;
                notice.Status = "Active";
                notice.Visible = Convert.ToBoolean(notice.Visible); 

                if (notice.StartDate != null)
                {
                    notice.EndDate = notice.StartDate.AddDays(7);
                }
                else
                {
                    ModelState.AddModelError("StartDate", "Start Date is required.");
                    return View(notice);
                }

                if (notice.EndDate == DateTime.MinValue)
                {
                    notice.EndDate = notice.StartDate.AddDays(7); 
                }

                db.Notices.Add(notice);
                db.SaveChanges();
                return RedirectToAction("NoticeList");
            }

            return View(notice);
        }

        public ActionResult NoticeList()
        {
            var notices = db.Notices.Where(n => n.IsDeleted != true).ToList();
            return View(notices);
        }


        public JsonResult GetNoticeDetails(int noticeId)
        {

            var notice = db.Notices.FirstOrDefault(n => n.NoticeId == noticeId && n.IsDeleted != true);

            if (notice != null)
            {
                var response = new
                {
                    success = true,
                    data = new
                    {
                        Title = notice.Title,
                        Category = notice.Category,
                        Description = notice.Description,
                        StartDate = notice.StartDate.ToString("yyyy-MM-dd"),
                        EndDate = notice.EndDate.ToString("yyyy-MM-dd"),
                        Status = notice.Status,
                        CreatedBy = notice.CreatedBy,
                        ModifiedBy = notice.ModifiedBy
                    }
                };

                return Json(response, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { success = false, message = "Notice not found." });
            }
        }


        [HttpPost]
        public ActionResult DeleteNotice(int noticeId)
        {
            var notice = db.Notices.FirstOrDefault(n => n.NoticeId == noticeId);
            if (notice != null)
            {
                notice.IsDeleted = true;
                db.SaveChanges();
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }


        public ActionResult EditNotices(int noticeId)
        {
            var notice = db.Notices.Find(noticeId);

            if (notice == null)
            {
                return HttpNotFound();
            }

            return View(notice);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditNotices(Notice notice)
        {
            if (ModelState.IsValid)
            {
                var existingNotice = db.Notices.Find(notice.NoticeId);

                if (existingNotice == null)
                {
                    return HttpNotFound();
                }

                existingNotice.Category = notice.Category;
                existingNotice.Title = notice.Title;
                existingNotice.Description = notice.Description;
                existingNotice.StartDate = notice.StartDate;
                existingNotice.EndDate = notice.EndDate;
                existingNotice.Visible = notice.Visible;

                db.SaveChanges();

                return RedirectToAction("NoticeList");
            }

            return View(notice);
        }


        public ActionResult AddClass(int page = 1)
        {
            int pageSize = 5;
            int totalClasses = db.AddClasses.Count(c => c.IsDeleted == false); 
            int totalPages = (int)Math.Ceiling((double)totalClasses / pageSize);

            var classList = db.AddClasses
                .Where(c => c.IsDeleted == false)  
                .OrderBy(c => c.ClassName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.ClassList = classList;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            if (TempData["Message"] != null)
            {
                ViewBag.Message = TempData["Message"];
            }

            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddClass(AddClass addClass)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ClassList = db.AddClasses.Where(c => c.IsDeleted == false)
                                                 .OrderBy(c => c.ClassName)
                                                 .Take(5).ToList();
                ViewBag.CurrentPage = 1;
                ViewBag.TotalPages = (int)Math.Ceiling((double)db.AddClasses.Count(c => c.IsDeleted == false) / 5);

                return View(addClass);
            }

            var existingClass = db.AddClasses.FirstOrDefault(c => c.ClassName == addClass.ClassName);

            if (existingClass != null)
            {
                if (existingClass.IsDeleted == true)
                {
                    existingClass.ModDate = DateTime.Now;
                    existingClass.IsDeleted = false;
                    db.SaveChanges();
                    TempData["Message"] = $"Class '{existingClass.ClassName}' restored successfully.";
                    return RedirectToAction("AddClass");
                }
                else
                {
                    TempData["Message"] = $"Class '{existingClass.ClassName}' already exists.";
                    return RedirectToAction("AddClass");
                }
            }

            addClass.IsDeleted = false;
            addClass.CreateDate = DateTime.Now;
            db.AddClasses.Add(addClass);
            db.SaveChanges();

            TempData["Message"] = $"Class '{addClass.ClassName}' added successfully.";
            return RedirectToAction("AddClass");
        }
        public ActionResult SearchClass(string searchTerm, int page = 1)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                ViewBag.Message = "Please enter any text to search.";
                ViewBag.ClassList = new List<AddClass>(); 
                ViewBag.CurrentPage = 1;
                ViewBag.TotalPages = 0;
                return View("AddClass");
            }

            int pageSize = 5;

            var filteredClasses = db.AddClasses
                .Where(c => c.ClassName.Contains(searchTerm) && c.IsDeleted == false)
                .OrderBy(c => c.ClassName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            int totalFiltered = db.AddClasses
                .Count(c => c.ClassName.Contains(searchTerm) && c.IsDeleted == false);

            int totalPages = (int)Math.Ceiling((double)totalFiltered / pageSize);

            ViewBag.ClassList = filteredClasses;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.SearchTerm = searchTerm;

            return View("AddClass");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteClass(int id)
        {
            var classToDelete = db.AddClasses.Find(id);

            if (classToDelete != null)
            {   
                classToDelete.ModDate = DateTime.Now;
                classToDelete.IsDeleted = true;
                db.SaveChanges();

                TempData["Message"] = $"Class '{classToDelete.ClassName}' deleted successfully.";
            }
            else
            {
                TempData["Message"] = "Class not found.";
            }

            return RedirectToAction("AddClass");
        }


        public void LoadClassList()
        {
            var classList = db.AddClasses
                              .Where(c => c.IsDeleted == false) 
                              .Select(c => new SelectListItem
                              {
                                  Text = c.ClassName,  
                                  Value = c.ClassId.ToString() 
                              }).ToList();

            ViewBag.ClassList = classList;
        }


        public ActionResult AddSection(int page = 1)
        {
            int pageSize = 5;
            int totalSections = db.AddSections.Count(s => s.IsDeleted == false);
            int totalPages = (int)Math.Ceiling((double)totalSections / pageSize);

            var sectionList = db.AddSections
                .Where(s => s.IsDeleted == false)
                .OrderBy(s => s.SectionName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            LoadClassList();

            ViewBag.SectionList = sectionList;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            if (TempData["Message"] != null)
            {
                ViewBag.Message = TempData["Message"];
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddSection(AddSection addSection)
        {
            if (ModelState.IsValid)
            {
                addSection.IsDeleted = false;  

                var className = db.AddClasses
                                  .Where(c => c.ClassId == addSection.ClassId && c.IsDeleted == false)
                                  .Select(c => c.ClassName)
                                  .FirstOrDefault();

                if (string.IsNullOrEmpty(className))
                {
                    TempData["Message"] = "Selected class does not exist.";
                    return RedirectToAction("AddSection");
                }

                addSection.ClassName = className;

                var existingSection = db.AddSections
                    .FirstOrDefault(s => s.SectionName == addSection.SectionName && s.ClassId == addSection.ClassId);

                if (existingSection != null)
                {
                    if (existingSection.IsDeleted == true)
                    { 
                        existingSection.ModDate = DateTime.Now;
                        existingSection.IsDeleted = false;
                        db.SaveChanges();

                        TempData["Message"] = $"Section '{existingSection.SectionName}' restored successfully.";
                        return RedirectToAction("AddSection");
                    }
                    else
                    {
                        TempData["Message"] = $"Section '{existingSection.SectionName}' already exists.";
                        return RedirectToAction("AddSection");
                    }
                }

                addSection.CreateDate = DateTime.Now;
                db.AddSections.Add(addSection);
                db.SaveChanges();

                TempData["Message"] = $"Section '{addSection.SectionName}' added successfully.";
                return RedirectToAction("AddSection");
            }

            // Reload Class List if validation fails
            LoadClassList();
            ViewBag.SectionList = db.AddSections
                .Where(s => s.IsDeleted == false)
                .OrderBy(s => s.SectionName)
                .Take(5)
                .ToList();
            ViewBag.CurrentPage = 1;
            ViewBag.TotalPages = (int)Math.Ceiling((double)db.AddSections.Count(s => s.IsDeleted == false) / 5);

            return View(addSection);
        }



        public ActionResult SearchSection(string className, string searchTerm, int page = 1)
        {
            if (string.IsNullOrEmpty(searchTerm) && string.IsNullOrEmpty(className))
            {
                TempData["Message"] = "Please enter at least one search criteria.";
                return RedirectToAction("AddSection");
            }

            int pageSize = 5;

            LoadClassList();

            var filteredSections = db.AddSections
                .Where(s => s.IsDeleted == false &&
                            (string.IsNullOrEmpty(searchTerm) || s.SectionName.ToLower().Contains(searchTerm.ToLower())) &&
                            (string.IsNullOrEmpty(className) || s.ClassName.ToLower().Contains(className.ToLower()))) // Filter by ClassName
                .OrderBy(s => s.SectionName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            int totalFiltered = db.AddSections
                .Count(s => s.IsDeleted == false &&
                            (string.IsNullOrEmpty(searchTerm) || s.SectionName.ToLower().Contains(searchTerm.ToLower())) &&
                            (string.IsNullOrEmpty(className) || s.ClassName.ToLower().Contains(className.ToLower()))); // Count with the same filters

            int totalPages = (int)Math.Ceiling((double)totalFiltered / pageSize);

            ViewBag.SectionList = filteredSections;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.SearchTerm = searchTerm;
            ViewBag.ClassName = className;  

            return View("AddSection");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteSection(int id)
        {
            var sectionToDelete = db.AddSections.Find(id);

            if (sectionToDelete != null)
            {
                sectionToDelete.ModDate = DateTime.Now ;
                sectionToDelete.IsDeleted = true;
                db.SaveChanges();

                TempData["Message"] = $"Section '{sectionToDelete.SectionName}' deleted successfully.";
            }
            else
            {
                TempData["Message"] = "Section not found.";
            }

            return RedirectToAction("AddSection");
        }
        public ActionResult ExamAndMarks(int? ExamTypeId)
        {
            var examTypes = db.ExamTypes.Where(e => e.IsDeleted == false).ToList();  
            var model = new ExamViewModel
            {
                ExamTypes = examTypes,
                NewExam = ExamTypeId.HasValue ? db.ExamTypes.SingleOrDefault(e => e.ExamTypeId == ExamTypeId && e.IsDeleted == false) : new ExamType()  // Edit if id is provided, else create new
            };

            if (model.NewExam == null && ExamTypeId.HasValue)
            {
                return HttpNotFound();
            }

            return View(model);  
        }

        [HttpPost]
        public ActionResult SaveExamType(ExamViewModel model)
        {
            if (ModelState.IsValid)
            {
                using (var context = new SchoolManagementEntities())
                {
                    if (model.NewExam.ExamTypeId == 0) 
                    {
                        model.NewExam.CreateDate = DateTime.Now;
                        model.NewExam.IsDeleted = false;
                        context.ExamTypes.Add(model.NewExam);
                        context.SaveChanges();
                        TempData["SuccessMessage"] = "Exam & Marks saved successfully!";
                    }
                    else 
                    {
                        var exam = context.ExamTypes.SingleOrDefault(e => e.ExamTypeId == model.NewExam.ExamTypeId && e.IsDeleted == false);
                        if (exam != null)
                        {
                            exam.ExamName = model.NewExam.ExamName;
                            exam.MaximumMarks = model.NewExam.MaximumMarks;
                            exam.ModDate = DateTime.Now;
                            context.SaveChanges();
                            TempData["SuccessMessage"] = "Exam & Marks updated successfully!";
                        }
                        else
                        {
                            // Handle case where the exam doesn't exist
                            TempData["ErrorMessage"] = "Exam not found.";
                        }
                    }
                }

                return RedirectToAction("ExamAndMarks");
            }

            var examTypes = db.ExamTypes.Where(e => e.IsDeleted == false).ToList();
            model.ExamTypes = examTypes;
            return View("ExamAndMarks", model); 
        }

        public ActionResult DeleteExamType(int ExamTypeId)
        {
            var exam = db.ExamTypes.SingleOrDefault(e => e.ExamTypeId == ExamTypeId && e.IsDeleted == false);
            if (exam != null)
            {
                exam.IsDeleted = true;
                db.SaveChanges();
                TempData["SuccessMessage"] = "Exam Type deleted successfully!";
            }

            return RedirectToAction("ExamAndMarks");
        }

        public ActionResult AddFeeType()
        {
            var feeTypes = db.FeeTypes.Where(f => f.Deleted == false).ToList();
            ViewBag.Type = "";
            return View(feeTypes);
        }
        [HttpPost]
        public ActionResult AddFeeType(FeeType feeType)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(feeType.Type))
                {
                    ViewBag.DangerMessage = "Please enter a fee type.";
                }
                else if (ModelState.IsValid)
                {
                    var existingFeeType = db.FeeTypes
                                            .FirstOrDefault(f => f.Type.Equals(feeType.Type, StringComparison.OrdinalIgnoreCase));

                    if (existingFeeType != null)
                    {
                        if (existingFeeType.Deleted.GetValueOrDefault())
                        {
                            existingFeeType.Deleted = false;
                            db.SaveChanges();
                            ViewBag.Message = $"Fee type '{existingFeeType.Type}' (ID: {existingFeeType.FeeTypeId}) restored successfully!";
                            ModelState.Clear();
                        }
                        else
                        {
                            ViewBag.DangerMessage = $"Fee type '{existingFeeType.Type}' (ID: {existingFeeType.FeeTypeId}) already exists!";
                            ModelState.Clear();
                        }
                    }
                    else
                    {
                        feeType.Deleted = false;
                        db.FeeTypes.Add(feeType);
                        feeType.CreateDate = DateTime.Now;
                        db.SaveChanges();
                        ViewBag.Message = $"Fee type '{feeType.Type}' (ID: {feeType.FeeTypeId}) added successfully!";

                        ModelState.Clear();
                        feeType = new FeeType();
                    }
                }
                else
                {
                    ViewBag.DangerMessage = "Failed to add fee type. Please check the data.";
                }
            }
            catch (Exception )
            {
                ViewBag.DangerMessage = "An error occurred while adding the fee type. Please try again.";
            }

            var feeTypes = db.FeeTypes.Where(f => f.Deleted == false).ToList();
            ViewBag.Type = "";
            return View(feeTypes);
        }
        [HttpPost]
        public ActionResult DeleteFeeType(int id)
        {
            try
            {
                var feeType = db.FeeTypes.FirstOrDefault(f => f.FeeTypeId == id);
                if (feeType != null)
                {
                    feeType.Deleted = true;
                    feeType.ModDate = DateTime.Now;
                    db.SaveChanges();
                    ViewBag.Message = $"Fee type '{feeType.Type}' (ID: {feeType.FeeTypeId}) deleted successfully!";
                }
                else
                {
                    ViewBag.DangerMessage = "Error: Fee type not found.";
                }
            }
            catch (Exception ex)
            {
                ViewBag.DangerMessage = "An error occurred while deleting the fee type. Please try again.";
            }

            var feeTypes = db.FeeTypes.Where(f => f.Deleted == false).ToList();
            return View("AddFeeType", feeTypes);
        }
        [HttpGet]
        public ActionResult AddFeeType(string search, bool searchClicked = false)
        {
            List<FeeType> feeTypes;

            try
            {
                if (searchClicked)
                {
                    if (!string.IsNullOrWhiteSpace(search))
                    {
                        feeTypes = db.FeeTypes
                                     .Where(f => f.Deleted == false &&
                                                (f.Type.Contains(search) ||
                                                 f.FeeTypeId.ToString().Contains(search)))
                                     .ToList();
                        ViewBag.SearchTerm = search;

                        if (!feeTypes.Any())
                        {
                            ViewBag.DangerMessage = "No records found.";
                        }

                    }
                    else
                    {
                        ViewBag.DangerMessage = "Please enter a search term.";
                        feeTypes = db.FeeTypes.Where(f => f.Deleted == false).ToList();
                        ViewBag.SearchTerm = "";
                    }
                }
                else
                {
                    feeTypes = db.FeeTypes.Where(f => f.Deleted == false).ToList();
                    ViewBag.SearchTerm = "";
                }
            }
            catch (Exception ex)
            {
                ViewBag.DangerMessage = "An error occurred while searching. Please try again.";
                feeTypes = new List<FeeType>();
            }

            return View(feeTypes);
        }

        public ActionResult Subjects()
        {
            var subjects = db.subjectmasters.Where(s => s.del == false).ToList();

            ViewBag.Classes = db.subjectmasters
                                .Select(s => s.Class)
                                .Distinct()
                                .OrderBy(s => s)
                                .ToList();

            return View(subjects);
        }

        [HttpPost]
        public ActionResult DeleteSubjects(int? subjectID)
        {
            var subject = db.subjectmasters.FirstOrDefault(s => s.SubjectID == subjectID);
            if (subject != null)
            {
                subject.del = true;
                subject.ModDate = DateTime.Now;
                db.SaveChanges();
                return Json(new { success = true, message = "Subject deleted successfully." });
            }
            return Json(new { success = false, message = "Subject not found." });
        }

        public ActionResult AddTotalFee()
        {
            ViewBag.ClassList = new SelectList(db.AddClasses.Where(c => c.IsDeleted == false), "ClassId", "ClassName");
            ViewBag.FeeTypeList = new SelectList(db.FeeTypes.Where(f => f.Deleted == false), "FeeTypeId", "Type");
            return View(db.AddTotalFees.ToList());
        }
        [HttpPost]
        public ActionResult AddTotalFee(int? ClassId, int? FeeTypeId, decimal? Fee)
        {
            if (ClassId.HasValue && FeeTypeId.HasValue && Fee.HasValue && Fee.Value > 0)
            {
                var selectedClass = db.AddClasses
                    .Where(c => c.ClassId == ClassId.Value && c.IsDeleted == false)
                    .Select(c => c.ClassName)
                    .FirstOrDefault();

                var selectedFeeType = db.FeeTypes
                    .Where(f => f.FeeTypeId == FeeTypeId.Value && f.Deleted == false)
                    .Select(f => f.Type)
                    .FirstOrDefault();

                if (!string.IsNullOrEmpty(selectedClass) && !string.IsNullOrEmpty(selectedFeeType))
                {
                    var existingFee = db.AddTotalFees
                        .FirstOrDefault(f => f.Class == selectedClass && f.FeeType == selectedFeeType);

                    if (existingFee != null)
                    {
                        existingFee.MonthlyFee = Fee.Value;
                        existingFee.ModDate = DateTime.Now;
                        db.Entry(existingFee).State = System.Data.Entity.EntityState.Modified;
                        ViewBag.SuccessMessage = $"Fee updated for Class '{selectedClass}' and Fee Type '{selectedFeeType}'!";
                    }
                    else
                    {
                        db.AddTotalFees.Add(new AddTotalFee
                        {
                            Class = selectedClass,
                            FeeType = selectedFeeType,
                            MonthlyFee = Fee.Value,
                            CreateDate = DateTime.Now,
                            Deleted = false
                        });
                        ViewBag.SuccessMessage = $"Fee added for Class '{selectedClass}' and Fee Type '{selectedFeeType}'!";
                    }

                    db.SaveChanges();
                    ModelState.Clear();
                }
            }
           

            ViewBag.ClassList = new SelectList(db.AddClasses.Where(c => c.IsDeleted == false), "ClassId", "ClassName");
            ViewBag.FeeTypeList = new SelectList(db.FeeTypes.Where(f => f.Deleted == false), "FeeTypeId", "Type");
            return View(db.AddTotalFees.ToList());
        }
        [HttpGet]
        public ActionResult AddTotalFee(string SearchTerm)
        {
            var fees = db.AddTotalFees.AsQueryable();

            if (Request.QueryString["SearchTerm"] != null && string.IsNullOrEmpty(SearchTerm))
            {
                ViewBag.ErrorMessage = "Please enter a class or fee type to search.";
            }

            if (!string.IsNullOrEmpty(SearchTerm))
            {
                fees = fees.Where(f => f.Class.Contains(SearchTerm) || f.FeeType.Contains(SearchTerm));

                if (!fees.Any())
                {
                    ViewBag.ErrorMessage = "Data not found.";
                }
            }

            ViewBag.ClassList = new SelectList(db.AddClasses.Where(c => c.IsDeleted == false), "ClassId", "ClassName");
            ViewBag.FeeTypeList = new SelectList(db.FeeTypes.Where(c => c.Deleted == false), "FeeTypeId", "Type");

            return View(fees.ToList());
        }
        public ActionResult Transport()
        {
           
                var transportList = db.Transports.Where(t => !t.IsDeleted).ToList();
                return View(transportList);
           
        }
        public ActionResult DeleteTransport(int transportId)
        {
            var transport = db.Transports.Find(transportId);
            if (transport != null)
            {
                transport.IsDeleted = true;
                transport.ModDate = DateTime.Now;
                db.SaveChanges();
            }
            return RedirectToAction("Transport");
        }
        public ActionResult EditTransport(int transportId)
        {
            var transport = db.Transports.Find(transportId);
            if (transport == null)
            {
                return HttpNotFound();
            }
            return View(transport);
        }
        [HttpPost]
        public ActionResult EditTransport(Transport transport)
        {
            if (ModelState.IsValid)
            {
                var existingTransport = db.Transports.Find(transport.TransportId);
                if (existingTransport != null)
                {
                    existingTransport.Route = transport.Route;
                    existingTransport.VehicleNo = transport.VehicleNo;
                    existingTransport.Driver = transport.Driver;
                    existingTransport.LicenseNo = transport.LicenseNo;
                    existingTransport.ContactNo = transport.ContactNo;
                    existingTransport.DriverAddress = transport.DriverAddress;
                    existingTransport.ModDate = DateTime.Now;

                    db.SaveChanges();
                    return RedirectToAction("Transport");
                }
            }
            return View(transport);
        }


        public ActionResult Hostel()
        {
            return View();
        }

        public ActionResult Inbox()
        {
            return View();
        }

        public ActionResult AddCircular(string selectedClass = null)
        {
            var students = string.IsNullOrEmpty(selectedClass)
                ? new List<StuAdmission>()
                : db.StuAdmissions.Where(s => s.Class == selectedClass).ToList();

            ViewBag.Students = students;
            ViewBag.Classes = db.AddClasses.Select(c => c.ClassName).ToList();

            return View();
        }

        [HttpPost]
        public ActionResult AddCircular(Circular model, List<string> selectedClasses, HttpPostedFileBase attachment)
        {
            if (selectedClasses == null || !selectedClasses.Any())
            {
                TempData["ErrorMessage"] = "No class selected!";
                ViewBag.Classes = db.AddClasses.Select(c => c.ClassName).ToList();
                return View(model);
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var currentYear = DateTime.Now.Year;
                    var currentMonth = DateTime.Now.Month;

                    var currentSession = currentMonth >= 4
                        ? $"{currentYear}-{currentYear + 1}"
                        : $"{currentYear - 1}-{currentYear}";

                    string fileName = HandleFileUpload(attachment);
                    if (!string.IsNullOrEmpty(fileName))
                    {
                        model.Attachment = fileName;
                    }

                    // Store selected class names as a comma-separated string
                    model.Class = string.Join(",", selectedClasses);
                    model.CreateDate = DateTime.Now;
                    model.session = currentSession;

                    // Save Circular to Database
                    db.Circulars.Add(model);
                    db.SaveChanges();
                    TempData["SuccessMessage"] ="Circular Added successfully";

                    // Send Emails to Students (Optional)
                    //string emailStatus = SendEmailsToStudents(selectedClasses, model.Title, fileName);

                    //TempData["SuccessMessage"] = emailStatus == "S"
                    //    ? "Circular added and emails sent successfully!"
                    //    : emailStatus;

                    return RedirectToAction("AddCircular");
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "An error occurred: " + ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to add circular. Please check the form.";
            }

            ViewBag.Classes = db.AddClasses.Select(c => c.ClassName).ToList();
            return View(model);
        }

        private string HandleFileUpload(HttpPostedFileBase file)
        {
            if (file != null && file.ContentLength > 0)
            {
                try
                {
                    string fileName = Path.GetFileName(file.FileName);
                    string directoryPath = Server.MapPath("~/Attachments");

                    if (!Directory.Exists(directoryPath))
                    {
                        Directory.CreateDirectory(directoryPath); 
                    }

                    string filePath = Path.Combine(directoryPath, fileName);
                    file.SaveAs(filePath);

                    return fileName;
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "File upload failed: " + ex.Message;
                }
            }
            return string.Empty;
        }
        public ActionResult CircularList(string selectedClass = null)
        {
            var dateThreshold = DateTime.Now.AddDays(-15);

            db.Circulars
              .Where(c => c.CreateDate < dateThreshold && !c.IsExpired)
              .ToList()
              .ForEach(c => c.IsExpired = true);
            db.SaveChanges(); 

            var query = db.Circulars
                          .Where(c => c.CreateDate >= dateThreshold && !c.del && !c.IsExpired);

            if (!string.IsNullOrEmpty(selectedClass))
            {
                query = query.Where(c => c.Class.Contains(selectedClass));
            }

            var circulars = query.OrderByDescending(c => c.CreateDate).ToList();

            ViewBag.Classes = db.AddClasses
                                .Select(c => c.ClassName)
                                .Distinct()
                                .OrderBy(c => c)
                                .ToList();

            ViewBag.TotalCirculars = query.Count();

            return View(circulars);
        }


        [HttpGet]
        public ActionResult DownloadCircular(int id)
        {
            try
            {
                var circular = db.Circulars.FirstOrDefault(c => c.CircularId == id);
                if (circular == null || string.IsNullOrEmpty(circular.Attachment))
                {
                    TempData["ErrorMessage"] = "Circular or attachment not found.";
                    return RedirectToAction("AddCircular");
                }

                string filePath = Server.MapPath("~/Attachments/" + circular.Attachment);
                if (!System.IO.File.Exists(filePath))
                {
                    TempData["ErrorMessage"] = "File does not exist.";
                    return RedirectToAction("AddCircular");
                }

                string fileName = circular.Attachment; 
                return File(filePath, "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred: " + ex.Message;
                return RedirectToAction("AddCircular");
            }
        }

        [HttpGet]
        public ActionResult ViewCircular(int id)
        {
            try
            {
                var circular = db.Circulars.FirstOrDefault(c => c.CircularId == id);
                if (circular == null || string.IsNullOrEmpty(circular.Attachment))
                {
                    TempData["ErrorMessage"] = "Circular or attachment not found.";
                    return RedirectToAction("AddCircular");
                }

                string filePath = Server.MapPath("~/Attachments/" + circular.Attachment);
                if (!System.IO.File.Exists(filePath))
                {
                    TempData["ErrorMessage"] = "File does not exist.";
                    return RedirectToAction("AddCircular");
                }

                string extension = Path.GetExtension(filePath).ToLower();
                string contentType;

                switch (extension)
                {
                    case ".pdf":
                        contentType = "application/pdf";
                        break;
                    case ".jpg":
                    case ".jpeg":
                        contentType = "image/jpeg";
                        break;
                    case ".png":
                        contentType = "image/png";
                        break;
                    case ".gif":
                        contentType = "image/gif";
                        break;
                    case ".bmp":
                        contentType = "image/bmp";
                        break;
                    case ".doc":
                        contentType = "application/msword";
                        break;
                    case ".docx":
                        contentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                        break;
                    case ".xls":
                        contentType = "application/vnd.ms-excel";
                        break;
                    case ".xlsx":
                        contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                        break;
                    case ".txt":
                        contentType = "text/plain";
                        break;
                    default:
                        TempData["ErrorMessage"] = "Unsupported file type.";
                        return RedirectToAction("AddCircular");
                }

                return File(filePath, contentType);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred: " + ex.Message;
                return RedirectToAction("AddCircular");
            }
        }


        [HttpPost]
        public ActionResult DeleteCircular(int id)
        {
            var circular = db.Circulars.FirstOrDefault(c => c.CircularId == id);
            if (circular == null)
            {
                return HttpNotFound(); 
            }

            circular.del = true;
            circular.ModDate = DateTime.Now;
            db.SaveChanges();

            TempData["SuccessMessage"] = "Circular deleted successfully!";
            return RedirectToAction("CircularList"); 
        }

        public ActionResult Profiles()
        {
            return View();
        }
        public ActionResult Departments()
        {
            return View();
        }

        public ActionResult StaffDetail(int idKey)
        {
            
            using (var db = new SchoolManagementEntities()) 
            {
                var staff = db.TchngStfDetails.FirstOrDefault(s => s.idKey == idKey);
                if (staff == null)
                {
                    return HttpNotFound();
                }

                var timetableEntries = db.TimeTables
                    .Where(t => t.TeacherId == idKey.ToString()) 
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

                ViewBag.Timetable = timetableViewModel;
                int assignmentCount = db.Assignments.Count(a => a.TeacherId == idKey);

                int totalLeaveCount = db.LeaveRequests.Count(l => l.TeacherId == idKey);

                ViewBag.Timetable = timetableViewModel;
                ViewBag.AssignmentCount = assignmentCount;
                ViewBag.TotalLeaveCount = totalLeaveCount;


                return View(staff);
            }
        }

        public ActionResult EditSports()
        {
            return View();
        }

        public ActionResult EditSubject(int? subjectID)
        {
            if (!subjectID.HasValue)
            {
                return HttpNotFound("Subject not found");
            }

            var subject = db.subjectmasters.FirstOrDefault(s => s.SubjectID == subjectID.Value);
            if (subject == null)
            {
                return HttpNotFound("Subject not found");
            }

            ViewBag.Classes = db.AddClasses
                                .OrderBy(c => c.ClassName) 
                                .Select(c => new SelectListItem
                                {
                                    Value = c.ClassName,  
                                    Text = c.ClassName,   
                                    Selected = (c.ClassName == subject.Class)
                                })
                                .ToList();

            return View(subject);
        }

        [HttpPost]
        public ActionResult EditSubject(subjectmaster model)
        {
            if (ModelState.IsValid)
            {
                var subject = db.subjectmasters.Find(model.SubjectID);
                if (subject != null)
                {
                    subject.subjectname = model.subjectname;
                    subject.ptype = model.ptype;
                    subject.Class = model.Class;
                    subject.ModDate = DateTime.Now;
                    db.SaveChanges();
                    return RedirectToAction("Subjects");
                };

            }
            return View(model);
        }

        public ActionResult StudentAdmission()
        {

            ViewBag.ClassList = new SelectList(
                                db.AddClasses.Where(c => c.IsDeleted == false),
                                             "ClassId",
                                             "ClassName");


            var states = db.StateDists
                .GroupBy(s => new { s.StateCode, s.StateName })
                .Select(g => new SelectListItem
                {
                    Value = g.Key.StateCode,
                    Text = g.Key.StateName,
                }).ToList();

            ViewBag.StateList = states;

            ViewBag.DistrictList = new List<SelectListItem>();

            return View();
        }

        [HttpPost]
        public JsonResult GetDistrictsByState(string stateCode)
        {
            var districts = db.StateDists
                .Where(d => d.StateCode == stateCode)
                .Select(d => new { d.DistCode, d.DistName })
                .ToList();

            return Json(districts);
        }

        [HttpPost]
        public JsonResult GetSectionsByClassId(int classId)
        {
            var sections = db.AddSections
                .Where(s => s.ClassId == classId)
                .Select(s => new { s.SectionId, s.SectionName })
                .ToList();

            return Json(sections);
        }

        [HttpPost]
        public ActionResult ValidatePreliminaryDetails(FormCollection frm)
        {
            using (var db = new SchoolManagementEntities())
            {
                string enquiryId = frm["enquiryId"];

                if (!string.IsNullOrEmpty(enquiryId))
                {
                    var student = db.StudentEnquiries.FirstOrDefault(s => s.EnquiryID.ToString() == enquiryId);

                    if (student == null)
                    {
                        if (Request.IsAjaxRequest())
                        {
                            return Json(new { success = false, message = "No student found with the provided Enquiry ID." }, JsonRequestBehavior.AllowGet);
                        }
                        TempData["ErrorMessage"] = "No student found with the provided Enquiry ID.";
                        return RedirectToAction("StudentAdmission", "Admin");
                    }

                    if (student.AdmissionTaken)
                    {
                        TempData["ErrorMessage"] = $"Student with Enquiry ID {enquiryId} has already taken admission. Check the student list for details.";
                        return RedirectToAction("StudentAdmission", "Admin");
                    }

                    Session["EnquiryID"] = enquiryId;
                    TempData["Name"] = student.Name;
                    TempData["Email"] = student.Email;
                    TempData["Mobileno"] = student.Phone;

                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = true, message = "Student found.", name = student.Name, email = student.Email, phone = student.Phone }, JsonRequestBehavior.AllowGet);
                    }

                    return RedirectToAction("StudentAdmission", "Admin");
                }

                return Json(new { success = false, message = "Please provide an Enquiry ID or search by Name/Mobile No." }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult SearchEnquiry(string searchText)
        {
            using (var db = new SchoolManagementEntities())
            {
                if (!string.IsNullOrEmpty(searchText))
                {
                    var student = db.StudentEnquiries
                                    .FirstOrDefault(s => s.Name.Contains(searchText) || s.Phone.Contains(searchText));

                    if (student != null)
                    {
                        TempData["SuccessMessage"] = $"Enquiry ID: {student.EnquiryID}";
                        return RedirectToAction("StudentAdmission", "Admin");
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "No student found with the provided details.";
                        return RedirectToAction("StudentAdmission", "Admin");
                    }
                }

                TempData["ErrorMessage"] = "Please provide a Name or Mobile No.";
                return RedirectToAction("StudentAdmission", "Admin");
            }
        }

        [HttpPost]
        public ActionResult StudentAdmission(FormCollection frm, string ClassId, HttpPostedFileBase Photo, HttpPostedFileBase Signature, HttpPostedFileBase GuardianPhoto,
                                                        HttpPostedFileBase Marksheet, HttpPostedFileBase BirthCertificate, HttpPostedFileBase Domicile, HttpPostedFileBase TransferCertificate)
        {
            using (var db = new SchoolManagementEntities())
            {
                string enquiryId = Session["EnquiryID"]?.ToString();
                if (string.IsNullOrEmpty(enquiryId))
                {
                    TempData["Error"] = "Enquiry ID is missing or expired.";
                    return RedirectToAction("StudentAdmission", new { section = "personalDetails" });
                }

                var student = db.StudentEnquiries.FirstOrDefault(s => s.EnquiryID.ToString() == enquiryId);
                if (student == null)
                {
                    TempData["Error"] = "No student found with the provided Enquiry ID.";
                    return RedirectToAction("StudentAdmission", new { section = "personalDetails" });
                }

                var lastStudent = db.StuAdmissions.OrderByDescending(s => s.roll_no).FirstOrDefault();
                int NewRollno = lastStudent == null ? 2025001 : int.Parse(lastStudent.roll_no) + 1;


                string sectionId = frm["section"];
                string currentDistrictCode = frm["CDist"];
                string currentStateCode = frm["CState"];
                string permanentDistrictCode = frm["PDist"];
                string permanentStateCode = frm["PState"];

                var newStudent = new StuAdmission
                {
                    Name = student.Name,
                    Email = student.Email,
                    mobileno = student.Phone,
                    PhoneNo = frm["PhoneNo"],
                    father_name = frm["father_name"],
                    mother_name = frm["mother_name"],
                    DOB = DateTime.TryParse(frm["DOB"], out DateTime dob) ? dob : (DateTime?)null,
                    Gender = frm["gender"],
                    Religion = frm["religion"],
                    Nationality = frm["nationality"],
                    Category = frm["category"],
                    caste = frm["caste"],
                    blood_group = frm["blood_group"],
                    CAdd = frm["CADD"],
                    CCity = frm["CCity"],
                    CPin = frm["CPin"],
                    PAdd = frm["PADD"],
                    PCity = frm["PCity"],
                    PPin = frm["PPin"],
                    HRollNo = frm["HRollNo"],
                    HBoard = frm["HBoard"],
                    HObtMarks = frm["HObtMarks"],
                    HPassYear = frm["HPassYear"],
                    HschlName = frm["HschlName"],
                    HPrcnt = frm["HPrcnt"],
                    father_occupation = frm["father_occupation"],
                    mother_occupation = frm["mother_occupation"],
                    admission_date = DateTime.Now,
                    CreateTime = DateTime.Now,
                    IsDeleted = false,
                    session = GetCurrentSession(),
                    roll_no = NewRollno.ToString(),

                    Class = db.AddClasses.Where(c => c.ClassId.ToString() == ClassId)
                                         .Select(c => c.ClassName)
                                         .FirstOrDefault(),
                    section = db.AddSections.Where(s => s.SectionId.ToString() == sectionId)
                                            .Select(s => s.SectionName)
                                            .FirstOrDefault(),

                    CDist = db.StateDists.Where(d => d.DistCode == currentDistrictCode)
                                                .Select(d => d.DistName)
                                                .FirstOrDefault(),
                    CState = db.StateDists.Where(s => s.StateCode == currentStateCode)
                                                 .Select(s => s.StateName)
                                                 .FirstOrDefault(),
                    PDist = db.StateDists.Where(d => d.DistCode == permanentDistrictCode)
                                                .Select(d => d.DistName)
                                                .FirstOrDefault(),
                    PState = db.StateDists.Where(s => s.StateCode == permanentStateCode)
                                                 .Select(s => s.StateName)
                                                 .FirstOrDefault()
                };

                try
                {
                    db.StuAdmissions.Add(newStudent);
                    db.SaveChanges();

                    string studentId = newStudent.sno.ToString();
                    newStudent.StudentPhoto = SaveDocument(Photo, "Photo", studentId);
                    SaveDocument(Signature, "Signature", studentId);
                    SaveDocument(GuardianPhoto, "GuardianPhoto", studentId);
                    SaveDocument(Marksheet, "Marksheet", studentId);
                    SaveDocument(BirthCertificate, "BirthCertificate", studentId);
                    SaveDocument(Domicile, "Domicile", studentId);
                    SaveDocument(TransferCertificate, "TransferCertificate", studentId);
                    db.SaveChanges();

                    var login = new Login
                    {
                        UserId = NewRollno,
                        Role = "Student",
                        Name = newStudent.Name,
                        emailId = newStudent.Email,
                        DOB = newStudent.DOB,
                        MobileNo = newStudent.mobileno,
                        Password = newStudent.mobileno, // Using mobile number as password
                        CreateDate = DateTime.Now,
                        Del = false
                    };
                    db.Logins.Add(login);

                    var enquiry = db.StudentEnquiries.FirstOrDefault(e => e.EnquiryID.ToString() == enquiryId);
                    if (enquiry != null)
                    {
                        enquiry.AdmissionTaken = true;
                    }

                    db.SaveChanges();

                    TempData["SuccessMessage"] = $"Student admission successful with AdmissionID : {NewRollno}";
                    return RedirectToAction("StudentAdmission", new { section = "addressDetails" });
                }
                catch (DbEntityValidationException ex)
                {
                    foreach (var entityError in ex.EntityValidationErrors)
                    {
                        foreach (var validationError in entityError.ValidationErrors)
                        {
                            Console.WriteLine($"Property: {validationError.PropertyName}, Error: {validationError.ErrorMessage}");
                        }
                    }
                    TempData["Error"] = "There were validation errors. Please check the input fields.";
                    return RedirectToAction("StudentAdmission", new { section = "personalDetails" });
                }
            }
        }

        private string SaveDocument(HttpPostedFileBase file, string docType, string sno)
        {
            using (var db = new SchoolManagementEntities())
            {
                var student = db.StuAdmissions.FirstOrDefault(s => s.sno.ToString() == sno);
                if (student == null)
                {
                    throw new Exception("Student not found.");
                }

                if (file == null || file.ContentLength == 0)
                {
                    return null;
                }

                int RollNo = int.Parse(student.roll_no);

                string studentBaseFolder = Server.MapPath("~/StudentDocuments/");

                string documentFolder = string.Empty;
                string fileName = string.Empty;
                string relativePath = string.Empty;

                switch (docType)
                {
                    case "Photo":
                        documentFolder = Path.Combine(studentBaseFolder, "Doc1");
                        fileName = $"{RollNo}_photo{Path.GetExtension(file.FileName)}";
                        relativePath = Path.Combine("StudentDocuments", "Doc1", fileName);
                        break;
                    case "Signature":
                        documentFolder = Path.Combine(studentBaseFolder, "Doc2");
                        fileName = $"{RollNo}_signature{Path.GetExtension(file.FileName)}";
                        relativePath = Path.Combine("StudentDocuments", "Doc2", fileName);
                        break;
                    case "GuardianPhoto":
                        documentFolder = Path.Combine(studentBaseFolder, "Doc3");
                        fileName = $"{RollNo}_guardianphoto{Path.GetExtension(file.FileName)}";
                        relativePath = Path.Combine("StudentDocuments", "Doc3", fileName);
                        break;
                    case "Marksheet":
                        documentFolder = Path.Combine(studentBaseFolder, "Doc4");
                        fileName = $"{RollNo}_marksheet{Path.GetExtension(file.FileName)}";
                        relativePath = Path.Combine("StudentDocuments", "Doc4", fileName);
                        break;
                    case "BirthCertificate":
                        documentFolder = Path.Combine(studentBaseFolder, "Doc5");
                        fileName = $"{RollNo}_birthcertificate{Path.GetExtension(file.FileName)}";
                        relativePath = Path.Combine("StudentDocuments", "Doc5", fileName);
                        break;
                    case "Domicile":
                        documentFolder = Path.Combine(studentBaseFolder, "Doc6");
                        fileName = $"{RollNo}_domicile{Path.GetExtension(file.FileName)}";
                        relativePath = Path.Combine("StudentDocuments", "Doc6", fileName);
                        break;
                    case "TransferCertificate":
                        documentFolder = Path.Combine(studentBaseFolder, "Doc7");
                        fileName = $"{RollNo}_transfercertificate{Path.GetExtension(file.FileName)}";
                        relativePath = Path.Combine("StudentDocuments", "Doc7", fileName);
                        break;
                }

                if (!Directory.Exists(documentFolder))
                {
                    Directory.CreateDirectory(documentFolder);
                }

                string fullFilePath = Path.Combine(documentFolder, fileName);

                if (file != null && file.ContentLength > 0)
                {
                    file.SaveAs(fullFilePath);
                }

                var docRecord = db.StuDocuments.FirstOrDefault(d => d.RollNo == student.roll_no);

                if (docRecord == null)
                {
                    docRecord = new StuDocument
                    {
                        RollNo = student.roll_no,
                        CreateDate = DateTime.Now
                    };
                    db.StuDocuments.Add(docRecord);
                }

                switch (docType)
                {
                    case "Photo":
                        docRecord.Photo = relativePath;
                        student.StudentPhoto = $"\\{relativePath}";
                        break;
                    case "Signature":
                        docRecord.Signature = relativePath;
                        break;
                    case "GuardianPhoto":
                        docRecord.GuardianPhoto = relativePath;
                        break;
                    case "Marksheet":
                        docRecord.Marksheet = relativePath;
                        break;
                    case "BirthCertificate":
                        docRecord.BirthCertificate = relativePath;
                        break;
                    case "Domicile":
                        docRecord.Domicile = relativePath;
                        break;
                    case "TransferCertificate":
                        docRecord.TransferCertificate = relativePath;
                        break;
                }

                db.SaveChanges();

                return relativePath; // Return only the relative path
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SubmitEnquiry(StudentEnquiry enquiry, string ClassId)
        {
            if (ModelState.IsValid)
            {
                var selectedClass = db.AddClasses.Where(c => c.ClassId.ToString() == ClassId)
                                         .Select(c => c.ClassName)
                                         .FirstOrDefault();
                if (selectedClass != null)
                {
                    enquiry.ClassInterested = selectedClass;
                }
                enquiry.Session = GetCurrentSession();
                enquiry.CreateDate = DateTime.Now;
                enquiry.AdmissionTaken = false;
                enquiry.Deleted = false;
                db.StudentEnquiries.Add(enquiry);
                db.SaveChanges();

                return Json(new { EnquiryID = enquiry.EnquiryID });
            }

            return View("StudentAdmission");
        }
        public ActionResult UpdateStudentDetails()
        {
            ViewBag.ClassList = new SelectList(
            db.AddClasses.Where(c => c.IsDeleted == false),
               "ClassId",
               "ClassName"
            );
            ViewBag.SectionList = new SelectList(Enumerable.Empty<SelectListItem>());
            return View();
        }

        [HttpPost]
        public JsonResult GetSectionsByClassName(string className)
        {
            var sections = db.AddSections
                .Where(s => s.ClassName == className)  
                .Select(s => new { s.SectionId, s.SectionName })
                .ToList();

            return Json(sections);
        }

        public ActionResult GetStudents(string className, string section, string field)
        {
            ViewBag.ClassList = new SelectList(db.AddClasses.Where(c => c.IsDeleted == false), "ClassId", "ClassName");
            ViewBag.SectionList = new SelectList(db.AddSections.Where(s => s.ClassName == className), "SectionId", "SectionName");

            var students = db.StuAdmissions
                .Where(s => s.Class == className && s.section == section) 
                .Select(s => new
                {
                    s.roll_no,
                    s.Name,
                    s.father_name,
                    FieldValue = (field == "AadharNo" ? s.AadharNo.ToString() :
                                  field == "Section" ? s.section :
                                  field == "BloodGroup" ? s.blood_group :
                                  field == "Caste" ? s.caste :
                                  field == "Category" ? s.Category :
                                  field == "Class" ? s.Class :
                                  field == "ContactNo" ? s.PhoneNo : "")
                })
                .ToList();

            return Json(students, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult UpdateStudentFields(List<UpdatedStudentModel> updatedStudents)
        {
            if (updatedStudents == null || !updatedStudents.Any())
            {
                return Json(new { success = false });
            }

            try
            {
                foreach (var student in updatedStudents)
                {
                    var existingStudent = db.StuAdmissions.FirstOrDefault(s => s.roll_no == student.RollNumber);

                    if (existingStudent != null)
                    {
                        switch (student.FieldName)
                        {
                            case "AadharNo":
                                existingStudent.AadharNo = student.UpdatedValue;
                                break;
                            case "Section":
                                existingStudent.section = student.UpdatedValue;
                                break;
                            case "BloodGroup":
                                existingStudent.blood_group = student.UpdatedValue;
                                break;
                            case "Caste":
                                existingStudent.caste = student.UpdatedValue;
                                break;
                            case "Category":
                                existingStudent.Category = student.UpdatedValue;
                                break;
                            case "Class":
                                existingStudent.Class = student.UpdatedValue;
                                break;
                            case "ContactNo":
                                existingStudent.PhoneNo = student.UpdatedValue;
                                break;
                            default:
                                break;
                        }

                        existingStudent.ModDate = DateTime.Now;
                        db.SaveChanges();
                        
                    }
                }
                
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                
                return Json(new { success = false, message = ex.Message });
            }
        }

        public ActionResult AddSubject()
        {
            var classList = db.AddClasses.Select(c => new SelectListItem
            {
                Value = c.ClassId.ToString(),  
                Text = c.ClassName             
            }).ToList();

            ViewBag.ClassList = classList; 

            return View();
        }
        [HttpPost]
        public ActionResult AddSubject(subjectmaster model)
        {
            if (string.IsNullOrWhiteSpace(model.Class) ||
                string.IsNullOrWhiteSpace(model.ptype) ||
                string.IsNullOrWhiteSpace(model.subjectname) ||
                string.IsNullOrWhiteSpace(model.SubjectCode) ||
                string.IsNullOrWhiteSpace(model.Abbreviation))
            {
                TempData["ErrorMessage"] = "All fields are required!";
                return RedirectToAction("AddSubject");
            }

            var className = db.AddClasses
                              .Where(c => c.ClassId.ToString() == model.Class)
                              .Select(c => c.ClassName)
                              .FirstOrDefault();

            bool isSubjectExists = db.subjectmasters.Any(s =>
                s.subjectname == model.subjectname &&
                s.Class == className &&
                s.ptype == model.ptype);

            if (isSubjectExists)
            {
                TempData["ErrorMessage"] = "This subject already exists for the selected class and type!";
                return RedirectToAction("AddSubject");
            }
            var currentYear = DateTime.Now.Year;
            var currentMonth = DateTime.Now.Month;

            var currentSession = currentMonth >= 4
                ? $"{currentYear}-{currentYear + 1}"
                : $"{currentYear - 1}-{currentYear}";
            var subject = new subjectmaster
            {
                subjectname = model.subjectname,
                Class = className,
                ptype = model.ptype,
                SubjectCode = model.SubjectCode,
                Abbreviation = model.Abbreviation,
                createtime = DateTime.Now,
                session = currentSession,
                del = false
            };

            db.subjectmasters.Add(subject);
            db.SaveChanges();

            TempData["SuccessMessage"] = "Subject added successfully!";
            return RedirectToAction("AddSubject");
        }

        public ActionResult AddTimeTable()
        {
            var subjects = db.subjectmasters
                .Select(s => new SelectListItem
                {
                    Value = s.SubjectID.ToString(),
                    Text = s.subjectname
                })
                .ToList();

            var teachersBySubject = db.subjectmasters
    .Join(
        db.TchngStfDetails,
        subject => subject.subjectname,
        teacher => teacher.subj_alott,
        (subject, teacher) => new { Subject = subject, Teacher = teacher }
    )
    .GroupBy(
        x => x.Subject.SubjectID,
        x => new
        {
            SubjectName = x.Subject.subjectname,
            TeacherId = x.Teacher.idKey,
            TeacherName = x.Teacher.name
        }
    )
    .AsEnumerable()
    .ToDictionary(
        g => g.Key,
        g => g.Select(t => new SelectListItem
        {
            Value = t.TeacherId.ToString(),
            Text = $"{t.SubjectName} - {t.TeacherName}"
        }).ToList()
    );

            ViewBag.Subjects = subjects;
            ViewBag.TeachersBySubject = teachersBySubject; 

            return View();
        }

        [HttpPost]
        public ActionResult AddTimeTable(
      string Class,
      string Section,
      string Day,
      string[] Teacher_1,
      string[] StartTime_1,
      string[] EndTime_1,
      string[] Teacher_2,
      string[] StartTime_2,
      string[] EndTime_2,
      string[] Teacher_3,
      string[] StartTime_3,
      string[] EndTime_3,
      string[] Teacher_4,
      string[] StartTime_4,
      string[] EndTime_4,
      string[] Teacher_5,
      string[] StartTime_5,
      string[] EndTime_5,
      string[] Teacher_6,
      string[] StartTime_6,
      string[] EndTime_6,
      string[] Teacher_7,
      string[] StartTime_7,
      string[] EndTime_7,
      string[] Teacher_8,
      string[] StartTime_8,
      string[] EndTime_8)
        {
            try
            {
                for (int period = 1; period <= 8; period++)
                {
                    var teachers = Request.Form[$"Teacher_{period}"]?.Split(',');
                    var startTimes = Request.Form[$"StartTime_{period}"]?.Split(',');
                    var endTimes = Request.Form[$"EndTime_{period}"]?.Split(',');

                    if (teachers == null || startTimes == null || endTimes == null)
                    {
                        continue; 
                    }

                    if (teachers.Length != startTimes.Length || teachers.Length != endTimes.Length)
                    {
                        TempData["ErrorMessage"] = $"Mismatch in number of teachers and time slots for period {period}.";
                        return View();
                    }

                    for (int i = 0; i < teachers.Length; i++)
                    {
                        var teacherData = teachers[i].Split('|');
                        if (teacherData.Length != 2)
                        {
                            TempData["ErrorMessage"] = $"Invalid teacher data for period {period}.";
                            return View();
                        }

                        var subjectId = teacherData[0];
                        var teacherId = teacherData[1];
                        var startTime = DateTime.Parse(startTimes[i]);
                        var endTime = DateTime.Parse(endTimes[i]);

                        var overlappingEntries = db.TimeTables
                            .Where(t => t.TeacherId == teacherId &&
                                        t.Day == Day &&
                                        ((startTime >= t.StartTime && startTime < t.EndTime) ||
                                         (endTime > t.StartTime && endTime <= t.EndTime) ||
                                         (startTime <= t.StartTime && endTime >= t.EndTime)))
                            .ToList();

                        if (overlappingEntries.Any())
                        {
                            TempData["ErrorMessage"] = $"Teacher with ID {teacherId} is already allocated to another period during this time on {Day}.";
                            return View();
                        }

                        var timetableEntry = new TimeTable
                        {
                            ClassId = Class,
                            Section = Section,
                            Day = Day,
                            SubjectId = subjectId,
                            TeacherId = teacherId,
                            StartTime = startTime,
                            EndTime = endTime,
                            Session = "2025-2026",
                            CreateDate = DateTime.Now,
                            ModDate = null
                        };

                        db.TimeTables.Add(timetableEntry); 
                    }
                }

                db.SaveChanges(); 
                TempData["SuccessMessage"] = "Timetable saved successfully!";
                return RedirectToAction("AddTimeTable");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"An error occurred: {ex.Message}";
                return View();
            }
        }

        public ActionResult ViewTimetable()
        {
            var classes = db.AddClasses
                            .Where(c => c.IsDeleted == false)
                            .Select(c => new SelectListItem
                            {
                                Value = c.ClassId.ToString(),
                                Text = c.ClassName
                            })
                            .ToList();

            ViewBag.Classes = new SelectList(classes, "Value", "Text");

            var sections = db.AddSections
                             .Where(s => s.IsDeleted == false)
                             .Select(s => new SelectListItem
                             {
                                 Value = s.SectionId.ToString(),
                                 Text = s.SectionName
                             })
                             .Distinct()
                             .ToList();

            ViewBag.Sections = new SelectList(sections, "Value", "Text");

            return View();
        }

        [HttpPost]
        public ActionResult ViewTimetable(string classId, string section)
        {
            var timetable = db.TimeTables
                              .Where(t => t.ClassId.ToString() == classId && t.Section == section)
                              .OrderBy(t => t.Day)
                              .ThenBy(t => t.StartTime)
                              .ToList();

            var subjects = db.subjectmasters.ToList();
            var teachers = db.TchngStfDetails.ToList();

            var timetableEntries = timetable.Select(t => new TimetableEntry
            {
                SubjectName = subjects.FirstOrDefault(s => s.SubjectID.ToString() == t.SubjectId)?.subjectname,
                StartTime = t.StartTime ?? DateTime.MinValue,
                EndTime = t.EndTime ?? DateTime.MinValue,
                TeacherName = teachers.FirstOrDefault(te => te.idKey.ToString() == t.TeacherId)?.name,
                Day = t.Day 
            }).ToList();

            var daysOfWeek = new[] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" };
            var groupedTimetable = daysOfWeek.ToDictionary(
                day => day,
                day => timetableEntries.Where(t => t.Day == day).ToList()
            );

            ViewBag.GroupedTimetable = JsonConvert.SerializeObject(groupedTimetable);

            var classes = db.AddClasses
                            .Where(c => c.IsDeleted == false)
                            .Select(c => new SelectListItem
                            {
                                Value = c.ClassId.ToString(),
                                Text = c.ClassName
                            })
                            .ToList();
            ViewBag.Classes = new SelectList(classes, "Value", "Text", classId);

            var sections = db.AddSections
                             .Where(s => s.IsDeleted == false)
                             .Select(s => new SelectListItem
                             {
                                 Value = s.SectionId.ToString(),
                                 Text = s.SectionName
                             })
                             .Distinct()
                             .ToList();
            ViewBag.Sections = new SelectList(sections, "Value", "Text", section);

            ViewBag.Class = classId;
            ViewBag.Section = section;
            ViewBag.GroupedTimetable = groupedTimetable;

            return View(groupedTimetable); 
        }

        [HttpGet]
        public ActionResult StudentAttendance()
        {
            int teacherId = Convert.ToInt32(Session["UserId"]);

            // Fetch all class-section assignments where the teacher is a class teacher
            var teacherAssignments = db.TeacherAssignments
                .Where(t => t.Tid == teacherId && t.is_classteacher == true && t.IsDelete == false) // Ensure is_classteacher condition
                .Select(t => new { t.Class, t.section })
                .ToList();



            if (!teacherAssignments.Any())
            {
                ModelState.AddModelError("", "You are not assigned as a class teacher to any class.");
                return View();
            }

            
            var classSections = teacherAssignments
                .GroupBy(t => t.Class)
                .ToDictionary(g => g.Key, g => g.Select(t => t.section).Distinct().ToList());

            ViewBag.Classes = classSections.Keys.ToList(); 

           
            ViewBag.SectionsJson = JsonConvert.SerializeObject(classSections);

            ViewBag.MinDate = DateTime.Now.AddDays(-7).ToString("yyyy-MM-dd");
            ViewBag.MaxDate = DateTime.Now.ToString("yyyy-MM-dd");

            return View();
        }
        [HttpPost]
        public ActionResult StudentAttendance(FormCollection frm)
        {
            string date = frm["selectedDate"];
            string assignedClass = frm["assignedClass"].Replace(",", "");
            string assignedSection = frm["assignedSection"].Replace(",", "");

            if (string.IsNullOrEmpty(date) || string.IsNullOrEmpty(assignedClass) || string.IsNullOrEmpty(assignedSection))
            {
                ModelState.AddModelError("", "Date, Class, and Section are required.");
                return View();
            }

            int teacherId = Convert.ToInt32(Session["UserId"]);


            Console.WriteLine($"Teacher ID: {teacherId}");
            Console.WriteLine($"Assigned Class: '{assignedClass}'");
            Console.WriteLine($"Assigned Section: '{assignedSection}'");

            var records = db.TeacherAssignments
                .Where(t => t.Tid == teacherId)
                .ToList(); 

            foreach (var record in records)
            {
                Console.WriteLine($"DB Record - Class: '{record.Class}', Section: '{record.section}', is_classteacher: {record.is_classteacher}");
            }

            var teacherAssignments = db.TeacherAssignments
     .Where(t => t.Tid == teacherId)
     .ToList(); 

            Console.WriteLine("Total Teacher Assignments Found: " + teacherAssignments.Count);

            var teacherAssignment = teacherAssignments
                .Any(t => t.is_classteacher == true
                          && t.Class.Trim().ToLower() == assignedClass.Trim().ToLower()
                          && t.section.Trim().ToLower() == assignedSection.Trim().ToLower());


            if (!teacherAssignment)
            {
                ModelState.AddModelError("", "You are not assigned as a class teacher to this class and section.");
                return View();
            }

            var students = db.StuAdmissions
                .Where(s => s.Class == assignedClass && s.section == assignedSection)
                .ToList();

            if (!students.Any())
            {
                ModelState.AddModelError("", "No students found for your assigned class and section.");
                return View();
            }


            var classSections = teacherAssignments
                .GroupBy(t => t.Class)
                .ToDictionary(g => g.Key, g => g.Select(t => t.section).Distinct().ToList());

            ViewBag.Classes = classSections.Keys.ToList();

            ViewBag.SectionsJson = JsonConvert.SerializeObject(classSections);

            ViewBag.Students = students;
            ViewBag.MaxDate = DateTime.Now.Date;
            ViewBag.MinDate = DateTime.Now.Date.AddDays(-7);
            ViewBag.SelectedDate = date;
            ViewBag.AssignedClass = assignedClass;
            ViewBag.AssignedSection = assignedSection;

            return View();
        }

        [HttpGet]
        public JsonResult CheckAttendanceExists(string date, string assignedClass, string assignedSection)
        {
           
            if (string.IsNullOrEmpty(date) || string.IsNullOrEmpty(assignedClass) || string.IsNullOrEmpty(assignedSection))
            {
                return Json(new { exists = false }, JsonRequestBehavior.AllowGet);
            }

            if (!DateTime.TryParse(date, out DateTime parsedDate))
            {
                return Json(new { exists = false }, JsonRequestBehavior.AllowGet);
            }

           
            string day = parsedDate.Day.ToString();
            string month = parsedDate.Month.ToString();
            string year = parsedDate.Year.ToString();

            // Check for an existing attendance record 
            var attendanceRecord = db.StuAttendances.FirstOrDefault(a =>
                a.Class != null && a.Section != null &&
                a.Class.Trim().ToLower() == assignedClass.Trim().ToLower() &&
                a.Section.Trim().ToLower() == assignedSection.Trim().ToLower() &&
                a.Day == day &&
               a.Month == month &&
                a.Year == year);

            bool exists = (attendanceRecord != null);
            return Json(new { exists = exists }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult SaveAttendance(string attendanceDate, string Class, string Section, string forceSubmit)
        {
            if (string.IsNullOrEmpty(attendanceDate) || string.IsNullOrEmpty(Class) || string.IsNullOrEmpty(Section))
            {
                TempData["ErrorMessage"] = "Attendance date, class, and section are required.";
                return RedirectToAction("StudentAttendance");
            }

            if (!DateTime.TryParse(attendanceDate, out DateTime date))
            {
                TempData["ErrorMessage"] = "Invalid attendance date format.";
                return RedirectToAction("StudentAttendance");
            }

            if (date.DayOfWeek == DayOfWeek.Sunday && forceSubmit != "true")
            {
                TempData["ErrorMessage"] = "Attendance cannot be marked on Sundays. Please confirm to force submit.";
                return RedirectToAction("StudentAttendance");
            }


            DateTime maxDate = DateTime.Now.Date;
            DateTime minDate = DateTime.Now.Date.AddDays(-7);

            if (date < minDate || date > maxDate)
            {
                TempData["ErrorMessage"] = "Attendance can only be marked for dates within the last 7 days, including today.";
                return RedirectToAction("StudentAttendance");
            }

            // Fetch students for the given class and section
            var students = db.StuAdmissions
                .Where(s => s.Class == Class && s.section == Section)
                .ToList();

            if (!students.Any())
            {
                TempData["ErrorMessage"] = "No students found for the selected class and section.";
                return RedirectToAction("StudentAttendance");
            }

            bool allMarked = students.All(student => !string.IsNullOrEmpty(Request.Form["attendance_" + student.roll_no]));
            if (!allMarked)
            {
                TempData["ErrorMessage"] = "All students must have their attendance marked before saving.";
                return RedirectToAction("StudentAttendance");
            }

            foreach (var student in students)
            {
                string formStatus = Request.Form["attendance_" + student.roll_no];
                string status;

                if (formStatus == "Present")
                {
                    status = "P";
                }
                else if (formStatus == "Absent")
                {
                    status = "A";
                }
                else if (formStatus == "Late")
                {
                    status = "L";
                }
                else
                {
                    status = "U";
                }

                string day = date.Day.ToString();
                string month = date.Month.ToString();

                string year = date.Year.ToString();

                var existingRecord = db.StuAttendances
                    .FirstOrDefault(a => a.RollNo == student.roll_no &&
                                         a.Class == Class &&
                                         a.Section == Section &&
                                         a.Day == day &&
                                         a.Month == month &&
                                         a.Year == year);

                if (existingRecord != null)
                {
                    existingRecord.Status = status;
                    if (status == "P")
                    {
                        existingRecord.Atndncecount += 1;
                    }
                }
                else
                {
                    var previousRecord = db.StuAttendances
                        .Where(a => a.RollNo == student.roll_no &&
                                    a.Class == Class &&
                                    a.Section == Section &&
                                    a.Year == year)
                        .OrderByDescending(a => a.Day)
                        .FirstOrDefault();

                    int attendanceCount = previousRecord?.Atndncecount ?? 0;
                    if (status == "P")
                    {
                        attendanceCount++;
                    }
                    // Determine the current session dynamically
                    var currentYear = DateTime.Now.Year;
                    var currentMonth = DateTime.Now.Month;

                    // If the current month is April or later, it's the current year to the next year session
                    var currentSession = currentMonth >= 4
                        ? $"{currentYear}-{currentYear + 1}"
                        : $"{currentYear - 1}-{currentYear}";


                    var newRecord = new StuAttendance
                    {
                        Name = student.Name,
                        RollNo = student.roll_no,
                        Class = student.Class,
                        Section = student.section,
                        Day = day,
                        Month = month,
                        Year = year,
                        Status = status,
                        Atndncecount = attendanceCount,
                        Session = currentSession,
                        CreateDate = DateTime.Now,
                        del = false
                    };

                    db.StuAttendances.Add(newRecord);
                }
            }

            try
            {
                db.SaveChanges();
                TempData["SuccessMessage"] = "Attendance saved successfully!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error saving attendance: " + ex.Message;
                return RedirectToAction("StudentAttendance");
            }

            return RedirectToAction("StudentAttendance", new { Class, Section });
        }


        public List<StuAttendance> GetAttendanceByDate(DateTime date)
        {
            var allAttendanceRecords = db.StuAttendances.ToList();

            var filteredAttendance = allAttendanceRecords
                .Where(a => DateTime.TryParse(a.Day, out DateTime attendanceDate) && attendanceDate.Date == date.Date)
                .ToList();

            return filteredAttendance;
        }

        public ActionResult ViewAttendance(string date = null)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            int teacherId = Convert.ToInt32(Session["UserId"]);

            var teacherAssignment = db.TeacherAssignments
                .FirstOrDefault(t => t.Tid == teacherId && t.is_classteacher);

            if (teacherAssignment == null)
            {
                ViewBag.ErrorMessage = "You are not assigned as a class teacher to any class.";
                return View(new List<StuAttendance>());
            }

            string assignedClass = teacherAssignment.Class;
            string assignedSection = teacherAssignment.section;

            DateTime selectedDate = string.IsNullOrEmpty(date) ? DateTime.Today : DateTime.Parse(date);

            DateTime maxDate = DateTime.Now.Date;
            DateTime minDate = maxDate.AddDays(-7);

            if (selectedDate < minDate || selectedDate > maxDate)
            {
                ViewBag.ErrorMessage = "You can only view attendance for the past 7 days.";
                return View(new List<StuAttendance>());
            }

            ViewBag.SelectedDate = selectedDate.ToString("yyyy-MM-dd");
            ViewBag.MinDate = minDate.ToString("yyyy-MM-dd");
            ViewBag.MaxDate = maxDate.ToString("yyyy-MM-dd");

            var attendanceList = db.StuAttendances
                .Where(a => a.Class == assignedClass &&
                            a.Section == assignedSection &&
                            a.Day == selectedDate.Day.ToString() &&
                            a.Month == selectedDate.Month.ToString() &&
                            a.Year == selectedDate.Year.ToString())
                .ToList();

            return View(attendanceList);
        }


        [HttpGet]
        public ActionResult FilterAttendance(string date)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            int teacherId = Convert.ToInt32(Session["UserId"]);

            try
            {
                var teacherAssignment = db.TeacherAssignments
                    .FirstOrDefault(t => t.Tid == teacherId && t.is_classteacher);

                if (teacherAssignment == null)
                {
                    ViewBag.ErrorMessage = "You are not assigned as a class teacher to any class.";
                    return PartialView("_AttendanceTable", new List<StuAttendance>()); 
                }

                if (!DateTime.TryParse(date, out DateTime selectedDate))
                {
                    ViewBag.ErrorMessage = "Invalid date format.";
                    return PartialView("_AttendanceTable", new List<StuAttendance>());
                }

                DateTime minDate = DateTime.Now.Date.AddDays(-7);
                DateTime maxDate = DateTime.Now.Date;

                if (selectedDate < minDate || selectedDate > maxDate)
                {
                    ViewBag.ErrorMessage = "Date must be within the past 7 days.";
                    return PartialView("_AttendanceTable", new List<StuAttendance>());
                }

                string day = selectedDate.Day.ToString();
                string month = selectedDate.Month.ToString();
                string year = selectedDate.Year.ToString();

                var filteredData = db.StuAttendances
                    .Where(a => a.Class == teacherAssignment.Class &&
                                a.Section == teacherAssignment.section &&
                                a.Day == day &&
                                a.Month == month &&
                                a.Year == year)
                    .ToList();

                return PartialView("_AttendanceTable", filteredData);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error loading data: " + ex.Message;
                return PartialView("_AttendanceTable", new List<StuAttendance>());
            }
        }
        public ActionResult AddTransport()
        {
            return View();
        }
        [HttpPost]
        public ActionResult AddTransport(Transport model)
        {
            if (ModelState.IsValid)
            {
                model.CreateDate = DateTime.Now;
                db.Transports.Add(model);
                db.SaveChanges();
                TempData["SuccessMessage"] = "Transport information saved successfully!";
                return RedirectToAction("Transport");
            }
            return View(model);
        }

        public ActionResult Compose()
        {
            return View();
        }

        public ActionResult AddBooks()
        {

            var classList = new SelectList(db.AddClasses.Select(c => new
            {
                c.ClassId,  
                c.ClassName 
            }).ToList(), "ClassId", "ClassName");

            ViewBag.ClassList = classList;
            return View();
        }
 
        [HttpPost]
        public ActionResult AddBookDetails(Library books)
        {
            if (ModelState.IsValid)
            {
                var book = new Library
                {
                    Name = books.Name,
                    Author = books.Author,
                    quantity = books.quantity,
                    Class = books.Class,
                    Type = books.Type,
                    Status = books.Status,
                    CreatedDate = DateTime.Now,
                    IsDeleted = false
                };

                db.Libraries.Add(book); 
                db.SaveChanges();

                TempData["SuccessMessage"] = "Book added successfully!";
                return RedirectToAction("AddBooks");
            }

            return View();
        }


        [HttpGet]
        public ActionResult EditBooks(int BookId)
        {


            var classList = new SelectList(db.AddClasses.Select(c => new
            {
                c.ClassId,
                c.ClassName
            }).ToList(), "ClassId", "ClassName");

            ViewBag.ClassList = classList;
        
            var book = db.Libraries.Find(BookId);
            if (book == null)
            {
                TempData["ErrorMessage"] = "Book not found!";
                return RedirectToAction("Library");
            }

            return View(book);
        }
        [HttpPost]
        public ActionResult EditBooks(Library model)
        {
            if (ModelState.IsValid)
            {
                var existingBook = db.Libraries.Find(model.BookId);
                if (existingBook != null)
                {
                    existingBook.Name = model.Name;
                    existingBook.Author = model.Author;
                    existingBook.quantity = model.quantity;
                    existingBook.Class = model.Class;
                    existingBook.Type = model.Type;
                    existingBook.Status = model.Status;


                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Book updated successfully!";
                    return RedirectToAction("Library");
                }
                else
                {
                    TempData["ErrorMessage"] = "Book not found!";
                }
            }
            return View(model);
        }

        public ActionResult Library()
        {

            var books = db.Libraries.Where(b => !b.IsDeleted).ToList();
            return View(books);
        }

        [HttpPost]
        public ActionResult DeleteBook(int bookId)
        {
            try
            {
                var book = db.Libraries.FirstOrDefault(b => b.BookId == bookId);
                if (book == null)
                {
                    TempData["ErrorMessage"] = "Book not found.";
                    return RedirectToAction("Library");
                }


                book.IsDeleted = true;
                db.SaveChanges();

                TempData["SuccessMessage"] = "Book deleted successfully.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while deleting the book.";

            }

            return RedirectToAction("Library");
        }

        public ActionResult AddDepartment()
        {
            return View();
        }

        public ActionResult AddEvents()
        {
            return View();
        }

        public ActionResult AddExam()
        {
            return View();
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
        public ActionResult AddPTTeacher()
        {
            PopulateStates();
            return View();
        }
        [HttpPost]
        public ActionResult AddPTTeacher(TchngStfDetail model, string expYears, string expMonths)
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
                    teach_exprnc = experience,
                    qualification = model.qualification,
                    address = model.address,
                    aadhar = model.aadhar,
                    pan = model.pan,
                    category = model.category,
                    city = model.city,
                    state = model.state,
                    pincode = model.pincode,
                    country = model.country,
                    del = false,
                    type = "PTTeacher",
                    CreateDate = DateTime.Now
                    
                };

                db.TchngStfDetails.Add(teacher);
                db.SaveChanges();

                var login = new Login
                {
                    UserId = teacher.idKey,
                    Role = "Teacher",
                    Name = teacher.name,
                    DOB = teacher.dob,
                    MobileNo = teacher.mobileno,
                    CreateDate = DateTime.Now,
                     Del = false
                };

                db.Logins.Add(login);
                db.SaveChanges();
                var teacherId = teacher.idKey;
                TempData["SuccessMessage"] = $"PTTeacher added successfully with Teacher ID: {teacherId}";
                return RedirectToAction("AddPTTeacher");
            }

            return View(model);
        }


        public ActionResult EditPTTeacher(int? idKey)  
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

            return View(teacher);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditPTTeacher(TchngStfDetail teacher)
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
                    existingTeacher.email = teacher.email;
                    existingTeacher.father_name = teacher.father_name;
                    existingTeacher.dob = teacher.dob;
                    existingTeacher.gender = teacher.gender;
                    existingTeacher.mobileno = teacher.mobileno;
                    existingTeacher.dateofappoint = teacher.dateofappoint;
                    existingTeacher.qualification = teacher.qualification;
                    existingTeacher.teach_exprnc = teacher.teach_exprnc;
                    existingTeacher.address = teacher.address;
                    existingTeacher.city = teacher.city;
                    existingTeacher.state = teacher.state;
                    existingTeacher.pincode = teacher.pincode;
                    existingTeacher.country = teacher.country;
                    existingTeacher.ModDate = DateTime.Now;
                    db.Entry(existingTeacher).State = EntityState.Modified;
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

            return View(teacher);
        }

        public ActionResult AddSportStudent()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AddSportStudent(string Class, string Section, string Age)
        {
            var students = db.StuAdmissions
                             .Where(s => s.Class == Class && s.section == Section) 
                             .ToList(); 
             
            ViewBag.SelectedClass = Class;
            ViewBag.SelectedSection = Section;
            ViewBag.Students = students; 


            return View();
        }

        [HttpPost]
        public ActionResult SaveStudentData(Dictionary<string, StuAdmission> students)
        {
            try
            {
                foreach (var student in students.Values)
                {
                    var existingStudent = db.StuAdmissions.FirstOrDefault(s => s.roll_no == student.roll_no);

                    if (existingStudent != null)
                    {
                        existingStudent.BMI = student.BMI;
                        existingStudent.height = student.height;
                        existingStudent.weight = student.weight;
                        existingStudent.ModDate = DateTime.Now;
                        db.SaveChanges();
                    }
                }

                TempData["Message"] = "All student data saved successfully!";
            }
            catch (Exception ex)
            {
                TempData["Message"] = $"An error occurred: {ex.Message}";
            }

            return RedirectToAction("AddSportStudent");
        }

        public ActionResult PaymentHead()
        {
            return View();
        }
        [HttpPost]
        public ActionResult PaymentHead(PayHead model)
        {
            if (ModelState.IsValid)
            {
                var pay = new PayHead
                {
                    paytype = model.paytype,
                    ModDate = DateTime.Now
                };

                db.PayHeads.Add(pay);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Head added successfully!";
                return RedirectToAction("PaymentHead");
            }

            return View(model);
        }


        public ActionResult AmountDeside()
        {
            var payHeads = db.PayHeads.Select(ph => new SelectListItem
            {
                Value = ph.paymentid.ToString(),
                Text = ph.paytype
            }).ToList();

            ViewBag.PayHeads = payHeads;
            return View();
        }
        [HttpPost]
        public ActionResult AmountDeside(AmountDeside model)
        {
            if (ModelState.IsValid)
            {
                var payTypeName = db.PayHeads
                                    .Where(ph => ph.paymentid.ToString() == model.paytype)
                                    .Select(ph => ph.paytype)
                                    .FirstOrDefault();

                if (payTypeName != null)
                {
                    var amount = new AmountDeside
                    {
                        paytype = payTypeName,
                        amount = model.amount,
                        ModDate= DateTime.Now
                    };

                    db.AmountDesides.Add(amount);
                    db.SaveChanges();

                    TempData["SuccessMessage"] = "Paymenthead added successfully!";
                    return RedirectToAction("AmountDeside");
                }

                ModelState.AddModelError("", "Invalid Pay Type selected.");
            }

            var payHeads = db.PayHeads.Select(ph => new SelectListItem
            {
                Value = ph.paymentid.ToString(),
                Text = ph.paytype
            }).ToList();
            ViewBag.PayHeads = payHeads;

            return View(model);
        }

        public ActionResult OfflineFeeCollection()
        {
            var payHeads = db.PayHeads.Select(ph => new SelectListItem
            {
                Value = ph.paymentid.ToString(),
                Text = ph.paytype
            }).ToList();

            ViewBag.PayHeads = payHeads;
            return View();
        }
        [HttpPost]
        public ActionResult OfflineFeeCollection(OfflineFeeCollection model)
        {
            if (ModelState.IsValid)
            {
                var selectedPayHead = db.PayHeads.FirstOrDefault(ph => ph.paymentid.ToString() == model.payhead);
                if (selectedPayHead == null)
                {
                    ModelState.AddModelError("payhead", "Selected payhead does not exist.");
                    ViewBag.PayHeads = db.PayHeads.Select(ph => new SelectListItem
                    {
                        Value = ph.paymentid.ToString(),
                        Text = ph.paytype
                    }).ToList();
                    return View(model);
                }
                var offlineFee = new OfflineFeeCollection
                {
                    payhead = selectedPayHead.paytype,
                    paytype = model.paytype,
                    payamount = model.payamount,
                    transactionid = model.transactionid,
                    paydate = DateTime.Now,
                    collection = "Offline"
                };

                db.OfflineFeeCollections.Add(offlineFee);

                db.SaveChanges();

                TempData["SuccessMessage"] = "Data has been successfully saved!";
                return RedirectToAction("OfflineFeeCollection");
            }

            ViewBag.PayHeads = db.PayHeads.Select(ph => new SelectListItem
            {
                Value = ph.paymentid.ToString(),
                Text = ph.paytype
            }).ToList();
            return View(model);
        }
        public ActionResult Principal()
        {
            var teacher = db.TchngStfDetails
                .Where(ph => ph.type == "Teacher" && ph.del == false)
                .Select(ph => new SelectListItem
                {
                    Value = ph.idKey.ToString(),
                    Text = ph.idKey + " - " + ph.name
                }).ToList();

            ViewBag.Teacher = teacher;

            var existingAdmin = db.TchngStfDetails.FirstOrDefault(t => t.type == "Admin" && t.confirmadmin == true);
            if (existingAdmin != null)
            {
                ViewBag.ExistingAdmin = $"Current Admin: {existingAdmin.name}-{existingAdmin.idKey}";
            }

            return View();
        }

        [HttpPost]
        public ActionResult Principal(TchngStfDetail model)
        {
            var existingAdmin = db.TchngStfDetails.FirstOrDefault(t => t.type == "Admin" && t.confirmadmin == true);
            if (existingAdmin != null)
            {
                TempData["ErrorMessage"] = $"An admin already exists: {existingAdmin.name}. You cannot assign another admin.";
                return RedirectToAction("Principal");
            }

            if (!string.IsNullOrEmpty(model.type))
            {
                var selectedTeacher = db.TchngStfDetails.FirstOrDefault(t => t.idKey.ToString() == model.type && t.del == false);

                if (selectedTeacher != null)
                {
                    selectedTeacher.type = "Admin";
                    selectedTeacher.confirmadmin = true;

                    db.SaveChanges();

                    TempData["SuccessMessage"] = $"Teacher {selectedTeacher.name} has been updated as Admin successfully!";
                    return RedirectToAction("Principal");
                }
                else
                {
                    ModelState.AddModelError("", "The selected teacher could not be found.");
                }
            }
            else
            {
                ModelState.AddModelError("", "Please select a valid teacher.");
            }

            ViewBag.Teacher = db.TchngStfDetails
                .Where(ph => ph.type == "Teacher" && ph.del == false)
                .Select(ph => new SelectListItem
                {
                    Value = ph.idKey.ToString(),
                    Text = ph.name
                }).ToList();

            return View(model);
        }


        public ActionResult AttendanceOpen()
        {

            if (Session["UserRole"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            return View();
        }

        [HttpPost]
        public ActionResult AttendanceOpen(OpenTchrAttendance model)
        {
            if (ModelState.IsValid)
            {
                var existingAttendance = db.OpenTchrAttendances
                                           .FirstOrDefault(a => a.attendancedate == model.attendancedate);

                if (existingAttendance != null)
                {
                    existingAttendance.isopen = true;
                    db.Entry(existingAttendance).State = EntityState.Modified;
                    TempData["SuccessMessage"] = "Attendance reopened successfully!";
                }
                else
                {
                    var attendance = new OpenTchrAttendance
                    {
                        attendancedate = model.attendancedate,
                        isopen = true
                    };

                    db.OpenTchrAttendances.Add(attendance);
                    TempData["SuccessMessage"] = "Attendance opened successfully!";
                }

                db.SaveChanges();
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to open attendance. Please try again.";
            }

            return RedirectToAction("AttendanceOpen");
        }

        public ActionResult StuAdmissionBulk()
        {

            if (Session["UserRole"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            return View();
        }
        [HttpPost]
        public ActionResult ImportFromExcel(HttpPostedFileBase postedFile)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { error = "Invalid request!" });
            }

            if (postedFile == null || postedFile.ContentLength == 0)
            {
                return Json(new { error = "No file was selected!" });
            }

            if (postedFile.ContentLength > (1024 * 1024 * 50)) // 50MB limit
            {
                return Json(new { error = "Your file is too large. Maximum size allowed is 50MB!" });
            }

            string filePath = string.Empty;
            string path = Server.MapPath("~/Uploads/");
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            filePath = Path.Combine(path, Path.GetFileName(postedFile.FileName));
            string extension = Path.GetExtension(postedFile.FileName);
            postedFile.SaveAs(filePath);

            string conString = string.Empty;
            switch (extension)
            {
                case ".xls": // Excel 97-03
                    conString = ConfigurationManager.ConnectionStrings["Excel03ConString"].ConnectionString;
                    break;
                case ".xlsx": // Excel 07+
                    conString = ConfigurationManager.ConnectionStrings["Excel07ConString"].ConnectionString;
                    break;
                default:
                    return Json(new { error = "Invalid file format. Only .xls and .xlsx are supported!" });
            }

            try
            {
                DataTable dt = new DataTable();
                conString = string.Format(conString, filePath);

                using (OleDbConnection connExcel = new OleDbConnection(conString))
                using (OleDbCommand cmdExcel = new OleDbCommand())
                using (OleDbDataAdapter odaExcel = new OleDbDataAdapter())
                {
                    cmdExcel.Connection = connExcel;

                    connExcel.Open();
                    DataTable dtExcelSchema = connExcel.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                    if (dtExcelSchema == null || dtExcelSchema.Rows.Count == 0)
                    {
                        return Json(new { error = "Excel file is empty or unreadable." });
                    }
                    string sheetName = dtExcelSchema.Rows[0]["TABLE_NAME"].ToString();
                    connExcel.Close();

                    connExcel.Open();
                    cmdExcel.CommandText = $"SELECT * FROM [{sheetName}]";
                    odaExcel.SelectCommand = cmdExcel;
                    odaExcel.Fill(dt);
                    connExcel.Close();
                }

                if (dt.Rows.Count == 0)
                {
                    return Json(new { error = "Excel file contains no data." });
                }

                // ✅ Validate Excel Schema with DB Schema
                List<string> dbColumns = new List<string>();
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString))
                {
                    con.Open();
                    string schemaQuery = @"SELECT COLUMN_NAME 
                                   FROM INFORMATION_SCHEMA.COLUMNS 
                                   WHERE TABLE_NAME = 'StuAdmission'";
                    using (SqlCommand cmd = new SqlCommand(schemaQuery, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            dbColumns.Add(reader.GetString(0));
                        }
                    }
                    con.Close();
                }

                // ✅ Check for missing required columns
                var missingColumns = new List<string>();
                foreach (string col in dbColumns)
                {
                    if (!dt.Columns.Contains(col) && !col.Equals("Id", StringComparison.OrdinalIgnoreCase)) // skip identity PK
                    {
                        missingColumns.Add(col);
                    }
                }

                if (missingColumns.Count > 0)
                {
                    return Json(new { error = $"Invalid schema! Missing columns: {string.Join(", ", missingColumns)}" });
                }

                // ✅ Convert numeric fields safely
                foreach (DataRow row in dt.Rows)
                {
                    decimal height, weight, bmi;
                    if (!decimal.TryParse(row["Height"].ToString(), out height)) { height = 0; }
                    if (!decimal.TryParse(row["Weight"].ToString(), out weight)) { weight = 0; }
                    if (!decimal.TryParse(row["BMI"].ToString(), out bmi)) { bmi = 0; }

                    row["Height"] = height;
                    row["Weight"] = weight;
                    row["BMI"] = bmi;
                }

                // ✅ Remove Age column if exists (not needed in DB)
                if (dt.Columns.Contains("Age"))
                {
                    dt.Columns.Remove("Age");
                }

                // ✅ Bulk Insert
                int insertedRows = 0;
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString))
                using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                {
                    sqlBulkCopy.DestinationTableName = "StuAdmission";
                    sqlBulkCopy.BulkCopyTimeout = 600;

                    foreach (DataColumn col in dt.Columns)
                    {
                        if (dbColumns.Contains(col.ColumnName))
                        {
                            sqlBulkCopy.ColumnMappings.Add(col.ColumnName, col.ColumnName);
                        }
                    }

                    sqlBulkCopy.NotifyAfter = dt.Rows.Count;
                    sqlBulkCopy.SqlRowsCopied += (sender, e) =>
                    {
                        insertedRows = (int)e.RowsCopied;
                    };

                    con.Open();
                    try
                    {
                        sqlBulkCopy.WriteToServer(dt);
                    }
                    catch (Exception ex)
                    {
                        return Json(new { error = $"Import failed: {ex.Message}" });
                    }
                    finally
                    {
                        con.Close();
                    }
                }

                // ✅ Return response
                if (insertedRows > 0)
                {
                    return Json(new { success = $"File uploaded and {insertedRows} rows imported successfully!" });
                }
                else
                {
                    return Json(new { error = "Import failed! No rows were inserted into the database." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { error = $"Error: {ex.Message}" });
            }
        }




        public ActionResult StuAdmissionExport()
        {
            if (Session["UserRole"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            // Fetch unique Class and Session values from StuAdmissions table
            ViewBag.Classes = db.StuAdmissions.Select(s => s.Class).Distinct().ToList();
            ViewBag.Sessions = db.StuAdmissions.Select(s => s.session).Distinct().ToList();

            return View();
        }

       

        [HttpPost]
        public FileResult ExportToExcel(string classFilter, string sessionFilter)
        {
            var admissions = db.StuAdmissions.AsQueryable();

            // Apply filters if selected
            if (!string.IsNullOrEmpty(classFilter))
            {
                admissions = admissions.Where(s => s.Class == classFilter);
            }
            if (!string.IsNullOrEmpty(sessionFilter))
            {
                admissions = admissions.Where(s => s.session == sessionFilter);
            }

            var admissionsList = admissions.ToList();

            if (!admissionsList.Any())
            {
                return null;
            }

            DataTable dt = new DataTable("StuAdmission");

            var properties = typeof(StuAdmission).GetProperties();
            foreach (var prop in properties)
            {
                dt.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
            }

            foreach (var student in admissionsList)
            {
                DataRow row = dt.NewRow();
                foreach (var prop in properties)
                {
                    object value = prop.GetValue(student, null);
                    row[prop.Name] = value ?? DBNull.Value;
                }
                dt.Rows.Add(row);
            }

            using (XLWorkbook wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);

                using (MemoryStream stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(
                        stream.ToArray(),
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "StuAdmissions.xlsx"
                    );
                }
            }
        }




        public ActionResult SubjectBulk()
        {
            if (Session["UserRole"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            return View();
        }

        [HttpPost]
        public ActionResult SubjectImportFromExcel(HttpPostedFileBase postedFile)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (postedFile == null || postedFile.ContentLength == 0)
                    {
                        return Json(new { error = "No file was selected!" });
                    }

                    if (postedFile.ContentLength > (1024 * 1024 * 50)) 
                    {
                        return Json(new { error = "File size exceeds 50MB limit!" });
                    }

                    string path = Server.MapPath("~/Uploads/");
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }

                    string filePath = Path.Combine(path, Path.GetFileName(postedFile.FileName));
                    string extension = Path.GetExtension(postedFile.FileName);
                    postedFile.SaveAs(filePath);

                    string conString = (extension == ".xls") ?
                        ConfigurationManager.ConnectionStrings["Excel03ConString"].ConnectionString :
                        ConfigurationManager.ConnectionStrings["Excel07ConString"].ConnectionString;

                    conString = string.Format(conString, filePath);

                    DataTable dt = new DataTable();

                    using (OleDbConnection connExcel = new OleDbConnection(conString))
                    {
                        connExcel.Open();
                        DataTable dtExcelSchema = connExcel.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                        string sheetName = dtExcelSchema.Rows[0]["TABLE_NAME"].ToString();
                        connExcel.Close();

                        using (OleDbCommand cmdExcel = new OleDbCommand("SELECT * FROM [" + sheetName + "]", connExcel))
                        using (OleDbDataAdapter odaExcel = new OleDbDataAdapter(cmdExcel))
                        {
                            connExcel.Open();
                            odaExcel.Fill(dt);
                            connExcel.Close();
                        }
                    }

                    Dictionary<string, string> columnMappings = new Dictionary<string, string>
            {
                { "SubjectID", "SubjectID" },
                { "subjectname", "SubjectName" },
                { "Class", "Class" },
                { "createtime", "CreateTime" },
                { "ptype", "PType" },
                //{ "del", "Del" },
                { "session", "Session" },
                { "SubjectCode", "SubjectCode" },
                { "Abbreviation", "Abbreviation" },
                //{ "ModDate", "ModDate" }
            };

                    DataTable mappedTable = new DataTable();
                    foreach (var column in columnMappings.Keys)
                    {
                        if (dt.Columns.Contains(column))
                            mappedTable.Columns.Add(columnMappings[column], dt.Columns[column].DataType);
                        else
                            mappedTable.Columns.Add(columnMappings[column], typeof(string)); 
                    }

                    foreach (DataRow row in dt.Rows)
                    {
                        DataRow newRow = mappedTable.NewRow();
                        foreach (var mapping in columnMappings)
                        {
                            if (dt.Columns.Contains(mapping.Key))
                            {
                                if (mapping.Key == "ModDate")
                                {
                                    DateTime parsedDate;
                                    if (DateTime.TryParse(row[mapping.Key]?.ToString(), out parsedDate))
                                        newRow[mapping.Value] = parsedDate;
                                    else
                                        newRow[mapping.Value] = DBNull.Value; 
                                }
                                else
                                {
                                    newRow[mapping.Value] = row[mapping.Key];
                                }
                            }
                        }
                        mappedTable.Rows.Add(newRow);
                    }

                    using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            sqlBulkCopy.DestinationTableName = "subjectmaster";
                            sqlBulkCopy.BulkCopyTimeout = 600;

                            foreach (var mapping in columnMappings)
                            {
                                sqlBulkCopy.ColumnMappings.Add(mapping.Value, mapping.Key);
                            }

                            con.Open();
                            sqlBulkCopy.WriteToServer(mappedTable);
                            con.Close();
                        }
                    }

                    return Json(new { success = "File uploaded and data imported successfully!" });
                }
                catch (Exception ex)
                {
                    return Json(new { error = "An error occurred: " + ex.Message });
                }
            }

            return Json(new { error = "Invalid request!" });
        }



        public ActionResult SubjectExport()
        {
            if (Session["UserRole"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            return View();
        }

        [HttpPost]
        public ActionResult SubjectExportToExcel()
        {
            try
            {
                string conString = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;

                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(conString))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM subjectmaster", con))
                    {
                        con.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            dt.Load(dr);
                        }
                        con.Close();
                    }
                }

                using (XLWorkbook workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("SubjectMasters");
                    //worksheet.Cell(1, 1).Value = "Logins Data"; // Add title
                    // worksheet.Cell(1, 1).Style.Font.Bold = true;
                    // worksheet.Cell(1, 1).Style.Font.FontSize = 16;
                    // worksheet.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    // Load DataTable into worksheet starting from the second row
                    //worksheet.Cell(2, 1).InsertTable(dt);
                    worksheet.Cell(1, 1).InsertTable(dt);

                    // Auto-fit columns
                    worksheet.Columns().AdjustToContents();

                    // Create a memory stream for the Excel file
                    using (MemoryStream stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        stream.Position = 0;

                        // Return the file for download
                        //string fileName = $"StuAdmissions_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
                        return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult TimeTableBulk()
        {
            if (Session["UserRole"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            return View();
        }

        [HttpPost]
        public ActionResult TimeTableImportFromExcel(HttpPostedFileBase postedFile)
        {
            if (ModelState.IsValid)
            {
                if (postedFile != null && postedFile.ContentLength > (1024 * 1024 * 50)) // 50MB limit
                {
                    return Json("Your file is too large. Maximum size allowed is 50MB!");
                }
                else
                {
                    string filePath = string.Empty;
                    string path = Server.MapPath("~/Uploads/");
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }

                    filePath = Path.Combine(path, Path.GetFileName(postedFile.FileName));
                    string extension = Path.GetExtension(postedFile.FileName);
                    postedFile.SaveAs(filePath);

                    string conString = string.Empty;
                    switch (extension)
                    {
                        case ".xls": //For Excel 97-03.
                            conString = ConfigurationManager.ConnectionStrings["Excel03ConString"].ConnectionString;
                            break;
                        case ".xlsx": //For Excel 07 and above.
                            conString = ConfigurationManager.ConnectionStrings["Excel07ConString"].ConnectionString;
                            break;
                        default:
                            return Json("Invalid file format. Only .xls and .xlsx are allowed.");
                    }

                    try
                    {
                        DataTable dt = new DataTable();
                        conString = string.Format(conString, filePath);

                        using (OleDbConnection connExcel = new OleDbConnection(conString))
                        {
                            using (OleDbCommand cmdExcel = new OleDbCommand())
                            {
                                using (OleDbDataAdapter odaExcel = new OleDbDataAdapter())
                                {
                                    cmdExcel.Connection = connExcel;

                                    // Open connection and get schema
                                    connExcel.Open();
                                    DataTable dtExcelSchema = connExcel.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                                    string sheetName = dtExcelSchema.Rows[0]["TABLE_NAME"].ToString();
                                    connExcel.Close();

                                    // Read Data from First Sheet
                                    connExcel.Open();
                                    cmdExcel.CommandText = "SELECT * FROM [" + sheetName + "]";
                                    odaExcel.SelectCommand = cmdExcel;
                                    odaExcel.Fill(dt);
                                    connExcel.Close();
                                }
                            }
                        }

                        // Define column mapping for the TimeTables table
                        DataTable mappedTable = new DataTable();
                        mappedTable.Columns.Add("ClassId", typeof(string));
                        mappedTable.Columns.Add("Section", typeof(string));
                        mappedTable.Columns.Add("SubjectId", typeof(string));
                        mappedTable.Columns.Add("TeacherId", typeof(string));
                        mappedTable.Columns.Add("Day", typeof(string));
                        mappedTable.Columns.Add("Period", typeof(int));
                        mappedTable.Columns.Add("StartTime", typeof(DateTime));
                        mappedTable.Columns.Add("EndTime", typeof(DateTime));
                        mappedTable.Columns.Add("Session", typeof(string));
                        //mappedTable.Columns.Add("CreateDate", typeof(DateTime));
                        //mappedTable.Columns.Add("ModDate", typeof(DateTime));
                        //mappedTable.Columns.Add("IsDelete", typeof(bool));

                        // Map data from Excel to mappedTable
                        foreach (DataRow row in dt.Rows)
                        {
                            try
                            {
                                mappedTable.Rows.Add(
                                    row["ClassId"].ToString(),
                                    row["Section"].ToString(),
                                    row["SubjectId"].ToString(),
                                    row["TeacherId"].ToString(),
                                    row["Day"].ToString(),
                                    Convert.ToInt32(row["Period"]),
                                    Convert.ToDateTime(row["StartTime"]),
                                    Convert.ToDateTime(row["EndTime"]),
                                    row["Session"].ToString()
                                    //DateTime.Now, // CreateDate - Set to current date/time
                                    //DateTime.Now, // ModDate - Set to current date/time
                                    //false // IsDelete - Default to false
                                );
                            }
                            catch (Exception ex)
                            {
                                return Json("Error in data conversion: " + ex.Message);
                            }
                        }

                        // Insert into database
                        conString = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
                        using (SqlConnection con = new SqlConnection(conString))
                        {
                            using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                            {
                                sqlBulkCopy.DestinationTableName = "TimeTable";

                                // Column Mappings
                                sqlBulkCopy.ColumnMappings.Add("ClassId", "ClassId");
                                sqlBulkCopy.ColumnMappings.Add("Section", "Section");
                                sqlBulkCopy.ColumnMappings.Add("SubjectId", "SubjectId");
                                sqlBulkCopy.ColumnMappings.Add("TeacherId", "TeacherId");
                                sqlBulkCopy.ColumnMappings.Add("Day", "Day");
                                sqlBulkCopy.ColumnMappings.Add("Period", "Period");
                                sqlBulkCopy.ColumnMappings.Add("StartTime", "StartTime");
                                sqlBulkCopy.ColumnMappings.Add("EndTime", "EndTime");
                                sqlBulkCopy.ColumnMappings.Add("Session", "Session");
                                //sqlBulkCopy.ColumnMappings.Add("CreateDate", "CreateDate");
                                //sqlBulkCopy.ColumnMappings.Add("ModDate", "ModDate");
                                //sqlBulkCopy.ColumnMappings.Add("IsDelete", "IsDelete");

                                sqlBulkCopy.BulkCopyTimeout = 600;
                                con.Open();
                                sqlBulkCopy.WriteToServer(mappedTable);
                                con.Close();
                            }
                        }
                        return Json("File uploaded successfully");
                    }
                    catch (Exception e)
                    {
                        return Json("Error: " + e.Message);
                    }
                }
            }
            return Json("No file was selected!");
        }

        public ActionResult TimeTableExport()
        {
            if (Session["UserRole"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            return View();
        }

        [HttpPost]
        public ActionResult TimeTableExportToExcel()
        {
            try
            {
                string conString = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;

                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(conString))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM TimeTable", con))
                    {
                        con.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            dt.Load(dr);
                        }
                        con.Close();
                    }
                }

                using (XLWorkbook workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("TimeTable");
                    //worksheet.Cell(1, 1).Value = "Logins Data"; // Add title
                    // worksheet.Cell(1, 1).Style.Font.Bold = true;
                    // worksheet.Cell(1, 1).Style.Font.FontSize = 16;
                    // worksheet.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    // Load DataTable into worksheet starting from the second row
                    //worksheet.Cell(2, 1).InsertTable(dt);
                    worksheet.Cell(1, 1).InsertTable(dt);

                    // Auto-fit columns
                    worksheet.Columns().AdjustToContents();

                    // Create a memory stream for the Excel file
                    using (MemoryStream stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        stream.Position = 0;

                        return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult Allocation(int roll_no)
        {
            var student = db.StuAdmissions
                .Where(s => s.roll_no == roll_no.ToString())
                .FirstOrDefault();

            if (student != null)
            {
                ViewBag.StudentDetails = student;

                ViewBag.AllocationList = db.Allocations
                    .Where(a => a.roll_no == roll_no && a.Delete == false)
                    .ToList();
                
            }
            else
            {
                TempData["ErrorMessage"] = "No student found with the given Admission ID.";
                ViewBag.AllocationList = null;
            }

            return View();
        }
        public ActionResult Allocation()
        {
            if (Session["UserRole"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            ViewBag.AllocationList = null;
            return View();
        }
        [HttpPost]
        public ActionResult SaveAllocation(Allocation model)
        {
            try
            {
                if (string.IsNullOrEmpty(model.AllocationType))
                {
                    TempData["ErrorMessage"] = "Please select at least one allocation type before submitting.";
                    return RedirectToAction("Allocation", new { roll_no = model.roll_no });
                }

                var existingAllocation = db.Allocations
                    .FirstOrDefault(a => a.roll_no == model.roll_no
                                         && a.AllocationType == model.AllocationType
                                         && a.Delete == false);

                if (existingAllocation != null)
                {
                    TempData["ErrorMessage"] = $"Admission ID {model.roll_no} is already allocated to {model.AllocationType}.";
                    return RedirectToAction("Allocation", new { roll_no = model.roll_no });
                }

                model.CreateDate = DateTime.Now;
                model.Delete = false;
                db.Allocations.Add(model);
                db.SaveChanges();

                TempData["SuccessMessage"] = $"Allocation successful for Admission ID {model.roll_no} as {model.AllocationType}.";
                return RedirectToAction("Allocation", new { roll_no = model.roll_no });
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An error occurred while processing the allocation. Please try again.";
                return RedirectToAction("Allocation", new { roll_no = model.roll_no });
            }
        }

        public ActionResult AllocationList()
        {
            ViewBag.ClassList = db.AddClasses
                                  .Where(c => c.IsDeleted == false)
                                  .Select(c => new SelectListItem
                                  {
                                      Value = c.ClassId.ToString(),
                                      Text = c.ClassName
                                  }).ToList();

            ViewBag.AllocationTypes = new List<SelectListItem>
    {
        new SelectListItem { Value = "Hostel", Text = "Hostel" },
        new SelectListItem { Value = "Transport", Text = "Transport" }
    };

            var allocations = db.Allocations.Where(a => a.Delete == false).ToList();
            return View(allocations);
        }

        [HttpPost]
        public ActionResult AllocationList(int? classId, string allocationType, int? roll_no)
        {
            var allocations = db.Allocations.Where(a => a.Delete == false);

            if (classId.HasValue)
            {
                var className = db.AddClasses.FirstOrDefault(c => c.ClassId == classId.Value)?.ClassName;
                if (!string.IsNullOrEmpty(className))
                {
                    allocations = allocations.Where(a => a.Class == className);
                }
            }

            if (!string.IsNullOrEmpty(allocationType))
            {
                allocations = allocations.Where(a => a.AllocationType == allocationType);
            }

            if (roll_no.HasValue)
            {
                allocations = allocations.Where(a => a.roll_no == roll_no.Value);
            }

            var filteredList = allocations.ToList();

            ViewBag.SelectedClassId = null;
            ViewBag.SelectedAllocationType = null;
            ViewBag.roll_no = null;

            ViewBag.ClassList = db.AddClasses
                                  .Where(c => c.IsDeleted == false)
                                  .Select(c => new SelectListItem
                                  {
                                      Value = c.ClassId.ToString(),
                                      Text = c.ClassName
                                  }).ToList();

            ViewBag.AllocationTypes = new List<SelectListItem>
    {
        new SelectListItem { Value = "Hostel", Text = "Hostel" },
        new SelectListItem { Value = "Transport", Text = "Transport" }
    };

            return View(filteredList);
        }

        public ActionResult DiscountFee()
        {

            if (Session["UserRole"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            return View();
        }

        [HttpPost]
        public ActionResult SearchStudent(string roll_no)
        {
            if (string.IsNullOrEmpty(roll_no))
            {
                TempData["Error"] = "Please enter Admission ID.";
                return RedirectToAction("DiscountFee");
            }

            if (!int.TryParse(roll_no, out int parsedAdmissionId))
            {
                TempData["Error"] = "Invalid Admission ID format.";
                return RedirectToAction("DiscountFee");
            }

            var student = db.StuAdmissions.FirstOrDefault(s => s.roll_no == parsedAdmissionId.ToString());
            if (student == null)
            {
                TempData["Error"] = "Student not found.";
                return RedirectToAction("DiscountFee");
            }

            var classFees = db.AddTotalFees.Where(f => f.Class == student.Class && f.Deleted == false).ToList();

            var allocation = db.Allocations.FirstOrDefault(a => a.roll_no == parsedAdmissionId && a.Delete == false);

            decimal transportFee = 0;
            decimal hostelFee = 0;
            decimal tuitionFee = classFees
                .Where(f => string.Equals(f.FeeType, "Tuition", StringComparison.OrdinalIgnoreCase))
                .Select(f => f.MonthlyFee)
                .FirstOrDefault() ?? 0;

            if (allocation != null)
            {
                if (string.Equals(allocation.AllocationType, "Transport", StringComparison.OrdinalIgnoreCase))
                {
                    transportFee = classFees
                        .Where(f => string.Equals(f.FeeType, "Transport", StringComparison.OrdinalIgnoreCase))
                        .Select(f => f.MonthlyFee)
                        .FirstOrDefault() ?? 0;
                }

                if (string.Equals(allocation.AllocationType, "Hostel", StringComparison.OrdinalIgnoreCase))
                {
                    hostelFee = classFees
                        .Where(f => string.Equals(f.FeeType, "Hostel", StringComparison.OrdinalIgnoreCase))
                        .Select(f => f.MonthlyFee)
                        .FirstOrDefault() ?? 0;
                }
            }

            decimal totalFee = transportFee + hostelFee + tuitionFee;

            ViewBag.Student = student;
            ViewBag.TransportFee = transportFee;
            ViewBag.HostelFee = hostelFee;
            ViewBag.TuitionFee = tuitionFee;
            ViewBag.TotalFee = totalFee;

            return View("DiscountFee");
        }

        [HttpPost]
        public ActionResult SaveDiscountFee(DiscountFee model, string Month, decimal paidAmount)
        {
            if (ModelState.IsValid)
            {
                var student = db.StuAdmissions.FirstOrDefault(s => s.roll_no.ToString() == model.roll_no);
                if (student == null)
                {
                    TempData["Error"] = "Student not found.";
                    return RedirectToAction("DiscountFee");
                }

                if (!int.TryParse(student.Class, out int studentClass))
                {
                    TempData["Error"] = "Invalid class value.";
                    return RedirectToAction("DiscountFee");
                }

                var classFees = db.AddTotalFees.Where(f => f.Class.ToString() == studentClass.ToString() && f.Deleted == false).ToList();

                decimal transportFee = 0, hostelFee = 0;
                decimal tuitionFee = classFees
                    .Where(f => string.Equals(f.FeeType, "Tuition", StringComparison.OrdinalIgnoreCase))
                    .Select(f => f.MonthlyFee)
                    .FirstOrDefault() ?? 0; 

                var allocation = db.Allocations.FirstOrDefault(a => a.roll_no.ToString() == model.roll_no && a.Delete == false);
                if (allocation != null)
                {
                    if (string.Equals(allocation.AllocationType, "Transport", StringComparison.OrdinalIgnoreCase))
                        transportFee = classFees.FirstOrDefault(f => f.FeeType == "Transport")?.MonthlyFee ?? 0; 

                    if (string.Equals(allocation.AllocationType, "Hostel", StringComparison.OrdinalIgnoreCase))
                        hostelFee = classFees.FirstOrDefault(f => f.FeeType == "Hostel")?.MonthlyFee ?? 0; 
                }

                decimal totalFee = transportFee + hostelFee + tuitionFee;

                decimal discount = model.Discount ?? 0; // Provide a default value of 0 if null
                decimal afterDiscount = totalFee - discount;

                decimal remainingFee = totalFee - (paidAmount + discount);


                FeeCollection feeCollection = new FeeCollection
                {
                    Type = "Offline",
                    Class = student.Class,
                    roll_no = student.roll_no.ToString(),
                    Name = student.Name,
                    Section = student.section,
                    Year = DateTime.Now.Year,
                    DueMonth = Month,
                    Amount = totalFee,
                    Discount = discount, 
                    AfterDiscount = afterDiscount,
                    TotalPay = paidAmount,
                    Status = true,
                    Remark = model.Remark,
                    RemainingFee = remainingFee,
                    CreateDate = DateTime.Now
                };

                db.FeeCollections.Add(feeCollection);
                db.SaveChanges();

                TempData["Success"] = "Discount fee details saved successfully.";
                return RedirectToAction("DiscountFee");
            }

            TempData["Error"] = "Failed to save discount fee details.";
            return View("DiscountFee", model);
        }

        public ActionResult DiscountFeeList(int? classId, int? sectionId, string roll_no, int pageNumber = 1, int pageSize = 5)
        {
            var classes = db.AddClasses.Where(c => c.IsDeleted == false).ToList();
            if (classes != null && classes.Any())
            {
                ViewBag.Classes = classes.Select(c => new SelectListItem
                {
                    Value = c.ClassId.ToString(),
                    Text = c.ClassName
                }).ToList();
            }
            if (classId.HasValue)
            {
                var sections = db.AddSections
                                .Where(s => s.IsDeleted == false && (!classId.HasValue || s.ClassId == classId))
                                .ToList();


                if (sections != null && sections.Any())
                {
                    ViewBag.Sections = sections.Select(s => new SelectListItem
                    {
                        Value = s.SectionId.ToString(),
                        Text = s.SectionName
                    }).ToList();
                }
               
            }
            else
            {
                ViewBag.Sections = new List<SelectListItem>();
            }
            ViewBag.AdmissionId = roll_no;


            string className = classId.HasValue ? db.AddClasses.FirstOrDefault(c => c.ClassId == classId)?.ClassName : null;
            string sectionName = sectionId.HasValue ? db.AddSections.FirstOrDefault(s => s.SectionId == sectionId)?.SectionName : null;

            var discountFeesQuery = db.FeeCollections.Where(df => df.Discount > 0);

            if (!string.IsNullOrEmpty(roll_no))
            {
                if (!discountFeesQuery.Any(df => df.roll_no == roll_no))
                {
                    TempData["DangerMessage"] = "Student not found";
                }
                else
                {
                    discountFeesQuery = discountFeesQuery.Where(df => df.roll_no == roll_no);
                }
            }

            if (classId.HasValue)
            {
                discountFeesQuery = discountFeesQuery.Where(df => df.Class == className);
            }

            if (sectionId.HasValue)
            {
                discountFeesQuery = discountFeesQuery.Where(df => df.Section == sectionName);
            }

            int totalRecords = discountFeesQuery.Count();
            var feeCollections = discountFeesQuery
                .OrderBy(df => df.FeeId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Pagination logic
            int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = totalPages;

            int startPage = Math.Max(1, pageNumber - 2);
            int endPage = Math.Min(totalPages, pageNumber + 2);

            ViewBag.StartPage = startPage;
            ViewBag.EndPage = endPage;


            ViewBag.ClassId = classId;
            ViewBag.SectionId = sectionId;
            ViewBag.RollNo = roll_no;

            return View(feeCollections);
        }

        public ActionResult ViewDetails(int id)
        {
            var discountFee = db.FeeCollections.FirstOrDefault(f => f.FeeId == id);
            if (discountFee == null)
            {
                TempData["DangerMessage"] = "Record not found.";
                return RedirectToAction("DiscountFeeList");
            }

            ViewBag.SelectedItem = discountFee;
            return View("DiscountFeeList", db.FeeCollections.ToList());
        }

        public ActionResult FeeReports(int? classId, int? sectionId, string month, string feeStatus, string paymentMethod, string searchText, int pageNumber = 1, int pageSize = 5)
        {
            var classes = db.AddClasses.Where(c => c.IsDeleted == false).ToList();
            if (classes != null && classes.Any())
            {
                ViewBag.Classes = classes.Select(c => new SelectListItem
                {
                    Value = c.ClassId.ToString(),
                    Text = c.ClassName
                }).ToList();
            }

            if (classId.HasValue)
            {
                var sections = db.AddSections
                                .Where(s => s.IsDeleted == false && s.ClassId == classId)
                                .ToList();
                ViewBag.Sections = sections.Select(s => new SelectListItem
                {
                    Value = s.SectionId.ToString(),
                    Text = s.SectionName
                }).ToList();
            }
            else
            {
                ViewBag.Sections = new List<SelectListItem>();
            }

            var feeReports = db.FeeCollections.AsQueryable();

            if (classId.HasValue)
            {
                string className = db.AddClasses.FirstOrDefault(c => c.ClassId == classId)?.ClassName;
                feeReports = feeReports.Where(fr => fr.Class == className);
            }

            if (sectionId.HasValue)
            {
                string sectionName = db.AddSections.FirstOrDefault(s => s.SectionId == sectionId)?.SectionName;
                feeReports = feeReports.Where(fr => fr.Section == sectionName);
            }

            if (!string.IsNullOrEmpty(month))
            {
                feeReports = feeReports.Where(fr => fr.DueMonth.Contains(month));
            }

            if (!string.IsNullOrEmpty(feeStatus))
            {
                if (feeStatus == "Paid")
                    feeReports = feeReports.Where(fr => fr.RemainingFee == 0);
                else if (feeStatus == "Remaining")
                    feeReports = feeReports.Where(fr => fr.RemainingFee > 0);
            }

            if (!string.IsNullOrEmpty(paymentMethod))
            {
                feeReports = feeReports.Where(fr => fr.Type == paymentMethod);
            }

            if (!string.IsNullOrEmpty(searchText))
            {
                feeReports = feeReports.Where(fr => fr.roll_no.Contains(searchText) || fr.Name.Contains(searchText));
            }

            int totalRecords = feeReports.Count();
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            ViewBag.CurrentPage = pageNumber;

            feeReports = feeReports.OrderBy(fr => fr.FeeId)
                                   .Skip((pageNumber - 1) * pageSize)
                                   .Take(pageSize);

            return View(feeReports.ToList());
        }
        public JsonResult GetFeeDetails(int id)
        {
            var feeDetails = db.FeeCollections
                .Where(f => f.FeeId == id)
                .Select(f => new
                {
                    f.roll_no,
                    f.Name,
                    f.Class,
                    f.Section,
                    f.DueMonth,
                    TotalFee = f.Amount,
                    PaidFee = f.TotalPay,
                    RemainingFee = f.RemainingFee,
                    f.Type,
                    f.Year,
                    f.Discount,
                    f.AfterDiscount,
                    f.Remark
                })
                .FirstOrDefault();

            return Json(feeDetails, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Alert()
        {

            if (Session["UserRole"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            ViewBag.ClassList = new SelectList(
                db.AddClasses.Where(c => c.IsDeleted == false),
                "ClassId", 
                "ClassName" 
            );
            return View();
        }

        [HttpPost]
        public ActionResult Alert(int? ClassId, string category, string recipients, string messageTitle, string messageBody, DateTime? schedule, HttpPostedFileBase attachment)
        {
            try
            {
                string filePath = null;
                if (attachment != null && attachment.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(attachment.FileName);
                    filePath = Path.Combine(Server.MapPath("~/Uploads"), fileName);
                    attachment.SaveAs(filePath);
                }

                string selectedClass = null;
                if (ClassId.HasValue)
                {
                    selectedClass = db.AddClasses
                        .Where(c => c.ClassId == ClassId.Value)
                        .Select(c => c.ClassName)
                        .FirstOrDefault();
                }

                Alert alert = new Alert
                {
                    Category = category,
                    Recipients = recipients,
                    Class = selectedClass, 
                    Title = messageTitle,
                    Body = messageBody,
                    AlertTime = schedule,
                    Upload = filePath, 
                    Status = "Pending" ,
                    ModDate = DateTime.Now
                };

                db.Alerts.Add(alert);
                db.SaveChanges();

                TempData["Message"] = "Alert sent successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while sending the alert: " + ex.Message;
            }

            return RedirectToAction("Alert");
        }

        public ActionResult NewsEvent()
        {

            if (Session["UserRole"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            return View();
        }
        [HttpPost]
        public ActionResult NewsEvent(NewsEvent model, HttpPostedFileBase Document)
        {
            if (ModelState.IsValid)
            {
                if (Document != null && Document.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(Document.FileName);
                    string filePath = Path.Combine(Server.MapPath("~/UploadedDocumentsForEvent"), fileName);

                    Document.SaveAs(filePath);

                    model.Document = fileName;
                }

                model.CreateDate = DateTime.Now;

                using (var db = new SchoolManagementEntities())
                {
                    db.NewsEvents.Add(model);
                    db.SaveChanges();
                }

                return RedirectToAction("EventList");
            }

            return View(model);
        }

        public ActionResult EventList(int page = 1, int pageSize = 5)
        {
            using (var db = new SchoolManagementEntities())
            {
                var totalRecords = db.NewsEvents.Count(e => e.IsDeleted == false);
                var events = db.NewsEvents
                               .Where(e => e.IsDeleted == false) 
                               .OrderByDescending(e => e.CreateDate)
                               .Skip((page - 1) * pageSize)
                               .Take(pageSize)
                               .ToList();

                ViewBag.TotalRecords = totalRecords;
                ViewBag.PageSize = pageSize;
                ViewBag.CurrentPage = page;

                return View(events);
            }
        }

        public ActionResult GetEventDetails(int EventId)
        {
            var eventDetails = db.NewsEvents.FirstOrDefault(e => e.EventId == EventId);
            if (eventDetails != null)
            {
                return Json(new
                {
                    Type = eventDetails.Type,
                    Title = eventDetails.Title,
                    Description = eventDetails.Description,
                    FromDate = eventDetails.FromDate?.ToString("yyyy-MM-dd"), 
                    ToDate = eventDetails.ToDate?.ToString("yyyy-MM-dd"), 
                    Document = eventDetails.Document
                }, JsonRequestBehavior.AllowGet);
            }
            return Json(null, JsonRequestBehavior.AllowGet);
        }

        public ActionResult DeleteEvent(int EventId)
        {
            using (var db = new SchoolManagementEntities())
            {
                var eventData = db.NewsEvents.FirstOrDefault(e => e.EventId == EventId);
                if (eventData == null)
                {
                    return HttpNotFound();
                }
                eventData.IsDeleted = true;
                eventData.ModDate = DateTime.Now;
                db.SaveChanges(); 

                return RedirectToAction("EventList");
            }
        }

        public ActionResult EditEvent(int EventId)
        {
            using (var db = new SchoolManagementEntities())
            {
                var eventData = db.NewsEvents.FirstOrDefault(e => e.EventId == EventId);
                if (eventData == null)
                {
                    return HttpNotFound();
                }

                return View(eventData); 
            }
        }

        [HttpPost]
        public ActionResult EditEvent(NewsEvent model, HttpPostedFileBase Document)
        {
            if (ModelState.IsValid)
            {
                using (var db = new SchoolManagementEntities())
                {
                    var eventData = db.NewsEvents.FirstOrDefault(e => e.EventId == model.EventId);
                    if (eventData == null)
                    {
                        return HttpNotFound();
                    }

                    eventData.Title = model.Title;
                    eventData.Type = model.Type;
                    eventData.Description = model.Description;
                    eventData.FromDate = model.FromDate;
                    eventData.ToDate = model.ToDate;

                    if (Document != null && Document.ContentLength > 0)
                    {
                        string fileName = Path.GetFileName(Document.FileName);
                        string filePath = Path.Combine(Server.MapPath("~/UploadedDocumentsForEvent"), fileName);
                        Document.SaveAs(filePath);
                        eventData.Document = fileName;
                    }

                    eventData.ModDate = DateTime.Now;

                    db.SaveChanges();
                }

                return RedirectToAction("EventList");
            }

            return View(model);
        }

        public ActionResult ManageLeaveRequests()
        {

            if (Session["UserRole"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            //  DateTime totalDays = DateTime.Now.AddDays(-15);

            //  var leaveRequests = db.LeaveRequests
            //.Where(lr => lr.RequestDate >= totalDays)
            //.OrderByDescending(lr => lr.RequestDate)
            //.ToList();

            var leaveRequests = db.LeaveRequests
            .Where(lr => (lr.Status == "Approved" || lr.Status == "Pending") && !lr.del)

              .OrderByDescending(lr => lr.RequestDate)
              .ToList();
            

            return View(leaveRequests);
        }

        [HttpPost]
        public ActionResult ApproveLeave(int id)
        {
            var leaveRequest = db.LeaveRequests.Find(id);
            if (leaveRequest != null)
            {
                leaveRequest.Status = "Approved";
                leaveRequest.ModDate = DateTime.Now;
                db.SaveChanges();
                TempData["SuccessMessage"] = "Leave request approved successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Leave request not found.";
            }
            return RedirectToAction("ManageLeaveRequests");
        }

        [HttpPost]
        public ActionResult DenyLeave(int id)
        {
            var leaveRequest = db.LeaveRequests.Find(id);
            if (leaveRequest != null)
            {
                leaveRequest.Status = "Denied";
                leaveRequest.ModDate = DateTime.Now;
                db.SaveChanges();
                TempData["SuccessMessage"] = "Leave request denied successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Leave request not found.";
            }
            return RedirectToAction("ManageLeaveRequests");
        }

        public ActionResult LeaveStatus()
        {
            int teacherId = Convert.ToInt32(Session["UserId"]);

            DateTime last30Days = DateTime.Now.AddDays(-30);

            var leaveRequests = db.LeaveRequests
                .Where(l => l.TeacherId == teacherId && l.StartDate >= last30Days)
                .OrderByDescending(l => l.StartDate) // Show latest first
                .ToList();

            return View(leaveRequests);
        }

        public ActionResult ManageStudentLeaveRequests()
        {
            //DateTime totalDays = DateTime.Now.AddDays(-15);

            //var leaveRequests = db.StuLeaves
            //    .Where(lr => lr.RequestDate >= totalDays
            //                 && lr.Status == "Pending"
            //                 && !lr.del) // or lr.IsDeleted == false
            //    .OrderByDescending(lr => lr.RequestDate)
            //    .ToList();

            var leaveRequests = db.StuLeaves
            .Where(lr => (lr.Status == "Approved" || lr.Status == "Pending") && !lr.del)

              .OrderByDescending(lr => lr.RequestDate)
              .ToList();

            return View(leaveRequests);
        }



        [HttpPost]
        public ActionResult ApproveStudentLeave(int id)
        {
            var leaveRequest = db.StuLeaves.Find(id);
            if (leaveRequest != null)
            {
                leaveRequest.Status = "Approved";
                leaveRequest.ModDate = DateTime.Now;
                db.SaveChanges();
                TempData["SuccessMessage"] = "Student leave request approved successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Student leave request not found.";
            }
            return RedirectToAction("ManageStudentLeaveRequests");
        }


        [HttpPost]
        public ActionResult DenyStudentLeave(int id)
        {
            var leaveRequest = db.StuLeaves.Find(id);
            if (leaveRequest != null)
            {
                leaveRequest.Status = "Denied";
                leaveRequest.ModDate = DateTime.Now;
                db.SaveChanges();
                TempData["SuccessMessage"] = "Student leave request denied successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Student leave request not found.";
            }
            return RedirectToAction("ManageStudentLeaveRequests");
        }


        public ActionResult Syllabus()
        {
            if (Session["UserRole"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            var classList = db.AddClasses.Select(c => new SelectListItem
            {
                Value = c.ClassId.ToString(),
                Text = c.ClassName
            }).ToList();

            ViewBag.ClassList = new SelectList(classList, "Value", "Text");

            return View();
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
                .ToList();

            if (!subjects.Any())
            {
                return Json(new { message = "No subjects found for Class: " + className }, JsonRequestBehavior.AllowGet);
            }

            return Json(subjects, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Syllabus(Syllabu model, HttpPostedFileBase UploadedFile, int Subject, string ClassName, string BookName , string AuthorName)
        {
            if (ModelState.IsValid)
            {
                model.Class = ClassName; 
                model.SubjectID = Subject;
                model.BookName = BookName;
                model.AuthorName = AuthorName;

                if (UploadedFile != null && UploadedFile.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(UploadedFile.FileName);
                    string path = Path.Combine(Server.MapPath("~/UploadedSyllabus/"), fileName);
                    UploadedFile.SaveAs(path);
                    model.UploadedFile = fileName;
                }

                model.CreateDate = DateTime.Now;
                db.Syllabus.Add(model);
                db.SaveChanges();

                ViewBag.Message = "Syllabus successfully added!";
                return RedirectToAction("SyllabusList");
            }

            ViewBag.ClassList = new SelectList(db.AddClasses, "ClassId", "ClassName");
            ViewBag.SubjectList = new SelectList(db.subjectmasters.Where(s => s.Class == model.Class).ToList(), "SubjectID", "subjectname");

            return View(model);
        }

        public ActionResult SyllabusList(int page = 1, int pageSize = 5)
        {
            using (var db = new SchoolManagementEntities())
            {
                var totalRecords = db.Syllabus
                                     .Where(s => s.IsDeleted == false)
                                     .Count();

                var syllabusList = db.Syllabus
                    .Where(s => s.IsDeleted == false)
                    .Join(db.subjectmasters,
                          syllabus => syllabus.SubjectID,
                          subject => subject.SubjectID,
                          (syllabus, subject) => new SyllabusViewModel
                          {
                              SyllabusID = syllabus.SyllabusID,
                              Class = syllabus.Class,
                              BookName = syllabus.BookName,
                              AuthorName = syllabus.AuthorName,
                              AcademicYear = syllabus.AcademicYear,
                              StartDate = syllabus.StartDate,
                              EndDate = syllabus.EndDate,
                              UploadedFile = syllabus.UploadedFile,
                              SubjectName = subject.subjectname,
                              PType = subject.ptype,  
                              CreateDate = syllabus.CreateDate
                          })
                    .OrderByDescending(e => e.CreateDate)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
               
               


                ViewBag.TotalRecords = totalRecords;
                ViewBag.PageSize = pageSize;
                ViewBag.CurrentPage = page;

                return View(syllabusList); 
            }
        }


        public JsonResult GetSyllabusDetails(int id)
        {
            using (var db = new SchoolManagementEntities())
            {
                var syllabus = db.Syllabus
                                 .Where(s => s.SyllabusID == id)
                                 .Select(s => new
                                 {
                                     s.SyllabusID,
                                     s.Class,
                                     s.BookName,
                                     s.AuthorName,
                                     s.AcademicYear,
                                     s.CreateDate,
                                     s.StartDate,
                                     s.EndDate,
                                     s.UploadedFile,
                                     Subject = db.subjectmasters
                                                 .Where(sub => sub.SubjectID == s.SubjectID)
                                                 .Select(sub => new
                                                 {
                                                     sub.subjectname,
                                                     sub.ptype
                                                 })
                                                 .FirstOrDefault()
                                 })
                                 .FirstOrDefault();

                if (syllabus != null)
                {
                    return Json(new
                    {
                        SubjectName = syllabus.Subject?.subjectname ?? "N/A",
                        PType = syllabus.Subject?.ptype ?? "N/A",
                        syllabus.Class,
                        syllabus.BookName,
                        syllabus.AuthorName,
                        CreateDate = syllabus.CreateDate.ToString("yyyy-MM-dd HH:mm:ss"),
                        syllabus.AcademicYear,
                        StartDate = syllabus.StartDate?.ToString("yyyy-MM-dd"),
                        EndDate = syllabus.EndDate?.ToString("yyyy-MM-dd"),
                        syllabus.UploadedFile
                    }, JsonRequestBehavior.AllowGet);
                }

                return Json(null, JsonRequestBehavior.AllowGet);
            }
        }


        public ActionResult EditSyllabus(int SyllabusID)
        {
            var syllabus = db.Syllabus.FirstOrDefault(s => s.SyllabusID == SyllabusID);
            if (syllabus == null)
            {
                return HttpNotFound();
            }

            // Use real type (like AddClass or a custom ViewModel) instead of anonymous type
            var classList = db.AddClasses
                              .Select(c => c.ClassName)
                              .Distinct()
                              .ToList();

            // Convert to SelectList with text & value set to class name
            ViewBag.ClassList = new SelectList(
                classList.Select(c => new SelectListItem { Text = c, Value = c }),
                "Value", "Text", syllabus.Class
            );

            ViewBag.SelectedSubjectID = syllabus.SubjectID;

            return View(syllabus);
        }


        [HttpPost]
[ValidateAntiForgeryToken]
public ActionResult EditSyllabus(Syllabu model, HttpPostedFileBase UploadedFile)
{
    if (ModelState.IsValid)
    {
        var syllabus = db.Syllabus.Find(model.SyllabusID);
        if (syllabus == null)
        {
            return HttpNotFound();
        }

        syllabus.Class = model.Class;
        syllabus.SubjectID = model.SubjectID;
        syllabus.BookName = model.BookName;
        syllabus.AuthorName = model.AuthorName;
        syllabus.AcademicYear = model.AcademicYear;

        if (UploadedFile != null && UploadedFile.ContentLength > 0)
        {
            string fileName = Path.GetFileName(UploadedFile.FileName);
            string path = Path.Combine(Server.MapPath("~/UploadedSyllabus/"), fileName);
            UploadedFile.SaveAs(path);
            syllabus.UploadedFile = fileName;
            syllabus.ModDate = DateTime.Now;
        }

        db.SaveChanges();
        TempData["Message"] = "Syllabus Updated Successfully!";
        return RedirectToAction("SyllabusList");
    }

    var classList = db.AddClasses.Select(c => c.ClassName).Distinct().ToList();
    ViewBag.ClassList = new SelectList(classList, model.Class);
    ViewBag.SelectedSubjectID = model.SubjectID;

    return View(model);
}

public JsonResult GetSubjectsByClass1(string className)
{
    var subjects = db.subjectmasters
                     .Where(s => s.Class == className)
                     .Select(s => new { s.SubjectID, s.subjectname, s.ptype })
                     .ToList();

    return Json(subjects, JsonRequestBehavior.AllowGet);
}


        public ActionResult DeleteSyllabus(int SyllabusID)
        {
            using (var db = new SchoolManagementEntities())
            {
                var syllabus = db.Syllabus.FirstOrDefault(s => s.SyllabusID == SyllabusID);
                if (syllabus != null)
                {
                    syllabus.IsDeleted = true; 
                    db.SaveChanges();
                }
            }
            return RedirectToAction("SyllabusList");
        }


        public ActionResult AddPages(int? PageId)
        {

            if (Session["UserRole"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            if (PageId.HasValue)
            {
                var page = db.SMSPages.Find(PageId.Value);
                if (page == null)
                {
                    TempData["ErrorMP"] = "Page not found.";
                    return RedirectToAction("PageList");
                }
                return View(page);
            }

            return View(new SMSPage());
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddPages(SMSPage page)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (page.PageId == 0)
                    {
                        page.CreateDate = DateTime.Now;
                        page.Del = false;
                        db.SMSPages.Add(page);
                        TempData["SuccessMP"] = "Page added successfully.";
                    }
                    else
                    {
                        var existingPage = db.SMSPages.Find(page.PageId);
                        if (existingPage == null)
                        {
                            TempData["ErrorMP"] = "Page not found.";
                            return RedirectToAction("PageList");
                        }

                        existingPage.PageName = page.PageName;
                        existingPage.PageUser = page.PageUser;
                        existingPage.ActionName = page.ActionName;
                        existingPage.ControllerName = page.ControllerName;
                        existingPage.ModDate = DateTime.Now;
                        db.Entry(existingPage).State = EntityState.Modified;

                        TempData["SuccessMP"] = "Page updated successfully.";
                    }

                    db.SaveChanges();
                    return RedirectToAction("PageList");

                }
                catch (Exception ex)
                {
                    TempData["ErrorMP"] = "An error occurred: " + ex.Message;
                }
            }
            else
            {
                TempData["ErrorMP"] = "Please correct the errors in the form.";
            }

            return View(page);
        }

        public ActionResult PageList()
        {
            var pages = db.SMSPages
                .Where(p => p.Del == false)
                .OrderByDescending(p => p.CreateDate)
                .ToList();

            return View(pages);
        }

        public ActionResult DeletePage(int PageId)
        {
            try
            {
                var page = db.SMSPages.Find(PageId);
                if (page != null)
                {
                    page.Del = true;
                    page.ModDate = DateTime.Now;
                    db.SaveChanges();

                    TempData["SuccessMP"] = "Page deleted successfully.";
                }
                else
                {
                    TempData["ErrorMP"] = "Page not found.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMP"] = "An error occurred while deleting the page: " + ex.Message;
            }

            return RedirectToAction("PageList");
        }

        public ActionResult AssignPage()
        {
            if (Session["UserRole"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            var roles = db.Logins.Select(l => l.Role).Distinct().ToList();
            ViewBag.Roles = new SelectList(roles);
            ViewBag.Pages = db.SMSPages.ToList();


            return View();
        }

        public JsonResult GetAssignedPagesByRole(string role)
        {
            var assignedPages = db.AssignPages
                .Include(pa => pa.SMSPage)
                .Where(pa => !pa.Del && pa.Role == role)
                .Select(pa => new { pa.PageId, pa.SMSPage.PageName, pa.SMSPage.PageUser }) 
                .ToList();

            return Json(assignedPages, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult AssignPage(string role, List<int> pageIds)
        {
            try
            {
                if (pageIds == null || !pageIds.Any())
                {
                    TempData["ErrorMsg"] = "No pages selected for assignment.";
                    return RedirectToAction("AssignPage");
                }

                pageIds = pageIds.Distinct().ToList();

                var existingAssignments = db.AssignPages
                    .Where(a => a.Role == role)
                    .ToList();

                var assignedPageIds = existingAssignments.Select(a => a.PageId).ToHashSet();
                bool isNewAssignment = false;
                bool isUpdated = false;

                foreach (var assignment in existingAssignments)
                {
                    if (!pageIds.Contains(assignment.PageId))
                    {
                        assignment.Del = true;
                        assignment.ModDate = DateTime.Now;
                        isUpdated = true;
                    }
                    else
                    {
                        assignment.Del = false;
                        assignment.ModDate = DateTime.Now;
                        isUpdated = true;
                    }
                }

                foreach (var pageId in pageIds)
                {
                    if (!assignedPageIds.Contains(pageId)) 
                    {
                        db.AssignPages.Add(new AssignPage
                        {
                            Role = role,
                            PageId = pageId,
                            CreateDate = DateTime.Now,
                            Del = false
                        });
                        isNewAssignment = true;
                    }
                }

                db.SaveChanges();

                if (isNewAssignment)
                {
                    TempData["SuccessMsg"] = $"Pages successfully assigned to Role: {role}.";
                }
                else if (isUpdated)
                {
                    TempData["SuccessMsg"] = $"Pages successfully updated for Role: {role}.";
                }
                else
                {
                    TempData["SuccessMsg"] = $"No changes were made for Role: {role}.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMsg"] = $"An error occurred while assigning pages for Role: {role}: {ex.Message}";
            }

            return RedirectToAction("AssignPage");
        }

        [HttpPost]
        public ActionResult RemoveAssignment(int assignId)
        {
            try
            {
                var assignment = db.AssignPages.Find(assignId);
                if (assignment != null)
                {
                    assignment.Del = true;
                    assignment.ModDate = DateTime.Now;
                    db.SaveChanges();

                    TempData["SuccessMsg"] = "Assiged Page removed successfully.";
                }
                else
                {
                    TempData["ErrorMsg"] = "Assiged Page not found.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMsg"] = "An error occurred while removing the assignment: " + ex.Message;
            }

            return RedirectToAction("AssignPage");
        }


        public JsonResult GetUsersByRole(string role)
        {
            var users = db.Logins.Where(l => l.Role == role).Select(l => new { l.UserId, l.Name }).ToList();
            return Json(users, JsonRequestBehavior.AllowGet);
        }


        private string GetCurrentSession()
        {
            int currentYear = DateTime.Now.Year;
            int currentMonth = DateTime.Now.Month;

            return currentMonth >= 4
                ? $"{currentYear} - {currentYear + 1}"
                : $"{currentYear - 1} - {currentYear}";
        }

        [HttpGet]
        public ActionResult AddMenu()
        {
            if (Session["UserRole"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            var roles = db.Rolls.Select(r => new SelectListItem
            {
                Value = r.RollId.ToString(),
                Text = r.UserRoll
            }).ToList();

            var urls = GetControllerViewUrls()
                           .OrderBy(u => u.Key)
                           .ToList();

            ViewBag.PageUrls = GetControllerViewUrls()
                 .OrderBy(u => u.Key)
                 .Select(u => new SelectListItem
                 {
                   Text = u.Key,
                   Value = u.Value
                 }).ToList();

            ViewBag.Roles = db.Rolls.Select(r => new SelectListItem
            {
                Value = r.RollId.ToString(),
                Text = r.UserRoll
            }).ToList();

            ViewBag.Menus = db.PageMenus.Where(p => !p.isdeleted).ToList();

            return View();
        }


        [HttpPost]
        public ActionResult AddMenu(PageMenu model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var userRoll = db.Rolls
                                     .Where(r => r.RollId == model.Role.ToString())
                                     .Select(r => r.UserRoll)
                                     .FirstOrDefault();

                    if (string.IsNullOrEmpty(userRoll))
                    {
                        ModelState.AddModelError("RoleId", "Invalid role selected.");
                    }
                    else
                    {
                        model.Role = userRoll;
                        model.ParentId = userRoll;          
                        model.createtime = DateTime.Now;
                        model.isdeleted = false;
                        model.IsAdminMenu = false;

                        db.PageMenus.Add(model);
                        db.SaveChanges();

                        TempData["Success"] = "Menu assigned successfully!";
                        return RedirectToAction("AddMenu");
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error while saving: " + ex.Message);
                }
            }

            ViewBag.PageUrls = GetControllerViewUrls()
                .OrderBy(u => u.Key)
                .Select(u => new SelectListItem
                {
                    Text = u.Key,
                    Value = u.Value
                }).ToList();

            ViewBag.Roles = db.Rolls.Select(r => new SelectListItem
            {
                Value = r.RollId.ToString(),
                Text = r.UserRoll
            }).ToList();

            return View(model);
        }


        [HttpGet]
        public ActionResult AssignMenu()
    {

            if (Session["UserRole"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            var model = new AssignMenuViewModel
        {
            Roles = db.Rolls.Select(r => new SelectListItem
            {
                Value = r.RollId.ToString(),
                Text = r.UserRoll
            }).ToList(),
            Users = new List<SelectListItem>(),
            Menus = new List<MenuCheckbox>()
        };

        return View(model);
    }

        [HttpPost]
        public ActionResult AssignMenu(AssignMenuViewModel model)
        {
            var roleId = model.SelectedRoleId ?? "";
            var userId = model.SelectedUserId;

            var selectedPageIds = model.Menus.Where(m => m.IsChecked).Select(m => m.MenuId).ToList();


            var pageMenuIdsCsv = string.Join(",", selectedPageIds);

            if (!string.IsNullOrEmpty(userId?.ToString()))
            {
                var existing = db.UserMenuAssignments
                    .Where(a => a.RollId == roleId && a.UserId == userId.ToString())
                    .ToList();

                db.UserMenuAssignments.RemoveRange(existing);

                db.UserMenuAssignments.Add(new UserMenuAssignment
                {
                    UserId = userId.ToString(),
                    RollId = roleId,
                    PageMenuIds = pageMenuIdsCsv,
                    AssignedOn = DateTime.Now
                });
            }
            else
            {
                var roleName = db.Rolls
                    .Where(r => r.RollId == roleId)
                    .Select(r => r.UserRoll)
                    .FirstOrDefault();

                var userIds = db.Logins
                    .Where(l => l.Role == roleName)
                    .Select(l => l.UserId)
                    .ToList();

                foreach (var uId in userIds)
                {
                    var existing = db.UserMenuAssignments
                        .Where(a => a.RollId == roleId && a.UserId == uId.ToString())
                        .ToList();

                    db.UserMenuAssignments.RemoveRange(existing);

                    db.UserMenuAssignments.Add(new UserMenuAssignment
                    {
                        UserId = uId.ToString(),
                        RollId = roleId,
                        PageMenuIds = pageMenuIdsCsv,
                        AssignedOn = DateTime.Now
                    });
                }
            }

            db.SaveChanges();
            TempData["Success"] = "Menus assigned successfully!";
            return RedirectToAction("AssignMenu");
        }


        [HttpGet]
        public JsonResult GetUserByRole(string roleId)
        {
            var roleName = db.Rolls
                .Where(r => r.RollId == roleId)
                .Select(r => r.UserRoll)
                .FirstOrDefault();

            var users = db.Logins
                .Where(l => l.Role == roleName)
                .Select(l => new SelectListItem
                {
                    Value = l.UserId.ToString(),
                    Text = l.Name + " - " + l.UserId
                })
                .ToList();

            return Json(users, JsonRequestBehavior.AllowGet);
        }



        [HttpGet]
        public JsonResult GetMenusByRoleUser(string roleId, int? userId)
        {
            var menus = db.PageMenus.Where(p => !p.isdeleted).ToList();

            List<int> assigned = new List<int>();

            if (userId != null)
            {
                var entry = db.UserMenuAssignments
                              .FirstOrDefault(a => a.RollId == roleId && a.UserId == userId.ToString());
                if (entry != null && !string.IsNullOrEmpty(entry.PageMenuIds.ToString()))
                {
                    assigned = entry.PageMenuIds.ToString().Split(',').Select(int.Parse).ToList();
                }
            }
            else
            {
                var entries = db.UserMenuAssignments.Where(a => a.RollId == roleId).ToList();
                foreach (var entry in entries)
                {
                    if (!string.IsNullOrEmpty(entry.PageMenuIds.ToString()))
                    {
                        var pageIds = entry.PageMenuIds.ToString().Split(',').Select(int.Parse);
                        assigned.AddRange(pageIds);
                    }
                }

                assigned = assigned.Distinct().ToList();
            }

            var result = menus.Select(m => new
            {
                MenuId = m.id,
                DisplayName = m.display_name,
                ParentId = m.ParentId,
                IsSelected = assigned.Contains(m.id)
            });

            return Json(result, JsonRequestBehavior.AllowGet);
        }



        public ActionResult ManagePageMenus()
        {
            var pages = db.PageMenus
                          .Where(p => !p.isdeleted)
                          .Select(p => new PageMenuViewModel
                          {
                              Id = p.id,
                              DisplayName = p.display_name,
                              IsAdminMenu = p.IsAdminMenu ?? false
                          }).ToList();

            return View(pages);
        }

        [HttpPost]
        public ActionResult UpdatePageMenus(List<PageMenuViewModel> model)
        {
            foreach (var item in model)
            {
                var page = db.PageMenus.Find(item.Id);
                if (page != null)
                {
                    page.IsAdminMenu = item.IsAdminMenu;
                }
            }

            db.SaveChanges();

            TempData["Success"] = "Menu roles updated successfully.";
            return RedirectToAction("ManagePageMenus");
        }

        public List<KeyValuePair<string, string>> GetControllerViewUrls(string searchTerm = "")
        {
            var result = new List<KeyValuePair<string, string>>();
            var controllersPath = HttpContext.Server.MapPath("~/Controllers");
            var viewsPath = HttpContext.Server.MapPath("~/Views");

            var controllerFiles = Directory.GetFiles(controllersPath, "*Controller.cs");

            foreach (var controllerFile in controllerFiles)
            {
                var controllerName = Path.GetFileNameWithoutExtension(controllerFile)
                                         .Replace("Controller", "");

                var viewFolder = Path.Combine(viewsPath, controllerName);
                if (Directory.Exists(viewFolder))
                {
                    var viewFiles = Directory.GetFiles(viewFolder, "*.cshtml");

                    foreach (var viewFile in viewFiles)
                    {
                        var viewName = Path.GetFileNameWithoutExtension(viewFile);

                        // Combine for display and route
                        var displayName = $"{controllerName} - {viewName}";
                        string route = $"/{controllerName}/{viewName}";

                        // Optional: Special case for Home/Index => "/"
                        if (controllerName.Equals("Home", StringComparison.OrdinalIgnoreCase) &&
                            viewName.Equals("Index", StringComparison.OrdinalIgnoreCase))
                        {
                            route = "/";
                        }

                        if (string.IsNullOrEmpty(searchTerm) ||
                            displayName.IndexOf(searchTerm, StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            result.Add(new KeyValuePair<string, string>(displayName, route));
                        }
                    }
                }
            }

            return result;
        }



    }
}