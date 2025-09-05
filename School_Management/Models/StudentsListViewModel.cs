using System;
using System.Collections.Generic;
using System.Web.Mvc;
using School_Management.Models;

namespace School_Management.Models
{
    public class StudentsListViewModel
    {
        public List<StuAdmission> Students { get; set; }
        public List<SelectListItem> Classes { get; set; }
        public List<SelectListItem> Sections { get; set; }
        public string SelectedClass { get; set; }
        public string SelectedSection { get; set; }
    }
}