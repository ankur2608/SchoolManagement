using School_Management.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.Remoting;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using static System.Web.Razor.Parser.SyntaxConstants;

namespace School_Management.Controllers
{
    public class TimeTableController : Controller
    {
        // GET: TimeTable

        private SchoolManagementEntities db = new SchoolManagementEntities();

        public ActionResult DefinePeriod()
        {
            var periods = db.PeriodTimeSettings.ToList();
            return View(periods);
        }




        [HttpPost]
        public ActionResult SavePeriodTime(List<int> Period, List<string> Time)
        {
            if (Period != null && Time != null && Period.Count == Time.Count)
            {
                string timePattern = @"^([1-9]|1[0-2]):[0-5][0-9] (AM|PM) - ([1-9]|1[0-2]):[0-5][0-9] (AM|PM)$";
                Regex regex = new Regex(timePattern);

                for (int i = 0; i < Period.Count; i++)
                {
                    int periodNumber = Period[i];
                    string timeSlot = Time[i];

                    if (!regex.IsMatch(timeSlot))
                    {
                        TempData["ErrorMessage"] = "Invalid time format! Please enter in '7:00 AM - 8:00 AM' format.";
                        return RedirectToAction("DefinePeriod");
                    }

                    var existingPeriod = db.PeriodTimeSettings.FirstOrDefault(p => p.Period == periodNumber);

                    if (existingPeriod != null)
                    {
                        existingPeriod.ModDate = DateTime.Now;
                        existingPeriod.Time = timeSlot;
                        db.Entry(existingPeriod).State = System.Data.Entity.EntityState.Modified;
                    }
                    else
                    {

                        db.PeriodTimeSettings.Add(new PeriodTimeSetting
                        {
                            CreateDate = DateTime.Now,
                            Period = periodNumber,
                            Time = timeSlot
                        });
                    }
                }

                db.SaveChanges();
                TempData["SuccessMessage"] = "Period times saved successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Invalid data submitted!";
            }

            return RedirectToAction("DefinePeriod");
        }




        [HttpPost]
        public JsonResult GetSectionsByClassId1(string classId)
        {
            // classId is actually class name, not the numeric ID
            var classObj = db.AddClasses.FirstOrDefault(c => c.ClassName.Trim() == classId.Trim() && c.IsDeleted == false);

            if (classObj == null)
            {
                return Json(new { error = "Class not found." });
            }

            var sections = db.AddSections
                .Where(s => s.ClassId == classObj.ClassId && s.IsDeleted == false)
                .Select(s => new { s.SectionId, s.SectionName })
                .ToList();

            return Json(sections);
        }


        [HttpPost]
        public JsonResult GetTeachersByClassId(string classId)
        {
            if (string.IsNullOrWhiteSpace(classId))
            {
                return Json(new { message = "Class name is missing" });
            }

            string className = classId.Trim();

            var teachers = db.TeacherAssignments
                .Where(t => t.Class.Trim() == className && t.is_subjecttchr == true)
                .Select(t => new
                {
                    TeacherId = t.Tid,
                    TeacherName = t.T_name,
                    SubjectId = t.SubjectID,
                    SubjectName = db.subjectmasters
                                    .Where(s => s.SubjectID == t.SubjectID && s.Class.Trim() == className)
                                    .Select(s => s.subjectname)
                                    .FirstOrDefault(),
                    SubjectType = db.subjectmasters
                                    .Where(s => s.SubjectID == t.SubjectID && s.Class.Trim() == className)
                                    .Select(s => s.ptype)
                                    .FirstOrDefault()
                })
                .Where(t => t.SubjectName != null)
                .ToList();

            return Json(teachers);
        }



        public ActionResult AddTimeTable()
        {
            ViewBag.ClassList = new SelectList(
                db.AddClasses.Where(c => c.IsDeleted == false),
                "ClassId",
                "ClassName"
            );

            var periodTimes = db.PeriodTimeSettings.ToList();
            var periodTimeData = periodTimes.ToDictionary(
                p => p.Period,
                p => p.Time.Split('-').Select(t => t.Trim()).ToList()
            );
            ViewBag.PeriodTimes = periodTimeData;

            ViewBag.TeachersBySubject = new Dictionary<int, List<SelectListItem>>();

            return View();
        }


        //[HttpPost]
        //public ActionResult AddTimeTable(FormCollection form)
        //{
        //    try
        //    {
        //        var classId = int.Parse(form["ClassId"]);
        //        var sectionName = form["SectionName"];
        //        var day = form["Day"];
        //        var periodData = new List<TimeTable>();

        //        var className = db.AddClasses
        //                          .Where(c => c.ClassId == classId)
        //                          .Select(c => c.ClassName)
        //                          .FirstOrDefault();

        //        System.Diagnostics.Debug.WriteLine("Section Name: " + sectionName);

