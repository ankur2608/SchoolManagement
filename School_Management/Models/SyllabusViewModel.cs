using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace School_Management.Models
{
    public class SyllabusViewModel
    {
        public int SyllabusID { get; set; }
        public int SubjectID { get; set; }
        public string Class { get; set; }
        public string BookName { get; set; }
        public string AuthorName { get; set; }
        public string AcademicYear { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string UploadedFile { get; set; }
        public string SubjectName { get; set; }
        public string PType { get; set; }
        public DateTime? CreateDate { get; set; }


    }
}