using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace School_Management.Models
{
    public class BookIssueMemberViewModel
    {
        public string Name { get; set; }
        public string Class { get; set; }
        public string Section { get; set; }
        public string RollNo { get; set; }
        public string BookName { get; set; }
        public DateTime? Issue_Date { get; set; }
        public DateTime? Due_Date { get; set; }
        public bool? Is_Returned { get; set; }
        public DateTime? CreateDate { get; set; }
    }
}
