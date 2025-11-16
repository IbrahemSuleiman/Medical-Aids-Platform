using System.Data.Entity;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System.ComponentModel;
using System;

namespace Medical_Services.Models
{
    // You can add profile data for the user by adding more properties to your ApplicationUser class, please visit http://go.microsoft.com/fwlink/?LinkID=317594 to learn more.
    public class ApplicationUser : IdentityUser
    {
        public object DB { get; internal set; }
        [DisplayName("نوع الحساب")]
        public string UserType { get; set; }
        [DisplayName("الكنية")]
        public string LastName { get; set; }
        [DisplayName("اسم الأب")]
        public string MiddleName { get; set; }
        [DisplayName("تاريخ الميلاد")]
        public DateTime DOB { get; set; }// Age Should be between 17 and 65     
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

        public async Task<ClaimsIdentity> GenerateUserIdentityAsync(UserManager<ApplicationUser> manager)
        {
            // Note the authenticationType must match the one defined in CookieAuthenticationOptions.AuthenticationType
            var userIdentity = await manager.CreateIdentityAsync(this, DefaultAuthenticationTypes.ApplicationCookie);
            // Add custom user claims here
            return userIdentity;
        }
    }

    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext()
            : base("DefaultConnection", throwIfV1Schema: false)
        {
        }

        public static ApplicationDbContext Create()
        {
            return new ApplicationDbContext();
        }

        public System.Data.Entity.DbSet<Medical_Services.Models.CategoryBloodType> CategoryBloodTypes { get; set; }

        public System.Data.Entity.DbSet<Medical_Services.Models.CategoryMedicine> CategoryMedicines { get; set; }

        public System.Data.Entity.DbSet<Medical_Services.Models.BloodType> BloodTypes { get; set; }

        public System.Data.Entity.DbSet<Medical_Services.Models.User> ApplicationUsers { get; set; }

        public System.Data.Entity.DbSet<Medical_Services.Models.Medicine> Medicines { get; set; }

        public System.Data.Entity.DbSet<Medical_Services.Models.BloodDonation> BloodDonations { get; set; }

        public System.Data.Entity.DbSet<Medical_Services.Models.BloodRequest> BloodRequests { get; set; }

        public System.Data.Entity.DbSet<Medical_Services.Models.MedicineRequest> MedicineRequests { get; set; }

        public System.Data.Entity.DbSet<Medical_Services.Models.MedicineSupply> MedicineSupplies { get; set; }

        public System.Data.Entity.DbSet<Medical_Services.Models.ApplyForBloodDonation> ApplyForBloodDonations { get; set; }

        public System.Data.Entity.DbSet<Medical_Services.Models.MailBox> MailBoxes { get; set; }

        public System.Data.Entity.DbSet<Medical_Services.Models.ApplyForBloodRequest> ApplyForBloodRequests { get; set; }

        public System.Data.Entity.DbSet<Medical_Services.Models.ApplyForMedicineRequest> ApplyForMedicineRequests { get; set; }

        public System.Data.Entity.DbSet<Medical_Services.Models.ApplyForMedicineSupply> ApplyForMedicineSupplies { get; set; }

        public System.Data.Entity.DbSet<Medical_Services.Models.AllADDs> AllADDs { get; set; }
    }
}