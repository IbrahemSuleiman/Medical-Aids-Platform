using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace Medical_Services.Models
{
    public class BloodRequest
    {
        public int Id { get; set; }
        
        public string UserId { get; set; }
        [DisplayName("زمرة الدم")]
        public int BloodTypeCategoryId { get; set; }
        [DisplayName("زمرة الدم")]
        public string BloodGroup { get; set; }
        [DisplayName("عامل الريزوس")]
        public string Rhesus { get; set; }
        [DisplayName("الكمية المطلوبة")]
        public int Amount { get; set; }
        [DisplayName("ملاحظات")]
        public string Note { get; set; }
        [DisplayName("تاريخ الإعلان")]
        public DateTime RequestDate { get; set; }
        public virtual User user { get; set; }
        public virtual CategoryBloodType bloodtypecategory { get; set; }
       
    }
}