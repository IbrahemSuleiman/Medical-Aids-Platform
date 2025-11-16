using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace Medical_Services.Models
{
    public class MedicineRequest
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        [DisplayName("اسم الدواء")]
        public string MedicineName { get; set; }
        [DisplayName("الكمية المطلوبة")]
        public int Quantity { get; set; }
        [DisplayName("ملاحظات")]
        public string Note { get; set; }
        [DisplayName("تاريخ تقديم الطلب")]
        public DateTime RequestDate { get; set; }
        [DisplayName("اسم المجموعة الدوائية")]
        public int MedicineCategoryId { get; set; }

        public virtual Medicine medicine { get; set; }
        public virtual User user { get; set; }
    }
}