        //       for (int i = 1; i <= 15; i++)
        //        {
        //            var startTime = form["StartTime_" + i];
        //            var endTime = form["EndTime_" + i];
        //            var teacherId = form["Teacher_" + i];

        //            int teacherIdParsed = string.IsNullOrEmpty(teacherId) ? 0 : int.Parse(teacherId);

        //            var teacherSubjectId = teacherIdParsed != 0 ?
        //                                    db.TeacherAssignments
        //                                       .Where(t => t.Tid == teacherIdParsed)
        //                                       .Select(t => t.SubjectID)
        //                                       .FirstOrDefault() : (int?)null;

        //            if (!string.IsNullOrEmpty(teacherId))
        //            {
        //                // Determine the current session dynamically
        //                var currentYear = DateTime.Now.Year;
        //                var currentMonth = DateTime.Now.Month;

        //                // If the current month is April or later, it's the current year to the next year session
        //                var currentSession = currentMonth >= 4
        //                    ? $"{currentYear}-{currentYear + 1}"
        //                    : $"{currentYear - 1}-{currentYear}";
        //                var timeTable = new TimeTable
        //                {
        //                    ClassId = classId.ToString(), // Yahan classId ko className se replace kar rahe hain
        //                    Section = sectionName,
        //                    Day = day,
        //                    Period = i,
        //                    StartTime = DateTime.Parse(startTime),
        //                    EndTime = DateTime.Parse(endTime),
        //                    TeacherId = teacherId,
        //                    SubjectId = teacherSubjectId.ToString(),
        //                    Session = currentSession,
        //                    CreateDate = DateTime.Now
        //                };

        //                periodData.Add(timeTable);
        //            }
        //        }



        //        if (periodData.Count > 0)
        //        {
        //            db.TimeTables.AddRange(periodData);
        //            db.SaveChanges();
        //            TempData["SuccessMessage"] = "Timetable saved successfully!";
        //        }
        //        else
        //        {
        //            TempData["ErrorMessage"] = "No timetable data to save!";
        //        }

        //        return RedirectToAction("AddTimeTable");
        //    }
        //    catch (Exception ex)
        //    {
        //        TempData["ErrorMessage"] = "Error while saving the timetable: " + ex.Message;
        //        return RedirectToAction("AddTimeTable");
        //    }
        //}




