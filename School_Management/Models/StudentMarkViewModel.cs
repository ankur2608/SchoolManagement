using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace School_Management.Models
{
    public class StudentMarkViewModel
    {
        public int SubjectID { get; set; }
        public string SubjectName { get; set; }
        public string ExamType { get; set; }
        public int MaximumMarks { get; set; }
        public string MarksObtained { get; set; }
    }

}