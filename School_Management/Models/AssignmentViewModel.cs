using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace School_Management.Models
{
    public class AssignmentViewModel
    {
        public int AssignmentId { get; set; }
        public string Class { get; set; }
        public string Section { get; set; }
        public Nullable<bool> MultiSubmit { get; set; }
        public string Tittle { get; set; }
        public string Type { get; set; }
        public string Document { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? UploadDate { get; set; }

        // Fields from StuAssignment
        public int StuAssignmentId { get; set; }
        public string Doc1 { get; set; }
        public string Doc2 { get; set; }
        public string Doc3 { get; set; }
        public string Subject { get; set; }


    }

}