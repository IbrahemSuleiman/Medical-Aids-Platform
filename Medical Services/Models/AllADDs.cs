using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Medical_Services.Models
{
    public class AllADDs
    {
        public int Id { get; set; }
        public string Add_Type { get; set; }
        public int BloodDonationAddid { get; set; }
        public string BloodDonationAdd_bloodtype { get; set; }
        public int BloodRequestAddid { get; set; }
        public string BloodRequestAdd_bloodtype { get; set; }
        public int MedicineSupplyAddid { get; set; }
        public string MedicineSupplyAdd_name { get; set; }
        public int MedicineRequestAddid { get; set; }
        public string MedicineRequestAdd_name { get; set; }
    }
}