using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace School_Management.Models
{
    // Models/FeeHeadDTO.cs
    public class FeeHeadDTO
    {
        public int FeeHeadId { get; set; }
        public string FeeHeadName { get; set; }
        public decimal Amount { get; set; }
        public bool IsPercent { get; set; }
        public bool Selected { get; set; }  // Needed for checkbox binding
        public string Text => FeeHeadName;
        public string Value => FeeHeadId.ToString();
    }

}