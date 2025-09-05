using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace School_Management.Models
{
    public class StudentViewModel
    {
        public int Id { get; set; } 

        [Display(Name = "Admission No.")]
        public string AdmNo { get; set; }

        [Display(Name = "Student Name")]
        public string StudentName { get; set; }

        [Display(Name = "Father Name")]
        public string FatherName { get; set; }

        [Display(Name = "Class")]
        public string Class { get; set; }

        [Display(Name = "Section")]
        public string Section { get; set; }

        [Display(Name = "Active Status")]
        public bool IsActiveStatus { get; set; } 

        [Display(Name = "Last Modified Date")]
        public string ModDate { get; set; } 
    }

}