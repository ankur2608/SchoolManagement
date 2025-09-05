using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace School_Management.Models
{
    public class TimeTableViewModel
    {
        public string ClassName { get; set; }
        public string ClassId { get; set; }
        public string TimeTableId { get; set; }

        public string Section { get; set; }
        public string SubjectName { get; set; }
        public string PType { get; set; }
        public string TeacherName { get; set; }
        public int Period { get; set; }
        public string Day { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string Session { get; set; }
    }
}