        [HttpPost]
        public JsonResult AddTimeTable(FormCollection form)
        {
            try
            {
                var classId = int.Parse(form["ClassId"]);
                var sectionName = form["SectionName"];
                var day = form["Day"];
                var periodData = new List<TimeTable>();

                var className = db.AddClasses
                                  .Where(c => c.ClassId == classId)
                                  .Select(c => c.ClassName)
                                  .FirstOrDefault();

                var currentYear = DateTime.Now.Year;
                var currentMonth = DateTime.Now.Month;
                var currentSession = currentMonth >= 4
                    ? $"{currentYear}-{currentYear + 1}"
                    : $"{currentYear - 1}-{currentYear}";

                for (int i = 1; i <= 15; i++)
                {
                    var startTimeStr = form["StartTime_" + i];
                    var endTimeStr = form["EndTime_" + i];
                    var teacherIdStr = form["Teacher_" + i];

                    if (!string.IsNullOrEmpty(teacherIdStr))
                    {
                        var startTime = DateTime.Parse(startTimeStr);
                        var endTime = DateTime.Parse(endTimeStr);
                        int teacherId = int.Parse(teacherIdStr);

                        // ✅ Conflict check based on period number
                        var conflict = db.TimeTables.Any(t =>
                            t.TeacherId == teacherIdStr &&
                            t.Day == day &&
                            t.Session == currentSession &&
                            t.Period == i &&
                            !(t.ClassId == classId.ToString() && t.Section == sectionName)
                        );

                        if (conflict)
                        {
                            var teacherName = db.TeacherAssignments
                                .Where(t => t.Tid == teacherId)
                                .Select(t => t.T_name)
                                .FirstOrDefault();

                            return Json(new
                            {
                                success = false,
                                message = $"❌ Conflict: Teacher {teacherName} is already assigned to Period {i} on {day} in another class."
                            });
                        }

                        var teacherSubjectId = db.TeacherAssignments
                            .Where(t => t.Tid == teacherId)
                            .Select(t => t.SubjectID)
                            .FirstOrDefault();

                        periodData.Add(new TimeTable
                        {
                            ClassId = className,
                            Section = sectionName,
                            Day = day,
                            Period = i,
                            StartTime = startTime,
                            EndTime = endTime,
                            TeacherId = teacherIdStr,
                            SubjectId = teacherSubjectId?.ToString(),
                            Session = currentSession,
                            CreateDate = DateTime.Now
                        });
                    }

                }

                if (periodData.Count > 0)
                {
                    db.TimeTables.AddRange(periodData);
                    db.SaveChanges();
                    return Json(new { success = true, message = "✅ Timetable saved successfully!" });
                }
                else
                {
                    return Json(new { success = false, message = "⚠️ No timetable data to save!" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "❌ Error: " + ex.Message });
            }
        }

        [HttpPost]

        public JsonResult GetSectionsByClassId2(int classId)
        {
            var sections = db.AddSections
                .Where(s => s.ClassId == classId && s.IsDeleted == false)
                .Select(s => new { s.SectionId, s.SectionName })
                .ToList();

            return Json(sections);
        }

        public ActionResult TeacherAssign()
        {
            var teachers = db.TchngStfDetails
     .Where(t => t.type == "Teacher")  // Filter by type "Teacher"
     .Select(t => new SelectListItem
     {
         Value = t.idKey.ToString(),
         Text = t.name
     })
     .ToList();


            ViewData["TeacherList"] = teachers;

            ViewBag.ClassList = new SelectList(
                db.AddClasses.Where(c => !c.IsDeleted == true),
                "ClassId",
                "ClassName"
            );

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

            var sectionDetail = db.AddSections.FirstOrDefault(sec => sec.SectionId.ToString() == Section);
            string sectionName = sectionDetail != null ? sectionDetail.SectionName : null;

            if (teacher == null || subject == null || classDetail == null || sectionDetail == null)
            {
                TempData["ErrorMessage"] = "Invalid selection for teacher, class, subject, or section.";
                return RedirectToAction("TeacherAssign");
            }

            string className = classDetail.ClassName;
            DateTime assignedDate = DateTime.Now;

            var existingAssignment = db.TeacherAssignments
                .FirstOrDefault(ta => ta.Tid == TeacherId && ta.Class == className && ta.section == sectionName && ta.SubjectID == SubjectId);

            if (existingAssignment != null)
            {
                TempData["ErrorMessage"] = "This teacher is already assigned to this class, section, and subject.";
                return RedirectToAction("TeacherAssign");
            }

            if (assignAsClassTeacher)
            {
                var existingClassTeacher = db.TeacherAssignments
                    .FirstOrDefault(ta => ta.Class == className && ta.section == sectionName && ta.is_classteacher);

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
                section = sectionName,
                is_classteacher = assignAsClassTeacher,
                is_subjecttchr = true,
                is_sbstitute = false,
                assigned_date = assignedDate,
                CreateDate = DateTime.Now
            };

            db.TeacherAssignments.Add(teacherAssignment);
            db.SaveChanges();

            TempData["SuccessMessage"] = "Teacher assigned successfully.";
            return RedirectToAction("TeacherAssign");
        }


        public ActionResult TeacherSetting()
        {
            using (var db = new SchoolManagementEntities())
            {
                var teachers = db.TchngStfDetails.ToList();

                return View(teachers);
            }
        }


        [HttpPost]
        public ActionResult SaveTeacherSettings(List<TchngStfDetail> Model)
        {
            if (Model == null)
            {
                TempData["ErrorMessage"] = "No data received!";
                return RedirectToAction("TeacherSetting");
            }

            using (var db = new SchoolManagementEntities())
            {
                foreach (var teacher in Model)
                {
                    var existingTeacher = db.TchngStfDetails.FirstOrDefault(t => t.idKey == teacher.idKey);
                    if (existingTeacher != null)
                    {
                        existingTeacher.CanSubstitute = teacher.CanSubstitute;
                        db.Entry(existingTeacher).State = System.Data.Entity.EntityState.Modified;
                    }
                }
                db.SaveChanges();
            }
            TempData["SuccessMessage"] = "Teacher settings updated successfully!";
            return RedirectToAction("TeacherSetting");
        }


        public ActionResult ReplaceTeacher()
        {
            ViewBag.TeachersList = new SelectList(
                db.TeacherAssignments
                  .Select(t => new { Tid = t.Tid, T_name = t.T_name })
                  .Distinct()
                  .ToList(),
                "Tid", "T_name");

            return View();
        }

        public JsonResult GetTeacherSubjects(int teacherId)
        {
            var subjects = (from t in db.TimeTables
                            join s in db.subjectmasters on t.SubjectId equals s.SubjectID.ToString()
                            where t.TeacherId == teacherId.ToString()
                            select new
                            {
                                t.ClassId,
                                t.Section,
                                SubjectName = s.subjectname,
                                PType = s.ptype,
                                t.Period,
                                IsAssigned = db.TimeTables.Any(tt => tt.SubjectId == t.SubjectId && tt.TeacherId == teacherId.ToString())
                            }).ToList();

            return Json(subjects, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public JsonResult ReplaceTeacher(int selectedTeacher, int replaceTeacher, List<int> subjectIds)
        {
            try
            {
                var newTeacher = db.TchngStfDetails.FirstOrDefault(t => t.idKey == replaceTeacher);
                if (newTeacher == null)
                {
                    return Json(new { success = false, message = "Replacement teacher not found!" });
                }

                string newTeacherName = newTeacher.name;

                var assignmentUpdates = db.TeacherAssignments
                                          .Where(t => t.Tid == selectedTeacher)
                                          .ToList();

                Debug.WriteLine($"Total assignments found for teacher {selectedTeacher}: {assignmentUpdates.Count}");

                foreach (var assign in assignmentUpdates)
                {
                    assign.Tid = replaceTeacher;
                    assign.T_name = newTeacherName;
                    assign.ModDate = DateTime.Now;
                    db.Entry(assign).State = EntityState.Modified;
                }

                var timeTableUpdates = db.TimeTables
                                          .Where(t => t.TeacherId == selectedTeacher.ToString())
                                          .ToList();

                Debug.WriteLine($"Total TimeTable records found for teacher {selectedTeacher}: {timeTableUpdates.Count}");

                foreach (var schedule in timeTableUpdates)
                {
                    schedule.TeacherId = replaceTeacher.ToString();
                    schedule.ModDate = DateTime.Now;
                    db.Entry(schedule).State = EntityState.Modified;
                }

                int affectedRows = db.SaveChanges();
                if (affectedRows == 0)
                {
                    return Json(new { success = false, message = "No changes detected. Check data consistency." });
                }

                return Json(new { success = true, message = "Teacher replaced successfully!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }


        public ActionResult DefineResource()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DefineResource(DefineResource model)
        {
            if (ModelState.IsValid)
            {
                var existingResource = db.DefineResources.FirstOrDefault(r => r.Resource == model.Resource);

                if (existingResource != null)
                {
                    TempData["ErrorMessage"] = "This resource is already added!";
                    return View("DefineResource", model);
                }

                model.Del = false;
                model.CreateDate = DateTime.Now;

                db.DefineResources.Add(model);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Resource saved successfully!";
                return RedirectToAction("DefineResource");
            }

            TempData["ErrorMessage"] = "Failed to save resource. Please try again.";
            return View("DefineResource", model);
        }



        public JsonResult GetResources()
        {
            var resources = db.DefineResources
                .Where(r => r.Del != true)
                .Select(r => new
                {
                    Id = r.Id,
                    Resource = r.Resource,
                    Del = r.Del
                }).ToList();

            return Json(resources, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public JsonResult DeleteResource(int id)
        {
            var resource = db.DefineResources.FirstOrDefault(r => r.Id == id);
            if (resource != null)
            {
                resource.Del = true;
                resource.ModDate = DateTime.Now;
                db.SaveChanges();

                return Json(new { success = true, message = "Resource deleted successfully!" });
            }
            return Json(new { success = false, message = "Resource not found!" });
        }



        public JsonResult GetSubjectsByClassAndResource(int classId, int resourceId)
        {
            using (var db = new SchoolManagementEntities())
            {
                var className = db.AddClasses
                                  .Where(c => c.ClassId == classId && (c.IsDeleted == false || c.IsDeleted == null))
                                  .Select(c => c.ClassName)
                                  .FirstOrDefault();

                if (className != null)
                {
                    var subjects = (from t in db.TimeTables
                                    join s in db.subjectmasters on t.SubjectId equals s.SubjectID.ToString()
                                    where t.ClassId == className
                                    select new
                                    {
                                        t.ClassId,
                                        ClassName = className,
                                        SubjectName = s.subjectname,
                                        Ptype = s.ptype,
                                        t.Period
                                    }).ToList();

                    return Json(subjects, JsonRequestBehavior.AllowGet);
                }

                return Json(new List<object>(), JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult RelateResourceToSub()
        {
            using (var db = new SchoolManagementEntities())
            {
                var classList = db.AddClasses
                                  .Where(c => c.IsDeleted == false || c.IsDeleted == null)
                                  .Select(c => new { c.ClassId, c.ClassName })
                                  .ToList();

                var resourceList = db.DefineResources
                                     .Where(r => r.Del == false)
                                     .Select(r => new { r.Id, r.Resource })
                                     .ToList();

                ViewBag.ClassList = new SelectList(classList, "ClassId", "ClassName");
                ViewBag.ResourceList = new SelectList(resourceList, "Id", "Resource");
            }

            return View();
        }


        public ActionResult TimeTableDetail()
        {
            using (var db = new SchoolManagementEntities())
            {
                var classList = db.AddClasses
                                  .Where(c => c.IsDeleted == false || c.IsDeleted == null)
                                  .Select(c => new { c.ClassId, c.ClassName })
                                  .ToList();
                ViewBag.ClassList = new SelectList(classList, "ClassId", "ClassName");
            }
            return View();
        }

        public JsonResult GetTimeTableData(string classId, string day)
        {
            using (var db = new SchoolManagementEntities())
            {
                var timeTables = db.TimeTables.ToList();
                var subjects = db.subjectmasters.ToList();
                var teachers = db.TchngStfDetails.ToList();

                var query = (from t in timeTables
                             join s in subjects on t.SubjectId.ToString() equals s.SubjectID.ToString()
                             join teacher in teachers on t.TeacherId equals teacher.idKey.ToString()
                             where (string.IsNullOrEmpty(classId) || t.ClassId == classId)
                             where (string.IsNullOrEmpty(day) || t.Day == day)
                             select new
                             {
                                 ClassId = t.ClassId,
                                 ClassName = t.ClassId,
                                 Section = t.Section,
                                 SubjectName = s.subjectname,
                                 PType = s.ptype,
                                 TeacherName = teacher.name,
                                 Period = t.Period,
                                 Day = t.Day,
                                 StartTime = t.StartTime.HasValue ? t.StartTime.Value.ToString("hh:mm tt") : "",
                                 EndTime = t.EndTime.HasValue ? t.EndTime.Value.ToString("hh:mm tt") : ""
                             }).ToList();

                return Json(query, JsonRequestBehavior.AllowGet);
            }
        }


        public ActionResult ParallelAllocation()
        {
            using (var db = new SchoolManagementEntities())
            {
                var classList = db.AddClasses
                                  .Where(c => c.IsDeleted == false || c.IsDeleted == null)
                                  .Select(c => new { c.ClassId, c.ClassName })
                                  .ToList();
                ViewBag.ClassList = new SelectList(classList, "ClassId", "ClassName");
            }
            return View();
        }

        public JsonResult GetSubjectsByClass1(int classId)
        {
            using (var db = new SchoolManagementEntities())
            {
                var className = db.AddClasses
                                  .Where(c => c.ClassId == classId && (c.IsDeleted == false || c.IsDeleted == null))
                                  .Select(c => c.ClassName)
                                  .FirstOrDefault();

                if (className != null)
                {
                    var subjects = (from t in db.TimeTables
                                    join s in db.subjectmasters on t.SubjectId equals s.SubjectID.ToString()
                                    join teacher in db.TchngStfDetails on t.TeacherId equals teacher.idKey.ToString()
                                    where t.ClassId == className
                                    select new
                                    {
                                        t.ClassId,
                                        ClassName = className,
                                        SubjectName = s.subjectname,
                                        Ptype = s.ptype,
                                        t.Period,
                                        TeacherName = teacher.name
                                    }).ToList();

                    return Json(subjects, JsonRequestBehavior.AllowGet);
                }

                return Json(new List<object>(), JsonRequestBehavior.AllowGet);
            }
        }



        public ActionResult AddWing()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddWing(AddWing model)
        {
            if (ModelState.IsValid)
            {
                var existingResource = db.AddWings.FirstOrDefault(r => r.WingName == model.WingName);

                if (existingResource != null)
                {
                    TempData["ErrorMessage"] = "This wing is already added!";
                    return View("AddWing", model);
                }

                model.Del = false;
                model.CreateDate = DateTime.Now;

                db.AddWings.Add(model);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Wing saved successfully!";
                return RedirectToAction("AddWing");
            }

            TempData["ErrorMessage"] = "Failed to save wing. Please try again.";
            return View("AddWing", model);
        }


        public JsonResult Getwing()
        {
            var resources = db.AddWings
                .Where(r => r.Del != true)
                .Select(r => new
                {
                    Id = r.Id,
                    Resource = r.WingName,
                    Del = r.Del
                }).ToList();

            return Json(resources, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public JsonResult Deletewing(int id)
        {
            var resource = db.AddWings.FirstOrDefault(r => r.Id == id);
            if (resource != null)
            {
                resource.Del = true;
                resource.moddate = DateTime.Now;
                db.SaveChanges();

                return Json(new { success = true, message = "wing deleted successfully!" });
            }
            return Json(new { success = false, message = "wing not found!" });
        }


        [HttpPost]
        public ActionResult SavePeriodTime1(List<ClassSectionViewModel> model)
        {
            if (model == null || !model.Any())
            {
                TempData["ErrorMessage"] = "No data received.";
                return RedirectToAction("ClassSetting");
            }

            foreach (var item in model)
            {
                var section = db.AddSections.FirstOrDefault(s => s.SectionId == item.SectionId);
                if (section != null)
                {
                    section.WorkingDays_PW = item.WorkingDays;
                    section.Periods_PD = item.Periods;
                    section.Recess1_PW = item.Recess1;
                    section.Recess2_PW = item.Recess2;
                    section.WingName = item.WingName;
                    section.ModDate = DateTime.Now;
                }
            }

            db.SaveChanges();

            TempData["SuccessMessage"] = "Class section details updated successfully!";
            return RedirectToAction("ClassSetting");
        }



        public ActionResult ClassSetting()
        {
            var classes = db.AddClasses.Where(c => c.IsDeleted == false).ToList();
            var sections = db.AddSections.Where(s => s.IsDeleted == false).ToList();

            var classSectionList = (from c in classes
                                    join s in sections on c.ClassId equals s.ClassId into sectionGroup
                                    from s in sectionGroup.DefaultIfEmpty()
                                    select new ClassSectionViewModel
                                    {
                                        ClassId = c.ClassId,
                                        ClassName = c.ClassName,
                                        SectionId = s?.SectionId,
                                        SectionName = s?.SectionName ?? string.Empty,
                                        WingName = "Kindergarten",
                                        WorkingDays = s?.WorkingDays_PW,
                                        Periods = s?.Periods_PD,
                                        Recess1 = s?.Recess1_PW,
                                        Recess2 = s?.Recess2_PW
                                    }).ToList();

            return View(classSectionList);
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


        public ActionResult Dashboard()
        {
            int totalTeachers = db.TchngStfDetails.Count(t => t.del == false);

            int totalWings = db.AddWings.Count(w => w.Del == false);

            int totalSubjects = db.subjectmasters.Count(s => s.del == false);

            ViewBag.TotalTeachers = totalTeachers;
            ViewBag.TotalWings = totalWings;
            ViewBag.TotalSubjects = totalSubjects;

            return View();
        }

        public ActionResult ReplaceSubject()
        {
            ViewBag.TeachersList = new SelectList(
    db.TeacherAssignments
      .Select(t => new { Tid = t.Tid, T_name = t.T_name })
      .Distinct()
      .ToList(),
    "Tid", "T_name");

            return View();
        }

        public JsonResult GetTeacherSubjects1(int teacherId)
        {
            var subjects = db.TimeTables
                            .Where(t => t.TeacherId == teacherId.ToString())
                            .Join(db.subjectmasters,
                                  t => t.SubjectId,
                                  s => s.SubjectID.ToString(),
                                  (t, s) => new
                                  {
                                      t.TimeTableId,
                                      t.ClassId,
                                      t.Section,
                                      SubjectName = s.subjectname,
                                      PType = s.ptype,
                                      t.Period
                                  })
                            .ToList();

            return Json(subjects, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult ReplaceSubject(int selectedTeacher, int replaceTeacher, List<int> periodIds)
        {
            try
            {
                var timeTableUpdates = db.TimeTables
                                          .Where(t => periodIds.Contains(t.TimeTableId))
                                          .ToList();

                foreach (var schedule in timeTableUpdates)
                {
                    schedule.TeacherId = replaceTeacher.ToString();
                    schedule.ModDate = DateTime.Now;
                    db.Entry(schedule).State = EntityState.Modified;
                }

                int affectedRows = db.SaveChanges();
                if (affectedRows == 0)
                {
                    return Json(new { success = false, message = "No changes detected. Check data consistency." });
                }

                return Json(new { success = true, message = "Subjects replaced successfully!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }


        public ActionResult TransferTimeTable()
        {
            using (var db = new SchoolManagementEntities())
            {
                var sessions = db.TimeTables
                                 .Where(t => !t.IsDelete)
                                 .Select(t => t.Session)
                                 .Distinct()
                                 .ToList();

                ViewBag.Sessions = sessions;

                if (sessions.Any())
                {
                    string latestSession = sessions.Max();
                    string nextSession = GenerateNextSession(latestSession);
                    ViewBag.NextSession = nextSession;

                    ViewBag.CurrentTimeTable = db.TimeTables
                                                 .Where(t => t.Session == latestSession && !t.IsDelete)
                                                 .ToList();
                }
                else
                {
                    ViewBag.NextSession = "";
                    ViewBag.CurrentTimeTable = new List<TimeTable>();
                }
            }

            return View();
        }


        [HttpGet]
        public JsonResult GetCurrentTimeTable(string session)
        {
            using (var db = new SchoolManagementEntities())
            {
                var timeTables = db.TimeTables
                                   .Where(t => t.Session == session && !t.IsDelete)
                                   .ToList();

                var subjects = db.subjectmasters.ToList();
                var teachers = db.TchngStfDetails.ToList();

                var currentTimetable = (from t in timeTables
                                        join s in subjects on t.SubjectId.ToString() equals s.SubjectID.ToString() into subjectJoin
                                        from s in subjectJoin.DefaultIfEmpty()
                                        join teach in teachers on t.TeacherId.ToString() equals teach.idKey.ToString() into teacherJoin
                                        from teach in teacherJoin.DefaultIfEmpty()
                                        select new
                                        {
                                            t.ClassId,
                                            t.Section,
                                            SubjectName = s != null ? s.subjectname + " (" + s.ptype + ")" : "Unknown",
                                            TeacherName = teach != null ? teach.name : "Unknown",
                                            t.Day,
                                            t.Period,
                                            StartTime = t.StartTime.HasValue ? t.StartTime.Value.ToString("hh:mm tt") : "N/A",
                                            EndTime = t.EndTime.HasValue ? t.EndTime.Value.ToString("hh:mm tt") : "N/A"
                                        }).ToList();

                return Json(currentTimetable, JsonRequestBehavior.AllowGet);
            }
        }

        private string GenerateNextSession(string currentSession)
        {
            string[] parts = currentSession.Split('-');
            if (parts.Length == 2 && int.TryParse(parts[0], out int startYear) && int.TryParse(parts[1], out int endYear))
            {
                return $"{startYear + 1}-{endYear + 1}";
            }
            return "";
        }

        [HttpPost]
        public JsonResult ProcessTransferTimeTable(string currentSession, string nextSession)
        {
            try
            {
                using (var db = new SchoolManagementEntities())
                {
                    var timeTables = db.TimeTables
                        .Where(t => t.Session == currentSession && !t.IsDelete)
                        .ToList();

                    if (!timeTables.Any())
                    {
                        return Json(new { success = false, message = "No records found to transfer!" });
                    }

                    foreach (var item in timeTables)
                    {
                        var newTimeTable = new TimeTable
                        {
                            ClassId = item.ClassId,
                            Section = item.Section,
                            SubjectId = item.SubjectId,
                            TeacherId = item.TeacherId,
                            Day = item.Day,
                            Period = item.Period,
                            StartTime = item.StartTime,
                            EndTime = item.EndTime,
                            Session = nextSession,
                            CreateDate = DateTime.Now,
                            IsDelete = false
                        };

                        db.TimeTables.Add(newTimeTable);
                    }

                    db.SaveChanges();
                    return Json(new { success = true, message = "Timetable successfully transferred!" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }


        public ActionResult TimeTables(string classId, string day, string session)
        {
            using (var db = new SchoolManagementEntities())
            {
                var classList = db.AddClasses
                                  .Where(c => c.IsDeleted == false || c.IsDeleted == null)
                                  .Select(c => new { c.ClassId, c.ClassName })
                                  .ToList();
                ViewBag.ClassList = new SelectList(classList, "ClassId", "ClassName");

                var sessionList = db.TimeTables
                                    .Where(t => !string.IsNullOrEmpty(t.Session))
                                    .Select(t => t.Session)
                                    .Distinct()
                                    .ToList();
                ViewBag.SessionList = new SelectList(sessionList);

                var timeTables = db.TimeTables.Where(t => t.IsDelete == false || t.IsDelete == null).AsQueryable();
                var subjects = db.subjectmasters.ToList();
                var teachers = db.TchngStfDetails.ToList();
                var classes = db.AddClasses.ToList();

                if (!string.IsNullOrEmpty(classId))
                {
                    var selectedClass = classes.FirstOrDefault(c => c.ClassId.ToString() == classId)?.ClassName;
                    if (!string.IsNullOrEmpty(selectedClass))
                    {
                        timeTables = timeTables.Where(t => t.ClassId == selectedClass);
                    }
                }

                if (!string.IsNullOrEmpty(day))
                {
                    timeTables = timeTables.Where(t => t.Day == day);
                }

                if (!string.IsNullOrEmpty(session))
                {
                    timeTables = timeTables.Where(t => t.Session == session);
                }

                var query = (from t in timeTables.ToList()
                             join c in classes on t.ClassId equals c.ClassName
                             join s in subjects on t.SubjectId.ToString() equals s.SubjectID.ToString()
                             join teacher in teachers on t.TeacherId equals teacher.idKey.ToString()
                             select new TimeTableViewModel
                             {
                                 TimeTableId = t.TimeTableId.ToString(),
                                 ClassId = t.ClassId,
                                 ClassName = c.ClassName,
                                 Section = t.Section,
                                 SubjectName = s.subjectname,
                                 PType = s.ptype,
                                 TeacherName = teacher.name,
                                 Period = t.Period ?? 0,
                                 Day = t.Day,
                                 StartTime = t.StartTime.HasValue ? t.StartTime.Value.ToString("hh:mm tt") : "",
                                 EndTime = t.EndTime.HasValue ? t.EndTime.Value.ToString("hh:mm tt") : "",
                                 Session = t.Session
                             }).ToList();

                return View(query);
            }
        }


        public JsonResult GetTimeTableList(string classId, string day, string session)
        {
            using (var db = new SchoolManagementEntities())
            {
                var timeTables = db.TimeTables.Where(t => t.IsDelete == false || t.IsDelete == null).ToList();
                var subjects = db.subjectmasters.ToList();
                var teachers = db.TchngStfDetails.ToList();
                var classes = db.AddClasses.ToList();

                Console.WriteLine("Selected Class: " + classId);
                Console.WriteLine("Selected Day: " + day);
                Console.WriteLine("Selected Session: " + session);

                int classIdInt;
                bool isValid = int.TryParse(classId, out classIdInt);

                var selectedClass = classes.FirstOrDefault(c => c.ClassId == classIdInt)?.ClassName;

                var query = (from t in timeTables
                             join c in classes on t.ClassId equals c.ClassName
                             join s in subjects on t.SubjectId.ToString() equals s.SubjectID.ToString()
                             join teacher in teachers on t.TeacherId equals teacher.idKey.ToString()
                             where (string.IsNullOrEmpty(selectedClass) || t.ClassId == selectedClass)
                             where (string.IsNullOrEmpty(day) || t.Day == day)
                             where (string.IsNullOrEmpty(session) || t.Session == session)
                             select new
                             {
                                 TimeTableId = t.TimeTableId,
                                 ClassId = t.ClassId,
                                 ClassName = c.ClassName,
                                 Section = t.Section,
                                 SubjectName = s.subjectname,
                                 PType = s.ptype,
                                 TeacherName = teacher.name,
                                 Period = t.Period,
                                 Day = t.Day,
                                 StartTime = t.StartTime.HasValue ? t.StartTime.Value.ToString("hh:mm tt") : "",
                                 EndTime = t.EndTime.HasValue ? t.EndTime.Value.ToString("hh:mm tt") : "",
                                 Session = t.Session
                             }).ToList();

                Console.WriteLine("Records Found: " + query.Count);
                return Json(new { success = true, data = query }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult DeleteTimeTable(int id)
        {
            using (var db = new SchoolManagementEntities())
            {
                var record = db.TimeTables.FirstOrDefault(t => t.TimeTableId == id);
                if (record != null)
                {
                    record.IsDelete = true;
                    db.SaveChanges();
                    return Json(new { success = true });
                }
                return Json(new { success = false, message = "Record not found" });
            }
        }

        public ActionResult UpdateTimeTable()
        {
            ViewBag.ClassList = new SelectList(
                db.AddClasses.Where(c => c.IsDeleted == false),
                "ClassName",   // VALUE sent to client
                "ClassName"    // Displayed to user
            );

            var periodTimes = db.PeriodTimeSettings.ToList();
            var periodTimeData = periodTimes.ToDictionary(
                p => p.Period,
                p => p.Time.Split('-').Select(t => t.Trim()).ToList()
            );
            ViewBag.PeriodTimes = periodTimeData;

            return View();
        }

        [HttpPost]
public JsonResult GetTimeTable(string classId, string section, string day)
{
    var timetable = (from tt in db.TimeTables
                     where tt.Day == day
                           && tt.IsDelete == false
                           && tt.ClassId.Trim() == classId.Trim()
                           && tt.Section.Trim() == section.Trim()
                     select new
                     {
                         tt.Period,
                         tt.TeacherId
                     }).ToList();

    if (!timetable.Any())
    {
        return Json(new { error = "No timetable found for the selected class, section, and day." });
    }

    return Json(timetable);
}

[HttpPost]
public ActionResult UpdateTimeTable(FormCollection form)
{
    using (var transaction = db.Database.BeginTransaction())
    {
        try
        {
            string className = form["ClassId"];
            string sectionName = form["SectionName"];
            string day = form["Day"]?.Trim();

            var existingRecords = db.TimeTables
                .Where(t => t.ClassId.Trim() == className.Trim()
                            && t.Section.Trim() == sectionName.Trim()
                            && t.Day == day
                            && t.IsDelete == false)
                .ToList();

            for (int i = 1; i <= 8; i++)
            {
                string teacherId = form["Teacher_" + i];
                if (string.IsNullOrEmpty(teacherId)) continue;

                int teacherIntId = int.Parse(teacherId);
                var subjectId = db.TeacherAssignments
                                 .Where(t => t.Tid == teacherIntId)
                                 .Select(t => t.SubjectID)
                                 .FirstOrDefault();

                if (subjectId == null) continue;

                var existingPeriod = existingRecords.FirstOrDefault(t => t.Period == i);

                if (existingPeriod != null)
                {
                    existingPeriod.TeacherId = teacherId;
                    existingPeriod.SubjectId = subjectId.ToString();
                    existingPeriod.ModDate = DateTime.Now;
                }
            }

            db.SaveChanges();
            transaction.Commit();
            TempData["SuccessMessage"] = "Timetable updated successfully!";
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            TempData["ErrorMessage"] = "Error updating timetable: " + ex.Message;
        }
    }

    return RedirectToAction("UpdateTimeTable");
}




    }
}