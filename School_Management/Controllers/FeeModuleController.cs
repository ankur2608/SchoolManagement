using ClosedXML.Excel;

using DocumentFormat.OpenXml.Office.Word;
using School_Management.Models;

using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity.Validation;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web.Mvc;



namespace School_Management.Controllers
{
    public class FeeModuleController : BaseController
    {
        private string connStr = "Data Source=DESKTOP-DSHIMD3;Initial Catalog=SchoolManagement;User ID=sa;Password=sa123;TrustServerCertificate=True;MultipleActiveResultSets=True";

        private SchoolManagementEntities db = new SchoolManagementEntities();

        [HttpGet]
        public ActionResult EditInstallment(int id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            FeeInstallment model = null;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = $"SELECT * FROM FeeInstallments WHERE InstallmentId = {id} AND IsDeleted = 0";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    model = new FeeInstallment
                    {
                        InstallmentId = (int)reader["InstallmentId"],
                        InstallmentName = reader["InstallmentName"].ToString(),
                        InstallmentPrintName = reader["InstallmentPrintName"].ToString(),
                        PreferenceNo = (int)reader["PreferenceNo"],
                        DueYear = (int)reader["DueYear"],
                        DueMonth = reader["DueMonth"].ToString(),
                        DueDay = (int)reader["DueDay"],
                        DueDate = (DateTime)reader["DueDate"],
                        Month = reader["Month"].ToString()
                    };
                }
                conn.Close();
            }

