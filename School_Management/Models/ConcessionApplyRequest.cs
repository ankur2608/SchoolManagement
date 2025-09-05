using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace School_Management.Models
{
    public class ConcessionApplyRequest
    {
        public int ConcessionId { get; set; }
        public List<int> StudentIds { get; set; }
    }
}