using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace Medical_Services.Models
{
    public class BloodDonation
    {
        public int Id { get; set; }
        
        public string UserId { get; set; }
        public int BloodTypeCategoryId { get; set; }
        [DisplayName("زمرة الدم")]
        public string BloodGroup { get; set; }
        [DisplayName("عامل الريزوس")]
        public string Rhesus { get; set; }
        [DisplayName("خضاب الدم")]
        public string Hemoglobin { get; set; }
        [DisplayName("الحالة الصحية")]
        public string HealhState { get; set; }
        [DisplayName("الأمراض السارية")]
        public bool ContagiousDisease { get; set; }
        [DisplayName("رسالة")]
        public string Message { get; set; }
        [DisplayName("تاريخ التبرع")]
        public DateTime DonateDate { get; set; }
        public virtual User user { get; set; }
        public virtual CategoryBloodType bloodtypecategory { get; set; }
        
    }
}