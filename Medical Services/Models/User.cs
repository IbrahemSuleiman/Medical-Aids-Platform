using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace Medical_Services.Models
{
    public class User : ApplicationUser
    {
        [DisplayName("الكنية")]
        public string LastName { get; set; }
        [DisplayName("اسم الأب")]
        public string MiddleName { get; set; }
        [DisplayName("تاريخ الميلاد")]
        public DateTime DOB { get; set; } // Age Should be between 17 and 65     
        [DisplayName("الوزن")]
        public int Weight { get; set; } // Min Weight is 50Kg
        [DisplayName("العنوان")]
        public string Address { get; set; }
        [DisplayName("رقم الجوال")]
        public string Mobile { get; set; }
        [DisplayName("الرقم الوطني")]
        public string NationalId { get; set; }
        [DisplayName("الحالة الاجتماعية")]
        public string SocialStatus { get; set; }
        [DisplayName("صورة شخصية")]
        public string ImagePath { get; set; }
    }
}