            return View("DefineFeeInstallment", model);
        }

        [HttpPost]
        public ActionResult EditInstallment(FeeInstallment model)
        {
            if (ModelState.IsValid)
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string query = $@"UPDATE FeeInstallments SET 
                        InstallmentName = '{model.InstallmentName.Replace("'", "''")}',
                        InstallmentPrintName = '{model.InstallmentPrintName.Replace("'", "''")}',
                        PreferenceNo = {model.PreferenceNo},
                        DueYear = {model.DueYear},
                        DueMonth = '{model.DueMonth}',
                        DueDay = {model.DueDay},
                        DueDate = '{model.DueDate}',
                        Month = '{model.Month}',
                        ModifiedDate = '{DateTime.Now}'
                        WHERE InstallmentId = {model.InstallmentId} AND IsDeleted = 0";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                ViewBag.Message = "Installment updated successfully.";
            }

            return View("DefineFeeInstallment", model);
        }


        public ActionResult DefineFeeInstallment()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            var model = new FeeInstallment();

           
                string query = "SELECT ISNULL(MAX(PreferenceNo), 0) + 1 FROM FeeInstallments WHERE IsDeleted = 0";
                SqlCommand cmd = new SqlCommand(query);
                
               
           
            return View(model);
        }

        [HttpPost]
        public ActionResult DefineFeeInstallment(FeeInstallment model)
        {
            if (ModelState.IsValid)
            {

                    string checkQuery = @"SELECT COUNT(*) FROM FeeInstallments 
                                  WHERE IsDeleted = 0 
                                  AND InstallmentName = @Name 
                                  AND GroupId = @GroupId 
                                  AND DueDate = @DueDate";

                    SqlCommand checkCmd = new SqlCommand(checkQuery);
                    checkCmd.Parameters.AddWithValue("@Name", model.InstallmentName);
                    checkCmd.Parameters.AddWithValue("@GroupId", model.GroupId ?? (object)DBNull.Value);
                    checkCmd.Parameters.AddWithValue("@DueDate", model.DueDate ?? (object)DBNull.Value);

                    
                    //int existingCount = (int)checkCmd.ExecuteScalar();

                    //if (existingCount > 0)
                    //{
                    //    ViewBag.Message = "❌ Duplicate record exists for this group and due date.";
                    //    ViewBag.MessageType = "error";
                    //    return View(model);
                    //}

                    string insertQuery = @"INSERT INTO FeeInstallments
                (InstallmentName, InstallmentPrintName, PreferenceNo,
                 DueYear, DueMonth, DueDay, DueDate,
                 DueOnYear, DueOnMonth, DueOnDay, DueOnDate,
                 Month, CreatedDate, IsDeleted, GroupId)
                VALUES
                (@InstallmentName, @InstallmentPrintName, @PreferenceNo,
                 @DueYear, @DueMonth, @DueDay, @DueDate,
                 @DueOnYear, @DueOnMonth, @DueOnDay, @DueOnDate,
                 @Month, @CreatedDate, 0, @GroupId)";

                    SqlCommand cmd = new SqlCommand(insertQuery);

                    cmd.Parameters.AddWithValue("@InstallmentName", model.InstallmentName ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@InstallmentPrintName", model.InstallmentPrintName ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@PreferenceNo", model.PreferenceNo);

                    cmd.Parameters.AddWithValue("@DueYear", model.DueYear);
                    cmd.Parameters.AddWithValue("@DueMonth", model.DueMonth ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@DueDay", model.DueDay);
                    cmd.Parameters.AddWithValue("@DueDate", model.DueDate ?? (object)DBNull.Value);

                    cmd.Parameters.AddWithValue("@DueOnYear", model.DueOnYear);
                    cmd.Parameters.AddWithValue("@DueOnMonth", model.DueOnMonth ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@DueOnDay", model.DueOnDay);
                    cmd.Parameters.AddWithValue("@DueOnDate", model.DueOnDate ?? (object)DBNull.Value);

                    cmd.Parameters.AddWithValue("@Month", model.Month ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@CreatedDate", DateTime.Now);
                    cmd.Parameters.AddWithValue("@GroupId", model.GroupId ?? (object)DBNull.Value);

                  
                }

                ModelState.Clear();
                TempData["Message"] = "✅ Installment saved successfully.";
                TempData["MessageType"] = "success";
                return RedirectToAction("DefineFeeInstallment");
        }

           
       



        public ActionResult GetFeeInstallments()
        {
            List<FeeInstallment> installments = new List<FeeInstallment>();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT InstallmentId, InstallmentName, InstallmentPrintName, PreferenceNo, DueDate,DueOndate FROM FeeInstallments WHERE IsDeleted = 0 ORDER BY PreferenceNo";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        installments.Add(new FeeInstallment
                        {
                            InstallmentId = Convert.ToInt32(reader["InstallmentId"]),
                            InstallmentName = reader["InstallmentName"].ToString(),
                            InstallmentPrintName = reader["InstallmentPrintName"].ToString(),
                            PreferenceNo = Convert.ToInt32(reader["PreferenceNo"]),
                            DueDate = reader["DueDate"] as DateTime?,
                            DueOnDate = reader["DueOndate"]as DateTime?
                        });
                    }
                }
            }

            return PartialView("_InstallmentTable", installments);
        }


        [HttpPost]
        public JsonResult DeleteInstallment(int id)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "UPDATE FeeInstallments SET IsDeleted = 1 WHERE InstallmentId = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            return Json(new { success = true, message = "Installment deleted successfully." });
        }

        [HttpPost]
        public JsonResult UpdateInstallment(int InstallmentId, string InstallmentName, string InstallmentPrintName, int PreferenceNo)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"UPDATE FeeInstallments 
                         SET InstallmentName = @Name, 
                             InstallmentPrintName = @PrintName,
                             PreferenceNo = @Pref 
                         WHERE InstallmentId = @Id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", InstallmentName);
                cmd.Parameters.AddWithValue("@PrintName", InstallmentPrintName);
                cmd.Parameters.AddWithValue("@Pref", PreferenceNo);
                cmd.Parameters.AddWithValue("@Id", InstallmentId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            return Json(new { success = true, message = "✅ Installment updated successfully." });
        }


        [HttpGet]
        public ActionResult DefineCategory()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            var list = new List<defineCategory>();
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT * FROM defineCategory WHERE IsDeleted = 0 ORDER BY CreatedDate DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new defineCategory
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Name = reader["Name"].ToString(),
                        CreatedDate = Convert.ToDateTime(reader["CreatedDate"]),
                        ModifiedDate = reader["ModifiedDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(reader["ModifiedDate"]),
                        IsDeleted = Convert.ToBoolean(reader["IsDeleted"])
                    });
                }
            }

            return View(list);
        }

      
        [HttpGet]
        public JsonResult IsCategoryNameExists(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return Json(false, JsonRequestBehavior.AllowGet);

            var exists = db.defineCategories
                           .Any(c => c.Name.ToLower() == name.ToLower() && !c.IsDeleted);
            return Json(exists, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
       
        public ActionResult DefineCategory(string Name)
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                TempData["Message"] = "Name cannot be empty.";
                TempData["MessageType"] = "error";
                return RedirectToAction("DefineCategory");
            }

            // Check for duplicate
            var exists = db.defineCategories.Any(c => c.Name.ToLower() == Name.ToLower() && !c.IsDeleted);
            if (exists)
            {
                TempData["Message"] = "This category name already exists.";
                TempData["MessageType"] = "error";
                return RedirectToAction("DefineCategory");
            }

            // Save if valid
            var newCategory = new defineCategory
            {
                Name = Name.Trim(),
                CreatedDate = DateTime.Now,
                IsDeleted = false
            };
            db.defineCategories.Add(newCategory);
            db.SaveChanges();

            TempData["Message"] = "Category added successfully.";
            TempData["MessageType"] = "success";
            return RedirectToAction("DefineCategory");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult DeleteCategory(int id)
        {
            try
            {
                var category = db.defineCategories.FirstOrDefault(c => c.Id == id && !c.IsDeleted);
                if (category == null)
                {
                    return Json(new { success = false, message = "Category not found." });
                }

                category.IsDeleted = true;
                category.ModifiedDate = DateTime.Now;
                db.SaveChanges();

                return Json(new { success = true, message = "Category deleted successfully." });
            }
            catch
            {
                return Json(new { success = false, message = "An error occurred during deletion." });
            }
        }




        public ActionResult DefineFeeHead()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            var model = new FeeHead();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string priorityQuery = "SELECT ISNULL(MAX(PriorityNumber), 0) + 1 FROM feeheads WHERE IsDeleted = 0";
                SqlCommand priorityCmd = new SqlCommand(priorityQuery, conn);
                model.PriorityNumber = Convert.ToInt32(priorityCmd.ExecuteScalar());

                string categoryQuery = "SELECT Id, Name FROM defineCategory WHERE IsDeleted = 0";
                SqlCommand categoryCmd = new SqlCommand(categoryQuery, conn);
                SqlDataReader reader = categoryCmd.ExecuteReader();

                var categoryTypes = new List<SelectListItem>();
                while (reader.Read())
                {
                    categoryTypes.Add(new SelectListItem
                    {
                        Value = reader["Id"].ToString(),    
                        Text = reader["Name"].ToString()
                    });
                }

                ViewBag.CategoryTypes = categoryTypes;
            }

            return View(model);
        }



        [HttpPost]
        public ActionResult DefineFeeHead(FeeHead model)
        {
            if (ModelState.IsValid)
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string query = $@"INSERT INTO FeeHeads
            (HeadName, HeadPrintName, HeadType, PriorityNumber, CategoryType, AccountLedger, TallyLedgerName, ShowInCertificate, FeeRefundable, CreatedDate, IsDeleted)
            VALUES
            ('{model.HeadName.Replace("'", "''")}',
             '{model.HeadPrintName.Replace("'", "''")}',
             '{model.HeadType}',
              {model.PriorityNumber ?? 0},
             '{model.CategoryType}',
             '{model.AccountLedger}',
             '{model.TallyLedgerName}',
             {(model.ShowInCertificate ? 1 : 0)},
             {(model.FeeRefundable ? 1 : 0)},
             '{DateTime.Now:yyyy-MM-dd HH:mm:ss}',
             0)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                ModelState.Clear();
                ViewBag.Message = "Fee Head saved successfully.";
                ViewBag.MessageType = "success";
                return View(new FeeHead());
            }

            ViewBag.Message = "Please correct the fields.";
            ViewBag.MessageType = "error";
            return View(model);
        }


        public ActionResult DefineFeeType()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            int nextPreference = 1;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT ISNULL(MAX(PreferenceNo), 0) + 1 FROM DefFeeType WHERE IsDeleted = 0";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                nextPreference = Convert.ToInt32(cmd.ExecuteScalar());
            }

            var model = new DefFeeType
            {
                PreferenceNo = nextPreference
            };

            ViewBag.FeeHeads = db.FeeHeads
                                 .Where(fh => !fh.IsDeleted)
                                 .ToList();

            return View(model);
        }


        // POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DefineFeeType(DefFeeType model, FormCollection form)
        {
            if (ModelState.IsValid)
            {
                model.CreatedDate = DateTime.Now;
                model.IsDeleted = false;

                db.DefFeeTypes.Add(model);
                db.SaveChanges();

                int feeTypeId = model.FeeTypeId;

                // Get selected head IDs
                string[] selectedHeads = form.GetValues("selectedHeads");

                if (selectedHeads != null)
                {
                    foreach (string headId in selectedHeads)
                    {
                        int feeHeadId = Convert.ToInt32(headId);

                        var map = new FeeTypeHeadMap
                        {
                            FeeTypeId = feeTypeId,
                            FeeHeadId = feeHeadId,
                            CreatedDate = DateTime.Now
                        };

                        db.FeeTypeHeadMaps.Add(map);
                    }

                    db.SaveChanges();
                }

                TempData["Message"] = "Fee Type and Head Mappings saved successfully.";
                TempData["MessageType"] = "success";

                return RedirectToAction("DefineFeeType");
            }

            // Reload fee heads on error
            ViewBag.FeeHeads = db.FeeHeads
                                 .Where(fh => !fh.IsDeleted)
                                 .ToList();

            ViewBag.Message = "Validation failed.";
            ViewBag.MessageType = "error";

            return View(model);
        }

        private List<FeeHead> LoadFeeHeads()
        {
            var feeHeads = new List<FeeHead>();
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT HeadId, HeadName FROM FeeHead WHERE IsDeleted = 0";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    feeHeads.Add(new FeeHead
                    {
                        FeeHeadId = Convert.ToInt32(reader["HeadId"]),
                        HeadName = reader["HeadName"].ToString()
                    });
                }
                conn.Close();
            }
            return feeHeads;
        }

        public JsonResult GetFeeTypeList()
        {

            using (var db = new SchoolManagementEntities())
            {
                var types = db.DefFeeTypes
                    .Where(t => !t.IsDeleted)
                    .Select(t => new
                    {
                        t.FeeTypeId,
                        t.FeeTypeName,
                        t.PreferenceNo,
                        FeeHeads = db.FeeTypeHeadMaps
                                     .Where(m => m.FeeTypeId == t.FeeTypeId)
                                     .Select(m => m.FeeHead.HeadName)
                                     .ToList()
                    }).ToList();

                return Json(types, JsonRequestBehavior.AllowGet);
            }
        }


        public JsonResult GetFeeHeadMappings(int feeTypeId)
        {
            var allHeads = db.FeeHeads.ToList(); // or relevant fetch
            var assignedIds = db.FeeTypeHeadMaps
                                .Where(x => x.FeeTypeId == feeTypeId)
                                .Select(x => x.FeeHeadId)
                                .ToList();

            return Json(new
            {
                AllHeads = allHeads.Select(h => new { h.FeeHeadId, h.HeadName }),
                SelectedHeadIds = assignedIds
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult UpdateFeeHeadMappings(int feeTypeId, List<int> selectedHeads)
        {
         
            var existing = db.FeeTypeHeadMaps.Where(m => m.FeeTypeId == feeTypeId);
            db.FeeTypeHeadMaps.RemoveRange(existing);
            db.SaveChanges();

            // Add new
            if (selectedHeads != null)
            {
                foreach (var headId in selectedHeads)
                {
                    db.FeeTypeHeadMaps.Add(new FeeTypeHeadMap
                    {
                        FeeTypeId = feeTypeId,
                        FeeHeadId = headId,
                        CreatedDate = DateTime.Now 
                    });
                }

            }

            db.SaveChanges();

            return Json(new { success = true, message = "Mappings updated." });
        }



        public ActionResult FeeTypeList()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            using (var db = new SchoolManagementEntities())
            {
                var types = db.DefFeeTypes.Where(d => !d.IsDeleted).ToList();
                return View(types);
            }
        }


        public JsonResult GetFeeHeadsByType(int feeTypeId)
        {
            using (var db = new SchoolManagementEntities())
            {
                var result = db.FeeTypeHeadMaps
                    .Where(map => map.FeeTypeId == feeTypeId)
                    .Select(map => map.FeeHead.HeadName)
                    .ToList();

                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult EditFeeType(int id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            using (var db = new SchoolManagementEntities())
            {
                var feeType = db.DefFeeTypes.Find(id);
                if (feeType == null)
                {
                    TempData["Message"] = "Fee type not found.";
                    TempData["MessageType"] = "error";
                    return RedirectToAction("FeeTypeList");
                }

                // Load all fee heads
                var allHeads = db.FeeHeads.Where(f => !f.IsDeleted).ToList();

                // Load selected head IDs
                var selectedHeadIds = db.FeeTypeHeadMaps
                                        .Where(m => m.FeeTypeId == id)
                                        .Select(m => m.FeeHeadId)
                                        .ToList();

                ViewBag.FeeHeads = allHeads;
                ViewBag.SelectedHeadIds = selectedHeadIds;

                return View(feeType);
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditFeeType(DefFeeType model, FormCollection form)
        {
            if (!ModelState.IsValid)
            {
                using (var db = new SchoolManagementEntities())
                {
                    ViewBag.FeeHeads = db.FeeHeads.Where(f => !f.IsDeleted).ToList();
                    ViewBag.SelectedHeadIds = db.FeeTypeHeadMaps
                                                 .Where(m => m.FeeTypeId == model.FeeTypeId)
                                                 .Select(m => m.FeeHeadId)
                                                 .ToList();

                    TempData["Message"] = "Validation error.";
                    TempData["MessageType"] = "error";

                    return View(model);
                }
            }

            using (var db = new SchoolManagementEntities())
            {
                var existing = db.DefFeeTypes.Find(model.FeeTypeId);
                if (existing == null)
                {
                    TempData["Message"] = "Fee type not found.";
                    TempData["MessageType"] = "error";
                    return RedirectToAction("FeeTypeList");
                }

                // Update fee type fields
                existing.FeeTypeName = model.FeeTypeName;
                existing.PreferenceNo = model.PreferenceNo;
                existing.ModifiedDate = DateTime.Now;

                // Delete old mappings
                var oldMappings = db.FeeTypeHeadMaps.Where(m => m.FeeTypeId == model.FeeTypeId);
                db.FeeTypeHeadMaps.RemoveRange(oldMappings);

                // Add new mappings
                string[] selectedHeads = form.GetValues("selectedHeads");
                if (selectedHeads != null)
                {
                    foreach (var headId in selectedHeads)
                    {
                        db.FeeTypeHeadMaps.Add(new FeeTypeHeadMap
                        {
                            FeeTypeId = model.FeeTypeId,
                            FeeHeadId = Convert.ToInt32(headId),
                            CreatedDate = DateTime.Now
                        });
                    }
                }

                db.SaveChanges();

                TempData["Message"] = "Fee type updated successfully.";
                TempData["MessageType"] = "success";
                return RedirectToAction("FeeTypeList");
            }
        }




        public ActionResult DashBoard()
        {
            return View();
        }


















        [HttpGet]
        public ActionResult ListInstallments(string searchName = "", string searchMonth = "")
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            List<FeeInstallment> installments = new List<FeeInstallment>();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = $@"SELECT * FROM FeeInstallments 
                    WHERE IsDeleted = 0
                    AND ('{searchName}' = '' OR InstallmentName LIKE '%{searchName.Replace("'", "''")}%')
                    AND ('{searchMonth}' = '' OR Month = '{searchMonth}')
                    ORDER BY InstallmentId DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    installments.Add(new FeeInstallment
                    {
                        InstallmentId = (int)reader["InstallmentId"],
                        InstallmentName = reader["InstallmentName"].ToString(),
                        InstallmentPrintName = reader["InstallmentPrintName"].ToString(),
                        PreferenceNo = (int)reader["PreferenceNo"],
                        DueYear = (int)reader["DueYear"],
                        DueMonth = reader["DueMonth"].ToString(),
                        DueDay = (int)reader["DueDay"],
                        DueDate = (DateTime)reader["DueDate"],
                        Month = reader["Month"].ToString(),
                        CreatedDate = (DateTime)reader["CreatedDate"]
                    });
                }

                conn.Close();
            }

            ViewBag.SearchName = searchName;
            ViewBag.SearchMonth = searchMonth;

            return View(installments);
        }

       


        public ActionResult DefineBank()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            return View();
        }


        [HttpPost]
        public ActionResult DefineBank(BankDetail model)
        {
            if (ModelState.IsValid)
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string query = $@"INSERT INTO BankDetails
                (BankName, AccountNumber, Mobile, Address, IFSCCode, BSRCode, IsSchool, CreatedDate, IsDeleted)
                VALUES
                ('{model.BankName.Replace("'", "''")}',
                 '{model.AccountNumber.Replace("'", "''")}',
                 '{model.Mobile}',
                 '{model.Address}',
                 '{model.IFSCCode}',
                 '{model.BSRCode}',
                 {(model.IsSchool ? 1 : 0)},
                 '{DateTime.Now:yyyy-MM-dd HH:mm:ss}',
                 0)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                ModelState.Clear();
                ViewBag.Message = "Bank details saved successfully.";
                ViewBag.MessageType = "success";
                return View(new BankDetail());
            }

            ViewBag.Message = "Please correct the errors and try again.";
            ViewBag.MessageType = "error";
            return View(model);
        }


        //[HttpGet]
        //public ActionResult ListBanks(string searchBank = "")

        //{

        //    if (Session["UserId"] == null)
        //    {
        //        return RedirectToAction("Login", "Home");
        //    }
        //    List<BankDetail> banks = new List<BankDetail>();

        //    using (SqlConnection conn = new SqlConnection(connStr))
        //    {
        //        string query = @"SELECT * FROM BankDetails 
        //                 WHERE IsDeleted = 0 
        //                 AND (@search = '' OR BankName LIKE '%' + @search + '%')
        //                 ORDER BY BankName";

        //        SqlCommand cmd = new SqlCommand(query, conn);
        //        cmd.Parameters.AddWithValue("@search", searchBank ?? "");

        //        conn.Open();
        //        SqlDataReader reader = cmd.ExecuteReader();

        //        while (reader.Read())
        //        {
        //            banks.Add(new BankDetail
        //            {
        //                BankId = (int)reader["BankId"],
        //                BankName = reader["BankName"].ToString(),
        //                AccountNumber = reader["AccountNumber"].ToString(),
        //                Mobile = reader["Mobile"].ToString(),
        //                Address = reader["Address"].ToString(),
        //                IFSCCode = reader["IFSCCode"].ToString(),
        //                BSRCode = reader["BSRCode"].ToString(),
        //                IsSchool = (bool)reader["IsSchool"]
        //            });
        //        }

        //        conn.Close();
        //    }

        //    ViewBag.SearchBank = searchBank;
        //    return View(banks);
        //}


        [HttpGet]
        public JsonResult GetAllBanks()
        {
            List<BankDetail> banks = new List<BankDetail>();

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string query = @"SELECT * FROM BankDetails WHERE IsDeleted = 0 ORDER BY BankName";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            banks.Add(new BankDetail
                            {
                                BankId = Convert.ToInt32(reader["BankId"]),
                                BankName = reader["BankName"].ToString(),
                                AccountNumber = reader["AccountNumber"].ToString(),
                                Mobile = reader["Mobile"].ToString(),
                                Address = reader["Address"].ToString(),
                                IFSCCode = reader["IFSCCode"].ToString(),
                                BSRCode = reader["BSRCode"].ToString(),
                                IsSchool = Convert.ToBoolean(reader["IsSchool"])
                            });
                        }
                    }
                }

                return Json(banks, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }



        [HttpPost]
        public JsonResult UpdateBank(BankDetail model)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string query = @"UPDATE BankDetails SET 
                BankName = @BankName,
                AccountNumber = @AccountNumber,
                Mobile = @Mobile,
                Address = @Address,
                IFSCCode = @IFSCCode,
                BSRCode = @BSRCode,
                IsSchool = @IsSchool,
                ModifiedDate = GETDATE()
                WHERE BankId = @BankId";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@BankName", model.BankName ?? "");
                    cmd.Parameters.AddWithValue("@AccountNumber", model.AccountNumber ?? "");
                    cmd.Parameters.AddWithValue("@Mobile", model.Mobile ?? "");
                    cmd.Parameters.AddWithValue("@Address", model.Address ?? "");
                    cmd.Parameters.AddWithValue("@IFSCCode", model.IFSCCode ?? "");
                    cmd.Parameters.AddWithValue("@BSRCode", model.BSRCode ?? "");
                    cmd.Parameters.AddWithValue("@IsSchool", model.IsSchool);
                    cmd.Parameters.AddWithValue("@BankId", model.BankId);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    conn.Close();

                    return Json(new { success = rowsAffected > 0 });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }


        [HttpPost]
        public JsonResult DeleteBank(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string query = "UPDATE BankDetails SET IsDeleted = 1 WHERE BankId = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rows > 0)
                        return Json(new { success = true, message = "Bank deleted successfully." });
                    else
                        return Json(new { success = false, message = "Bank not found." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }



        public ActionResult ExportBanksStyled(string searchBank = "")
        {
            var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("BankDetails");

            ws.Cell(1, 1).Value = "Bank Name";
            ws.Cell(1, 2).Value = "Account Number";
            ws.Cell(1, 3).Value = "Mobile";
            ws.Cell(1, 4).Value = "Address";
            ws.Cell(1, 5).Value = "IFSC Code";
            ws.Cell(1, 6).Value = "BSR Code";
            ws.Cell(1, 7).Value = "Is School";

            int row = 2;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"SELECT * FROM BankDetails 
                         WHERE IsDeleted = 0 AND 
                         (@search = '' OR BankName LIKE '%' + @search + '%')";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@search", searchBank ?? "");

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    ws.Cell(row, 1).Value = reader["BankName"].ToString();
                    ws.Cell(row, 2).Value = reader["AccountNumber"].ToString();
                    ws.Cell(row, 3).Value = reader["Mobile"].ToString();
                    ws.Cell(row, 4).Value = reader["Address"].ToString();
                    ws.Cell(row, 5).Value = reader["IFSCCode"].ToString();
                    ws.Cell(row, 6).Value = reader["BSRCode"].ToString();
                    ws.Cell(row, 7).Value = ((bool)reader["IsSchool"]) ? "Yes" : "No";
                    row++;
                }

                conn.Close();
            }


            var headerRange = ws.Range(1, 1, 1, 7);
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.AshGrey;
            headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            ws.RangeUsed().SetAutoFilter();
            ws.Columns().AdjustToContents();


            using (var ms = new MemoryStream())
            {
                wb.SaveAs(ms);
                ms.Position = 0;
                return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "BankDetails.xlsx");
            }
        }

       

        private List<SelectListItem> GetFeeGroupsFromDatabase()
        {
            var list = new List<SelectListItem>();
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT GroupName FROM FeeGroups WHERE IsDeleted = 0"; 
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                var added = new HashSet<string>();
                while (reader.Read())
                {
                    string value = reader[0].ToString();
                    if (added.Add(value))
                    {
                        list.Add(new SelectListItem { Text = value, Value = value });
                    }
                }
            }
            return list;
        }


        private List<SelectListItem> GetFeeGroupList()
        {
            return new List<SelectListItem>
    {
        new SelectListItem { Text = "IX-X", Value = "IX-X" },
        new SelectListItem { Text = "XI-XII", Value = "XI-XII" }
    };
        }

        private List<SelectListItem> GetDropdown(string query)
        {
            var values = new HashSet<string>(); 
            var list = new List<SelectListItem>();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string value = reader[0].ToString();
                    if (values.Add(value)) 
                    {
                        list.Add(new SelectListItem
                        {
                            Text = value,
                            Value = value
                        });
                    }
                }
            }

            return list;
        }
        private List<SelectListItem> GetFeeTypeDropdown()
        {
            var feeTypes = new HashSet<string>();
            var list = new List<SelectListItem>();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT FeeTypeName FROM DefFeeType WHERE IsDeleted = 0"; 
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string type = reader["FeeTypeName"].ToString();
                    if (feeTypes.Add(type)) 
                    {
                        list.Add(new SelectListItem
                        {
                            Text = type,
                            Value = type
                        });
                    }
                }
            }

            return list;
        }



        private List<FeeGroupHeadItem> LoadFeeHeadsFromDb()
        {
            var heads = new List<FeeGroupHeadItem>();
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT FeeHeadId, HeadType, HeadName FROM FeeHeads WHERE IsDeleted = 0";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    heads.Add(new FeeGroupHeadItem
                    {
                        HeadId = (int)reader["FeeHeadId"],
                        FeeType = reader["HeadType"].ToString(),
                        FeeHead = reader["HeadName"].ToString()
                    });
                }
            }
            return heads;
        }

        private void LoadMappingsIntoModel(FeeGroupMappingViewModel model)
        {
            if (string.IsNullOrEmpty(model.SelectedFeeGroup) || model.FeeHeads == null || model.FeeHeads.Count == 0)
                return;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                foreach (var head in model.FeeHeads)
                {
                    string query = @"SELECT ScheduleType, Installment, FeeAccount, FeePostAccount, DefFeeType
                             FROM FeeGroupFeeHeadMappings
                             WHERE FeeGroup = @FeeGroup AND FeeHeadId = @HeadId";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@FeeGroup", model.SelectedFeeGroup);
                        cmd.Parameters.AddWithValue("@HeadId", head.HeadId);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                head.Selected = true;
                                head.ScheduleType = reader["ScheduleType"]?.ToString();
                                head.Installment = reader["Installment"]?.ToString();
                                head.FeeAccount = reader["FeeAccount"]?.ToString();
                                head.FeePostAccount = reader["FeePostAccount"]?.ToString();
                                head.DefFeeType = reader["DefFeeType"]?.ToString();
                            }
                        }
                    }
                }

                conn.Close();
            }
        }

        private List<FeeGroupHeadItem> LoadFeeHeadsWithMappings(string feeGroup)
        {
            var result = new List<FeeGroupHeadItem>();

            string query = @"
        SELECT fh.FeeHeadId, fh.HeadName,
               ISNULL(m.Installment, '') AS Installment,
               ISNULL(m.FeeAccount, '') AS FeeAccount,
               ISNULL(m.FeePostAccount, '') AS FeePostAccount,
               ISNULL(m.DefFeeType, '') AS DefFeeType
        FROM FeeHeads fh
        LEFT JOIN FeeGroupFeeHeadMappings m
            ON m.FeeHeadId = fh.FeeHeadId AND m.FeeGroup = @FeeGroup
        WHERE fh.IsDeleted = 0";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@FeeGroup", feeGroup);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    result.Add(new FeeGroupHeadItem
                    {
                        HeadId = Convert.ToInt32(reader["FeeHeadId"]),
                        FeeHead = reader["HeadName"].ToString(),
                        Installment = reader["Installment"].ToString(),
                        FeeAccount = reader["FeeAccount"].ToString(),
                        FeePostAccount = reader["FeePostAccount"].ToString(),
                        DefFeeType = reader["DefFeeType"].ToString(),
                        Selected = !string.IsNullOrEmpty(reader["Installment"].ToString()) // mark as selected if mapping exists
                    });
                }
            }

            return result;
        }


        public ActionResult FeeGroupToHead(string feeGroup = null)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            var model = new FeeGroupMappingViewModel
            {
                SelectedFeeGroup = feeGroup,
                FeeGroups = GetFeeGroupsFromDatabase(),
                FeeAccounts = GetDropdown("SELECT AccountName FROM FeeAccounts WHERE IsDeleted = 0"),
                FeePostAccounts = GetDropdown("SELECT AccountName FROM FeeAccounts WHERE IsDeleted = 0"),
                Installments = GetDropdown("SELECT InstallmentName FROM FeeInstallments WHERE IsDeleted = 0"),
                DefFeeType = GetFeeTypeDropdown(),
                FeeHeads = new List<FeeGroupHeadItem>()
            };

            if (!string.IsNullOrEmpty(feeGroup))
            {
                model.FeeHeads = LoadFeeHeadsWithMappings(feeGroup);
            }

            foreach (var head in model.FeeHeads)
            {
                //head.Selected = false;
            }

            return View(model);
        }


        //[HttpPost]
        //public ActionResult FeeGroupToHead(FeeGroupMappingViewModel model)
        //{
        //    if (string.IsNullOrEmpty(model.SelectedFeeGroup))
        //    {
        //        TempData["Error"] = "Please select a Fee Group.";
        //        RefillDropdowns(model);
        //        model.FeeHeads = LoadFeeHeadsWithMappings(model.SelectedFeeGroup);
        //        return View(model);
        //    }

        //    if (model.FeeHeads == null || !model.FeeHeads.Any(h => h.Selected))
        //    {
        //        TempData["Error"] = "No fee heads were selected to save.";
        //        RefillDropdowns(model);
        //        model.FeeHeads = LoadFeeHeadsWithMappings(model.SelectedFeeGroup);
        //        return View(model);
        //    }

        //    int mappingsSaved = 0;
        //    using (SqlConnection conn = new SqlConnection(connStr))
        //    {
        //        conn.Open();

        //        foreach (var head in model.FeeHeads.Where(h => h.Selected))
        //        {
        //            if (string.IsNullOrWhiteSpace(head.DefFeeType) ||
        //                string.IsNullOrWhiteSpace(head.Installment) ||
        //                string.IsNullOrWhiteSpace(head.FeeAccount) ||
        //                string.IsNullOrWhiteSpace(head.FeePostAccount))
        //            {
        //                TempData["Error"] = "All selected Fee Heads must have all fields filled.";
        //                RefillDropdowns(model);
        //                model.FeeHeads = LoadFeeHeadsWithMappings(model.SelectedFeeGroup);
        //                return View(model);
        //            }

        //            // NEW: Enhanced duplicate check
        //            string duplicateCheckQuery = @"
        //        SELECT COUNT(*) FROM FeeGroupFeeHeadMappings
        //        WHERE FeeGroup = @FeeGroup AND FeeHeadId = @HeadId 
        //        AND DefFeeType = @DefFeeType AND Installment = @Installment";

        //            SqlCommand dupCheckCmd = new SqlCommand(duplicateCheckQuery, conn);
        //            dupCheckCmd.Parameters.AddWithValue("@FeeGroup", model.SelectedFeeGroup);
        //            dupCheckCmd.Parameters.AddWithValue("@HeadId", head.HeadId);
        //            dupCheckCmd.Parameters.AddWithValue("@DefFeeType", head.DefFeeType ?? "");
        //            dupCheckCmd.Parameters.AddWithValue("@Installment", head.Installment);

        //            int duplicateExists = (int)dupCheckCmd.ExecuteScalar();
        //            if (duplicateExists > 0)
        //            {
        //                continue; // Skip saving duplicate mapping
        //            }

        //            // Insert mapping (since it's not a duplicate)
        //            string insertQuery = @"
        //        INSERT INTO FeeGroupFeeHeadMappings
        //        (FeeGroup, FeeHeadId, ScheduleType, Installment, FeeAccount, FeePostAccount, DefFeeType)
        //        VALUES
        //        (@FeeGroup, @HeadId, @ScheduleType, @Installment, @FeeAccount, @FeePostAccount, @DefFeeType)";

        //            SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
        //            insertCmd.Parameters.AddWithValue("@FeeGroup", model.SelectedFeeGroup);
        //            insertCmd.Parameters.AddWithValue("@HeadId", head.HeadId);
        //            insertCmd.Parameters.AddWithValue("@ScheduleType", head.ScheduleType ?? "");
        //            insertCmd.Parameters.AddWithValue("@Installment", head.Installment);
        //            insertCmd.Parameters.AddWithValue("@FeeAccount", head.FeeAccount);
        //            insertCmd.Parameters.AddWithValue("@FeePostAccount", head.FeePostAccount);
        //            insertCmd.Parameters.AddWithValue("@DefFeeType", head.DefFeeType ?? "");
        //            insertCmd.ExecuteNonQuery();

        //            mappingsSaved++;
        //        }

        //        conn.Close();
        //    }

        //    if (mappingsSaved > 0)
        //    {
        //        TempData["Message"] = "Mappings saved successfully.";
        //        TempData["MessageType"] = "success";
        //    }
        //    else
        //    {
        //        TempData["Message"] = "No new mappings were saved. Possible duplicates were ignored.";
        //        TempData["MessageType"] = "warning";
        //    }

        //    return RedirectToAction("FeeGroupToHead", new { feeGroup = model.SelectedFeeGroup });
        //}



        [HttpPost]
        public ActionResult FeeGroupToHead(FeeGroupMappingViewModel model)
        {
            if (string.IsNullOrEmpty(model.SelectedFeeGroup))
            {
                TempData["Message"] = "Please select a Fee Group.";
                TempData["MessageType"] = "danger";
                RefillDropdowns(model);
                model.FeeHeads = LoadFeeHeadsWithMappings(null);
                return View(model);
            }

            if (model.FeeHeads == null || !model.FeeHeads.Any(h => h.Selected))
            {
                TempData["Message"] = "Please select at least one fee head to save.";
                TempData["MessageType"] = "danger";
                RefillDropdowns(model);
                model.FeeHeads = LoadFeeHeadsWithMappings(model.SelectedFeeGroup);
                return View(model);
            }

            int mappingsSaved = 0;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                foreach (var head in model.FeeHeads.Where(h => h.Selected))
                {
                    if (string.IsNullOrWhiteSpace(head.DefFeeType) ||
                        string.IsNullOrWhiteSpace(head.Installment) ||
                        string.IsNullOrWhiteSpace(head.FeeAccount) ||
                        string.IsNullOrWhiteSpace(head.FeePostAccount))
                    {
                        TempData["Message"] = "All fields must be selected for every checked fee head.";
                        TempData["MessageType"] = "danger";
                        RefillDropdowns(model);
                        model.FeeHeads = LoadFeeHeadsWithMappings(model.SelectedFeeGroup);
                        return View(model);
                    }

                    string checkQuery = @"
                SELECT COUNT(*) FROM FeeGroupFeeHeadMappings
                WHERE FeeGroup = @FeeGroup AND FeeHeadId = @HeadId
                AND Installment = @Installment AND DefFeeType = @DefFeeType";

                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@FeeGroup", model.SelectedFeeGroup);
                    checkCmd.Parameters.AddWithValue("@HeadId", head.HeadId);
                    checkCmd.Parameters.AddWithValue("@Installment", head.Installment);
                    checkCmd.Parameters.AddWithValue("@DefFeeType", head.DefFeeType ?? "");

                    int exists = (int)checkCmd.ExecuteScalar();
                    if (exists > 0)
                        continue;

                    string insertQuery = @"
                INSERT INTO FeeGroupFeeHeadMappings
                (FeeGroup, FeeHeadId, ScheduleType, Installment, FeeAccount, FeePostAccount, DefFeeType)
                VALUES
                (@FeeGroup, @HeadId, @ScheduleType, @Installment, @FeeAccount, @FeePostAccount, @DefFeeType)";

                    SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
                    insertCmd.Parameters.AddWithValue("@FeeGroup", model.SelectedFeeGroup);
                    insertCmd.Parameters.AddWithValue("@HeadId", head.HeadId);
                    insertCmd.Parameters.AddWithValue("@ScheduleType", head.ScheduleType ?? "");
                    insertCmd.Parameters.AddWithValue("@Installment", head.Installment);
                    insertCmd.Parameters.AddWithValue("@FeeAccount", head.FeeAccount);
                    insertCmd.Parameters.AddWithValue("@FeePostAccount", head.FeePostAccount);
                    insertCmd.Parameters.AddWithValue("@DefFeeType", head.DefFeeType ?? "");
                    insertCmd.ExecuteNonQuery();

                    mappingsSaved++;
                }

                conn.Close();
            }

            if (mappingsSaved > 0)
            {
                TempData["Message"] = $"{mappingsSaved} mapping(s) saved successfully.";
                TempData["MessageType"] = "success";
            }
            else
            {
                TempData["Message"] = "No new mappings were saved (possible duplicates or empty data).";
                TempData["MessageType"] = "warning";
            }

            return RedirectToAction("FeeGroupToHead", new { feeGroup = model.SelectedFeeGroup });
        }


        [HttpPost]
        public JsonResult SaveMapping(FeeGroupHeadItem item, string feeGroup)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string checkQuery = @"SELECT COUNT(*) FROM FeeGroupFeeHeadMappings WHERE FeeGroup = @FeeGroup AND FeeHeadId = @HeadId";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@FeeGroup", feeGroup);
                    checkCmd.Parameters.AddWithValue("@HeadId", item.HeadId);
                    int exists = (int)checkCmd.ExecuteScalar();

                    if (exists == 0)
                    {
                        string insert = @"INSERT INTO FeeGroupFeeHeadMappings
                (FeeGroup, FeeHeadId, ScheduleType, Installment, FeeAccount, FeePostAccount, DefFeeType)
                VALUES
                (@FeeGroup, @HeadId, @ScheduleType, @Installment, @FeeAccount, @FeePostAccount, @DefFeeType)";

                        SqlCommand insertCmd = new SqlCommand(insert, conn);
                        insertCmd.Parameters.AddWithValue("@FeeGroup", feeGroup);
                        insertCmd.Parameters.AddWithValue("@HeadId", item.HeadId);
                        insertCmd.Parameters.AddWithValue("@ScheduleType", item.ScheduleType ?? "");
                        insertCmd.Parameters.AddWithValue("@Installment", item.Installment ?? "");
                        insertCmd.Parameters.AddWithValue("@FeeAccount", item.FeeAccount ?? "");
                        insertCmd.Parameters.AddWithValue("@FeePostAccount", item.FeePostAccount ?? "");
                        insertCmd.Parameters.AddWithValue("@DefFeeType", item.DefFeeType ?? "");
                        insertCmd.ExecuteNonQuery();
                    }
                }

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        [HttpPost]
        public JsonResult DeleteMapping(int headId, string feeGroup)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string update = @"UPDATE FeeGroupFeeHeadMappings
                              SET IsDeleted = 1, ModifiedDate = GETDATE()
                              WHERE FeeGroup = @FeeGroup AND FeeHeadId = @HeadId";

                    SqlCommand cmd = new SqlCommand(update, conn);
                    cmd.Parameters.AddWithValue("@FeeGroup", feeGroup);
                    cmd.Parameters.AddWithValue("@HeadId", headId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }









        private void RefillDropdowns(FeeGroupMappingViewModel model)
        {
            model.FeeGroups = GetFeeGroupsFromDatabase();
            model.FeeAccounts = GetDropdown("SELECT AccountName FROM FeeAccounts WHERE IsDeleted = 0");
            model.FeePostAccounts = GetDropdown("SELECT AccountName FROM FeeAccounts WHERE IsDeleted = 0");
            model.Installments = GetDropdown("SELECT InstallmentName FROM FeeInstallments WHERE IsDeleted = 0");
            model.DefFeeType = GetFeeTypeDropdown();
        }



        public ActionResult AssignAmountGroup()
        {

            return View();
        }

        [HttpGet]
        public JsonResult GetFeeGroups()
        {
            var groups = db.FeeGroups
                .Where(x => !(x.IsDeleted ?? false))
                .Select(g => new { g.GroupId, g.GroupName })
                .ToList();
            return Json(groups, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetInstallments(int groupId)
        {

            var installments = db.FeeInstallments
                .Where(i => i.GroupId == groupId && !(i.IsDeleted == false))
                .Select(i => new { i.InstallmentId, i.InstallmentName })
                .ToList();
            return Json(installments, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetFeeHeads(int groupId, int installmentId)
        {
            var mappedHeads = (from map in db.FeeGroupFeeHeadMappings
                               join fh in db.FeeHeads on map.FeeHeadId equals fh.FeeHeadId
                               where map.FeeGroup == groupId.ToString() && map.Installment == installmentId.ToString() && !fh.IsDeleted
                               select new
                               {
                                   fh.FeeHeadId,
                                   fh.HeadName,
                                   Amount = db.FeeGroupAmountMappings
                                       .Where(x => x.FeeGroup == groupId.ToString() &&
                                                   x.Installment == installmentId.ToString() &&
                                                   x.FeeHeadId == fh.FeeHeadId)
                                       .Select(x => x.Amount)
                                       .FirstOrDefault()
                               }).ToList();

            return Json(mappedHeads, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult SaveFeeAmounts(int groupId, int installmentId, List<FeeAmountDTO> amounts)
        {
            var existing = db.FeeGroupAmountMappings
                .Where(x => x.FeeGroup == groupId.ToString()     && x.Installment == installmentId.ToString())
                .ToList();

            db.FeeGroupAmountMappings.RemoveRange(existing);

            foreach (var item in amounts)
            {
                db.FeeGroupAmountMappings.Add(new FeeGroupAmountMapping
                {
                    FeeGroup = groupId.ToString(),
                    Installment = installmentId.ToString(),
                    FeeHeadId = item.FeeHeadId,
                    Amount = item.Amount,
                    CreatedDate = DateTime.Now,
                    IsDeleted = false
                });
            }

            db.SaveChanges();
            return Json(new { message = "Amounts saved successfully." });
        }


        public ActionResult DefineConcession(int? id)
        {
            if (Session["UserId"] == null)
                {
                    return RedirectToAction("Login", "Home");
                }
            FeeConcession concession = null;
            List<FeeConcession> list = new List<FeeConcession>();
            List<SelectListItem> types = new List<SelectListItem>();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("SELECT ConcessionId, ConcessionName FROM FeeConcessionType WHERE IsDeleted = 0", conn);
                SqlDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    types.Add(new SelectListItem
                    {
                        Value = rdr["ConcessionName"].ToString(), 
                        Text = rdr["ConcessionName"].ToString()
                    });
                }
                rdr.Close();

                // Load list of existing concessions
                SqlCommand listCmd = new SqlCommand("SELECT * FROM FeeConcessions WHERE IsDeleted = 0 ORDER BY ConcessionId DESC", conn);
                SqlDataReader reader = listCmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new FeeConcession
                    {
                        ConcessionId = (int)reader["ConcessionId"],
                        ConcessionName = reader["ConcessionName"].ToString(),
                        ConcessionType = reader["ConcessionType"].ToString(),
                        CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
                    });
                }
                reader.Close();

                // If in edit mode
                if (id.HasValue)
                {
                    SqlCommand editCmd = new SqlCommand("SELECT * FROM FeeConcessions WHERE ConcessionId = @Id", conn);
                    editCmd.Parameters.AddWithValue("@Id", id.Value);
                    SqlDataReader editReader = editCmd.ExecuteReader();
                    if (editReader.Read())
                    {
                        concession = new FeeConcession
                        {
                            ConcessionId = (int)editReader["ConcessionId"],
                            ConcessionName = editReader["ConcessionName"].ToString(),
                            ConcessionType = editReader["ConcessionType"].ToString()
                        };
                    }
                    editReader.Close();
                }

                conn.Close();
            }

            ViewBag.Types = types;
            ViewBag.List = list;
            ViewBag.EditConcession = concession;

            return View();
        }



        [HttpPost]
        public JsonResult SaveConcession(int? ConcessionId, string ConcessionName, string ConcessionType)
        {
            if (string.IsNullOrWhiteSpace(ConcessionName) || string.IsNullOrWhiteSpace(ConcessionType))
                return Json(new { success = false, message = "All fields are required." });

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string check = @"SELECT COUNT(*) FROM FeeConcessions 
                         WHERE ConcessionName = @Name AND ConcessionType = @Type 
                         AND IsDeleted = 0 AND (@Id IS NULL OR ConcessionId != @Id)";
                SqlCommand checkCmd = new SqlCommand(check, conn);
                checkCmd.Parameters.AddWithValue("@Name", ConcessionName.Trim());
                checkCmd.Parameters.AddWithValue("@Type", ConcessionType.Trim());
                checkCmd.Parameters.AddWithValue("@Id", (object)ConcessionId ?? DBNull.Value);

                int exists = (int)checkCmd.ExecuteScalar();
                if (exists > 0)
                    return Json(new { success = false, message = "Duplicate entry not allowed." });

                if (ConcessionId.HasValue && ConcessionId > 0)
                {
                    SqlCommand update = new SqlCommand(@"UPDATE FeeConcessions SET ConcessionName=@Name, ConcessionType=@Type, ModifiedDate=GETDATE() WHERE ConcessionId=@Id", conn);
                    update.Parameters.AddWithValue("@Name", ConcessionName);
                    update.Parameters.AddWithValue("@Type", ConcessionType);
                    update.Parameters.AddWithValue("@Id", ConcessionId);
                    update.ExecuteNonQuery();

                    return Json(new { success = true, message = "Updated successfully." });
                }
                else
                {
                    SqlCommand insert = new SqlCommand(@"INSERT INTO FeeConcessions (ConcessionName, ConcessionType, CreatedDate, IsDeleted) 
                                                 VALUES (@Name, @Type, GETDATE(), 0)", conn);
                    insert.Parameters.AddWithValue("@Name", ConcessionName);
                    insert.Parameters.AddWithValue("@Type", ConcessionType);
                    insert.ExecuteNonQuery();

                    return Json(new { success = true, message = "Created successfully." });
                }
            }
        }

        public JsonResult GetConcessionById(int id)
        {
            var model = new FeeConcession();
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM FeeConcessions WHERE ConcessionId = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                var rdr = cmd.ExecuteReader();
                if (rdr.Read())
                {
                    model.ConcessionId = (int)rdr["ConcessionId"];
                    model.ConcessionName = rdr["ConcessionName"].ToString();
                    model.ConcessionType = rdr["ConcessionType"].ToString();
                }
            }
            return Json(model, JsonRequestBehavior.AllowGet);
        }



        public ActionResult DeleteConcession(int id)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string softDelete = "UPDATE FeeConcessions SET IsDeleted = 1, ModifiedDate = GETDATE() WHERE ConcessionId = @Id";
                SqlCommand cmd = new SqlCommand(softDelete, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
                conn.Close();
            }

            TempData["Message"] = "Concession deleted successfully.";
            return RedirectToAction("DefineConcession");
        }



        private List<FeeConcession> GetConcessions()
        {
            List<FeeConcession> list = new List<FeeConcession>();
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT * FROM FeeConcessions WHERE IsDeleted = 0 ORDER BY ConcessionId DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new FeeConcession
                    {
                        ConcessionId = (int)reader["ConcessionId"],
                        ConcessionName = reader["ConcessionName"].ToString(),
                        ConcessionType = reader["ConcessionType"].ToString()
                    });
                }
            }
            return list;
        }


        public ActionResult DefineFeeHeadConcession()
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Home");

            LoadDropdowns();

            var feeHeads = db.FeeHeads
                .Where(f => !f.IsDeleted)
                .Select(f => new FeeGroupHeadItem
                {
                    HeadId = f.FeeHeadId,
                    FeeHead = f.HeadName
                }).ToList();

            ViewBag.FeeHeads = feeHeads; 

            return View();
        }





        private void LoadDropdowns()
        {
            ViewBag.ConcessionList = db.FeeConcessions
                .Where(c => !c.IsDeleted)
                .Select(c => new SelectListItem
                {
                    Value = c.ConcessionId.ToString(),
                    Text = c.ConcessionName
                }).ToList();

            ViewBag.Installments = db.FeeInstallments
                .Where(i => !i.IsDeleted)
                .Select(i => new SelectListItem
                {
                    Value = i.InstallmentId.ToString(),
                    Text = i.InstallmentName
                }).ToList();
        }

        [HttpGet]
        public JsonResult GetFeeHeads(string concessionId, string installmentId)
        {
            var feeHeads = db.FeeHeads
                .Where(f => !f.IsDeleted)
                .Select(f => new
                {
                    FeeHeadId = f.FeeHeadId,
                    HeadName = f.HeadName
                }).ToList();

            return Json(feeHeads, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public JsonResult SaveFeeHeadConcessions(FormCollection form)
        {
            string concessionId = form["ConcessionId"];
            string installment = form["Installment"];
            int rowsProcessed = 0;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                for (int i = 0; ; i++)
                {
                    string feeHeadId = form[$"items[{i}].FeeHeadId"];
                    if (feeHeadId == null) break;

                    bool selected = form[$"items[{i}].Selected"]?.ToLower() == "true";
                    if (!selected) continue;

                    decimal amount = 0;
                    decimal.TryParse(form[$"items[{i}].Amount"], out amount);
                    bool isPercent = form[$"items[{i}].IsPercent"]?.ToLower().Contains("true") == true;

                    string checkQuery = @"
                SELECT COUNT(*) FROM FeeHeadConcessions 
                WHERE ConcessionId = @ConcessionId AND Installment = @Installment 
                AND FeeHeadId = @FeeHeadId AND IsDeleted = 0";

                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@ConcessionId", concessionId);
                        checkCmd.Parameters.AddWithValue("@Installment", installment);
                        checkCmd.Parameters.AddWithValue("@FeeHeadId", feeHeadId);

                        int exists = (int)checkCmd.ExecuteScalar();

                        if (exists > 0)
                        {
                            string update = @"
                        UPDATE FeeHeadConcessions 
                        SET Amount = @Amount, IsPercent = @IsPercent, ModifiedDate = GETDATE()
                        WHERE ConcessionId = @ConcessionId AND Installment = @Installment 
                        AND FeeHeadId = @FeeHeadId AND IsDeleted = 0";

                            using (SqlCommand updateCmd = new SqlCommand(update, conn))
                            {
                                updateCmd.Parameters.AddWithValue("@Amount", amount);
                                updateCmd.Parameters.AddWithValue("@IsPercent", isPercent);
                                updateCmd.Parameters.AddWithValue("@ConcessionId", concessionId);
                                updateCmd.Parameters.AddWithValue("@Installment", installment);
                                updateCmd.Parameters.AddWithValue("@FeeHeadId", feeHeadId);
                                updateCmd.ExecuteNonQuery();
                                rowsProcessed++;
                            }
                        }
                        else
                        {
                            string insert = @"
                        INSERT INTO FeeHeadConcessions (ConcessionId, Installment, FeeHeadId, Amount, IsPercent)
                        VALUES (@ConcessionId, @Installment, @FeeHeadId, @Amount, @IsPercent)";

                            using (SqlCommand insertCmd = new SqlCommand(insert, conn))
                            {
                                insertCmd.Parameters.AddWithValue("@ConcessionId", concessionId);
                                insertCmd.Parameters.AddWithValue("@Installment", installment);
                                insertCmd.Parameters.AddWithValue("@FeeHeadId", feeHeadId);
                                insertCmd.Parameters.AddWithValue("@Amount", amount);
                                insertCmd.Parameters.AddWithValue("@IsPercent", isPercent);
                                insertCmd.ExecuteNonQuery();
                                rowsProcessed++;
                            }
                        }
                    }
                }

                conn.Close();
            }

            return Json(new
            {
                success = rowsProcessed > 0,
                message = rowsProcessed > 0 ? "Saved successfully." : "No items were selected."
            });
        }






        public ActionResult DefineConcessionType()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            return View();
        }
        [HttpPost]
        public ActionResult DefineConcessionType(string ConcessionName)
        {
            if (string.IsNullOrWhiteSpace(ConcessionName))
            {
                TempData["ToastError"] = "Concession name is required.";
                return RedirectToAction("DefineConcessionType");
            }

            string name = ConcessionName.Trim();

            var exists = db.FeeConcessionTypes.Any(c =>
                c.ConcessionName.ToLower() == name.ToLower() && c.IsDeleted == false);

            if (exists)
            {
                TempData["ToastError"] = "This concession type already exists.";
                return RedirectToAction("DefineConcessionType");
            }

            try
            {
                db.FeeConcessionTypes.Add(new FeeConcessionType
                {
                    ConcessionName = name.Length > 100 ? name.Substring(0, 100) : name,
                    CreatedDate = DateTime.Now,
                    ModifiedDate = DateTime.Now,
                    IsDeleted = false
                });

                db.SaveChanges();
                TempData["ToastSuccess"] = "Concession type saved successfully.";
            }
            catch (DbEntityValidationException ex)
            {
                var messages = ex.EntityValidationErrors
                    .SelectMany(e => e.ValidationErrors)
                    .Select(e => $"Property: {e.PropertyName}, Error: {e.ErrorMessage}");

                TempData["ToastError"] = "Validation error: " + string.Join(" | ", messages);
            }
            catch (Exception ex)
            {
                TempData["ToastError"] = "Unexpected error: " + ex.Message;
            }

            return RedirectToAction("DefineConcessionType");
        }






        public ActionResult ViewConcessionTypes()
        {
            try
            {
                var list = db.FeeConcessionTypes
                             .Where(c => c.IsDeleted == false)
                             .OrderByDescending(c => c.ConcessionId)
                             .ToList();

                return PartialView("_ConcessiontypeList", list);
            }
            catch (Exception ex)
            {
                return Content("ERROR: " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult DeleteConcessionType(int id)
        {
            try
            {
                var item = db.FeeConcessionTypes.FirstOrDefault(x => x.ConcessionId == id);
                if (item == null)
                {
                    return Json(new { success = false, message = "Concession type not found." });
                }

                item.IsDeleted = true;
                item.ModifiedDate = DateTime.Now;
                db.SaveChanges();

                return Json(new { success = true, message = "Deleted successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }



        public ActionResult AssignConcession(int? concessionId)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            ViewBag.ConcessionId = concessionId;
            ViewBag.ConcessionList = GetConcessionList();

            if (concessionId != null)
                ViewBag.FeeHeads = GetFeeHeadsWithConcession(concessionId.Value);
            else
                ViewBag.FeeHeads = GetAllFeeHeads();

            return View();
        }

        [HttpPost]
        public ActionResult AssignConcession(int concessionId, FormCollection form)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                   
                    var deleteCmd = new SqlCommand("DELETE FROM ConcessionFeeHeadMapping WHERE ConcessionId = @ConcessionId", conn);
                    deleteCmd.Parameters.AddWithValue("@ConcessionId", concessionId);
                    deleteCmd.ExecuteNonQuery();

                    foreach (string key in form.AllKeys)
                    {
                        if (key.StartsWith("amount_"))
                        {
                            int feeHeadId = int.Parse(key.Replace("amount_", ""));
                            decimal amount = decimal.Parse(form[key]);
                            bool isPercent = form["isPercent_" + feeHeadId] == "true";

                            var insertCmd = new SqlCommand(@"INSERT INTO ConcessionFeeHeadMapping 
                            (ConcessionId, FeeHeadId, Amount, IsPercent)
                            VALUES (@ConcessionId, @FeeHeadId, @Amount, @IsPercent)", conn);

                            insertCmd.Parameters.AddWithValue("@ConcessionId", concessionId);
                            insertCmd.Parameters.AddWithValue("@FeeHeadId", feeHeadId);
                            insertCmd.Parameters.AddWithValue("@Amount", amount);
                            insertCmd.Parameters.AddWithValue("@IsPercent", isPercent);

                            insertCmd.ExecuteNonQuery();
                        }
                    }

                    ViewBag.Message = "Concession mapping saved successfully!";
                    ViewBag.MessageType = "success";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Error: " + ex.Message;
                ViewBag.MessageType = "error";
            }

            ViewBag.ConcessionId = concessionId;
            ViewBag.ConcessionList = GetConcessionList();
            ViewBag.FeeHeads = GetFeeHeadsWithConcession(concessionId);

            return View();
        }

        public ActionResult GetConcessionList()
        {
            List<FeeConcession> list = new List<FeeConcession>();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("SELECT * FROM FeeConcessions WHERE IsDeleted = 0 ORDER BY ConcessionId DESC", conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new FeeConcession
                    {
                        ConcessionId = (int)reader["ConcessionId"],
                        ConcessionName = reader["ConcessionName"].ToString(),
                        ConcessionType = reader["ConcessionType"].ToString(),
                        CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
                    });
                }

                reader.Close();
                conn.Close();
            }

            return PartialView("_ConcessionList", list);
        }


        

        private List<FeeHeadDTO> GetAllFeeHeads()
        {
            var list = new List<FeeHeadDTO>();
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT FeeHeadId, HeadName FROM FeeHeads WHERE IsDeleted = 0", conn);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new FeeHeadDTO
                    {
                        FeeHeadId = Convert.ToInt32(reader["FeeHeadId"]),
                        FeeHeadName = reader["HeadName"].ToString()
                    });
                }
            }
            return list;
        }

        private List<FeeHeadDTO> GetFeeHeadsWithConcession(int concessionId)
        {
            var list = new List<FeeHeadDTO>();
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                SELECT f.FeeHeadId, f.HeadName, ISNULL(m.Amount, 0) AS Amount, ISNULL(m.IsPercent, 0) AS IsPercent
                FROM FeeHeads f
                LEFT JOIN ConcessionFeeHeadMapping m ON f.FeeHeadId = m.FeeHeadId AND m.ConcessionId = @ConcessionId
                WHERE f.IsDeleted = 0", conn);

                cmd.Parameters.AddWithValue("@ConcessionId", concessionId);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new FeeHeadDTO
                    {
                        FeeHeadId = Convert.ToInt32(reader["FeeHeadId"]),
                        FeeHeadName = reader["HeadName"].ToString(),
                        Amount = Convert.ToDecimal(reader["Amount"]),
                        IsPercent = Convert.ToBoolean(reader["IsPercent"])
                    });
                }
            }
            return list;
        }

        public ActionResult StudentFeeAdjustment()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            ViewBag.Classes = db.AddClasses.Where(c => c.IsDeleted == false).ToList();
            ViewBag.Concessions = db.FeeConcessions.Where(c => c.IsDeleted == false).ToList();
            return View();
        }

        [HttpGet]
        public JsonResult GetSections(int classId)
        {
            var sections = db.AddSections
                .Where(s => s.ClassId == classId && s.IsDeleted == false)
                .Select(s => new { s.SectionId, s.SectionName })
                .ToList();

            return Json(sections, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetStudents(int classId, string sectionName)
        {
            var className = db.AddClasses
                .Where(c => c.ClassId == classId)
                .Select(c => c.ClassName)
                .FirstOrDefault();

            if (string.IsNullOrEmpty(className))
                return Json(new { success = false, message = "Class not found" }, JsonRequestBehavior.AllowGet);

            var students = db.StuAdmissions
                .Where(s => s.Class == className && s.section == sectionName)
                .Select(s => new
                {
                    s.sno,
                    s.Name,
                    AdmissionNo = s.roll_no,
                    FatherName = s.father_name
                })
                .ToList();

            return Json(students, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetStudentDetails(int sno)
        {
            var student = db.StuAdmissions.FirstOrDefault(s => s.sno == sno);
            if (student == null)
                return Json(new { success = false, message = "Student not found." }, JsonRequestBehavior.AllowGet);

            return Json(new
            {
                success = true,
                data = new
                {
                    Name = student.Name,
                    Father_Name = student.father_name,
                    AdmissionNo = student.roll_no,
                    ClassId = student.Class,
                    FeesGroup = "" 
                }
            }, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult ApplyConcessionBulk(ConcessionApplyRequest request)
        {
            if (request == null || request.StudentIds == null || request.StudentIds.Count == 0)
            {
                return Json(new { success = false, message = "Invalid request." });
            }

            // 🟢 Get a valid FeeHeadId from the DB
            var defaultFeeHead = db.FeeHeads.FirstOrDefault(f => f.IsDeleted == false);
            if (defaultFeeHead == null)
            {
                return Json(new { success = false, message = "No valid Fee Head found. Please configure one." });
            }

            int appliedCount = 0;

            foreach (var sno in request.StudentIds)
            {
                bool exists = db.ConcessionFeeHeadMappings
                    .Any(x => x.Sno == sno && x.ConcessionId == request.ConcessionId && x.isdeleted == false);

                if (!exists)
                {
                    db.ConcessionFeeHeadMappings.Add(new ConcessionFeeHeadMapping
                    {
                        Sno = sno,
                        ConcessionId = request.ConcessionId,
                        FeeHeadId = defaultFeeHead.FeeHeadId, 
                        Amount = 0,
                        IsPercent = false,
                        createdate = DateTime.Now,
                        isdeleted = false
                    });

                    appliedCount++;
                }
            }

            db.SaveChanges();

            return Json(new { success = true, message = $"Concession applied to {appliedCount} student(s)." });
        }




        public ActionResult FeeEntry()
        {
            ViewBag.Classes = db.AddClasses.Where(c => c.IsDeleted == false).ToList();
            ViewBag.Banks = db.BankDetails.ToList();
            ViewBag.Installments = db.FeeInstallments
                .GroupBy(i => i.InstallmentName)
                .Select(g => g.FirstOrDefault())
                .ToList();

            // Fix: bind FeeTypes correctly
            var types = db.DefFeeTypes
                .Where(f => f.IsDeleted == false)
                .Select(f => f.FeeTypeName)
                .Distinct()
                .ToList();
            ViewBag.FeeType = new SelectList(types); 

            return View(new FeeMaster());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult FeeEntry(FeeMaster model)
        {
            if (ModelState.IsValid)
            {
                model.CreatedAt = DateTime.Now;
                model.PayReference = Request["PayReference"]; // optional

                db.FeeMasters.Add(model);
                db.SaveChanges();

                TempData["Success"] = "Fee entry saved successfully.";
                TempData["LastReceiptId"] = model.FeeId;
                return RedirectToAction("FeeReceipt");
            }

            // Re-populate ViewBag on validation failure
            ViewBag.Classes = db.AddClasses.Where(c => c.IsDeleted == false).ToList();
            ViewBag.Banks = db.BankDetails.ToList();
            ViewBag.Installments = db.FeeInstallments
    .GroupBy(i => i.InstallmentName)
    .Select(g => g.FirstOrDefault())
    .ToList();



            var types = db.DefFeeTypes
                .Where(f => f.IsDeleted == false)
                .Select(f => f.FeeTypeName)
                .Distinct()
                .ToList();
            ViewBag.FeeType = new SelectList(types); 

            return View(model);
        }




        [HttpGet]
        public JsonResult GetSectionsByClass(int classId)
        {

            var sections = db.AddSections
                .Where(s => s.ClassId == classId && s.IsDeleted == false)
                .Select(s => new { s.SectionId, s.SectionName })
                .ToList();

            return Json(sections, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public JsonResult GetStudentList(int classId, int sectionId)
        {

            var className = db.AddClasses
                              .Where(c => c.ClassId == classId)
                              .Select(c => c.ClassName)
                              .FirstOrDefault();

            var sectionName = db.AddSections
                                .Where(s => s.SectionId == sectionId)
                                .Select(s => s.SectionName)
                                .FirstOrDefault();

            if (string.IsNullOrEmpty(className) || string.IsNullOrEmpty(sectionName))
                return Json(new { success = false, message = "Class or Section not found." }, JsonRequestBehavior.AllowGet);

            var students = db.StuAdmissions
                .Where(s => s.Class == className && s.section == sectionName)
                .Select(s => new
                {
                    s.sno,
                    s.Name,
                    FatherName = s.father_name,
                    AdmissionNo = s.roll_no
                })
                .ToList();

            return Json(students, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetFeeBalance(string roll_no)
        {

            var structure = db.StudentFeeMappings.FirstOrDefault(f => f.RollNo == roll_no);
            var paid = db.FeeMasters
                .Where(f => f.Roll_No == roll_no)
                .Sum(f => (decimal?)f.Amount) ?? 0;

            decimal totalFee = db.StudentFeeMappings
     .Where(m => m.RollNo == roll_no)
     .Sum(m => (decimal?)m.Amount) ?? 0;

            decimal balance = totalFee - paid;

            return Json(new { balance }, JsonRequestBehavior.AllowGet);
        }


        public ActionResult FeeReceipt()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            if (TempData["LastReceiptId"] == null)
                return RedirectToAction("FeeEntry");

            int receiptId = Convert.ToInt32(TempData["LastReceiptId"]);

            var receipt = db.FeeMasters
                .Include("AddClass")
                .Include("AddSection")
                .Include("BankDetail")
                .Include("FeeInstallment")
                .FirstOrDefault(f => f.FeeId == receiptId);

            if (receipt == null)
                return HttpNotFound();

            return View(receipt);
        }

        public ActionResult DownloadReceiptPdf(int id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            var receipt = db.FeeMasters
                .Include("AddClass")
                .Include("AddSection")
                .Include("BankDetail")
                .Include("FeeInstallment")
                .FirstOrDefault(f => f.FeeId == id);

            if (receipt == null)
                return HttpNotFound();

            string htmlContent = RenderViewToString(this.ControllerContext, "FeeReceipt", receipt);

            // Use Rotativa, DinkToPdf, or SelectPdf
            return new Rotativa.ViewAsPdf("FeeReceipt", receipt)
            {
                FileName = $"FeeReceipt_{receipt.ReceiptNo}.pdf",
                PageSize = Rotativa.Options.Size.A4
            };
        }


        public static string RenderViewToString(ControllerContext context, string viewName, object model)
        {
            var viewEngineResult = ViewEngines.Engines.FindView(context, viewName, null);
            var view = viewEngineResult.View;

            context.Controller.ViewData.Model = model;

            using (var sw = new StringWriter())
            {
                var ctx = new ViewContext(context, view, context.Controller.ViewData, context.Controller.TempData, sw);
                view.Render(ctx, sw);
                return sw.ToString();
            }
        }


        public ActionResult FeeBreakdown(int studentId)
        {
            var fee = db.StudentFeeMappings.FirstOrDefault(f => f.RollNo == studentId.ToString());
            if (fee == null)
                return HttpNotFound();

            return View(fee);
        }

    }



    public class FeeAmountDTO
    {
        public int FeeHeadId { get; set; }
        public decimal Amount { get; set; }
    }
}

