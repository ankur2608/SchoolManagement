using DocumentFormat.OpenXml.EMMA;
using School_Management.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace School_Management.Controllers
{
    public class AdmissionManagerController : Controller
    {
        private SchoolManagementEntities db = new SchoolManagementEntities();
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Dashboard()
        {
            return View();
        }

        public ActionResult DefineAcademicYear()
        {
            return PartialView();
        }

        [HttpPost]
        public ActionResult SaveAcademicYear(AcademicYear model, string StartYear, string StartMonth, string StartDay, string EndYear, string EndMonth, string EndDay, bool IsActive)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    model.StartDate = new DateTime(int.Parse(StartYear), int.Parse(StartMonth), int.Parse(StartDay));
                    model.EndDate = new DateTime(int.Parse(EndYear), int.Parse(EndMonth), int.Parse(EndDay));

                    model.IsActive = true;

                    if (model.IsActive)
                    {
                        var existingActiveYears = db.AcademicYears.Where(x => x.IsActive).ToList();
                        foreach (var year in existingActiveYears)
                        {
                            year.IsActive = false;
                        }
                        model.Createdate = DateTime.Now;
                        db.SaveChanges();
                    }

                    db.AcademicYears.Add(model);
                    db.SaveChanges();

                    TempData["SuccessMessage"] = "Academic Year saved successfully!";
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "An error occurred while saving the Academic Year: " + ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Please fill in all required fields.";
            }

            return RedirectToAction("DefineAcademicYear");
        }

        public ActionResult GetAcademicYearList()
        {
            try
            {
                var academicYears = db.AcademicYears.ToList();

                if (academicYears == null || academicYears.Count == 0)
                {
                    TempData["ErrorMessage"] = "No academic years found.";
                    return PartialView("_AcademicYearList", new List<AcademicYear>()); 
                }

                return PartialView("_AcademicYearList", academicYears);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error retrieving data: " + ex.Message;
                return PartialView("_AcademicYearList", new List<AcademicYear>());
            }
        }

        public ActionResult DefineFinancialYear()
        {
            return PartialView();
        }

        [HttpPost]
        public ActionResult SaveFinancialYear(FinancialYear model, string StartYear, string StartMonth, string StartDay, string EndYear, string EndMonth, string EndDay)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    model.StartDate = new DateTime(int.Parse(StartYear), int.Parse(StartMonth), int.Parse(StartDay));
                    model.EndDate = new DateTime(int.Parse(EndYear), int.Parse(EndMonth), int.Parse(EndDay));

                    model.IsActive = true;


                    if (model.IsActive)
                    {
                        var existingActiveYears = db.FinancialYears.Where(x => x.IsActive).ToList();
                        foreach (var year in existingActiveYears)
                        {
                            year.IsActive = false;
                        }
                        db.SaveChanges();
                    }

                    model.Createdate = DateTime.Now;
                    db.FinancialYears.Add(model);
                    db.SaveChanges();

                    TempData["SuccessMessage"] = "Academic Year saved successfully!";
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "An error occurred while saving the Academic Year: " + ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Please fill in all required fields.";
            }

            return RedirectToAction("DefineAcademicYear");
        }
        public ActionResult DefineProfession()
        {
            return PartialView();
        }

        [HttpPost]
        public ActionResult SaveProfession(Profession model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (!db.Professions.Any(p => p.ProfessionName == model.ProfessionName))
                    {
                        model.createdate = DateTime.Now;
                        db.Professions.Add(model);
                        db.SaveChanges();
                        TempData["SuccessMessage"] = "Profession added successfully!";
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "This profession already exists.";
                    }
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error saving profession: " + ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Please enter a valid profession name.";
            }

            return RedirectToAction("DefineProfession");
        }

        public ActionResult GetProfessionList()
        {
            try
            {
                var professions = db.Professions.ToList();
                return PartialView("_ProfessionList", professions);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error retrieving data: " + ex.Message;
                return PartialView("_ProfessionList", new List<Profession>());
            }
        }


        public ActionResult DefineWing()
        {
            return PartialView();
        }

        [HttpPost]
        public ActionResult SaveWing(Wing model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (!db.Wings.Any(w => w.WingName == model.WingName))
                    {
                        db.Wings.Add(model);
                        model.createdate = DateTime.Now;
                        db.SaveChanges();
                        TempData["SuccessMessage"] = "Wing added successfully!";
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "This wing already exists.";
                    }
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error saving wing: " + ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Please enter a valid wing name.";
            }

            return RedirectToAction("DefineWing");
        }

        public ActionResult GetWingList()
        {
            try
            {
                var wings = db.Wings.ToList();
                return PartialView("WingList", wings);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error retrieving data: " + ex.Message;
                return PartialView("WingList", new List<Wing>());
            }
        }

        public ActionResult DefineClass()
        {
            ViewBag.Wings = new SelectList(db.Wings, "ID", "WingName");
            return PartialView();
        }

        [HttpPost]
        public ActionResult SaveClass(Class model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (!db.Classes.Any(c => c.ClassName == model.ClassName))
                    {
                        model.Createdate = DateTime.Now;
                        db.Classes.Add(model);
                        db.SaveChanges();
                        TempData["SuccessMessage"] = "Class added successfully!";
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "This class already exists.";
                    }
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error saving class: " + ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Please enter valid class details.";
            }

            return RedirectToAction("DefineClass");
        }

        public ActionResult ClassList()
        {
            try
            {
                var classes = db.Classes.Include("Wing").ToList();
                return PartialView("ClassList", classes);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error retrieving data: " + ex.Message;
                return PartialView("ClassList", new List<Class>());
            }
        }


        public ActionResult RelateClassSection()
        {
            ViewBag.Classes = new SelectList(db.Classes, "ID", "ClassName");
            ViewBag.Sections = db.Sections.ToList();
            return PartialView();
        }

        [HttpPost]
        public ActionResult SaveClassSection(int ClassID, int[] SectionIDs)
        {
            if (ClassID == 0 || SectionIDs == null)
            {
                TempData["ErrorMessage"] = "Please select a class and at least one section.";
                return RedirectToAction("RelateClassSection");
            }

            try
            {
                var existingRelations = db.ClassSectionRelations.Where(r => r.ClassID == ClassID).ToList();
                db.ClassSectionRelations.RemoveRange(existingRelations);
                db.SaveChanges();

                var className = db.Classes.Where(c => c.ID == ClassID).Select(c => c.ClassName).FirstOrDefault();


                foreach (var sectionID in SectionIDs)
                {
                    var existingRelation = existingRelations.FirstOrDefault(r => r.SectionID == sectionID);
                    var sectionName = db.Sections.Where(s => s.ID == sectionID).Select(s => s.SectionName).FirstOrDefault();

                    if (existingRelation != null)
                    {
                        existingRelation.Moddate = DateTime.Now;
                    }
                    else
                    {
                        db.ClassSectionRelations.Add(new ClassSectionRelation
                        {
                            ClassID = ClassID,
                            ClassName = className,
                            SectionName = sectionName,
                            SectionID = sectionID,
                            Createdate = DateTime.Now
                        });
                    }
                }
                db.SaveChanges();
                TempData["SuccessMessage"] = "Class-Section relation updated successfully!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error saving data: " + ex.Message;
            }

            return RedirectToAction("RelateClassSection");
        }


        public ActionResult DefineReligion()
        {
            return PartialView();
        }

        [HttpPost]
        public ActionResult SaveReligion(Religion model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var existingReligion = db.Religions.FirstOrDefault(r => r.ReligionName == model.ReligionName);

                    if (existingReligion == null)
                    {
                        model.createdate = DateTime.Now;
                        db.Religions.Add(model);
                        TempData["SuccessMessage"] = "Religion added successfully!";
                    }
                    else
                    {
                        existingReligion.moddate = DateTime.Now;
                        existingReligion.ReligionName = model.ReligionName; 
                        TempData["SuccessMessage"] = "Religion updated successfully!";
                    }

                    db.SaveChanges();
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error saving religion: " + ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Please enter a valid religion name.";
            }

            return RedirectToAction("DefineReligion");
        }
        public ActionResult GetReligionList()
        {
            try
            {
                var religions = db.Religions.ToList();
                return PartialView("ReligionList", religions);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error retrieving data: " + ex.Message;
                return PartialView("ReligionList", new List<Religion>());
            }
        }

        public ActionResult DefineCaste()
        {
            return PartialView();
        }

        [HttpPost]
        public ActionResult SaveCaste(Caste model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (!db.Castes.Any(c => c.CasteName == model.CasteName))
                    {
                        model.createdate = DateTime.Now;
                        db.Castes.Add(model);
                        db.SaveChanges();
                        TempData["SuccessMessage"] = "Caste added successfully!";
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "This caste already exists.";
                    }
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error saving caste: " + ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Please enter a valid caste name.";
            }

            return RedirectToAction("DefineCaste");
        }

        public ActionResult GetCasteList()
        {
            try
            {
                var castes = db.Castes.ToList();
                return PartialView("CasteList", castes);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error retrieving data: " + ex.Message;
                return PartialView("CasteList", new List<Caste>());
            }
        }

        public ActionResult DefineSubCaste()
        {
            ViewBag.Castes = new SelectList(db.Castes, "ID", "CasteName");
            return PartialView();
        }


        [HttpPost]
        public ActionResult SaveSubCaste(SubCaste model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (!db.SubCastes.Any(sc => sc.SubCasteName == model.SubCasteName))
                    {
                        model.createdate = DateTime.Now;
                        db.SubCastes.Add(model);
                        db.SaveChanges();
                        TempData["SuccessMessage"] = "Sub-Caste added successfully!";
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "This sub-caste already exists.";
                    }
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error saving sub-caste: " + ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Please enter valid sub-caste details.";
            }

            return RedirectToAction("DefineSubCaste");
        }

        public ActionResult GetSubCasteList()
        {
            try
            {
                var subCastes = db.SubCastes.Include("Caste").ToList();
                return PartialView("SubCasteList", subCastes);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error retrieving data: " + ex.Message;
                return PartialView("SubCasteList", new List<SubCaste>());
            }

        }

        public ActionResult DefineCategory()
        {
            return PartialView();
        }

        [HttpPost]
        public ActionResult SaveCategory(Category model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (model.IsDefault)
                    {
                        var existingDefault = db.Categories.Where(c => c.IsDefault).ToList();
                        foreach (var category in existingDefault)
                        {
                            category.IsDefault = false;
                        }
                        db.SaveChanges();
                    }

                    if (!db.Categories.Any(c => c.CategoryName == model.CategoryName))
                    {
                        model.createdate = DateTime.Now;
                        db.Categories.Add(model);
                        db.SaveChanges();
                        TempData["SuccessMessage"] = "Category added successfully!";
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "This category already exists.";
                    }
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error saving category: " + ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Please enter a valid category name.";
            }

            return RedirectToAction("DefineCategory");
        }


        public ActionResult GetCategoryList()
        {
            try
            {
                var categories = db.Categories.ToList();
                return PartialView("CategoryList", categories);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error retrieving data: " + ex.Message;
                return PartialView("CategoryList", new List<Category>());
            }
        }

        public ActionResult DefineHouse()
        {
            return PartialView();
        }


        [HttpPost]
        public ActionResult SaveHouse(House model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (!db.Houses.Any(h => h.HouseName == model.HouseName))
                    {
                        model.createdate = DateTime.Now;
                        db.Houses.Add(model);
                        db.SaveChanges();
                        TempData["SuccessMessage"] = "House added successfully!";
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "This house already exists.";
                    }
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error saving house: " + ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Please enter a valid house name.";
            }

            return RedirectToAction("DefineHouse");
        }


        public ActionResult GetHouseList()
        {
            try
            {
                var houses = db.Houses.ToList();
                return PartialView("HouseList", houses);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error retrieving data: " + ex.Message;
                return PartialView("HouseList", new List<House>());
            }
        }

        public ActionResult DefineSection()
        {
            return PartialView();
        }

        [HttpPost]
        public ActionResult SaveSection(Section model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (!db.Sections.Any(s => s.SectionName == model.SectionName))
                    {
                        model.Createdate = DateTime.Now;
                        db.Sections.Add(model);
                        db.SaveChanges();
                        TempData["SuccessMessage"] = "Section added successfully!";
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "This section already exists.";
                    }
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error saving section: " + ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Please enter valid section details.";
            }

            return RedirectToAction("DefineSection");
        }
        public ActionResult DefineCommittee()
        {
            return PartialView();
        }

        [HttpPost]
        public ActionResult SaveCommittee(Committee model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var existingCommittee = db.Committees.FirstOrDefault(c =>
                        c.CommitteeType == model.CommitteeType &&
                        c.Designation == model.Designation &&
                        c.StaffName == model.StaffName);

                    if (existingCommittee == null)
                    {
                        model.Createdate = DateTime.Now;
                        db.Committees.Add(model);
                        TempData["SuccessMessage"] = "Committee entry added successfully!";
                    }
                    else
                    {
                        existingCommittee.Moddate = DateTime.Now;
                        existingCommittee.FromDate = model.FromDate;
                        existingCommittee.ToDate = model.ToDate;
                        existingCommittee.ActiveStatus = model.ActiveStatus;
                        TempData["SuccessMessage"] = "Committee entry updated successfully!";
                    }

                    db.SaveChanges();
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error saving committee entry: " + ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Please enter valid committee details.";
            }

            return RedirectToAction("DefineCommittee");
        }

        public ActionResult GetCommitteeList()
        {
            var committees = db.Committees.ToList();
            return PartialView("_CommitteeList", committees);
        }


        public ActionResult DefineMeeting()
        {
            return PartialView();
        }

        [HttpPost]
        public ActionResult SaveMeeting(MeetingDetail model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    model.Createdate = DateTime.Now;
                    db.MeetingDetails.Add(model);
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Meeting details saved successfully!";
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error saving meeting details: " + ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Please enter valid meeting details.";
            }

            return RedirectToAction("DefineMeeting");
        }

        public ActionResult GetMeetingList()
        {
            var meetings = db.MeetingDetails.ToList();
            return PartialView("_MeetingList", meetings);
        }


        public ActionResult DefineClub()
        {
            return PartialView();
        }

        [HttpPost]
        public ActionResult SaveClub(Club model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (!db.Clubs.Any(c => c.ClubName == model.ClubName))
                    {
                        model.Createdate = DateTime.Now;
                        db.Clubs.Add(model);
                        db.SaveChanges();
                        TempData["SuccessMessage"] = "Club added successfully!";
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "This club already exists.";
                    }
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error saving club: " + ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Please enter a valid club name.";
            }

            return RedirectToAction("DefineClub");
        }

        public ActionResult GetClubList()
        {
            var clubs = db.Clubs.ToList();
            return PartialView("_ClubList", clubs);
        }


        public ActionResult DefineStream()
        {
            return PartialView();
        }
        [HttpPost]
        public ActionResult SaveStream(DefStream model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (!db.DefStreams.Any(s => s.StreamName == model.StreamName))
                    {
                        model.Createdate = DateTime.Now;
                        db.DefStreams.Add(model);
                        db.SaveChanges();
                        TempData["SuccessMessage"] = "Stream added successfully!";
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "This stream already exists.";
                    }
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error saving stream: " + ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Please enter a valid stream name.";
            }

            return RedirectToAction("DefineStream");
        }


        public ActionResult GetStreamList()
        {
            var streams = db.DefStreams.ToList();
            return PartialView("_StreamList", streams);
        }

        public ActionResult DefineOptionalSubject()
        {
            return PartialView();
        }

        [HttpPost]
        public ActionResult SaveOptionalSubject(OptionalSubject model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (!db.OptionalSubjects.Any(s => s.SubjectName == model.SubjectName))
                    {
                        model.Createdate = DateTime.Now;
                        db.OptionalSubjects.Add(model);
                        db.SaveChanges();
                        TempData["SuccessMessage"] = "Optional Subject added successfully!";
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "This subject already exists.";
                    }
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error saving optional subject: " + ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Please enter a valid subject name.";
            }

            return RedirectToAction("DefineOptionalSubject");
        }

        public ActionResult GetOptionalSubjectList()
        {
            var subjects = db.OptionalSubjects.ToList();
            return PartialView("_OptionalSubjectList", subjects);
        }

        public ActionResult DefineParentsStatus()
        {
            return PartialView();
        }

        [HttpPost]
        public ActionResult SaveParentsStatus(ParentsStatu model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (!db.ParentsStatus.Any(s => s.StatusName == model.StatusName))
                    {
                        model.Createdate = DateTime.Now;
                        db.ParentsStatus.Add(model);
                        db.SaveChanges();
                        TempData["SuccessMessage"] = "Parents Status added successfully!";
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "This status already exists.";
                    }
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error saving parents status: " + ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Please enter a valid status.";
            }

            return RedirectToAction("DefineParentsStatus");
        }

        public ActionResult GetParentsStatusList()
        {
            var statuses = db.ParentsStatus.ToList();
            return PartialView("_ParentsStatusList", statuses);
        }

        public ActionResult DefineClassification()
        {
            return PartialView();
        }

        [HttpPost]
        public ActionResult SaveClassification(StudentClassification model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (!db.StudentClassifications.Any(c => c.ClassificationName == model.ClassificationName))
                    {
                        model.Createdate = DateTime.Now;
                        db.StudentClassifications.Add(model);
                        db.SaveChanges();
                        TempData["SuccessMessage"] = "Student Classification added successfully!";
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "This classification already exists.";
                    }
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error saving classification: " + ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Please enter a valid classification name.";
            }

            return RedirectToAction("DefineClassification");
        }

        public ActionResult GetClassificationList()
        {
            var classifications = db.StudentClassifications.ToList();
            return PartialView("_ClassificationList", classifications);
        }

        public ActionResult DefineRemark()
        {
            return PartialView();
        }

        [HttpPost]
        public ActionResult SaveRemark(Remark model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (!db.Remarks.Any(r => r.RemarkName == model.RemarkName))
                    {
                        model.Createdate = DateTime.Now;
                        db.Remarks.Add(model);
                        db.SaveChanges();
                        TempData["SuccessMessage"] = "Remark added successfully!";
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "This remark already exists.";
                    }
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error saving remark: " + ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Please enter a valid remark.";
            }

            return RedirectToAction("DefineRemark");
        }

        public ActionResult GetRemarkList()
        {
            var remarks = db.Remarks.ToList();
            return PartialView("_RemarkList", remarks);
        }



        public ActionResult DefineReason()
        {
            return PartialView();
        }

        [HttpPost]
        public ActionResult SaveReason(Reason model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (!db.Reasons.Any(r => r.ReasonName == model.ReasonName))
                    {
                        model.Createdate = DateTime.Now;
                        db.Reasons.Add(model);
                        db.SaveChanges();
                        TempData["SuccessMessage"] = "Reason added successfully!";
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "This reason already exists.";
                    }
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error saving reason: " + ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Please enter a valid reason name.";
            }

            return RedirectToAction("DefineReason");
        }

        public ActionResult GetReasonList()
        {
            var reasonList = db.Reasons.ToList();
            return PartialView("_ReasonList", reasonList);
        }

        public ActionResult ChangeAcademicYear()
        {
            return PartialView();
        }

        [HttpPost]
        public ActionResult ChangeAcademicYear(AcademicYearSetting model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var existingRecord = db.AcademicYearSettings.FirstOrDefault();
                    if (existingRecord == null)
                    {
                        model.Createdate = DateTime.Now;
                        db.AcademicYearSettings.Add(model);
                    }
                    else
                    {
                        existingRecord.AcademicYear = model.AcademicYear;
                        existingRecord.FinancialYear = model.FinancialYear;
                        existingRecord.SchoolName = model.SchoolName;
                        existingRecord.Moddate = DateTime.Now;
                    }

                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Academic Year updated successfully!";
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error saving data: " + ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Please select valid details.";
            }

            return RedirectToAction("ChangeAcademicYear");
        }




        public ActionResult ProspectusRegistrationNoSetting()
        {
            ViewBag.Schools = new List<SelectListItem>
    {
        new SelectListItem { Value = "1", Text = "Lucknow International Public School" },
        new SelectListItem { Value = "2", Text = "Delhi Public School" },
        new SelectListItem { Value = "3", Text = "Saint Xavier's School" }
    };

            ViewBag.Classes = db.Classes.Select(c => new SelectListItem
            {
                Value = c.ID.ToString(),
                Text = c.ClassName
            }).ToList();

            ViewBag.Boards = new List<SelectListItem>
    {
        new SelectListItem { Value = "CBSE", Text = "CBSE" },
        new SelectListItem { Value = "ICSE", Text = "ICSE" },
        new SelectListItem { Value = "UP Board", Text = "UP Board" },
        new SelectListItem { Value = "Bihar Board", Text = "Bihar Board" },
        new SelectListItem { Value = "MP Board", Text = "MP Board" },
        new SelectListItem { Value = "Punjab Board", Text = "Punjab Board" },
        new SelectListItem { Value = "Rajasthan Board", Text = "Rajasthan Board" },
        new SelectListItem { Value = "Gujarat Board", Text = "Gujarat Board" },
        new SelectListItem { Value = "Tamil Nadu Board", Text = "Tamil Nadu Board" },
        new SelectListItem { Value = "Karnataka Board", Text = "Karnataka Board" }
    };

            return PartialView();
        }

        public JsonResult GetSectionsByClass(int classId)
        {
            var sections = db.ClassSectionRelations.Where(s => s.ClassID == classId).Select(s => new
            {
                Value = s.ID,
                Text = s.SectionID
            }).ToList();

            return Json(sections, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public ActionResult SaveProspectusSetting(ProspectusRegistrationSetting model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var existingRecord = db.ProspectusRegistrationSettings.FirstOrDefault(r => r.SchoolID == model.SchoolID);
                    if (existingRecord == null)
                    {
                        model.Createdate = DateTime.Now;
                        db.ProspectusRegistrationSettings.Add(model);
                    }
                    else
                    {
                        existingRecord.RegistrationNoType = model.RegistrationNoType;
                        existingRecord.RecNoStart = model.RecNoStart;
                        existingRecord.Prefix = model.Prefix;
                        existingRecord.StartFrom = model.StartFrom;
                        existingRecord.LeadZero = model.LeadZero;
                        existingRecord.Suffix = model.Suffix;
                        existingRecord.Moddate = DateTime.Now;
                    }

                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Prospectus & Registration No settings saved successfully!";
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error saving data: " + ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Please enter valid details.";
            }

            return RedirectToAction("ProspectusRegistrationNoSetting");
        }

        public ActionResult ProspectusRegistrationNoList()
        {
            var settingsList = db.ProspectusRegistrationSettings.ToList();
            return View(settingsList);
        }

        public ActionResult EditProspectusSetting(int id)
        {
            var setting = db.ProspectusRegistrationSettings.Find(id);
            if (setting == null)
            {
                TempData["ErrorMessage"] = "Record not found!";
                return RedirectToAction("ProspectusRegistrationNoList");
            }
            return View("ProspectusRegistrationNoSetting", setting);
        }

        public ActionResult DeleteProspectusSetting(int id)
        {
            var setting = db.ProspectusRegistrationSettings.Find(id);
            if (setting != null)
            {
                db.ProspectusRegistrationSettings.Remove(setting);
                db.SaveChanges();
                TempData["SuccessMessage"] = "Record deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Error deleting record!";
            }

            return RedirectToAction("ProspectusRegistrationNoList");
        }


        public ActionResult DefineLanguage()
        {
            return PartialView();
        }

        [HttpPost]
        public ActionResult SaveLanguage(Language model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (!db.Languages.Any(l => l.LanguageName == model.LanguageName))
                    {
                        model.Createdate = DateTime.Now;
                        db.Languages.Add(model);
                        db.SaveChanges();
                        TempData["SuccessMessage"] = "Language added successfully!";
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "This language already exists.";
                    }
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error saving language: " + ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Please enter a valid language name.";
            }

            return RedirectToAction("DefineLanguage");
        }

        public ActionResult LanguageList()
        {
            var languages = db.Languages.ToList();
            return PartialView("_LanguageList", languages);
        }

        public ActionResult DefineTCCaste()
        {
            return PartialView();
        }

        [HttpPost]

        public ActionResult SaveTCCaste(TCCaste model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (!db.TCCastes.Any(c => c.CasteName == model.CasteName))
                    {
                        model.CreatedDate = DateTime.Now;
                        db.TCCastes.Add(model);
                        db.SaveChanges();
                        TempData["SuccessMessage"] = "TC Caste added successfully!";
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "This TC Caste already exists.";
                    }
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error saving caste: " + ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Please enter valid caste details.";
            }

            return RedirectToAction("DefineTCCaste");
        }

        public ActionResult TCCasteList()
        {
            var castes = db.TCCastes.ToList();
            return PartialView(castes);
        }


        public ActionResult DefineStationaryDetails()
        {
            ViewBag.Schools = new List<SelectListItem>
            {
               new SelectListItem { Value = "1", Text = "Lucknow International Public School" },
               new SelectListItem { Value = "2", Text = "Delhi Public School" },
               new SelectListItem { Value = "3", Text = "Saint Xavier's School" }
            };

            ViewBag.PostAccounts = new List<SelectListItem>
            {
             new SelectListItem { Value = "1", Text = "School Fund Account" },
             new SelectListItem { Value = "2", Text = " Expenses Account" },
             new SelectListItem { Value = "3", Text = "Library Account" },
             new SelectListItem { Value = "4", Text = "Sports Fund Account" }
            };

            ViewBag.session = db.AcademicYears.Select(c => new SelectListItem
            {
                Value = c.ID.ToString(),
                Text = c.AcademicYearName
            }).ToList();

            return PartialView();
        }

        [HttpPost]
        public ActionResult SaveStationaryDetails(StationaryDetail model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    model.Createdate = DateTime.Now;
                    db.StationaryDetails.Add(model);
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Stationary details added successfully!";
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error saving stationary details: " + ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Please enter valid details.";
            }

            return RedirectToAction("DefineStationaryDetails");
        }


        public ActionResult EnquiryForm()
        {
            return PartialView();
        }

        [HttpPost]
        public ActionResult SubmitEnquiry(Enquiry model)
        {
            if (ModelState.IsValid)
            {
                db.Enquiries.Add(model);
                model.createdate = DateTime.Now;
                db.SaveChanges();
                TempData["SuccessMessage"] = "Enquiry submitted successfully!";
                return RedirectToAction("Index");
            }
            return PartialView();
        }

        public ActionResult GetFollowUpData(DateTime? followUpDate, DateTime? enquiryDate, string studentDetails)
        {
            var followUps = db.EnquiryFollowUps.AsQueryable();

            if (followUpDate.HasValue)
            {
                followUps = followUps.Where(f => f.FollowUpDate.Date == followUpDate.Value.Date);
            }

            if (enquiryDate.HasValue)
            {
                followUps = followUps.Where(f => f.FollowUpDate.Date == followUpDate.Value.Date);

            }

            if (!string.IsNullOrEmpty(studentDetails))
            {
                followUps = followUps.Where(f => f.StudentName.Contains(studentDetails));
            }

            return Json(followUps.ToList(), JsonRequestBehavior.AllowGet);
        }





        public ActionResult getstdntstat()
        {

            return PartialView();
        }

        [HttpGet]
        public JsonResult GetClasses()
        {
            var classes = db.Classes
                            .Select(c => new { c.ID, c.ClassName })
                            .OrderBy(c => c.ClassName)
                            .ToList();

            return Json(classes, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetSectionsByClassId(int classId)
        {
            var sections = db.ClassSectionRelations
                            .Where(csr => csr.ClassID == classId)
                            .Select(csr => new { ID = csr.SectionID, SectionName = csr.SectionName })
                            .Distinct()
                            .OrderBy(s => s.SectionName)
                            .ToList();

            return Json(sections, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetStudents(string className, string section)
        {
            Debug.WriteLine($"Received className: {className}, section: {section}");

            if (string.IsNullOrEmpty(className) || string.IsNullOrEmpty(section))
            {
                Debug.WriteLine("Error: className or section is NULL");
                return PartialView("getstdntstat", "AdmissionManager");
            }

            var students = db.StuAdmissions
                .Where(s => s.Class.Trim().ToLower() == className.Trim().ToLower() &&
                            s.section.Trim().ToLower() == section.Trim().ToLower())
                .Select(s => new StuAdmission
                {
                    sno = s.sno,
                    roll_no = s.ClassRollNo.ToString(),
                    Name = s.Name,
                    father_name = s.father_name,
                    IsActiveStatus = s.IsActiveStatus
                })
                .ToList();

            Debug.WriteLine($"Students Found: {students.Count}");

            return PartialView("_StudentList", "students");
        }


        [HttpPost]
        public JsonResult UpdateStudentStatus(int id, bool isChecked)
        {
            var student = db.StuAdmissions.FirstOrDefault(s => s.ClassRollNo == id.ToString());
            if (student != null)
            {
                student.IsActiveStatus = isChecked;
                student.ModDate = DateTime.Now;
                db.SaveChanges();
                return Json(new { success = true, modDate = student.ModDate.ToString() });
            }

            return Json(new { success = false });
        }





        public ActionResult AssignRoll()
        {
            ViewBag.Classes = db.AddClasses
                                 .Select(c => new SelectListItem
                                 {
                                     Value = c.ClassId.ToString(),
                                     Text = c.ClassName
                                 }).ToList();

            return PartialView();
        }


        public JsonResult GetSections(int classId)
        {
            var sections = db.AddSections
                             .Where(s => s.ClassId == classId)
                             .Select(s => new { s.SectionId, s.SectionName })
                             .ToList();
            return Json(sections, JsonRequestBehavior.AllowGet);
        }

        public PartialViewResult StudentListPartial(int classId, int sectionId, string order = "ASC", int autoAssign = 0)
        {
            var students = db.StuAdmissions
                             .Where(s => s.Class == db.AddClasses.Where(c => c.ClassId == classId).Select(c => c.ClassName).FirstOrDefault()
                                      && s.section == db.AddSections.Where(sec => sec.SectionId == sectionId).Select(sec => sec.SectionName).FirstOrDefault())
                             .ToList();

            if (!students.Any())
            {
                return PartialView("_StudentListPartial", new List<StuAdmission>());
            }

            if (autoAssign == 1)
            {
                students = students.OrderBy(s => s.Name).ToList();

                for (int i = 0; i < students.Count; i++)
                {
                    students[i].ClassRollNo = (i + 1).ToString();
                }
                db.SaveChanges();
            }
            else
            {
                if (order == "ASC")
                    students = students.OrderBy(s => s.Name).ToList();
                else if (order == "DESC")
                    students = students.OrderByDescending(s => s.Name).ToList();
            }

            return PartialView("_StudentListPartial", students);
        }



        [HttpPost]
        public JsonResult UpdateRollNumbers(List<StuAdmission> rollNumbers)
        {
            foreach (var item in rollNumbers)
            {
                var student = db.StuAdmissions.FirstOrDefault(s => s.ClassRollNo  == item.ClassRollNo);

                if (student != null)
                {
                    student.ClassRollNo = item.ClassRollNo;
                }
            }
            db.SaveChanges();
            return Json(new { success = true });
        }




        public ActionResult UpdateStatus()
        {
            ViewBag.Classes = db.AddClasses
                                 .Select(c => new SelectListItem
                                 {
                                     Value = c.ClassId.ToString(),
                                     Text = c.ClassName
                                 }).ToList();

            ViewBag.Sessions = db.AcademicYears
                         .Select(s => new SelectListItem
                         {
                             Value = s.AcademicYearName.ToString(),
                             Text = s.AcademicYearName
                         }).ToList();


            return PartialView();
        }

        public PartialViewResult StudentStatusPartial(int classId, int sectionId)
        {
            var students = db.StuAdmissions
                             .Where(s => s.Class == db.AddClasses.Where(c => c.ClassId == classId)
                                                                 .Select(c => c.ClassName)
                                                                 .FirstOrDefault()
                                      && s.section == db.AddSections.Where(sec => sec.SectionId == sectionId)
                                                                    .Select(sec => sec.SectionName)
                                                                    .FirstOrDefault())
                             .ToList();

            return PartialView("_StudentStatusPartial", students);
        }



        [HttpPost]
        public JsonResult UpdateStatus(List<StuAdmission> studentStatuses)
        {
            if (studentStatuses == null || !studentStatuses.Any())
            {
                return Json(new { success = false, message = "No data received" });
            }

            foreach (var item in studentStatuses)
            {
                var student = db.StuAdmissions.FirstOrDefault(s => s.roll_no == item.roll_no);

                if (student != null)
                {
                    student.IsActiveStatus = item.IsActiveStatus; // Directly assign bool
                }
            }

            db.SaveChanges();
            return Json(new { success = true });
        }



        public ActionResult StudPromotion()
        {
            ViewBag.Classes = db.AddClasses
                                 .Select(c => new SelectListItem
                                 {
                                     Value = c.ClassId.ToString(),
                                     Text = c.ClassName
                                 }).ToList();
            ViewBag.Sessions = db.StuAdmissions
                                 .Select(s => s.session)
                                 .Distinct()
                                 .OrderByDescending(s => s)
                                 .Select(s => new SelectListItem
                                 {
                                     Value = s,
                                     Text = s
                                 }).ToList();



            return PartialView();
        }

        public ActionResult StudentList(int classId, int sectionId, string gender, string nextSession)
        {
            try
            {
                var className = db.AddClasses
                                  .Where(c => c.ClassId == classId)
                                  .Select(c => c.ClassName)
                                  .FirstOrDefault();

                var SectionName = db.AddSections
                                  .Where(s => s.SectionId == sectionId)
                                  .Select(s => s.SectionName)
                                  .FirstOrDefault();

                if (string.IsNullOrEmpty(className))
                {
                    return Json(new { success = false, message = "Class not found." }, JsonRequestBehavior.AllowGet);
                }

                ViewBag.Classes = db.AddClasses
                                .Select(c => new SelectListItem
                                {
                                    Value = c.ClassId.ToString(),
                                    Text = c.ClassName
                                }).ToList();

                var students = db.StuAdmissions
                                 .Where(s => s.Class == className &&
                                             s.section == SectionName &&
                                             (string.IsNullOrEmpty(gender) || s.Gender == gender) &&
                                             s.session == nextSession)
                                 .ToList();

                return PartialView("_StudentList", students);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in StudentList: " + ex.Message);
                return Json(new { success = false, message = "An error occurred while fetching students." }, JsonRequestBehavior.AllowGet);
            }

        }

        [HttpPost]
        public JsonResult UpdateStudentClassSectionPromotion(List<StuAdmission> studentUpdates)
        {
            try
            {
                if (studentUpdates == null || !studentUpdates.Any())
                {
                    return Json(new { success = false, message = "No data received" });
                }

                int updatedCount = 0;

                foreach (var item in studentUpdates)
                {
                    var student = db.StuAdmissions.FirstOrDefault(s => s.roll_no == item.roll_no);
                    if (student != null)
                    {
                        student.Class = item.Class;
                        student.section = item.section;
                        updatedCount++;
                    }
                }

                db.SaveChanges();
                return Json(new { success = true, message = $"{updatedCount} student(s) updated." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }


        public ActionResult Sectiontrnsfr()
        {
            ViewBag.Classes = db.AddClasses
                                 .Select(c => new SelectListItem
                                 {
                                     Value = c.ClassId.ToString(),
                                     Text = c.ClassName
                                 }).ToList();




            return PartialView();
        }

        public ActionResult ClassStudentList(int classId, int sectionId)
        {
            try
            {
                var classEntity = db.AddClasses.FirstOrDefault(c => c.ClassId == classId);
                var sectionEntity = db.AddSections.FirstOrDefault(s => s.SectionId == sectionId);

                if (classEntity == null || sectionEntity == null)
                {
                    return Json(new { success = false, message = "Class or Section not found." }, JsonRequestBehavior.AllowGet);
                }

                string className = classEntity.ClassName;
                string sectionName = sectionEntity.SectionName;

               
              

                ViewBag.SelectedClass = className; 


                ViewBag.Classes = db.AddClasses
                                    .Select(c => new SelectListItem
                                    {
                                        Value = c.ClassId.ToString(),
                                        Text = c.ClassName
                                    }).ToList();


                var students = db.StuAdmissions
                               .Where(s => s.Class.Equals(className, StringComparison.OrdinalIgnoreCase) &&
                                           s.section.Equals(sectionName, StringComparison.OrdinalIgnoreCase))
                               .ToList();

                return PartialView("_ClassStudentList", students);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in ClassStudentList: " + ex.Message);
                return Json(new { success = false, message = "An error occurred while fetching students." }, JsonRequestBehavior.AllowGet);
            }

        }

        public JsonResult GetSectionsByClassName(string className)
        {
            var sections = db.AddSections
                             .Where(s => s.ClassName == className) 
                             .Select(s => new
                             {
                                 SectionId = s.SectionId,
                                 SectionName = s.SectionName
                             })
                             .ToList();

            return Json(sections, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public JsonResult SaveSectionTransfer(List<string> studentRollNos, string selectedSection)
        {
            try
            {
                if (studentRollNos == null || !studentRollNos.Any() || string.IsNullOrEmpty(selectedSection))
                {
                    return Json(new { success = false, message = "Invalid data. Please select students and a section." });
                }

                var studentsToUpdate = db.StuAdmissions.Where(s => studentRollNos.Contains(s.ClassRollNo)).ToList();

                if (!studentsToUpdate.Any())
                {
                    return Json(new { success = false, message = "No students found for the given Roll Numbers." });
                }

                foreach (var student in studentsToUpdate)
                {
                    student.section = selectedSection;
                    db.Entry(student).State = EntityState.Modified;
                }

                db.SaveChanges();
                return Json(new { success = true, message = "Students' section updated successfully!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }


    }
}