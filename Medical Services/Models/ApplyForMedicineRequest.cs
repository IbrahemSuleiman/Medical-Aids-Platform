using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace Medical_Services.Models
{
    public class ApplyForMedicineRequest
    {
        public int Id { get; set; }
        [DisplayName("نص الرسالة")]
        public string Message { get; set; }
        [DisplayName("تاريخ التقدم لإعلان التبرع بالدم")]
        public DateTime ApplyDate { get; set; }
        public int AddID { get; set; }
        public string UserId { get; set; }
    }
}