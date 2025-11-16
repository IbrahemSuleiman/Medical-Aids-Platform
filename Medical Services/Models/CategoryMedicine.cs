using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Medical_Services.Models
{
    public class CategoryMedicine
    {
        public int Id { get; set; }
        [Display(Name = "اسم المجموعة الدوائية")]
        public string CategoryName { get; set; }
        [Display(Name = "توصيف المجموعة")]
        public string CategoryDescription { get; set; }

        public virtual ICollection<Medicine> Medicines { get; set; }
    }
}