using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace School_Management.Models
{
    public class ExamViewModel
    {
        public List<ExamType> ExamTypes { get; set; }  
        public ExamType NewExam { get; set; }         
    }

}