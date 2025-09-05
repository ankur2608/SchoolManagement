using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using School_Management.Models;



namespace School_Management.Models
{
    public class AssignAmountGroupViewModel
    {
        public string SelectedFeeGroup { get; set; }
        public string SelectedInstallment { get; set; }

        public List<SelectListItem> FeeGroups { get; set; }
        public List<SelectListItem> Installments { get; set; }

        public List<FeeAmountItem> FeeHeadAmounts { get; set; }
    }

    public class FeeAmountItem
    {
        public int FeeHeadId { get; set; }
        public string FeeHeadName { get; set; }
        public decimal? Amount { get; set; }
    }



}