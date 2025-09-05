using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace School_Management.Models
{
    // ViewModel for Assign Menu 
    public class AssignMenuViewModel
    {
        public string SelectedRoleId { get; set; }
        public int? SelectedUserId { get; set; }

        public List<SelectListItem> Roles { get; set; }
        public List<SelectListItem> Users { get; set; }
        public List<MenuCheckbox> Menus { get; set; }
    }

    public class MenuCheckbox
    {
        public int MenuId { get; set; }
        public string DisplayName { get; set; }
        public bool IsChecked { get; set; }
    }


}