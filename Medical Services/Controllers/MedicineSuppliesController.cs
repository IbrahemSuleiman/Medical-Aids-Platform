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
    public class MedicineSuppliesController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: MedicineSupplies
        public ActionResult Index()
        {
            var UserId = User.Identity.GetUserId();
            var medicineSupplies = db.MedicineSupplies.Where(b => b.UserId == UserId).ToList();
            if (medicineSupplies != null)
            {
                return View(medicineSupplies);
            }
            else
            {
                return View();
            }
        }

        // GET: MedicineSupplies/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            MedicineSupply medicineSupply = db.MedicineSupplies.Find(id);
            if (medicineSupply == null)
            {
                return HttpNotFound();
            }
            return View(medicineSupply);
        }

        // GET: MedicineSupplies/Create
        public ActionResult Create()
        {
            ViewBag.MedicineCategoryId = new SelectList(db.CategoryMedicines, "Id", "CategoryName");
            ViewBag.UserId = new SelectList(db.ApplicationUsers, "Id", "UserType");
            return View();
        }

        // POST: MedicineSupplies/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,UserId,MedicineName,Quantity,Price,Note,AnnounceDate,MedicineCategoryId")] MedicineSupply medicineSupply)
        {
            if (ModelState.IsValid)
            {
                medicineSupply.Id = db.MedicineSupplies.Count() + 1;
                db.MedicineSupplies.Add(medicineSupply);
                db.SaveChanges();

                var MedicineSupplynew = db.MedicineSupplies.Where(c => c.AnnounceDate == medicineSupply.AnnounceDate).SingleOrDefault();

                AllADDs add = new AllADDs();
                add.MedicineSupplyAddid = MedicineSupplynew.Id;
                add.MedicineSupplyAdd_name = medicineSupply.MedicineName;
                add.Add_Type = "إعلان تأمين دواء";
                db.AllADDs.Add(add);

                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.MedicineCategoryId = new SelectList(db.Medicines, "Id", "Name", medicineSupply.MedicineCategoryId);
            ViewBag.UserId = new SelectList(db.ApplicationUsers, "Id", "UserType", medicineSupply.UserId);
            return View(medicineSupply);
        }

        // GET: MedicineSupplies/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            MedicineSupply medicineSupply = db.MedicineSupplies.Find(id);
            if (medicineSupply == null)
            {
                return HttpNotFound();
            }
            ViewBag.MedicineCategoryId = new SelectList(db.CategoryMedicines, "Id", "CategoryName", medicineSupply.MedicineCategoryId);
            ViewBag.UserId = new SelectList(db.ApplicationUsers, "Id", "UserType", medicineSupply.UserId);
            return View(medicineSupply);
        }

        // POST: MedicineSupplies/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,UserId,MedicineName,Quantity,Price,Note,AnnounceDate,MedicineCategoryId")] MedicineSupply medicineSupply)
        {
            if (ModelState.IsValid)
            {
                db.Entry(medicineSupply).State = EntityState.Modified;
                db.SaveChanges();

                AllADDs add = db.AllADDs.Where(b => b.MedicineSupplyAddid == medicineSupply.Id).SingleOrDefault();
                add.MedicineSupplyAdd_name = medicineSupply.MedicineName;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.MedicineCategoryId = new SelectList(db.Medicines, "Id", "Name", medicineSupply.MedicineCategoryId);
            ViewBag.UserId = new SelectList(db.ApplicationUsers, "Id", "UserType", medicineSupply.UserId);
            return View(medicineSupply);
        }

        // GET: MedicineSupplies/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            MedicineSupply medicineSupply = db.MedicineSupplies.Find(id);
            ViewBag.MedicineCategoryId = medicineSupply.MedicineCategoryId;
            if (medicineSupply == null)
            {
                return HttpNotFound();
            }
            return View(medicineSupply);
        }

        // POST: MedicineSupplies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            MedicineSupply medicineSupply = db.MedicineSupplies.Find(id);
            db.MedicineSupplies.Remove(medicineSupply);

            AllADDs AllADDs = db.AllADDs.Where(b => b.MedicineSupplyAddid == id).SingleOrDefault();
            db.AllADDs.Remove(AllADDs);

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
