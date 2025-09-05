using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace School_Management.Models
{
    public class ClassSectionViewModel
    {
        public int ClassId { get; set; }
        public string ClassName { get; set; }
        public int? SectionId { get; set; }
        public string SectionName { get; set; }
        public string WingName { get; set; }

        public string WorkingDays { get; set; }
        public string Periods { get; set; }
        public string Recess1 { get; set; }
        public string Recess2 { get; set; }

    }
}