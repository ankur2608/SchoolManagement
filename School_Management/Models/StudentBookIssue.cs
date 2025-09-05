using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace School_Management.Models
{
    public class IssuedStudent
    {
        public string StudentName { get; set; }
        public string Class { get; set; }
        public string Section { get; set; }
    }

    public class TopIssuedBook
    {
        public string BookName { get; set; }
        public int IssuedCount { get; set; }
        public List<IssuedStudent> Students { get; set; }
    }
    public class RecentlyIssuedStudent
    {
        public string StudentName { get; set; }
        public string Class { get; set; }
        public string Section { get; set; }
        public DateTime IssueDate { get; set; }
    }
    public class LibraryDashboardViewModel
    {
        public int TotalBooks { get; set; }
        public int IssuedTodayCount { get; set; }
        public int ExpectedReturnCount { get; set; }
        public int CirculationCount { get; set; }
        public int TotalMagazines { get; set; }
        public List<TopIssuedBook> TopIssuedBooks { get; set; }
        public List<RecentlyIssuedStudent> RecentIssuedStudents { get; set; }

        public int AvailableBooksCount { get; set; }
        public int IssuedBooksCount { get; set; }
        public int ReturnedBooksCount { get; set; }
    }

    public class StudentBookIssue
    {
        public string Class { get; set; }
        public string Section { get; set; }
        public string Name { get; set; }
        public string RollNo { get; set; }
        public int BookId { get; set; }
        public string BookName { get; set; }
        public string BookType { get; set; }
    }

    public class IssuedBookDTO
    {
        public string Name { get; set; }
        public int BookId { get; set; }
        public string BookName { get; set; }
        public DateTime? Issue_Date { get; set; }
        public DateTime? Due_Date { get; set; }
        public DateTime? Return_Date { get; set; }
    }

    public class StudentBookReturn
    {
        public string Name { get; set; }
        public string RollNo { get; set; }
        public int BookId { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime Return_Date { get; set; }
    }


}