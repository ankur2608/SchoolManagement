using School_Management.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.IO;


namespace School_Management.Controllers
{
    public class StudentController : Controller
    {
        private SchoolManagementEntities db = new SchoolManagementEntities();

        // GET: Student
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Error()
        {
            return View();
        }

        public ActionResult Dashboard(string selectedDate = "")
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            int userId = Convert.ToInt32(Session["UserId"]);
            string userRole = Session["UserRole"]?.ToString();

            if (string.IsNullOrEmpty(userRole) || userRole != "Student")
            {
                return RedirectToAction("Login", "Home");
            }

            var student = db.StuAdmissions.FirstOrDefault(s => s.roll_no == userId.ToString());
            if (student == null)
            {
                return RedirectToAction("Login", "Home");
            }
            ViewBag.UserName = student.Name;
            ViewBag.StudentPhoto = student.StudentPhoto;

            DateTime dateToFetch = string.IsNullOrEmpty(selectedDate) ? DateTime.Today : DateTime.Parse(selectedDate);

            var attendanceRecords = db.StuAttendances
       .Where(a => a.RollNo == student.roll_no)
       .ToList();

            //var attendanceRecords = db.StuAttendances
            //    .Where(a => a.RollNo == student.roll_no &&
            //                a.Day == dateToFetch.Day.ToString() &&
            //                a.Month == dateToFetch.Month.ToString() &&
            //                a.Year == dateToFetch.Year.ToString())
            //    .ToList();

            // Fetch circulars for the student's class
            var circulars = db.Circulars
                .Where(c => c.Class == student.Class)
                .OrderByDescending(c => c.date)
                .ToList();


            // Fetch timetable for the student's class, section, and day
            string todayDayName = dateToFetch.DayOfWeek.ToString(); // e.g., "Monday"
            var timetable = db.TimeTables
                .Where(t => t.ClassId == student.Class &&
                            t.Section == student.section &&
                            t.Day == todayDayName)
                .OrderBy(t => t.StartTime) // Optional: Sort by start time
                .ToList();

            // Calculate attendance summary
            int totalDays = attendanceRecords.Count;
            int presentDays = attendanceRecords.Count(a => a.Status == "P");
            int absentDays = attendanceRecords.Count(a => a.Status == "A");
            int lateDays = attendanceRecords.Count(a => a.Status == "L");

            // Pass data to the view
            ViewBag.Student = student;
            ViewBag.Circulars = circulars;
            ViewBag.AttendanceRecords = attendanceRecords;
            ViewBag.TotalDays = totalDays;
            ViewBag.PresentDays = presentDays;
            ViewBag.AbsentDays = absentDays;
            ViewBag.LateDays = lateDays;
            ViewBag.SelectedDate = dateToFetch.ToString("yyyy-MM-dd");
            ViewBag.TimeTable = timetable;

            // Prevent caching
            Response.ClearHeaders();
            Response.AddHeader("Cache-Control", "no-cache, no-store, max-age=0, must-revalidate");
            Response.AddHeader("Pragma", "no-cache");

