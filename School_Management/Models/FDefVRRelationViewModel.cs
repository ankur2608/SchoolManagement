using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace School_Management.Models
{
    public class FDefVRRelationViewModel
    {
        //public FDefVRRelation FDefVRRelation { get; set; }
        public IEnumerable<SelectListItem> VehicleDetails { get; set; }
        public List<FDefVehicleRoute> RouteList { get; set; }
    }
}