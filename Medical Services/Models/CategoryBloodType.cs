using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Medical_Services.Models
{
    public class CategoryBloodType
    {
        public int Id { get; set; }
        [Display(Name = "اسم الزمرة")]
        public string CategoryName { get; set; }
        [Display(Name = "توصيف الزمرة")]
        public string CategoryDescription { get; set; }
        public virtual ICollection<BloodType> bloodtype { get; set; }
    }
}