            return View();
        }
        public ActionResult Students()
        {
            if (Session["UserRole"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            var stuAdmissions = db.StuAdmissions.Where(s => s.IsDeleted == false).ToList();
            //var classes = db.AddClasses.Where(c => c.IsDeleted == false).Select(c => c.ClassName).Distinct().ToList();

            var sections = db.StuAdmissions.Select(s => s.section).Distinct().ToList();
            var sessions = db.StuAdmissions.Select(s => s.session).Distinct().ToList();
            var classes = db.AddClasses.Select(c => new SelectListItem
            {
                Value = c.ClassId.ToString(),
                Text = c.ClassName
            }).ToList();

            ViewBag.Classes = new SelectList(classes, "Value", "Text");

            //ViewBag.Classes = classes;
            ViewBag.Sections = sections;
            ViewBag.Sessions = sessions;


            return View(stuAdmissions);

        }

        [HttpGet]
        public JsonResult GetSectionsByClass(string className)
        {
            try
            {
                var sections = db.AddSections
                    .Where(s => s.ClassName == className && s.IsDeleted == false)
                    .Select(s => new
                    {
                        SectionName = s.SectionName
                    })
                    .ToList();

                return Json(sections, JsonRequestBehavior.AllowGet);
            }
            catch (Exception )
            {
                return Json(new List<object>(), JsonRequestBehavior.AllowGet);
            }
        }


        [HttpPost]
        public JsonResult DeleteStudent(string roll_no)
        {
            var student = db.StuAdmissions.FirstOrDefault(s => s.roll_no == roll_no);
            if (student != null)
            {
                student.IsDeleted = true;
                student.ModDate = DateTime.Now;

                var loginRecord = db.Logins.FirstOrDefault(l => l.UserId.ToString() == roll_no);
                if (loginRecord != null)
                {
                    loginRecord.Del = true;
                }

                db.SaveChanges();
                return Json(new { success = true, message = "Student deleted successfully." });
            }
            return Json(new { success = false, message = "Student not found." });
        }


        public ActionResult EditStudent(string roll_no)
        {

            var student = db.StuAdmissions.FirstOrDefault(s => s.roll_no == roll_no);
            if (student == null)
            {
                return HttpNotFound("Student not found");
            }
            return View(student);

        }
        [HttpPost]
        public ActionResult EditStudent(StuAdmission model)
        {
            if (ModelState.IsValid)
            {


                var existingStudent = db.StuAdmissions.FirstOrDefault(s => s.roll_no == model.roll_no);
                if (existingStudent != null)
                {
                    // Update properties
                    existingStudent.Name = model.Name;
                    existingStudent.mobileno = model.mobileno;
                    existingStudent.DOB = model.DOB;
                    existingStudent.father_name = model.father_name;
                    existingStudent.mother_name = model.mother_name;
                    existingStudent.Gender = model.Gender;
                    existingStudent.Category = model.Category;
                    existingStudent.PhoneNo = model.PhoneNo;
                    existingStudent.Email = model.Email;
                    existingStudent.blood_group = model.blood_group;
                    existingStudent.father_occupation = model.father_occupation;
                    existingStudent.mother_occupation = model.mother_occupation;
                    existingStudent.weight = model.weight;
                    existingStudent.admission_date = model.admission_date;
                    existingStudent.caste = model.caste;
                    existingStudent.height = model.height;
                    existingStudent.Religion = model.Religion;
                    existingStudent.Nationality = model.Nationality;
                    existingStudent.Domicile = model.Domicile;
                    existingStudent.CAdd = model.CAdd;
                    existingStudent.CDist = model.CDist;
                    existingStudent.CState = model.CState;
                    existingStudent.CCity = model.CCity;
                    existingStudent.CPin = model.CPin;
                    existingStudent.PAdd = model.PAdd;
                    existingStudent.PDist = model.PDist;
                    existingStudent.PState = model.PState;
                    existingStudent.PCity = model.PCity;
                    existingStudent.PPin = model.PPin;
                    existingStudent.HRollNo = model.HRollNo;
                    existingStudent.HObtMarks = model.HObtMarks;
                    existingStudent.HBoard = model.HBoard;
                    existingStudent.HPassYear = model.HPassYear;
                    existingStudent.HPrcnt = model.HPrcnt;
                    existingStudent.HschlName = model.HschlName;
                    existingStudent.ModDate = DateTime.Now;

                    db.SaveChanges();
                    return RedirectToAction("Students");
                }
                return HttpNotFound("Student not found");
            }

            return View(model);
        }


        public ActionResult StudentDetail(string roll_no)
        {
            if (Session["UserRole"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            var student = db.StuAdmissions.FirstOrDefault(t => t.roll_no == roll_no);
            if (student == null)
            {
                return HttpNotFound("Student not found");
            }


            var studentMarks = (from marks in db.StudentMarks
                                join subjects in db.subjectmasters
                                on marks.SubjectID equals subjects.SubjectID
                                where marks.RollNumber == student.roll_no
                                orderby marks.SubjectID
                                select new StudentMarkViewModel 
                                {
                                    SubjectID = marks.SubjectID ?? 0,
                                    SubjectName = subjects.subjectname,
                                    ExamType = marks.ExamType,
                                    MaximumMarks = marks.MaximumMarks ?? 0,
                                    MarksObtained = marks.MarksObtained
                                }).ToList();

            ViewBag.StudentMarks = studentMarks; 

            var attendanceRecords = db.StuAttendances
                .Where(a => a.RollNo == student.roll_no)
                .ToList();

            ViewBag.AttendanceRecords = attendanceRecords;

            var monthlyAttendance = attendanceRecords
              .Where(a => !string.IsNullOrEmpty(a.Month)) 
          .GroupBy(a => Convert.ToInt32(a.Month))
           .OrderBy(g => g.Key) 
          .Select(g => new AttendanceSummary
       {
           Month = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(g.Key), 
           WorkingDays = g.Count(),
           Present = g.Count(a => a.Status == "P"),
           Absent = g.Count(a => a.Status == "A"),
           Leave = g.Count(a => a.Status == "L"),
           Late = g.Count(a => a.Status == "Late")
       })
       .ToList();
          
            //ViewBag.MonthlyAttendance = monthlyAttendance;
            int totalDays = attendanceRecords.Count;
            int presentDays = attendanceRecords.Count(a => a.Status == "P");
            ViewBag.TotalDays = totalDays;
            ViewBag.PresentDays = presentDays;
            ViewBag.AbsentDays = attendanceRecords.Count(a => a.Status == "A");
            ViewBag.LeaveDays = attendanceRecords.Count(a => a.Status == "L");
            ViewBag.LateDays = attendanceRecords.Count(a => a.Status == "L");

            ViewBag.AttendancePercentage = totalDays > 0 ? (presentDays * 100) / totalDays : 0;



            var feeRecords = db.FeeCollections
              .Where(f => f.roll_no == student.roll_no)
               .ToList();

            ViewBag.FeeRecords = feeRecords;

            var groupedFees = feeRecords
                .GroupBy(f => f.DueMonth)
                .Select(g => new
                {
                    Month = g.Key,
                    TotalAmount = g.Sum(f => f.Amount),
                    TotalPaid = g.Sum(f => f.TotalPay),
                    TotalDue = g.Sum(f => f.RemainingFee)
                }).ToList();

            ViewBag.GroupedFees = groupedFees;
            ViewBag.TotalFeePaid = feeRecords.Sum(f => f.TotalPay);
            ViewBag.TotalFeeDue = feeRecords.Sum(f => f.RemainingFee);
            ViewBag.TotalFeeAmount = feeRecords.Sum(f => f.Amount);



            return View(student);
        }

        public ActionResult FeeCollection()
        {
            string admissionId = Session["UserId"]?.ToString();
            if (string.IsNullOrEmpty(admissionId))
            {
                TempData["ErrorMessage"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Home");
            }

            int admissionIdInt = Convert.ToInt32(admissionId);
            var student = db.StuAdmissions.FirstOrDefault(s => s.roll_no == admissionIdInt.ToString());

            if (student != null)
            {
                ViewBag.UserName = student.Name;
                ViewBag.StudentPhoto = student.StudentPhoto;
                var classFees = db.AddTotalFees.Where(f => f.Class == student.Class && f.Deleted == false).ToList();
                var allocation = db.Allocations.FirstOrDefault(a => a.roll_no == admissionIdInt && a.Delete == false);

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

                var paymentStatuses = new Dictionary<string, bool>();
                var remainingFees = new Dictionary<string, decimal>();

                for (int i = 1; i <= 12; i++)
                {
                    string monthName = new DateTime(DateTime.Now.Year, i, 1).ToString("MMMM");

                    var feeRecord = db.FeeCollections
                        .Where(f => f.roll_no == student.roll_no.ToString() && f.DueMonth == monthName)
                        .FirstOrDefault();

                    decimal remainingFee = feeRecord != null ? feeRecord.RemainingFee : totalFee;
                    bool isPaid = remainingFee <= 0;

                    paymentStatuses[monthName] = isPaid;
                    remainingFees[monthName] = remainingFee;

                }

                // Pass data to the view
                ViewBag.TransportFee = transportFee;
                ViewBag.HostelFee = hostelFee;
                ViewBag.TuitionFee = tuitionFee;
                ViewBag.TotalFee = totalFee;
                ViewBag.PaymentStatuses = paymentStatuses;
                ViewBag.RemainingFees = remainingFees;
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult FeeCollection(decimal paidAmount, string dueMonth)
        {
            string admissionId = Session["UserId"]?.ToString();
            if (string.IsNullOrEmpty(admissionId))
            {
                TempData["ErrorMessage"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Home");
            }

            int admissionIdInt = Convert.ToInt32(admissionId);
            var student = db.StuAdmissions.FirstOrDefault(s => s.roll_no == admissionIdInt.ToString());

            if (student != null)
            {
                var existingFee = db.FeeCollections
                    .FirstOrDefault(f => f.roll_no == student.roll_no.ToString() && f.DueMonth == dueMonth);

                if (existingFee != null)
                {
                    existingFee.TotalPay += paidAmount;
                    existingFee.ModDate = DateTime.Now;

                    existingFee.RemainingFee = existingFee.Amount - existingFee.TotalPay;


                    if (existingFee.RemainingFee <= 0)
                    {
                        existingFee.Status = true;  
                    }
                }
                else
                {
                    var classFees = db.AddTotalFees.Where(f => f.Class == student.Class && f.Deleted == false).ToList();
                    var allocation = db.Allocations.FirstOrDefault(a => a.roll_no == admissionIdInt && a.Delete == false);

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

                    FeeCollection newFee = new FeeCollection
                    {
                        Type = "Online",
                        Class = student.Class,
                        Year = DateTime.Now.Year,
                        roll_no = student.roll_no.ToString(),
                        Name = student.Name,
                        Section = student.section,
                        DueMonth = dueMonth,
                        Amount = totalFee,
                        TotalPay = paidAmount,
                        Status = totalFee == paidAmount, 
                        CreateDate = DateTime.Now,
                        RemainingFee = totalFee - paidAmount 

                    };

                    db.FeeCollections.Add(newFee);
                }

                db.SaveChanges();

                TempData["SuccessMessage"] = $"Payment of {paidAmount:C} for {dueMonth} recorded successfully!";
            }

            return RedirectToAction("FeeCollection");
        }


        public ActionResult StudentProfile()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            int userId = Convert.ToInt32(Session["UserId"]);
            var student = db.StuAdmissions.FirstOrDefault(s => s.roll_no == userId.ToString());

            if (student == null)
            {
                ViewBag.Message = "Student details not found.";
                return View();
            }
            ViewBag.UserName = student.Name;
            ViewBag.StudentPhoto = student.StudentPhoto;
            return View(student);
        }


        public ActionResult Syllabus()
        {
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "Student")
            {
                return RedirectToAction("Login", "Home");
            }

            int userId = Convert.ToInt32(Session["UserId"]);
            var student = db.StuAdmissions.FirstOrDefault(s => s.roll_no == userId.ToString());

            if (student == null)
            {
                return RedirectToAction("Login", "Home");
            }
            ViewBag.UserName = student.Name;
            ViewBag.StudentPhoto = student.StudentPhoto;
            var syllabusList = db.Syllabus
                .Where(s => s.Class == student.Class && !s.IsDeleted)
                .Select(s => new SyllabusViewModel
                {
                    SyllabusID = s.SyllabusID,
                    BookName = s.BookName,
                    AuthorName = s.AuthorName,
                    UploadedFile = s.UploadedFile,
                    CreateDate = s.CreateDate,
                    SubjectName = db.subjectmasters
                        .Where(sub => sub.SubjectID == s.SubjectID)
                        .Select(sub => sub.subjectname)
                        .FirstOrDefault()
                })
                .ToList();

            return View(syllabusList);
        }


        public ActionResult Assignment(string subject = null)
        {
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "Student")
            {
                return RedirectToAction("Login", "Home");
            }

            int userId = Convert.ToInt32(Session["UserId"]);
            var student = db.StuAdmissions.FirstOrDefault(s => s.roll_no == userId.ToString());

            if (student == null)
            {
                return RedirectToAction("Login", "Home");
            }
            ViewBag.UserName = student.Name;
            ViewBag.StudentPhoto = student.StudentPhoto;
            var studentSubjects = db.subjectmasters
                                    .Where(s => s.Class == student.Class)
                                    .Select(s => new { s.SubjectID, s.subjectname })
                                    .ToList();

            ViewBag.StudentSubjects = studentSubjects.Select(s => s.subjectname).ToList();

            var subjectIds = studentSubjects.Select(s => s.SubjectID.ToString()).ToList();

            var assignments = db.Assignments
                        .Where(a => subjectIds.Contains(a.Subject) && a.Class == student.Class.ToString())
                        .AsQueryable();

            var assignmentsList = assignments.ToList();

            if (!string.IsNullOrEmpty(subject))
            {
                var selectedSubject = studentSubjects.FirstOrDefault(s => s.subjectname == subject);

                if (selectedSubject != null)
                {
                    assignmentsList = assignmentsList.Where(a => a.Subject == selectedSubject.SubjectID.ToString()).ToList();
                }
            }

            var assignmentViewModels = assignmentsList.Select(a => new AssignmentViewModel
            {
                AssignmentId = a.AssignmentId,
                Tittle = a.Tittle,
                Type = a.Type,
                Document = a.Document,
                CreateDate = a.CreateDate,
                UploadDate = a.UploadDate,
                Subject = a.Subject,
                StuAssignmentId = db.StuAssignments
                                    .Where(sa => sa.AssignmentId == a.AssignmentId && sa.Roll_no == userId.ToString())
                                    .Select(sa => sa.StuAssignmentId)
                                    .FirstOrDefault(),
                Doc1 = db.StuAssignments
                            .Where(sa => sa.AssignmentId == a.AssignmentId && sa.Roll_no == userId.ToString())
                            .Select(sa => sa.Doc1)
                            .FirstOrDefault(),
                Doc2 = db.StuAssignments
                            .Where(sa => sa.AssignmentId == a.AssignmentId && sa.Roll_no == userId.ToString())
                            .Select(sa => sa.Doc2)
                            .FirstOrDefault(),
                Doc3 = db.StuAssignments
                            .Where(sa => sa.AssignmentId == a.AssignmentId && sa.Roll_no == userId.ToString())
                            .Select(sa => sa.Doc3)
                            .FirstOrDefault()
            }).ToList();


            return View(assignmentViewModels);
        }

        [HttpPost]
        public ActionResult UploadAssignment(HttpPostedFileBase file, int AssignmentId)
        {
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "Student")
            {
                return RedirectToAction("Login", "Home");
            }

            int userId = Convert.ToInt32(Session["UserId"]);
            var student = db.StuAdmissions.FirstOrDefault(s => s.roll_no == userId.ToString());

            if (student == null)
            {
                return RedirectToAction("Login", "Home");
            }

            if (file != null && file.ContentLength > 0)
            {
                string fileName = Path.GetFileNameWithoutExtension(file.FileName);
                string extension = Path.GetExtension(file.FileName);
                string newFileName = $"{fileName}{extension}";
                string filePath = Path.Combine(Server.MapPath("~/UploadedFiles/"), newFileName);

                file.SaveAs(filePath);

                var assignment = db.Assignments.FirstOrDefault(a => a.AssignmentId == AssignmentId);
                if (assignment == null)
                {
                    TempData["ErrorMessage"] = "Invalid Assignment.";
                    return RedirectToAction("Assignment");
                }

                bool isMultiSubmit = assignment.MultiSubmit ?? false; // Null check

                int teacherId = db.Assignments.Where(a => a.AssignmentId == AssignmentId)
                                              .Select(a => a.TeacherId)
                                              .FirstOrDefault() ?? 0;

                string subjectId = db.Assignments.Where(a => a.AssignmentId == AssignmentId)
                                                 .Select(a => a.Subject)
                                                 .FirstOrDefault();

                var existingAssignment = db.StuAssignments
                                            .FirstOrDefault(a => a.Roll_no == student.roll_no
                                                             && a.AssignmentId == AssignmentId
                                                             && a.Name == student.Name
                                                             && a.TeacherId == teacherId
                                                             && a.SubjectId == subjectId);

                if (existingAssignment != null)
                {
                    if (isMultiSubmit)
                    {
                        if (existingAssignment.Doc1 == null)
                        {
                            existingAssignment.Doc1 = newFileName;
                        }
                        else if (existingAssignment.Doc2 == null)
                        {
                            existingAssignment.Doc2 = newFileName;
                        }
                        else if (existingAssignment.Doc3 == null)
                        {
                            existingAssignment.Doc3 = newFileName;
                        }
                        else
                        {
                            TempData["ErrorMessage"] = "All document slots are already filled for this assignment.";
                            return RedirectToAction("Assignment");
                        }

                        existingAssignment.ModDate = DateTime.Now;
                        db.SaveChanges();

                        TempData["SuccessMessage"] = "Assignment updated successfully!";
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "You can only submit this assignment once.";
                        return RedirectToAction("Assignment");
                    }
                }
                else
                {
                    StuAssignment stuAssignment = new StuAssignment
                    {
                        AssignmentId = AssignmentId,
                        Roll_no = student.roll_no,
                        Name = student.Name,
                        Class = student.Class,
                        Section = student.section,
                        Session = student.session,
                        TeacherId = teacherId,
                        SubjectId = subjectId,
                        Doc1 = newFileName,
                        UploadDate = DateTime.Now,
                        ModDate = DateTime.Now
                    };

                    db.StuAssignments.Add(stuAssignment);
                    db.SaveChanges();

                    TempData["SuccessMessage"] = "Assignment uploaded successfully!";
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Please select a file to upload.";
            }

            return RedirectToAction("Assignment");
        }


        public ActionResult TimeTable()
        {
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "Student")
            {
                return RedirectToAction("Login", "Home");
            }

            int userId = Convert.ToInt32(Session["UserId"]);
            var student = db.StuAdmissions.FirstOrDefault(s => s.roll_no == userId.ToString());

            if (student == null)
            {
                return RedirectToAction("Login", "Home");
            }
            ViewBag.UserName = student.Name;
            ViewBag.StudentPhoto = student.StudentPhoto;
            var rawTimetable = db.TimeTables
     .Where(t => t.ClassId == student.Class && t.Section == student.section)
     .AsEnumerable()  
     .Join(
         db.subjectmasters,  
         t =>
         {
             int subjectId = 0;
             if (int.TryParse(t.SubjectId, out subjectId))
             {
                 return subjectId; 
             }
             return 0; 
         },
         s => s.SubjectID,  
         (t, s) => new      
         {
             ClassName = t.ClassId,
             Section = t.Section,
             Day = t.Day,
             Subject = s.subjectname,  
             Teacher = t.TeacherId,
             StartTime = t.StartTime,
             EndTime = t.EndTime
         })
     .ToList();


            var timetable = rawTimetable.Select(t => new TimetableViewModel
            {
                ClassName = t.ClassName,
                Section = t.Section,
                Day = t.Day,
                Subject = t.Subject, 
                Teacher = t.Teacher,
                StartTime = t.StartTime.HasValue ? t.StartTime.Value.ToString("HH:mm") : "",
                EndTime = t.EndTime.HasValue ? t.EndTime.Value.ToString("HH:mm") : ""
            }).ToList();

            return View(timetable);
        }


        public ActionResult Attendance(int? month, int? year)
        {
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "Student")
            {
                return RedirectToAction("Login", "Home");
            }

            int userId = Convert.ToInt32(Session["UserId"]);
            var student = db.StuAdmissions.FirstOrDefault(s => s.roll_no == userId.ToString());

            if (student == null)
            {
                return RedirectToAction("Login", "Home");
            }
            ViewBag.UserName = student.Name;
            ViewBag.StudentPhoto = student.StudentPhoto;
            // Default to current month and year if not provided
            int selectedMonth = month ?? DateTime.Now.Month;
            int selectedYear = year ?? DateTime.Now.Year;

            var attendanceList = db.StuAttendances
                .Where(a => a.RollNo == student.roll_no && a.Month == selectedMonth.ToString() && a.Year == selectedYear.ToString())
                .ToList();

            ViewBag.SelectedMonth = selectedMonth;
            ViewBag.SelectedYear = selectedYear;

            return View(attendanceList);
        }

        public ActionResult Library()
        {
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "Student")
            {
                return RedirectToAction("Login", "Home");
            }

            int userId = Convert.ToInt32(Session["UserId"]);
            var student = db.StuAdmissions.FirstOrDefault(s => s.roll_no == userId.ToString());

            if (student == null)
            {
                return RedirectToAction("Login", "Home");
            }

            ViewBag.UserName = student.Name;
            ViewBag.StudentPhoto = student.StudentPhoto;

            var issuedBooks = db.BookIssues
                .Where(b => b.RollNo == student.roll_no) 
                .ToList();

            var model = issuedBooks.Select(x => new BookIssue
            {
                RollNo = x.RollNo,
                Book_Id = x.Book_Id,
                Name = db.Libraries.Where(l => l.BookId == x.Book_Id).Select(l => l.Name).FirstOrDefault(), // Fetch Book Name from Library
                Issue_Date = x.Issue_Date,
                Due_Date = x.Due_Date,
                ModDate = x.ModDate,
                Is_Returned = x.Is_Returned
            }).ToList();

            return View(model);
        }
        public ActionResult AddTimeTable()
        {
            return View();
        }

        public ActionResult AcademicPerformance(int StudentClass)
        {
            var subjects = db.subjectmasters
                  .Where(s => s.Class == StudentClass.ToString())
                  .Select(s => new
                  {
                      s.SubjectID,
                      s.subjectname
                  })
                  .ToList();

            if (!subjects.Any())
            {
                return Json(new { message = "No subjects found for this class." }, JsonRequestBehavior.AllowGet);
            }

            return Json(subjects, JsonRequestBehavior.AllowGet);

        }


        public JsonResult GetMarks(int studentId, int subjectId)
        {
            var marks = (from m in db.StudentMarks
                         join s in db.subjectmasters on m.SubjectID equals s.SubjectID
                         where m.RollNumber == studentId.ToString() && m.SubjectID == subjectId
                         select new
                         {
                             s.subjectname,
                             m.ExamType,
                             m.MaximumMarks,
                             m.MarksObtained
                         }).ToList();

            return Json(marks, JsonRequestBehavior.AllowGet);
        }

        public ActionResult stuLeaveRequest()
        {
            int studentId = Convert.ToInt32(Session["UserId"]);
            var student = db.StuAdmissions.FirstOrDefault(s => s.roll_no == studentId.ToString());

            if (student == null)
            {
                TempData["ErrorMessage"] = "Student details not found.";
                return RedirectToAction("Dashboard", "Student");
            }

            ViewBag.StudentName = student.Name;
            ViewBag.MobileNo = student.mobileno;
            ViewBag.Class = student.Class;
            ViewBag.Section = student.section;
            ViewBag.RollNo = student.roll_no;

            return View();
        }


        [HttpPost]
        public ActionResult stuLeaveRequest(HttpPostedFileBase FileUpload, string LeaveType, DateTime StartDate, DateTime EndDate, string Reason)
        {
            int studentId = Convert.ToInt32(Session["UserId"]);
            var student = db.StuAdmissions.FirstOrDefault(s => s.roll_no == studentId.ToString());

            if (student == null)
            {
                TempData["ErrorMessage"] = "Student details not found.";
                return RedirectToAction("Dashboard", "Student");
            }

            StuLeave leave = new StuLeave
            {
                //StudentId = student.LibraryId,
                StudentName = student.Name,
                MobileNo = student.mobileno,
                Class = student.Class,
                Section = student.section,
                RollNo = student.roll_no,
                LeaveType = LeaveType,
                StartDate = StartDate,
                EndDate = EndDate,
                Days = (EndDate - StartDate).Days + 1,
                Reason = Reason,
                Status = "Pending",
                RequestDate = DateTime.Now,
                CreateDate = DateTime.Now,
                del = false
            };

            if (FileUpload != null && FileUpload.ContentLength > 0)
            {
                string fileName = Path.GetFileName(FileUpload.FileName);
                string filePath = Path.Combine(Server.MapPath("~/Upload/LeaveDocuments"), fileName);
                FileUpload.SaveAs(filePath);

                leave.DocPath = "/Upload/LeaveDocuments/" + fileName;
                leave.HasAttachment = true;
            }

            db.StuLeaves.Add(leave);
            db.SaveChanges();

            TempData["SuccessMessage"] = "Leave request submitted successfully.";
            return RedirectToAction("stuLeaveRequest");
        }


        public ActionResult StudentLeaveStatus()
        {
            if (Session["UserId"] == null)
            {
                TempData["ErrorMessage"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Account");
            }

            int studentId = Convert.ToInt32(Session["UserId"]);
            if (!int.TryParse(Session["UserId"].ToString(), out studentId))
            {
                TempData["ErrorMessage"] = "Invalid session data. Please log in again.";
                return RedirectToAction("Login", "Account");
            }

            
            var student = db.StuAdmissions.FirstOrDefault(s => s.roll_no == studentId.ToString());
            if (student == null)
            {
                TempData["ErrorMessage"] = "Student details not found.";
                return RedirectToAction("Dashboard", "Student");
            }

            DateTime last15Days = DateTime.Now.AddDays(-15);
            DateTime last30Days = DateTime.Now.AddDays(-30);
            DateTime currentDate = DateTime.Now;

            // *Auto-delete expired leave requests*
            var expiredLeaves = db.StuLeaves.Where(l =>
                (l.Status == "Pending" && l.RequestDate <= last30Days) ||
                ((l.Status == "Approved" || l.Status == "Denied") && l.RequestDate <= last15Days)
            ).ToList();

            if (expiredLeaves.Any())
            {
                db.StuLeaves.RemoveRange(expiredLeaves);
                db.SaveChanges();
            }

            var leaveRequests = db.StuLeaves
        .Where(l => l.RollNo == student.roll_no &&
                    new[] { "Approved", "Pending", "Denied" }.Contains(l.Status) &&  
                    l.StartDate >= last15Days &&
                    l.del == false)  
        .OrderByDescending(l => l.StartDate)
        .ToList();

            if (leaveRequests.Count == 0)
            {
                TempData["InfoMessage"] = "No leave requests found in the last 10 days.";
            }

            return View(leaveRequests);
        }
    }
}