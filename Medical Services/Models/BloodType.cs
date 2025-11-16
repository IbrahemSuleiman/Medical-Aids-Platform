using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace Medical_Services.Models
{
    public class BloodType
    {
        public int Id { get; set; }
        [DisplayName("زمرة الدم")]
        public string BloodGroup { get; set; }
        [DisplayName("عامل الريزوس")]
        public string Rhesus { get; set; }        
        public string UserId { get; set; }
        public int BloodTypeCategoryId { get; set; }
        public virtual User user { get; set; }
        public virtual CategoryBloodType bloodtypecategory { get; set; }
    }
}