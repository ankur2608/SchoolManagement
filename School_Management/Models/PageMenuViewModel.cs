using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace School_Management.Models
{
    public class PageMenuViewModel
    {
        public int Id { get; set; }
        public string DisplayName { get; set; }
        public bool IsAdminMenu { get; set; }
    }
}