using School_Management.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace School_Management.Controllers
{
    public class StockController : Controller
    {
        private SchoolManagementEntities db = new SchoolManagementEntities();

        // GET: Stock
        public ActionResult Index()
        {
            return View();
        }


        public JsonResult GetSubCategories(int categoryId)
        {
            var subCategories = db.DefSubCategories
                                  .Where(s => s.CategoryId == categoryId && !s.Del)
                                  .Select(s => new { Value = s.SubCategoryId, Text = s.SubCategory })
                                  .ToList();

            return Json(subCategories, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetItems(int subCategoryId)
        {
            var items = db.DefItems
                          .Where(i => i.SubCategoryId == subCategoryId && !i.Del)
                          .Select(i => new { Value = i.ItemId, Text = i.Name })
                          .ToList();

            return Json(items, JsonRequestBehavior.AllowGet);
        }


        public ActionResult Dashboard()
        {
            return View();
        }


        public ActionResult DefCategory()
        {
            var category = db.DefCategories
                  .Where(r => r.Del == false)
                  .ToList();

            ViewBag.ItemCategory = category;
            return PartialView();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DefCategory(DefCategory model)
        {
            if (ModelState.IsValid)
            {
                model.CreateDate = DateTime.Now;
                model.Del = false;
                db.DefCategories.Add(model);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Item category added successfully!";

                return RedirectToAction("DefCategory");
            }
            else
            {
                TempData["ErrorMessage"] = "Something went wrong. Please try again.";
                return PartialView(model);
            }
        }


        public ActionResult DefUnit()
        {
            var unit = db.DefUnits
                  .Where(r => r.Del == false)
                  .ToList();

            ViewBag.Units = unit;
            return PartialView();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DefUnit(DefUnit model)
        {
            if (ModelState.IsValid)
            {
                model.CreateDate = DateTime.Now;
                model.Del = false;
                db.DefUnits.Add(model);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Unit added successfully!";

                return RedirectToAction("DefUnit");
            }
            else
            {
                TempData["ErrorMessage"] = "Something went wrong. Please try again.";
                return PartialView(model);
            }
        }


        public ActionResult DefSubCategory()
        {
            ViewBag.Categories = new SelectList(db.DefCategories.Where(c => !c.Del), "CategoryId", "Category");
            return PartialView();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DefSubCategory(DefSubCategory model)
        {
            if (ModelState.IsValid)
            {
                model.CreateDate = DateTime.Now;
                model.Del = false;
                db.DefSubCategories.Add(model);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Sub Category added successfully!";

                ModelState.Clear();
                ViewBag.Categories = new SelectList(db.DefCategories.Where(c => !c.Del), "CategoryId", "Category");
                return PartialView(new DefSubCategory());
            }
            else
            {
                TempData["ErrorMessage"] = "Something went wrong. Please try again.";
                ViewBag.Categories = new SelectList(db.DefCategories.Where(c => !c.Del), "CategoryId", "Category");
                return PartialView(model);
            }
        }


        public ActionResult DefItem()
        {
            ViewBag.Categories = new SelectList(db.DefCategories.Where(c => !c.Del), "CategoryId", "Category");
            ViewBag.SubCategories = new SelectList(db.DefSubCategories.Where(c => !c.Del), "SubCategoryId", "SubCategory");
            ViewBag.Units = new SelectList(db.DefUnits.Where(c => !c.Del), "UnitId", "UnitName");
            return PartialView();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DefItem(DefItem model)
        {
            if (ModelState.IsValid)
            {
                model.CreateDate = DateTime.Now;
                model.Del = false;
                db.DefItems.Add(model);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Items added successfully!";

                ModelState.Clear();
                ViewBag.Categories = new SelectList(db.DefCategories.Where(c => !c.Del), "CategoryId", "Category");
                ViewBag.SubCategories = new SelectList(db.DefSubCategories.Where(c => !c.Del), "SubCategoryId", "SubCategory");
                ViewBag.Units = new SelectList(db.DefUnits.Where(c => !c.Del), "UnitId", "UnitName");
                return PartialView(new DefUnit());
            }
            else
            {
                TempData["ErrorMessage"] = "Something went wrong. Please try again.";
                ViewBag.Categories = new SelectList(db.DefCategories.Where(c => !c.Del), "CategoryId", "Category");
                ViewBag.SubCategories = new SelectList(db.DefSubCategories.Where(c => !c.Del), "SubCategoryId", "SubCategory");
                ViewBag.Units = new SelectList(db.DefUnits.Where(c => !c.Del), "UnitId", "UnitName");
                return PartialView(model);
            }
        }


        public ActionResult DefBrandName()
        {
            return PartialView();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DefBrandName(DefBrandName model)
        {
            if (ModelState.IsValid)
            {
                model.CreateDate = DateTime.Now;
                model.Del = false;
                db.DefBrandNames.Add(model);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Brand Name added successfully!";

                ModelState.Clear();
                return PartialView(new DefBrandName());
            }
            else
            {
                TempData["ErrorMessage"] = "Something went wrong. Please try again.";
                return PartialView(model);
            }
        }


        public ActionResult DefSection()
        {
            return PartialView();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DefSection(DefStockSection model)
        {
            if (ModelState.IsValid)
            {
                model.CreateDate = DateTime.Now;
                model.Del = false;
                db.DefStockSections.Add(model);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Stock Section added successfully!";

                ModelState.Clear();
                return PartialView(new DefStockSection());
            }
            else
            {
                TempData["ErrorMessage"] = "Something went wrong. Please try again.";
                return PartialView(model);
            }
        }


        public ActionResult DefCostCenter()
        {
            return PartialView();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DefCostCenter(DefStockCostCenter model)
        {
            if (ModelState.IsValid)
            {
                model.CreateDate = DateTime.Now;
                model.Del = false;
                db.DefStockCostCenters.Add(model);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Cost Center added successfully!";

                ModelState.Clear();
                return PartialView(new DefStockCostCenter());
            }
            else
            {
                TempData["ErrorMessage"] = "Something went wrong. Please try again.";
                return PartialView(model);
            }
        }


        public ActionResult DefStatusMaster()
        {
            return PartialView();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DefStatusMaster(DefItemStatusMaster model)
        {
            if (ModelState.IsValid)
            {
                model.CreateDate = DateTime.Now;
                model.Del = false;
                db.DefItemStatusMasters.Add(model);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Status Master added successfully!";

                ModelState.Clear();
                return PartialView(new DefItemStatusMaster());
            }
            else
            {
                TempData["ErrorMessage"] = "Something went wrong. Please try again.";
                return PartialView(model);
            }
        }


        public ActionResult DefAllocationMaster()
        {
            return PartialView();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DefAllocationMaster(DefAllocationMaster model)
        {
            if (ModelState.IsValid)
            {
                model.CreateDate = DateTime.Now;
                model.Del = false;
                db.DefAllocationMasters.Add(model);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Allocation Master added successfully!";

                ModelState.Clear();
                return PartialView(new DefAllocationMaster());
            }
            else
            {
                TempData["ErrorMessage"] = "Something went wrong. Please try again.";
                return PartialView(model);
            }
        }


        public ActionResult DefVerificationMaster()
        {
            return PartialView();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DefVerificationMaster(DefVerificationMaster model)
        {
            if (ModelState.IsValid)
            {
                model.CreateDate = DateTime.Now;
                model.Del = false;
                db.DefVerificationMasters.Add(model);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Verification Master added successfully!";

                ModelState.Clear();
                return PartialView(new DefVerificationMaster());
            }
            else
            {
                TempData["ErrorMessage"] = "Something went wrong. Please try again.";
                return PartialView(model);
            }
        }


        public ActionResult StockMasterSetting()
        {
            return PartialView();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult StockMasterSetting(StockMasterSetting model)
        {
            if (ModelState.IsValid)
            {
                model.CreateDate = DateTime.Now;
                model.Del = false;
                db.StockMasterSettings.Add(model);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Stock Master Setting added successfully!";

                ModelState.Clear();
                return PartialView(new StockMasterSetting());
            }
            else
            {
                TempData["ErrorMessage"] = "Something went wrong. Please try again.";
                return PartialView(model);
            }
        }


        public ActionResult BarcodeAndUID()
        {
            var model = new BarcodeUIDViewModel
            {
                BarcodeSetting = new BarcodeSetting(),
                UIDSetting = new UIDSetting()
            };
            return PartialView();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BarcodeSetting(BarcodeUIDViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.BarcodeSetting.Automatic == false && model.BarcodeSetting.Manual == false)
                {
                    TempData["ErrorMessage"] = "Please select either 'Is Fixed Asset' or 'To be Verified'.";
                    return PartialView("BarcodeAndUID", model);
                }
                model.BarcodeSetting.CreateDate = DateTime.Now;
                model.BarcodeSetting.Del = false;
                db.BarcodeSettings.Add(model.BarcodeSetting);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Barcode settings saved successfully!";

                ModelState.Clear();
                return PartialView("BarcodeAndUID", new BarcodeUIDViewModel());
            }
            else
            {
                TempData["ErrorMessage"] = "Error in saving barcode settings!";
            }
            return PartialView("BarcodeAndUID", model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ItemUIDSetting(BarcodeUIDViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.UIDSetting.Automatic == false && model.UIDSetting.Manual == false)
                {
                    TempData["ErrorMessage"] = "Please select either 'Is Fixed Asset' or 'To be Verified'.";
                    return PartialView("BarcodeAndUID", model);
                }

                model.UIDSetting.CreateDate = DateTime.Now;
                model.UIDSetting.Del = false;
                db.UIDSettings.Add(model.UIDSetting);
                db.SaveChanges();

                TempData["SuccessMessage"] = "UID settings saved successfully!";

                ModelState.Clear();
                return PartialView("BarcodeAndUID", new BarcodeUIDViewModel());
            }
            else
            {
                TempData["ErrorMessage"] = "Error in saving UID settings!";
            }
            return PartialView("BarcodeAndUID", model);
        }


        public ActionResult Notification()
        {
            return PartialView();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Notification(StockNotification model)
        {
            if (ModelState.IsValid)
            {
                if (string.IsNullOrWhiteSpace(model.FReminder) && string.IsNullOrWhiteSpace(model.SReminder) && string.IsNullOrWhiteSpace(model.TReminder))
                {
                    TempData["ErrorMessage"] = "Please enter at least one reminder before saving.";
                    return PartialView(model);
                }

                model.CreateDate = DateTime.Now;
                model.Del = false;
                db.StockNotifications.Add(model);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Notification Scheduler added successfully!";

                ModelState.Clear();
                return PartialView(new StockNotification());
            }
            else
            {
                TempData["ErrorMessage"] = "Something went wrong. Please try again.";
                return PartialView(model);
            }
        }


        public ActionResult StockReminderDetail()
        {
            ViewBag.Categories = new SelectList(db.DefCategories.Where(c => !c.Del), "CategoryId", "Category");
            ViewBag.SubCategories = new SelectList(db.DefSubCategories.Where(c => !c.Del), "SubCategoryId", "SubCategory");
            ViewBag.Items = new SelectList(db.DefItems.Where(c => !c.Del), "ItemId", "Name");
            ViewBag.Notifications = new SelectList(db.StockNotifications.Where(c => !c.Del), "NotificationId", "NotificationType");
            return PartialView();
        }
    }
}