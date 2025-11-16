using Medical_Services.Models;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Medical_Services.Controllers
{    
    public class HomeController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        //----------------------------------------------------------------------------BloodDonationADD
        //****************************************************************************
        public ActionResult BloodDonationADD()
        {

            return View(db.BloodDonations.ToList());
        }
        public ActionResult Details_BloodDonation(int AddId)
        {
            var BloodDonations_Add = db.BloodDonations.Find(AddId);
            if (BloodDonations_Add == null)
            {
                return HttpNotFound();
            }
            Session["Id"] = AddId;
            return View(BloodDonations_Add);
        }
        [Authorize]
        public ActionResult Apply_BloodDonation()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Apply_BloodDonation(string Message, int AddID)
        {
            var UserId = User.Identity.GetUserId();
            var check = db.ApplyForBloodDonations.Where(a => a.AddID == AddID && a.UserId == UserId).ToList();
            var blooddonation = db.BloodDonations.Where(a => a.Id == AddID).SingleOrDefault();

            if (check.Count < 1)
            {
                var add = new ApplyForBloodDonation();
                add.UserId = UserId;
                add.AddID = AddID;
                add.Message = Message;
                add.ApplyDate = DateTime.Now;

                ApplicationDbContext db = new ApplicationDbContext();
                db.ApplyForBloodDonations.Add(add);
                db.SaveChanges();

                MailBox mail = new MailBox();
                mail.Message = Message;
                mail.Subject = "التقدم إلى إعلان التبرع بالدم";
                mail.TargetID = blooddonation.UserId;
                mail.SenderID = UserId;
                mail.TimeStamp = System.DateTime.Now.ToString();
                db.MailBoxes.Add(mail);
                db.SaveChanges();

                ViewBag.Result = "تمت عملية المراسلة بنجاح";
            }
            else
            {
                ViewBag.Result = "المعذرة؛ لقد سبق وتقدمت إلى نفس الإعلان";
            }
            return View();
        }
        //----------------------------------------------------------------------------BloodRequestADD
        //****************************************************************************
        public ActionResult BloodRequestADD()
        {
            return View(db.BloodRequests.ToList());
        }
        public ActionResult Details_BloodRequestADD(int AddId)
        {
            var BloodRequestADD = db.BloodRequests.Find(AddId);
            if (BloodRequestADD == null)
            {
                return HttpNotFound();
            }
            Session["Id"] = AddId;
            return View(BloodRequestADD);
        }
        [Authorize]
        public ActionResult Apply_BloodRequest()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Apply_BloodRequest(string Message, int AddID)
        {
            var UserId = User.Identity.GetUserId();
            var check = db.ApplyForBloodRequests.Where(a => a.AddID == AddID && a.UserId == UserId).ToList();
            var bloodrequest = db.BloodRequests.Where(a => a.Id == AddID).SingleOrDefault();

            if (check.Count < 1)
            {
                var add = new ApplyForBloodRequest();
                add.UserId = UserId;
                add.AddID = AddID;
                add.Message = Message;
                add.ApplyDate = DateTime.Now;

                ApplicationDbContext db = new ApplicationDbContext();
                db.ApplyForBloodRequests.Add(add);
                db.SaveChanges();

                MailBox mail = new MailBox();
                mail.Message = Message;
                mail.Subject = "التقدم إلى إعلان احتياج زمرة دم";
                mail.TargetID = bloodrequest.UserId;
                mail.SenderID = UserId;
                mail.TimeStamp = System.DateTime.Now.ToString();
                db.MailBoxes.Add(mail);
                db.SaveChanges();

                ViewBag.Result = "تمت عملية المراسلة بنجاح";
            }
            else
            {
                ViewBag.Result = "المعذرة؛ لقد سبق وتقدمت إلى نفس الإعلان";
            }
            return View();
        }

        //----------------------------------------------------------------------------MedicineRequestADD
        //****************************************************************************
        public ActionResult MedicineRequestADD()
        {
            return View(db.CategoryMedicines.ToList());
        }
        public ActionResult Details_MedicineRequestADD(int AddId)
        {
            var MedicineRequest = db.MedicineRequests.Find(AddId);
            if (MedicineRequest == null)
            {
                return HttpNotFound();
            }
            Session["Id"] = AddId;
            return View(MedicineRequest);
        }
        [Authorize]
        public ActionResult Apply_MedicineRequest()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Apply_MedicineRequest(string Message, int AddID)
        {
            var UserId = User.Identity.GetUserId();
            var check = db.ApplyForMedicineRequests.Where(a => a.AddID == AddID && a.UserId == UserId).ToList();
            var medicineRequest = db.MedicineRequests.Where(a => a.Id == AddID).SingleOrDefault();

            if (check.Count < 1)
            {
                var add = new ApplyForMedicineRequest();
                add.UserId = UserId;
                add.AddID = AddID;
                add.Message = Message;
                add.ApplyDate = DateTime.Now;

                ApplicationDbContext db = new ApplicationDbContext();
                db.ApplyForMedicineRequests.Add(add);
                db.SaveChanges();

                MailBox mail = new MailBox();
                mail.Message = Message;
                mail.Subject = "التقدم إلى إعلان احتياج دواء";
                mail.TargetID = medicineRequest.UserId;
                mail.SenderID = UserId;
                mail.TimeStamp = System.DateTime.Now.ToString();
                db.MailBoxes.Add(mail);
                db.SaveChanges();

                ViewBag.Result = "تمت عملية المراسلة بنجاح";
            }
            else
            {
                ViewBag.Result = "المعذرة؛ لقد سبق وتقدمت إلى نفس الإعلان";
            }
            return View();
        }
        //----------------------------------------------------------------------------MedicineSupplyADD
        //****************************************************************************
        public ActionResult MedicineSupplyADD()
        {
            return View(db.CategoryMedicines.ToList());
        }
        public ActionResult Details_MedicineSupplyADD(int AddId)
        {
            var MedicineSupply = db.MedicineSupplies.Find(AddId);
            if (MedicineSupply == null)
            {
                return HttpNotFound();
            }
            Session["Id"] = AddId;
            return View(MedicineSupply);
        }
        [Authorize]
        public ActionResult Apply_MedicineSupply()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Apply_MedicineSupply(string Message, int AddID)
        {
            var UserId = User.Identity.GetUserId();
            var check = db.ApplyForMedicineSupplies.Where(a => a.AddID == AddID && a.UserId == UserId).ToList();
            var medicinesupply = db.MedicineSupplies.Where(a => a.Id == AddID).SingleOrDefault();

            if (check.Count < 1)
            {
                var add = new ApplyForMedicineSupply();
                add.UserId = UserId;
                add.AddID = AddID;
                add.Message = Message;
                add.ApplyDate = DateTime.Now;

                ApplicationDbContext db = new ApplicationDbContext();
                db.ApplyForMedicineSupplies.Add(add);
                db.SaveChanges();

                MailBox mail = new MailBox();
                mail.Message = Message;
                mail.Subject = "التقدم إلى إعلان تأمين دواء";
                mail.TargetID = medicinesupply.UserId;
                mail.SenderID = UserId;
                mail.TimeStamp = System.DateTime.Now.ToString();
                db.MailBoxes.Add(mail);
                db.SaveChanges();

                ViewBag.Result = "تمت عملية المراسلة بنجاح";
            }
            else
            {
                ViewBag.Result = "المعذرة؛ لقد سبق وتقدمت إلى نفس الإعلان";
            }
            return View();
        }
        //----------------------------------------------------------------------------

        [HttpPost]
        public ActionResult Search(string searchName)
        {
            var result = db.AllADDs.Where(a => a.BloodDonationAdd_bloodtype.Contains(searchName)
            || a.BloodRequestAdd_bloodtype.Contains(searchName)
            || a.MedicineRequestAdd_name.Contains(searchName)
            || a.MedicineSupplyAdd_name.Contains(searchName)).ToList();

            return View(result);
        }
        //----------------------------------------------------------------------------
    }
}