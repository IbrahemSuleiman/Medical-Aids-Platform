using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Medical_Services.Models
{
    public class Medicine
    {
        public int Id { get; set; }
        [Display(Name = "اسم الدواء")]
        public string Name { get; set; }
        [Display(Name = "الاستطباب")]
        public string Uses { get; set; }
        [Display(Name = "الجرعة")]
        public string Therapy { get; set; }
        [Display(Name = "نوع الدواء")]
        public string Type { get; set; }
        [Display(Name = "الآثار الجانبية")]
        public string SideEffects { get; set; }
        [Display(Name = "ملاحظات")]
        public string Notes { get; set; }

        public int MedicineCategoryId { get; set; }
        public string UserId { get; set; }

        public virtual CategoryMedicine medicinecategory { get; set; }
        public virtual User user { get; set; }
    }
}