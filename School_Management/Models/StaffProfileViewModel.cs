using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;



namespace School_Management.Models
{
    public class StaffProfileViewModel
    {
        public string Role { get; set; }

        public TchngStfDetail TeacherDetail { get; set; }
        public OthrStfdetail OtherStaffDetail { get; set; }

        public string FormattedDob { get; set; }

        // Optional helper property to get the common details
        public string Name => Role == "Teacher" ? TeacherDetail?.name : OtherStaffDetail?.name;
        public string Email => Role == "Teacher" ? TeacherDetail?.email : OtherStaffDetail?.email;
        public string Mobile => Role == "Teacher" ? TeacherDetail?.mobileno : OtherStaffDetail?.mobileno;
        public string Address => Role == "Teacher" ? TeacherDetail?.address : OtherStaffDetail?.address;
        public string Qualification => Role == "Teacher" ? TeacherDetail?.qualification : OtherStaffDetail?.qualification;
        public string Designation => Role == "Teacher" ? TeacherDetail?.present_designation : OtherStaffDetail?.designation;
        public string PhotoPath => Role == "Teacher" ? TeacherDetail?.photo_path : OtherStaffDetail?.photo_path;
        public string SignPath => Role == "Teacher" ? TeacherDetail?.sign_path : OtherStaffDetail?.sign_path;
        public string City => Role == "Teacher" ? TeacherDetail?.city : OtherStaffDetail?.city;
        public string State => Role == "Teacher" ? TeacherDetail?.state : OtherStaffDetail?.state;
        public string Country => Role == "Teacher" ? TeacherDetail?.country : OtherStaffDetail?.country;
        public string Pincode => Role == "Teacher" ? TeacherDetail?.pincode : OtherStaffDetail?.pincode;
        public string Department => Role == "Teacher" ? TeacherDetail?.type : OtherStaffDetail?.dept_name;
    }
}
