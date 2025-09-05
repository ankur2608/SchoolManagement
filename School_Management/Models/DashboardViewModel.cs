using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace School_Management.Models
{
    public class DashboardViewModel
    {
        public string UserName { get; set; }
        public TimetableViewModel Timetable { get; set; }
        public List<StuAttendance> Classes { get; set; }
    }
    public class ClassAttendance
    {
        public string ClassName { get; set; }
        public int Present { get; set; }
        public int Absent { get; set; }
        public int Leave { get; set; }
        public int Late { get; set; }
    }
    public class TimetableViewModel
    {
        public string CurrentDay { get; set; }
        public List<TimetableEntry> Timetable { get; set; }
        public string ClassName { get; set; }
        public string Section { get; set; }
        public string Day { get; set; }
        public string Subject { get; set; }
        public string Teacher { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public int PresentCount { get; set; }
        public int AbsentCount { get; set; }
        public int LateCount { get; set; }
        public int TotalStudents { get; set; }
        public List<ClassAttendance> Classes { get; set; }
        public List<AttendanceEntry> Attendance { get; set; }

    }

    public class AttendanceEntry
    {
        public DateTime Date { get; set; }
        public string Status { get; set; }
    }

    public class TimetableEntry
    {
        public string ClassName { get; set; }
        public string Section { get; set; }
        public string SubjectName { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Day { get; set; }
        public string TeacherName { get; set; }

    }

    public class NotificationViewModel
    {
        public int NoticeId { get; set; }
        public string Category { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public bool Seen { get; set; }
    }


}