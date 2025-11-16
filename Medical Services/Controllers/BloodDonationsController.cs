using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Medical_Services.Models;
using Microsoft.AspNet.Identity;

namespace Medical_Services.Controllers
{
    [Authorize]
    public class BloodDonationsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: BloodDonations
        public ActionResult Index()
        {
            var UserId = User.Identity.GetUserId();
            var Bloodtype = db.BloodTypes.Where(b => b.UserId == UserId).SingleOrDefault();
            if (Bloodtype != null)
            {
                var bloodDonations = db.BloodDonations.Where(b => b.UserId == UserId).ToList();
                return View(bloodDonations.ToList());
            }
            else
            {
                ViewBag.Result = "يرجى تعديل الحساب وإدخال زمرة الدم الخاصة بكم قبل المحاولة.";
                return View();
            }
            
        }

        // GET: BloodDonations/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            BloodDonation bloodDonation = db.BloodDonations.Find(id);
            if (bloodDonation == null)
            {
                return HttpNotFound();
            }
            return View(bloodDonation);
        }

        // GET: BloodDonations/Create
        public ActionResult Create()
        {
            ViewBag.BloodTypeCategoryId = new SelectList(db.CategoryBloodTypes, "Id", "CategoryName");
            ViewBag.UserId = new SelectList(db.Users, "Id", "UserType");
            return View();
        }

        // POST: BloodDonations/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,UserId,BloodTypeCategoryId,BloodGroup,Rhesus,Hemoglobin,HealhState,ContagiousDisease,Message,DonateDate")] BloodDonation bloodDonation)
        {
            if (ModelState.IsValid)
            { 
                db.BloodDonations.Add(bloodDonation);
                db.SaveChanges();

                var bloodDonationnew = db.BloodDonations.Where(c => c.DonateDate == bloodDonation.DonateDate).SingleOrDefault();

                AllADDs add = new AllADDs();
                add.BloodDonationAddid = bloodDonationnew.Id;

                add.BloodDonationAdd_bloodtype = bloodDonation.BloodGroup;
                add.Add_Type = "إعلان تبرع بالدم ";
                db.AllADDs.Add(add);

                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.BloodTypeCategoryId = new SelectList(db.CategoryBloodTypes, "Id", "CategoryName", bloodDonation.BloodTypeCategoryId);
            ViewBag.UserId = new SelectList(db.Users, "Id", "UserType", bloodDonation.UserId);
            return View(bloodDonation);
        }

        // GET: BloodDonations/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            BloodDonation bloodDonation = db.BloodDonations.Find(id);
            if (bloodDonation == null)
            {
                return HttpNotFound();
            }
            ViewBag.BloodTypeCategoryId = new SelectList(db.CategoryBloodTypes, "Id", "CategoryName", bloodDonation.BloodTypeCategoryId);
            ViewBag.UserId = new SelectList(db.Users, "Id", "UserType", bloodDonation.UserId);
            return View(bloodDonation);
        }

        // POST: BloodDonations/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,UserId,BloodTypeCategoryId,BloodGroup,Rhesus,Hemoglobin,HealhState,ContagiousDisease,Message,DonateDate")] BloodDonation bloodDonation)
        {
            if (ModelState.IsValid)
            {
                db.Entry(bloodDonation).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.BloodTypeCategoryId = new SelectList(db.CategoryBloodTypes, "Id", "CategoryName", bloodDonation.BloodTypeCategoryId);
            ViewBag.UserId = new SelectList(db.Users, "Id", "UserType", bloodDonation.UserId);
            return View(bloodDonation);
        }

        // GET: BloodDonations/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            BloodDonation bloodDonation = db.BloodDonations.Find(id);
            if (bloodDonation == null)
            {
                return HttpNotFound();
            }
            return View(bloodDonation);
        }

        // POST: BloodDonations/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            BloodDonation bloodDonation = db.BloodDonations.Find(id);

            AllADDs AllADDs = db.AllADDs.Where(b => b.BloodDonationAddid == id).SingleOrDefault();
            db.AllADDs.Remove(AllADDs);
            db.BloodDonations.Remove(bloodDonation);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
