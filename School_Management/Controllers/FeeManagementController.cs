using School_Management.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace School_Management.Controllers
{
    public class FeeManagementController : Controller
    {
        private SchoolManagementEntities db = new SchoolManagementEntities();
        // GET: FeeManagement
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Dashboard()
        {
            return View();
        }

        public ActionResult TravelAgencyMst()
        {
            var travelAgencys = db.TravelAgencies
                  .Where(r => r.Del == false)
                  .ToList();

            ViewBag.TravelAgency = travelAgencys;
            return PartialView();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult TravelAgencyMst(TravelAgency model)
        {
            if (ModelState.IsValid)
            {
                model.CreateDate = DateTime.Now;
                model.Del = false;
                db.TravelAgencies.Add(model);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Travel Agency added successfully!";

                return RedirectToAction("TravelAgencyMst");
            }
            else
            {
                TempData["ErrorMessage"] = "Something went wrong. Please try again.";
                return PartialView(model);
            }
        }


        public ActionResult FDefVehicleType()
        {
            var types = db.VehicleTypes
                  .Where(r => r.Del == false)
                  .ToList();

            ViewBag.VehicleTypes = types;
            return PartialView();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult FDefVehicleType(VehicleType model)
        {
            if (ModelState.IsValid)
            {
                model.CreateDate = DateTime.Now;
                model.Del = false;
                db.VehicleTypes.Add(model);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Vehicle Type added successfully!";

                return RedirectToAction("FDefVehicleType");
            }
            else
            {
                TempData["ErrorMessage"] = "Something went wrong. Please try again.";
                return PartialView(model);
            }
        }

        public ActionResult VehicleDetails()
        {
            ViewBag.Vehicles = new SelectList(db.VehicleTypes.Where(c => !c.Del), "VehicleTypeId", "Type");
            return PartialView();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult VehicleDetails(FDefVehicleDetail model)
        {
            if (ModelState.IsValid)
            {
                model.CreateDate = DateTime.Now;
                model.Del = false;
                db.FDefVehicleDetails.Add(model);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Vehicle Details added successfully!";

                ModelState.Clear();
                ViewBag.Vehicles = new SelectList(db.VehicleTypes.Where(c => !c.Del), "VehicleTypeId", "Type");
                return PartialView(new DefSubCategory());
            }
            else
            {
                TempData["ErrorMessage"] = "Something went wrong. Please try again.";
                ViewBag.Vehicles = new SelectList(db.VehicleTypes.Where(c => !c.Del), "VehicleTypeId", "Type");
                return PartialView(model);
            }
        }


        public ActionResult VehicleRoute()
        {
            var routes = db.FDefVehicleRoutes
                   .Where(r => r.Del == false)
                   .ToList();

            ViewBag.VehicleRoutes = routes;
            return PartialView();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult VehicleRoute(FDefVehicleRoute model)
        {
            if (ModelState.IsValid)
            {
                model.CreateDate = DateTime.Now;
                model.Del = false;
                db.FDefVehicleRoutes.Add(model);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Vehicle Route added successfully!";

                //ModelState.Clear();
                return RedirectToAction("VehicleRoute");
            }
            else
            {
                TempData["ErrorMessage"] = "Something went wrong. Please try again.";
                return PartialView(model);
            }
        }


        public ActionResult VehicleRouteRelation()
        {
            var vehicleDetails = db.FDefVehicleDetails
                                   .Where(c => !c.Del)
                                   .Select(c => new SelectListItem
                                   {
                                       Value = c.VehicleDetailsId.ToString(),
                                       Text = c.VehicleName
                                   }).ToList();

            var routeList = db.FDefVehicleRoutes
                              .Where(r => !r.Del)
                              .ToList();

            var viewModel = new FDefVRRelationViewModel
            {
                VehicleDetails = vehicleDetails,
                RouteList = routeList
            };

            return PartialView(viewModel);

        }
        public JsonResult GetVehicleNo(int vehicleId)
        {
            var vehicleRegNo = db.FDefVehicleDetails
                                .Where(v => v.VehicleDetailsId == vehicleId && !v.Del)
                                .Select(v => v.VehicleRegNo)
                                .FirstOrDefault();

            return Json(vehicleRegNo, JsonRequestBehavior.AllowGet);
        }


        public ActionResult TransportGrp()
        {
            var trnsprtGrp = db.FDefTrnsprtGrps
                   .Where(r => r.Del == false)
                   .ToList();

            ViewBag.TransportGrps = trnsprtGrp;
            return PartialView();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult TransportGrp(FDefTrnsprtGrp model)
        {
            if (ModelState.IsValid)
            {
                model.CreateDate = DateTime.Now;
                model.Del = false;
                db.FDefTrnsprtGrps.Add(model);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Transport Group added successfully!";

                //ModelState.Clear();
                return RedirectToAction("TransportGrp");
            }
            else
            {
                TempData["ErrorMessage"] = "Something went wrong. Please try again.";
                return PartialView(model);
            }
        }


        public ActionResult TransportMedium()
        {
            var trnsprtmedium = db.FDefTrnsprtMediums
                  .Where(r => r.Del == false)
                  .ToList();

            ViewBag.Trnsprtmediums = trnsprtmedium;
            return PartialView();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult TransportMedium(FDefTrnsprtMedium model)
        {
            if (ModelState.IsValid)
            {
                model.CreateDate = DateTime.Now;
                model.Del = false;
                db.FDefTrnsprtMediums.Add(model);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Transport Medium added successfully!";

                return RedirectToAction("TransportMedium");
            }
            else
            {
                TempData["ErrorMessage"] = "Something went wrong. Please try again.";
                return PartialView(model);
            }
        }
    }
}