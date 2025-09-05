using System.Collections.Generic;
using System.Web.Mvc;

namespace School_Management.Models
{
    public class FeeGroupMappingViewModel
    {
        public string SelectedFeeGroup { get; set; }
        public List<SelectListItem> FeeGroups { get; set; }

        public List<FeeGroupHeadItem> FeeHeads { get; set; }

        public List<SelectListItem> FeeAccounts { get; set; }
        public List<SelectListItem> FeePostAccounts { get; set; }
        public List<SelectListItem> Installments { get; set; }

        public List<SelectListItem> DefFeeType { get; set; }
    }

    public class FeeGroupHeadItem
    {
        public int HeadId { get; set; }
        public string FeeType { get; set; }
        public string FeeHead { get; set; }

        public bool Selected { get; set; }

        public string ScheduleType { get; set; }
        public string Installment { get; set; }

        public string FeeAccount { get; set; }
        public string FeePostAccount { get; set; }

        public string DefFeeType { get; set; }
    }


}