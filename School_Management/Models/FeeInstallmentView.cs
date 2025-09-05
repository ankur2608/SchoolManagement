using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace School_Management.Models
{
    public class FeeInstallmentView
    {
        public string InstallmentName { get; set; }
        public string InstallmentPrintName { get; set; }
        public int PreferenceNo { get; set; }
        public DateTime? DueOnDate { get; set; }
        public DateTime? DueDate { get; set; }
        public string GroupName { get; set; }
        public DateTime CreatedDate { get; set; }
    }

}